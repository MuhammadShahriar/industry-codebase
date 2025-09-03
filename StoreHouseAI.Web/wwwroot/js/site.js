
document.addEventListener('DOMContentLoaded', function () {
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');
    const sidebarOverlay = document.getElementById('sidebarOverlay');
    const mainContent = document.getElementById('mainContent');

    // Toggle sidebar on mobile
    sidebarToggle.addEventListener('click', function () {
        sidebar.classList.toggle('show');
        sidebarOverlay.classList.toggle('show');
        document.body.style.overflow = sidebar.classList.contains('show') ? 'hidden' : '';
    });

    // Close sidebar when clicking overlay
    sidebarOverlay.addEventListener('click', function () {
        sidebar.classList.remove('show');
        sidebarOverlay.classList.remove('show');
        document.body.style.overflow = '';
    });

    // Handle window resize
    window.addEventListener('resize', function () {
        if (window.innerWidth >= 992) {
            sidebar.classList.remove('show');
            sidebarOverlay.classList.remove('show');
            document.body.style.overflow = '';
        }
    });

    // Set active navigation link
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.sidebar-nav-link');

    navLinks.forEach(link => {
        link.classList.remove('active');
        if (link.getAttribute('href') === currentPath) {
            link.classList.add('active');
        }
    });
});





/**
 * Global AJAX helper for ASP.NET MVC
 * @param {object} options - Options object
 *    options.url        : string (Controller/Action URL)
 *    options.method     : string ('GET' or 'POST'), default 'GET'
 *    options.data       : object, default {}
 *    options.onSuccess  : function(response)
 *    options.onError    : function(error)
 *    options.beforeSend : function() (optional)
 */
function ajaxCall(options) {
    if (!options || !options.url) {
        console.error('ajaxCall requires at least a URL.');
        return;
    }

    const {
        url,
        method = 'GET',
        data = {},
        onSuccess = null,
        onError = null,
        beforeSend = null
    } = options;

    $.ajax({
        url: url,
        type: method,
        data: data,
        dataType: 'json',
        beforeSend: function () {
            if (beforeSend) beforeSend();
        },
        success: function (response) {
            if (onSuccess) onSuccess(response);
        },
        error: function (err) {
            console.error('AJAX Error:', err);
            if (onError) onError(err);
        }
    });
}




const defaultOptions = {
    responsive: true,
    processing: false, // We handle loading ourselves
    serverSide: false, // Client-side processing
    pageLength: 25,
    lengthMenu: [[10, 25, 50, 100], [10, 25, 50, 100]],
    dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>' +
        '<"row"<"col-sm-12"tr>>' +
        '<"row"<"col-sm-12 col-md-5"i><"col-sm-12 col-md-7"p>>',
    language: {
        emptyTable: '<div class="text-center text-muted py-4">' +
            '<i class="fas fa-inbox fa-3x mb-3"></i>' +
            '<p>No data available</p></div>',
        zeroRecords: '<div class="text-center text-muted py-4">' +
            '<i class="fas fa-search fa-3x mb-3"></i>' +
            '<p>No matching records found</p></div>'
    },
    drawCallback: function (settings) {
        $('[data-bs-toggle="tooltip"]').tooltip();
    }
};

async function loadProductsTable(tableId, data, customOptions = {}) {
    const columns = [
        { data: 'id', title: 'ID', width: '80px' },
        {
            data: 'name',
            title: 'Product Name',
            render: function (data, type, row) {
                return `<div class="d-flex align-items-center">
                             
                              <div>
                                <div class="fw-bold">${data}</div>
                                <small class="text-muted">${row.sku}</small>
                              </div>
                            </div>`;
            }
        },
        { data: 'category', title: 'Category' },
        {
            data: 'price',
            title: 'Price',
            render: function (data, type, row) {
                return `$${parseFloat(data).toFixed(2)}`;
            }
        },
        {
            data: 'stock',
            title: 'Stock',
            render: function (data, type, row) {
                const stockClass = row.stock > 10 ? 'text-success' :
                    row.stock > 0 ? 'text-warning' : 'text-danger';
                return `<span class="${stockClass} fw-bold">${data}</span>`;
            }
        },
        {
            data: null,
            title: 'Actions',
            orderable: false,
            width: '120px',
            render: function (data, type, row) {
                return `<div class="btn-group btn-group-sm" role="group">
                              <button class="btn btn-outline-primary" onclick="editProduct(${row.id})"
                                      data-bs-toggle="tooltip" title="Edit">
                                <i class="fas fa-edit"></i>
                              </button>
                              <button class="btn btn-outline-danger" onclick="deleteProduct(${row.id})"
                                      data-bs-toggle="tooltip" title="Delete">
                                <i class="fas fa-trash"></i>
                              </button>
                            </div>`;
            }
        }
    ];

    return await loadDataAndInitialize(tableId, columns, data, customOptions);
}

function showLoading(tableId) {
    const tableContainer = $('#' + tableId).closest('.card-body');
    const loadingHtml = `
            <div id="${tableId}-loading" class="text-center py-5">
                <div class="spinner-border text-primary mb-3" role="status">
                    <span class="visually-hidden">Loading...</span>
                </div>
                <p class="text-muted">Loading data...</p>
            </div>`;

    tableContainer.prepend(loadingHtml);
    $('#' + tableId).hide();
}
function hideLoading(tableId) {
    $('#' + tableId + '-loading').remove();
    $('#' + tableId).show();
}

async function loadDataAndInitialize(tableId, columns, data, customOptions = {}) {
    try {
        // Show loading spinner
        showLoading(tableId);

        // Initialize DataTable with fetched data
        const options = {
            ...this.defaultOptions,
            data, // Handle different response formats
            columns: columns,
            ...customOptions,
            destroy: true
        };

        return $('#' + tableId).DataTable(options);

    } catch (error) {
        console.error('Failed to load data:', error);
        this.hideLoading(tableId);
        this.showError(tableId, 'Failed to load data. Please try again.');
        throw error;
    }
}