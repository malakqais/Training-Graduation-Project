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
    // Render real stats
    renderRealStats();
};

function renderRealStats() {
    var tailors = JSON.parse(localStorage.getItem("tailorhubTailors") || "[]");
    var orders = JSON.parse(localStorage.getItem("tailorhubOrders") || "[]");
    var users = JSON.parse(localStorage.getItem("tailorhubUsers") || "[]");
    var cities = JSON.parse(localStorage.getItem("tailorhubCities") || '["عمان", "إربد", "الزرقاء", "السلط", "مادبا", "الكرك"]');

    var totalTailors = tailors.length;
    var completedOrders = orders.filter(function (o) { return o.status === "مكتمل"; }).length;
    var totalCustomers = users.filter(function (u) { return u.userType === "customer"; }).length;
    var totalCities = cities.length;

    document.getElementById('aboutTailors').innerHTML = "+" + totalTailors;
    document.getElementById('aboutOrders').innerHTML = "+" + completedOrders;
    document.getElementById('aboutCustomers').innerHTML = "+" + totalCustomers;
    document.getElementById('aboutCities').innerHTML = "+" + totalCities;
}
  

        function toggleMenu() {
            var menu = document.getElementById("mobileMenu");

        if (menu) {
            menu.classList.toggle("active");
            }
        }