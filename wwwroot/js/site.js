
function showToast(msg, duration = 2500) {
    const toast = document.getElementById('toast');
    if (!toast) return;
    toast.textContent = msg;
    toast.classList.add('show');
    setTimeout(() => toast.classList.remove('show'), duration);
}


document.addEventListener('DOMContentLoaded', function () {
    fetch('/Cart/Count')
        .then(r => r.json())
        .then(data => {
            const badge = document.getElementById('cartBadge');
            if (badge) badge.textContent = data.count;
        })
        .catch(() => {}); // тихо, если не удалось
});
