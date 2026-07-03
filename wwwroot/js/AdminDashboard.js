// Theme management
function initAppTheme() {
    var savedTheme = localStorage.getItem('adminTheme') || 'dark';
    document.documentElement.setAttribute('data-theme', savedTheme);
    var themeBtn = document.getElementById('themeToggle');
    if (themeBtn) {
        themeBtn.innerHTML = savedTheme === 'dark' ? '☀️' : '🌙';
    }
}

function toggleTheme() {
    var currentTheme = document.documentElement.getAttribute('data-theme');
    var newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', newTheme);
    localStorage.setItem('adminTheme', newTheme);
    var themeBtn = document.getElementById('themeToggle');
    if (themeBtn) {
        themeBtn.innerHTML = newTheme === 'dark' ? '☀️' : '🌙';
    }
}

// Dynamic Switcher for panels
function switchSection(sectionId) {
    document.querySelectorAll('.dashboard-section').forEach(function(sec) {
        sec.classList.remove('active');
    });
    document.querySelectorAll('.sidebar-item').forEach(function(item) {
        item.classList.remove('active');
    });

    var targetSec = document.getElementById(sectionId);
    if (targetSec) {
        targetSec.classList.add('active');
    }
    
    var activeMenuItem = document.querySelector(`.sidebar-item[data-target="${sectionId}"]`);
    if (activeMenuItem) {
        activeMenuItem.classList.add('active');
    }
}

// UI Toast helper
function showToast(message, type = 'info') {
    var toast = document.getElementById('toast');
    var msg = document.getElementById('toastMessage');
    var icon = document.getElementById('toastIcon');
    
    if (toast && msg && icon) {
        msg.innerHTML = message;
        icon.innerHTML = type === 'success' ? '✅' : (type === 'danger' ? '❌' : '✨');
        
        toast.classList.add('show');
        setTimeout(function() {
            toast.classList.remove('show');
        }, 3000);
    }
}

// Modals opening/closing helpers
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

// Client-side filtering for Users table
function filterUsers() {
    var query = document.getElementById('userSearch').value.toLowerCase();
    var role = document.getElementById('userRoleFilter').value;
    var rows = document.querySelectorAll('#usersTableBody tr');
    
    rows.forEach(function(row) {
        var name = row.getAttribute('data-name') || '';
        var email = row.getAttribute('data-email') || '';
        var userRole = row.getAttribute('data-role') || '';
        
        name = name.toLowerCase();
        email = email.toLowerCase();
        
        var matchQuery = name.includes(query) || email.includes(query);
        var matchRole = role === 'all' || userRole === role;
        
        if (matchQuery && matchRole) {
            row.style.display = '';
        } else {
            row.style.display = 'none';
        }
    });
}

// Client-side filtering for Tailors table
function filterTailors() {
    var query = document.getElementById('tailorSearch').value.toLowerCase();
    var city = document.getElementById('tailorCityFilter').value;
    var rows = document.querySelectorAll('#tailorsTableBody tr');
    
    rows.forEach(function(row) {
        var name = row.getAttribute('data-name') || '';
        var service = row.getAttribute('data-service') || '';
        var tailorCity = row.getAttribute('data-city') || '';
        
        name = name.toLowerCase();
        service = service.toLowerCase();
        
        var matchQuery = name.includes(query) || service.includes(query);
        var matchCity = city === 'all' || tailorCity === city;
        
        if (matchQuery && matchCity) {
            row.style.display = '';
        } else {
            row.style.display = 'none';
        }
    });
}

// Client-side filtering for Bookings/Orders table
function filterOrders() {
    var query = document.getElementById('orderSearch').value.toLowerCase();
    var type = document.getElementById('orderTypeFilter').value;
    var status = document.getElementById('orderStatusFilter').value;
    var rows = document.querySelectorAll('#ordersTableBody tr');
    
    rows.forEach(function(row) {
        var id = row.getAttribute('data-id') || '';
        var customer = row.getAttribute('data-customer') || '';
        var tailor = row.getAttribute('data-tailor') || '';
        var orderType = row.getAttribute('data-type') || '';
        var orderStatus = row.getAttribute('data-status') || '';
        
        id = id.toLowerCase();
        customer = customer.toLowerCase();
        tailor = tailor.toLowerCase();
        
        var matchQuery = id.includes(query) || customer.includes(query) || tailor.includes(query);
        var matchType = type === 'all' || orderType === type;
        var matchStatus = status === 'all' || orderStatus === status;
        
        if (matchQuery && matchType && matchStatus) {
            row.style.display = '';
        } else {
            row.style.display = 'none';
        }
    });
}

// View order details in modal
function viewOrderDetails(dbId, orderNumber, type, customerName, phone, city, tailorName, service, price, date, time, notes, chest, waist, hips, shoulder, arm, length) {
    var orderIdInput = document.getElementById('updateOrderStatusOrderId');
    if (orderIdInput) {
        orderIdInput.value = dbId;
    }
    
    var viewOrderIdSpan = document.getElementById('viewOrderId');
    if (viewOrderIdSpan) {
        viewOrderIdSpan.innerHTML = orderNumber;
    }
    document.getElementById('viewOrderType').innerHTML = type === 'booking' ? 'حجز موعد في الأتيليه' : (type === 'ready_piece' ? 'شراء قطعة جاهزة' : 'تفصيل مخصص');
    document.getElementById('viewCustomerName').innerHTML = customerName;
    document.getElementById('viewCustomerContact').innerHTML = `الهاتف: ${phone || '-'} | المدينة: ${city || '-'}`;
    document.getElementById('viewTailorName').innerHTML = tailorName || 'مباشر بدون خياط';
    document.getElementById('viewServicePrice').innerHTML = `الخدمة: ${service} | السعر: ${price || 0} د.أ`;
    document.getElementById('viewBookingTime').innerHTML = date ? `${date} | ${time}` : 'غير محدد';
    document.getElementById('viewOrderNotes').innerHTML = notes || 'لا توجد ملاحظات إضافية';
    
    var mContainer = document.getElementById('measurementsContainer');
    if (type === 'custom' || chest || waist || hips) {
        mContainer.style.display = 'block';
        document.getElementById('mChest').innerHTML = chest ? `${chest} سم` : '-';
        document.getElementById('mWaist').innerHTML = waist ? `${waist} سم` : '-';
        document.getElementById('mHips').innerHTML = hips ? `${hips} سم` : '-';
        document.getElementById('mShoulder').innerHTML = shoulder ? `${shoulder} سم` : '-';
        document.getElementById('mArm').innerHTML = arm ? `${arm} سم` : '-';
        document.getElementById('mLength').innerHTML = length ? `${length} سم` : '-';
    } else {
        mContainer.style.display = 'none';
    }
    
    openModal('orderDetailsModal');
}

// Initialize on page load
window.onload = function() {
    initAppTheme();
    switchSection('stats-section');
};
