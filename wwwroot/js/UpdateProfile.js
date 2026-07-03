document.addEventListener("DOMContentLoaded", function () {
    var form = document.querySelector("form");
    if (form) {
        form.addEventListener("submit", function (e) {
            var currentPassword = document.getElementById("currentPassword") ? document.getElementById("currentPassword").value : "";
            var newPassword = document.getElementById("newPassword") ? document.getElementById("newPassword").value : "";

            if (newPassword && !currentPassword) {
                alert("يرجى إدخال كلمة المرور الحالية لتتمكن من تغييرها إلى كلمة المرور الجديدة.");
                e.preventDefault();
                return false;
            }
            if (currentPassword && !newPassword) {
                alert("يرجى إدخال كلمة المرور الجديدة التي ترغب في تعيينها.");
                e.preventDefault();
                return false;
            }
        });
    }
});
