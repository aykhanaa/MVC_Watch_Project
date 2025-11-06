

document.getElementById('togglePassword').addEventListener('click', function (e) {
    // Toggle the type of the input field between 'password' and 'text'
    var passwordField = document.getElementById('password');
    var icon = document.getElementById('eyeIcon');

    if (passwordField.type === 'password') {
        passwordField.type = 'text';
        icon.classList.remove('fa-eye');
        icon.classList.add('fa-eye-slash');
    } else {
        passwordField.type = 'password';
        icon.classList.remove('fa-eye-slash');
        icon.classList.add('fa-eye');
    }
});

