var selectedProduct = {};

function openProductModal(title, tailor, price, desc, icon, sizes) {
    selectedProduct = { title: title, tailor: tailor, price: price, desc: desc, icon: icon };

    // Reset login notification state
    document.getElementById('loginNotification').style.display = "none";
    document.getElementById('modalFooterControls').style.display = "flex";

    document.getElementById('modalTitle').innerText = title;
    document.getElementById('modalTailor').innerText = tailor;
    document.getElementById('modalDesc').innerText = desc;
    document.getElementById('modalPrice').innerText = price + " JOD";
    
    // Check if icon is a URL (starts with http) or an emoji/text
    var modalIconElem = document.getElementById('modalIcon');
    if (icon && icon.startsWith('http')) {
        modalIconElem.innerHTML = `<img src="${icon}" alt="${title}" style="width:100%; height:100%; object-fit:cover; border-radius:15px;" />`;
        modalIconElem.style.fontSize = "0";
        modalIconElem.style.padding = "0";
        modalIconElem.style.overflow = "hidden";
        modalIconElem.style.display = "flex"; // ensure image takes full space
    } else {
        modalIconElem.innerText = icon;
        modalIconElem.style.fontSize = ""; // reset to default
        modalIconElem.style.padding = "";
    }

    var sizeDiv = document.getElementById('modalSizes');
    sizeDiv.innerHTML = "";
    sizes.forEach(function (size) {
        sizeDiv.innerHTML += `<button class="size-option" onclick="selectModalSize('${size}', this)">${size}</button>`;
    });

    // Pre-select first size
    if (sizes.length > 0) {
        setTimeout(function () {
            var firstBtn = sizeDiv.querySelector('.size-option');
            if (firstBtn) firstBtn.click();
        }, 50);
    }

    document.getElementById('productModal').classList.add('active');
}

function closeProductModal() {
    document.getElementById('productModal').classList.remove('active');
}

function selectModalSize(size, btn) {
    document.querySelectorAll('.size-option').forEach(function (b) {
        b.classList.remove('active');
    });
    btn.classList.add('active');
    selectedProduct.size = size;
}

function openCheckout(isLoggedIn) {
    if (isLoggedIn === false) {
        document.getElementById('loginNotification').style.display = "block";
        document.getElementById('modalFooterControls').style.display = "none";
        return;
    }

    if (!selectedProduct.size) {
        alert("يرجى تحديد المقاس المناسب أولاً.");
        return;
    }
    closeProductModal();

    document.getElementById('checkoutProductTitle').innerText = selectedProduct.title + " (مقاس " + selectedProduct.size + ")";
    document.getElementById('checkoutPriceText').innerText = (selectedProduct.price + 3) + " JOD (توصيل +3 JOD)";

    document.getElementById('checkoutModal').classList.add('active');
}

function closeCheckoutModal() {
    document.getElementById('checkoutModal').classList.remove('active');
    document.getElementById('purchaseForm').reset();
    document.getElementById('purchaseForm').style.display = "block";
    document.getElementById('purchaseSuccess').style.display = "none";
}

function submitPurchase(e) {
    e.preventDefault();

    var randId = "THP-" + Math.floor(100000 + Math.random() * 900000);
    document.getElementById('purchaseOrderId').innerText = randId;

    document.getElementById('purchaseForm').style.display = "none";
    document.getElementById('purchaseSuccess').style.display = "block";
}

function filterShop() {
    var search = normalizeText(document.getElementById('shopSearchInput').value);
    var category = document.getElementById('shopCategoryFilter').value;

    document.querySelectorAll('.product-card').forEach(function (card) {
        var title = normalizeText(card.dataset.title);
        var tailor = normalizeText(card.dataset.tailor);
        var cat = card.dataset.category;

        var matchesSearch = title.includes(search) || tailor.includes(search);
        var matchesCategory = category === "all" || cat === category;

        if (matchesSearch && matchesCategory) {
            card.style.display = "flex";
        } else {
            card.style.display = "none";
        }
    });
}

function normalizeText(t) {
    return String(t || '').toLowerCase()
        .replace(/أ|إ|آ/g, 'ا')
        .replace(/ة/g, 'ه')
        .replace(/ى/g, 'ي')
        .replace(/ؤ/g, 'و')
        .replace(/ئ/g, 'ي')
        .replace(/\s+/g, ' ')
        .trim();
}
