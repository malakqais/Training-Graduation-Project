function toggleMenu() {
    var m = document.getElementById('mobileMenu');

    if (m) {
        m.classList.toggle('active');
    }
}

function normalizeText(t) {
    return String(t || '')
        .toLowerCase()
        .replace(/أ|إ|آ/g, 'ا')
        .replace(/ة/g, 'ه')
        .replace(/ى/g, 'ي')
        .replace(/ؤ/g, 'و')
        .replace(/ئ/g, 'ي')
        .trim();
}

// إنشاء حساب أدمن افتراضي إذا مش موجود
(function () {
    var users = JSON.parse(localStorage.getItem("tailorhubUsers") || "[]");

    var adminExists = users.some(function (u) {
        return u.email === 'admin@tailorhub.jo' || u.email === 'malak@tailorhub.jo' || u.email === 'zoubimalak45@gmail.com';
    });

    if (!adminExists) {
        users.push({
            fullName: "ملاك الزعبي",
            email: "zoubimalak45@gmail.com",
            phone: "0779860338",
            city: "عمان",
            password: "admin",
            userType: "admin",
            bio: "مدير المنصة",
            createdAt: new Date().toISOString()
        });

        localStorage.setItem("tailorhubUsers", JSON.stringify(users));
    }
})();

window.onload = function () {
    var currentUser = JSON.parse(localStorage.getItem('tailorhubUser') || "null");

    var accountLink = document.getElementById('accountLink');
    var loginBtn = document.querySelector('.login-btn');
    var registerBtn = document.querySelector('.register-btn');

    if (currentUser) {
        if (accountLink) {
            accountLink.style.display = 'block';

            if (currentUser.userType === 'tailor') {
                accountLink.href = 'tailor-dashboard.html';
            } else if (currentUser.userType === 'admin' || currentUser.email === 'zoubimalak45@gmail.com') {
                accountLink.href = 'admin-dashboard.html';
            } else {
                accountLink.href = 'my-account.html';
            }
        }

        if (loginBtn) {
            loginBtn.style.display = 'none';
        }

        if (registerBtn) {
            registerBtn.style.display = 'none';
        }
    } else {
        if (accountLink) {
            accountLink.style.display = 'none';
        }
    }
};

// تبديل رؤية كلمة المرور
document.getElementById('togglePassword').onclick = function () {
    var passInput = document.getElementById('password');

    if (passInput.type === 'password') {
        passInput.type = 'text';
        this.innerHTML = '👁️‍🗨️';
    } else {
        passInput.type = 'password';
        this.innerHTML = '👁️';
    }
};

document.getElementById('loginForm').onsubmit = function (e) {
    e.preventDefault();

    var emailInput = document.getElementById('email');
    var passwordInput = document.getElementById('password');
    var loginError = document.getElementById('loginError');

    var users = JSON.parse(localStorage.getItem("tailorhubUsers") || "[]");

    var foundUser = users.find(function (u) {
        return u.email === emailInput.value && u.password === passwordInput.value;
    });

    if (foundUser) {
        loginError.style.display = 'none';

        localStorage.setItem("tailorhubUser", JSON.stringify(foundUser));

        if (foundUser.userType === "admin" || foundUser.email === "admin@tailorhub.jo" || foundUser.email === "zoubimalak45@gmail.com") {
            location.href = "admin-dashboard.html";
        } else if (foundUser.userType === "tailor") {
            location.href = "tailor-dashboard.html";
        } else {
            location.href = "my-account.html";
        }
    } else {
        loginError.style.display = 'block';
    }
};