// Admin pages ka common search aur status filter
const search = document.querySelector('.js-search');
const status = document.querySelector('.js-status');
const rows = document.querySelectorAll('.js-row');
const count = document.querySelector('.js-count');

function filterRows() {
    const text = search ? search.value.toLowerCase().trim() : '';
    let visible = 0;

    rows.forEach(row => {
        const show = row.dataset.text.includes(text)
            && (!status || !status.value || row.dataset.status === status.value);
        row.classList.toggle('d-none', !show);
        if (show) visible++;
    });

    if (count) count.textContent = `Showing ${visible} of ${rows.length} records`;
}

search?.addEventListener('input', filterRows);
status?.addEventListener('change', filterRows);

// ======Hamburger: show or hide the sidebar ===========
document.querySelector('.js-menu')?.addEventListener('click', () => {
    document.querySelector('.admin-wrapper').classList.toggle('collapsed');
});