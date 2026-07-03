
function renderFeatured() {
    var box = document.getElementById('featuredTailors');
    box.innerHTML = '';

    var tailors = JSON.parse(localStorage.getItem("tailorhubTailors") || "[]").slice(0, 8);

    if (tailors.length === 0) {
        box.innerHTML = '<p style="grid-column:1/-1; text-align:center; padding:40px; color:#666;">لا يوجد خياطون متاحون حالياً. كن أول من ينضم إلينا!</p>';
        return;
    }

    tailors.forEach(function (t) {
        var avatarHTML = t.avatar ? `<img src="${t.avatar}" style="width:100%; height:100%; object-fit:cover; border-radius:inherit;">` : t.letter;
        box.innerHTML += `<div class="tailor-card"><div class="tailor-img"><div class="placeholder-img" style="${t.avatar ? 'background:none' : ''}">${avatarHTML}</div><span class="heart" onclick="toggleFavorite(event,'${t.id}',this)">${isFavorite(t.id) ? '♥' : '♡'}</span></div><div class="tailor-content"><h3>${t.name}</h3><p class="service">${t.service}</p><div class="tailor-info"><span>${t.city}</span><span>${t.rate || 0} تقييم</span></div><p class="price">يبدأ من ${t.price || 0} د.أ</p><a href="tailor-profile.html?tailor=${t.id}" class="card-btn">عرض الملف</a></div></div>`
    })
}

function favs() { return JSON.parse(localStorage.getItem('favorites') || '[]') }
function isFavorite(id) { return favs().indexOf(id) !== -1 }
function toggleFavorite(e, id, el) { e.stopPropagation(); var f = favs(); if (f.indexOf(id) === -1) { f.push(id); el.innerHTML = '♥' } else { f = f.filter(x => x !== id); el.innerHTML = '♡' } localStorage.setItem('favorites', JSON.stringify(f)) }
function searchTailor(event) { event.preventDefault(); var v = document.getElementById('searchInput').value.trim(); if (v === '') { document.getElementById('searchResult').innerHTML = 'اكتبي اسم الخياط او الخدمة او المدينة'; document.getElementById('searchResult').style.color = 'red'; return } window.location.href = 'tailors.html?search=' + encodeURIComponent(v) }
function goService(s) { window.location.href = 'tailors.html?search=' + encodeURIComponent(s) }
function goCity(c) { window.location.href = 'tailors.html?city=' + encodeURIComponent(c) }

// Ensure default data is seeded if empty
(function () {
    if (!localStorage.getItem("tailorhubTailors")) {
        var initialTailors = [
            { id: "yasmeen", slug: "yasmeen", email: "yasmeen@tailorhub.jo", name: "أتيليه الياسمين", city: "عمان", service: "تفصيل فساتين سهرة وأعراس", price: 45, rate: 4.8, bio: "تفصيل فساتين سهرة وأفراح ومناسبات خاصة بأحدث القصات العالمية والموديلات الأنيقة", letter: "ي", gallery: [], verified: true },
            { id: "yousef", slug: "yousef", email: "yousef@tailorhub.jo", name: "دار يوسف للتفصيل", city: "الزرقاء", service: "بدلات رسمية ومناسبات", price: 80, rate: 4.9, bio: "تفصيل أحدث البدلات الرسمية والملابس التراثية الأردنية بأيدي أمهر المعلمين", letter: "د", gallery: [], verified: true },
            { id: "jordan", slug: "jordan", email: "jordan@tailorhub.jo", name: "مخيطة الأردن الرسمية", city: "إربد", service: "الثوب الأردني المطرز", price: 70, rate: 4.5, bio: "تفصيل وتطريز الأثواب والزي التراثي الأردني والعباءات الهاشمية بأعلى درجات الفخامة", letter: "أ", gallery: [], verified: false }
        ];
        localStorage.setItem("tailorhubTailors", JSON.stringify(initialTailors));
    }
    if (!localStorage.getItem("tailorhubCities")) {
        var defaultCities = ["عمان", "إربد", "مادبا", "السلط", "الكرك", "جرش", "معان", "العقبه", "الزرقاء", "عجلون", "المفرق", "البلقاء", "الطفيلة"];
        localStorage.setItem("tailorhubCities", JSON.stringify(defaultCities));
    }
})();

function renderRealStats() {
    var tailors = JSON.parse(localStorage.getItem("tailorhubTailors") || "[]");
    var orders = JSON.parse(localStorage.getItem("tailorhubOrders") || "[]");
    var cities = JSON.parse(localStorage.getItem("tailorhubCities") || '["عمان", "إربد", "الزرقاء", "السلط", "مادبا", "الكرك"]');

    var totalTailors = tailors.length;
    var totalOrders = orders.length;
    var totalCities = cities.length;

    // Calculate average rating
    var totalRate = 0;
    tailors.forEach(function (t) {
        totalRate += Number(t.rate || 0);
    });
    var avgRating = tailors.length > 0 ? (totalRate / tailors.length).toFixed(1) : "4.8";

    document.getElementById('statsTailors').innerHTML = totalTailors + "+";
    document.getElementById('statsOrders').innerHTML = totalOrders + "+";
    document.getElementById('statsCities').innerHTML = totalCities;
    document.getElementById('statsRating').innerHTML = avgRating;
}

renderFeatured();
renderRealStats();