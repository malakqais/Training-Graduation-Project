// Global State
var activeProductId = null;
var activeProductName = "";
var activeProductPrice = "";
var selectedSize = "";

// Open Details Dialog
function openDetails(id, name, icon, desc, price, tailorName, sizesStr) {
    activeProductId = id;
    activeProductName = name;
    activeProductPrice = price;
    selectedSize = "";

    var modalTitle = document.getElementById('modalTitle');
    var modalIcon = document.getElementById('modalIcon');
    var modalDesc = document.getElementById('modalDesc');
    var modalPrice = document.getElementById('modalPrice');
    var modalTailor = document.getElementById('modalTailor');
    var sizeContainer = document.getElementById('modalSizes');

    if (modalTitle) modalTitle.innerHTML = name;
    if (modalIcon) modalIcon.innerHTML = icon || "👗";
    if (modalDesc) modalDesc.innerHTML = desc || "لا يوجد وصف إضافي لهذه القطعة.";
    if (modalPrice) modalPrice.innerHTML = price + " د.أ";

    if (modalTailor) {
        var letter = tailorName ? tailorName.charAt(0) : "ت";
        modalTailor.innerHTML = `
            <span class="letter">${letter}</span>
            <span>الأتيليه المصنع: ${tailorName || "تيلورهب"}</span>
        `;
    }

    if (sizeContainer) {
        sizeContainer.innerHTML = "";
        if (sizesStr) {
            // Split sizes by comma or parse from JSON
            var sizes = [];
            try {
                if (sizesStr.startsWith('[') && sizesStr.endsWith(']')) {
                    sizes = JSON.parse(sizesStr);
                } else {
                    sizes = sizesStr.split(',').map(s => s.trim()).filter(s => s);
                }
            } catch (e) {
                sizes = sizesStr.split(',').map(s => s.trim()).filter(s => s);
            }

            if (sizes.length === 0) {
                sizeContainer.innerHTML = "<span style='color: var(--text-secondary); font-size: 13px;'>مقاس موحد (Free Size)</span>";
                selectedSize = "Free Size";
            } else {
                sizes.forEach(function (size) {
                    sizeContainer.innerHTML += `
                        <button type="button" class="size-option" onclick="selectSize(this, '${size}')">${size}</button>
                    `;
                });
            }
        } else {
            sizeContainer.innerHTML = "<span style='color: var(--text-secondary); font-size: 13px;'>مقاس موحد (Free Size)</span>";
            selectedSize = "Free Size";
        }
    }

    openModal('productModal');
}

function selectSize(element, size) {
    document.querySelectorAll('.size-option').forEach(btn => btn.classList.remove('active'));
    if (element) {
        element.classList.add('active');
    }
    selectedSize = size;
}

// Open Checkout Dialog
function openCheckout() {
    if (!selectedSize) {
        alert("يرجى اختيار مقاس التوصيل المناسب أولاً");
        return;
    }
    closeModal('productModal');

    var productIdInput = document.getElementById('checkoutProductIdInput');
    var productTitleSpan = document.getElementById('checkoutProductTitle');
    var priceTextSpan = document.getElementById('checkoutPriceText');
    var selectedSizeInput = document.getElementById('checkoutSelectedSizeInput');

    if (productIdInput) productIdInput.value = activeProductId;
    if (productTitleSpan) productTitleSpan.innerHTML = activeProductName;
    if (priceTextSpan) priceTextSpan.innerHTML = activeProductPrice + " د.أ";
    if (selectedSizeInput) selectedSizeInput.value = selectedSize;

    openModal('checkoutModal');
}

// Modal management
function openModal(id) {
    var modal = document.getElementById(id);
    if (modal) {
        modal.classList.add('active');
    }
}

function closeModal(id) {
    var modal = document.getElementById(id);
    if (modal) {
        modal.classList.remove('active');
    }
}

// Client-side Search & Filter logic for products
function filterShop() {
    var query = document.getElementById('shopSearchInput').value.toLowerCase();
    var category = document.getElementById('shopCategoryFilter').value;
    var cards = document.querySelectorAll('#productsGrid .product-card');

    cards.forEach(function (card) {
        var title = card.getAttribute('data-title') || '';
        var tailor = card.getAttribute('data-tailor') || '';
        var cardCategory = card.getAttribute('data-category') || '';

        title = title.toLowerCase();
        tailor = tailor.toLowerCase();

        var matchQuery = title.includes(query) || tailor.includes(query);
        var matchCategory = category === 'all' || cardCategory === category;

        if (matchQuery && matchCategory) {
            card.style.display = '';
        } else {
            card.style.display = 'none';
        }
    });
}
