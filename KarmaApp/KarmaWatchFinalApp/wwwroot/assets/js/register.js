
    document.getElementById('togglePassword').addEventListener('click', function () {
        var passwordField = document.getElementById('password');
    var eyeIcon = document.getElementById('passwordEyeIcon');
    if (passwordField.type === 'password') {
        passwordField.type = 'text';
    eyeIcon.classList.remove('fa-eye');
    eyeIcon.classList.add('fa-eye-slash');
        } else {
        passwordField.type = 'password';
    eyeIcon.classList.remove('fa-eye-slash');
    eyeIcon.classList.add('fa-eye');
        }
    });

    document.getElementById('toggleConfirmPassword').addEventListener('click', function () {
        var confirmPasswordField = document.getElementById('confirmPassword');
    var confirmEyeIcon = document.getElementById('confirmPasswordEyeIcon');
    if (confirmPasswordField.type === 'password') {
        confirmPasswordField.type = 'text';
    confirmEyeIcon.classList.remove('fa-eye');
    confirmEyeIcon.classList.add('fa-eye-slash');
        } else {
        confirmPasswordField.type = 'password';
    confirmEyeIcon.classList.remove('fa-eye-slash');
    confirmEyeIcon.classList.add('fa-eye');
        }
    });

