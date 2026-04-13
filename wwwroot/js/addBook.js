

let coverBase64 = null; 


function validate() {
    let valid = true;

    const title = document.getElementById('title').value.trim();
    const titleErr = document.getElementById('error-title');
    if (title.length < 3) {
        titleErr.textContent = 'Минимум 3 символа'; valid = false;
    } else { titleErr.textContent = ''; }

    const author = document.getElementById('author').value.trim();
    const authorErr = document.getElementById('error-author');
    if (author.length < 3) {
        authorErr.textContent = 'Минимум 3 символа'; valid = false;
    } else { authorErr.textContent = ''; }

    const year = parseInt(document.getElementById('year').value);
    const yearErr = document.getElementById('error-year');
    const curYear = new Date().getFullYear();
    if (isNaN(year) || year < 1500 || year > curYear) {
        yearErr.textContent = `Год от 1500 до ${curYear}`; valid = false;
    } else { yearErr.textContent = ''; }

    const price = parseFloat(document.getElementById('price').value);
    const priceErr = document.getElementById('error-price');
    if (isNaN(price) || price <= 0 || price > 50000) {
        priceErr.textContent = 'Цена от 1 до 50 000 ₽'; valid = false;
    } else { priceErr.textContent = ''; }

    const stock = parseInt(document.getElementById('stock').value);
    const stockErr = document.getElementById('error-stock');
    if (isNaN(stock) || stock < 0 || stock > 999) {
        stockErr.textContent = 'Количество от 0 до 999'; valid = false;
    } else { stockErr.textContent = ''; }

    const genre = document.getElementById('genre').value;
    if (!genre) {
        document.getElementById('error-genre').textContent = 'Выберите жанр'; valid = false;
    } else { document.getElementById('error-genre').textContent = ''; }

    const age = document.getElementById('ageCategory').value;
    if (!age) {
        document.getElementById('error-age').textContent = 'Выберите возраст'; valid = false;
    } else { document.getElementById('error-age').textContent = ''; }

    return valid;
}


document.getElementById('addBookForm').addEventListener('submit', function (e) {
    e.preventDefault();
    if (!validate()) return;

    const submitBtn = document.querySelector('.submit-btn');
    submitBtn.disabled = true;
    submitBtn.textContent = 'Добавляем...';

    const payload = {
        title:       document.getElementById('title').value.trim(),
        author:      document.getElementById('author').value.trim(),
        year:        parseInt(document.getElementById('year').value),
        price:       parseFloat(document.getElementById('price').value),
        stock:       parseInt(document.getElementById('stock').value),
        genre:       document.getElementById('genre').value,
        ageCategory: document.getElementById('ageCategory').value,
        description: document.getElementById('description').value.trim(),
        coverBase64: coverBase64   
    };

    fetch('/Catalog/AddBook', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
    .then(r => {
        if (!r.ok) return r.json().then(err => { throw new Error(err.error); });
        return r.json();
    })
    .then(data => {
        const msg = document.getElementById('formSuccess');
        msg.innerHTML = `✅ Книга <strong>«${data.book.title}»</strong> успешно добавлена!
            <a href="/Catalog/Details/${data.book.id}" style="color:#155724">Посмотреть →</a>`;
        msg.style.display = 'block';
        document.getElementById('addBookForm').reset();
        coverBase64 = null;
        resetCover();
        showToast(`Книга «${data.book.title}» добавлена!`);
        setTimeout(() => { msg.style.display = 'none'; }, 6000);
    })
    .catch(err => { showToast('Ошибка: ' + err.message); })
    .finally(() => { submitBtn.disabled = false; submitBtn.textContent = 'Добавить книгу'; });
});


const coverInput      = document.getElementById('cover');
const coverPreview    = document.getElementById('coverPreview');
const coverPlaceholder= document.getElementById('coverPlaceholder');
const coverRemoveBtn  = document.getElementById('coverRemove');
const coverArea       = document.getElementById('coverUploadArea');

function loadCoverFile(file) {
    if (!file) return;
    const errEl = document.getElementById('error-cover');
    if (!file.type.startsWith('image/')) { errEl.textContent = 'Только изображения'; return; }
    if (file.size > 5 * 1024 * 1024)    { errEl.textContent = 'Макс. 5 МБ'; return; }
    errEl.textContent = '';

    const reader = new FileReader();
    reader.onload = e => {
        coverBase64 = e.target.result;   
        coverPreview.src = coverBase64;
        coverPreview.style.display = 'block';
        coverPlaceholder.style.display = 'none';
        coverRemoveBtn.style.display = 'flex';
    };
    reader.readAsDataURL(file);
}

function resetCover() {
    coverInput.value = '';
    coverPreview.src = '';
    coverBase64 = null;
    coverPreview.style.display = 'none';
    coverPlaceholder.style.display = 'flex';
    coverRemoveBtn.style.display = 'none';
}

coverInput.addEventListener('change', e => loadCoverFile(e.target.files[0]));
coverRemoveBtn.addEventListener('click', resetCover);
coverArea.addEventListener('dragover', e => { e.preventDefault(); coverArea.classList.add('drag-over'); });
coverArea.addEventListener('dragleave', () => coverArea.classList.remove('drag-over'));
coverArea.addEventListener('drop', e => {
    e.preventDefault();
    coverArea.classList.remove('drag-over');
    loadCoverFile(e.dataTransfer.files[0]);
});
