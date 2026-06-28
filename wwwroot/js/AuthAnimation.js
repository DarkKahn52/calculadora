const form = document.getElementById('authForm');
const main = document.getElementById('authMain');

if (form && main) {
    form.addEventListener('submit', function () {
        main.classList.add('logged-in');
    });
}
