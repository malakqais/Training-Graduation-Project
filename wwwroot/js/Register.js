function toggleTailorFields() {
    var roleSelect = document.getElementById('Role');
    var tailorFields = document.querySelectorAll('.tailor-field');

    if (roleSelect) {
        tailorFields.forEach(function (field) {
            if (roleSelect.value === 'tailor') {
                field.style.display = 'flex';
                var input = field.querySelector('input');
                if (input) input.setAttribute('required', 'required');
            } else {
                field.style.display = 'none';
                var input = field.querySelector('input');
                if (input) input.removeAttribute('required');
            }
        });
    }
}

document.addEventListener('DOMContentLoaded', function () {
    // Initialize tailor fields state
    toggleTailorFields();

    var roleSelect = document.getElementById('Role');
    if (roleSelect) {
        roleSelect.addEventListener('change', toggleTailorFields);
    }

    // Toggle Password Visibility
    var togglePassword = document.getElementById('togglePassword');
    var password = document.getElementById('Password');

    if (togglePassword && password) {
        togglePassword.addEventListener('click', function () {
            var type = password.getAttribute('type') === 'password' ? 'text' : 'password';
            password.setAttribute('type', type);
            this.textContent = type === 'password' ? '👁️' : '🔒';
        });
    }
});
