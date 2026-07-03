window.onload = function () {
    var checkUser = (typeof user !== 'undefined' ? user : null) || (typeof userData !== 'undefined' ? userData : null) || JSON.parse(localStorage.getItem('tailorhubUser'));
    if (checkUser && checkUser.userType === 'tailor') {
        document.querySelectorAll('.nav-links a, .mobile-menu a').forEach(function (link) {
            var href = link.getAttribute('href');
            if (href === 'tailors.html' || href === 'custom-order.html' || href === 'booking.html' || href === 'tracking.html') {
                link.style.display = 'none';
                if (link.parentElement.tagName === 'LI') {
                    link.parentElement.style.display = 'none';
                }
            }
        });
    }

    var user = JSON.parse(localStorage.getItem('tailorhubUser'));
    var accountLink = document.getElementById('accountLink');
    var loginBtn = document.querySelector('.login-btn');
    var registerBtn = document.querySelector('.register-btn');

    if (user) {
        if (accountLink) {
            accountLink.style.display = 'block';
            accountLink.href = user.userType === 'tailor' ? 'tailor-dashboard.html' : ((user.userType === 'admin' || user.email === 'zoubimalak45@gmail.com') ? 'admin-dashboard.html' : 'my-account.html');
        }
        if (loginBtn) loginBtn.style.display = 'none';
        if (registerBtn) registerBtn.style.display = 'none';
    } else {
        if (accountLink) accountLink.style.display = 'none';
    }
};
    

        function toggleMenu() {
            var menu = document.getElementById("mobileMenu");

        if (menu) {
            menu.classList.toggle("active");
            }
        }

        document.getElementById("contactForm").onsubmit = function (event) {
            event.preventDefault();

        var messages = JSON.parse(localStorage.getItem("tailorhubMessages") || "[]");

        var newMessage = {
            name: document.getElementById("fullName").value.trim(),
        email: document.getElementById("email").value.trim(),
        message: document.getElementById("message").value.trim(),
        createdAt: new Date().toLocaleString("ar-JO")
            };

        messages.unshift(newMessage);

        localStorage.setItem("tailorhubMessages", JSON.stringify(messages));

        document.getElementById("successMessage").style.display = "block";

        document.getElementById("contactForm").reset();

        setTimeout(function () {
            document.getElementById("successMessage").style.display = "none";
            }, 4000);
        };
 
