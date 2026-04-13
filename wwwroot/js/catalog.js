

const state = {
    search: '', genre: 'all', ageCategory: 'all',
    priceFrom: null, priceTo: null, sortBy: 'stock',
    page: 1, pageSize: 8
};

const grid        = document.getElementById('booksGrid');
const totalEl     = document.getElementById('totalCount');
const spinner     = document.getElementById('loadingSpinner');
const loadMoreBtn = document.getElementById('loadMoreBtn');


function buildCard(book) {
    const imgSrc = book.coverBase64
        ? book.coverBase64
        : `/images/${book.imageFile}`;

    const cartBtn = book.inCart
        ? `<button class="btn btn-in-cart" data-id="${book.id}" disabled>✅ В корзине</button>`
        : `<button class="btn btn-primary add-to-cart-btn" data-id="${book.id}">🛒 В корзину</button>`;

    return `
        <div class="book-card" data-id="${book.id}">
            <a href="/Catalog/Details/${book.id}">
                <img src="${imgSrc}" alt="${book.title}" onerror="this.src='/images/placeholder.png'"/>
                <h3>${book.title}</h3>
            </a>
            <p class="author">${book.author}</p>
            <p>Осталось: <strong>${book.stock}</strong></p>
            <p class="price">${book.price} ₽</p>
            <p class="meta">${book.genre} · ${book.ageCategory}</p>
            ${cartBtn}
        </div>`;
}


function bindCartButtons() {
    grid.querySelectorAll('.add-to-cart-btn').forEach(btn => {
        if (btn._bound) return;
        btn._bound = true;
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();
            addToCart(parseInt(this.dataset.id), this);
        });
    });
}


function addToCart(bookId, btn) {
    fetch('/Cart/Add', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ bookId })
    })
    .then(r => r.json())
    .then(data => {
        showToast(data.message);
        const badge = document.getElementById('cartBadge');
        if (badge) badge.textContent = data.cartCount;

        
        if (btn && !data.alreadyInCart) {
            btn.textContent = '✅ В корзине';
            btn.classList.remove('btn-primary', 'add-to-cart-btn');
            btn.classList.add('btn-in-cart');
            btn.disabled = true;
        }
    })
    .catch(() => showToast('Ошибка при добавлении в корзину'));
}


function fetchBooks(append = false) {
    spinner.style.display = 'inline';

    const params = new URLSearchParams();
    if (state.search)              params.append('search', state.search);
    if (state.genre !== 'all')     params.append('genre', state.genre);
    if (state.ageCategory !== 'all') params.append('ageCategory', state.ageCategory);
    if (state.priceFrom != null)   params.append('priceFrom', state.priceFrom);
    if (state.priceTo != null)     params.append('priceTo', state.priceTo);
    params.append('sortBy',   state.sortBy);
    params.append('page',     state.page);
    params.append('pageSize', state.pageSize);

    fetch(`/Catalog/Filter?${params}`)
        .then(r => r.json())
        .then(data => {
            spinner.style.display = 'none';

            if (append) {
                data.books.forEach(b => grid.insertAdjacentHTML('beforeend', buildCard(b)));
            } else {
                grid.innerHTML = data.books.length
                    ? data.books.map(buildCard).join('')
                    : '<p style="padding:30px;text-align:center;color:#aaa;grid-column:1/-1">Книги не найдены 😔</p>';
            }

            bindCartButtons();
            totalEl.textContent = data.totalCount;

            if (data.hasMore) {
                loadMoreBtn.style.display = 'inline-block';
                loadMoreBtn.dataset.page = state.page + 1;
            } else {
                loadMoreBtn.style.display = 'none';
            }
        })
        .catch(() => {
            spinner.style.display = 'none';
            showToast('Ошибка загрузки данных');
        });
}


loadMoreBtn?.addEventListener('click', function () {
    state.page = parseInt(this.dataset.page);
    fetchBooks(true);
});


let searchTimer = null;
document.getElementById('searchInput').addEventListener('input', function () {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(() => {
        state.search = this.value.trim();
        state.page = 1;
        fetchBooks(false);
    }, 400);
});


document.getElementById('sortSelect').addEventListener('change', function () {
    state.sortBy = this.value; state.page = 1; fetchBooks(false);
});
document.getElementById('genreSelect').addEventListener('change', function () {
    state.genre = this.value; state.page = 1; fetchBooks(false);
});
document.getElementById('ageSelect').addEventListener('change', function () {
    state.ageCategory = this.value; state.page = 1; fetchBooks(false);
});

let priceTimer = null;
function onPriceChange() {
    clearTimeout(priceTimer);
    priceTimer = setTimeout(() => {
        state.priceFrom = document.getElementById('priceFrom').value || null;
        state.priceTo   = document.getElementById('priceTo').value   || null;
        state.page = 1;
        fetchBooks(false);
    }, 600);
}
document.getElementById('priceFrom').addEventListener('input', onPriceChange);
document.getElementById('priceTo').addEventListener('input', onPriceChange);


bindCartButtons();
