class AjaxHelper {
    constructor() {
        this.defaultOptions = {
            timeout: 30000,
            showLoading: true,
            showErrors: true,
            loadingSelector: null,
            successMessage: null
        };

        // Setup CSRF token for all AJAX requests
        this.setupCSRFToken();

        // Setup global AJAX settings
        this.setupGlobalSettings();
    }

    setupCSRFToken() {
        const token = $('input[name="__RequestVerificationToken"]').val();
        if (token) {
            $.ajaxSetup({
                beforeSend: function (xhr) {
                    xhr.setRequestHeader('RequestVerificationToken', token);
                }
            });
        }
    }

    setupGlobalSettings() {
        const self = this;

        // Global AJAX error handler
        $(document).ajaxError(function (event, xhr, settings, thrownError) {
            if (xhr.status === 401) {
                self.handleUnauthorized();
            } else if (xhr.status === 403) {
                self.handleForbidden();
            }
        });
    }

    // GET Method
    async get(url, options = {}) {
        const config = { ...this.defaultOptions, ...options };

        try {
            this.showLoading(config);

            const response = await $.ajax({
                url: url,
                type: 'GET',
                dataType: 'json',
                timeout: config.timeout,
                cache: false
            });

            this.hideLoading(config);
            this.handleSuccess(response, config);
            return response;

        } catch (error) {
            this.hideLoading(config);
            this.handleError(error, config);
            throw error;
        }
    }

    // POST Method
    async post(url, data = {}, options = {}) {
        const config = { ...this.defaultOptions, ...options };

        try {
            this.showLoading(config);

            const response = await $.ajax({
                url: url,
                type: 'POST',
                data: JSON.stringify(data),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                timeout: config.timeout
            });

            this.hideLoading(config);
            this.handleSuccess(response, config);
            return response;

        } catch (error) {
            this.hideLoading(config);
            this.handleError(error, config);
            throw error;
        }
    }

    // PUT Method
    async put(url, data = {}, options = {}) {
        const config = { ...this.defaultOptions, ...options };

        try {
            this.showLoading(config);

            const response = await $.ajax({
                url: url,
                type: 'PUT',
                data: JSON.stringify(data),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                timeout: config.timeout
            });

            this.hideLoading(config);
            this.handleSuccess(response, config);
            return response;

        } catch (error) {
            this.hideLoading(config);
            this.handleError(error, config);
            throw error;
        }
    }

    // DELETE Method
    async delete(url, options = {}) {
        const config = { ...this.defaultOptions, ...options };

        try {
            this.showLoading(config);

            const response = await $.ajax({
                url: url,
                type: 'DELETE',
                dataType: 'json',
                timeout: config.timeout
            });

            this.hideLoading(config);
            this.handleSuccess(response, config);
            return response;

        } catch (error) {
            this.hideLoading(config);
            this.handleError(error, config);
            throw error;
        }
    }

    // Form Data POST (for file uploads)
    async postFormData(url, formData, options = {}) {
        const config = { ...this.defaultOptions, ...options };

        try {
            this.showLoading(config);

            const response = await $.ajax({
                url: url,
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                timeout: config.timeout
            });

            this.hideLoading(config);
            this.handleSuccess(response, config);
            return response;

        } catch (error) {
            this.hideLoading(config);
            this.handleError(error, config);
            throw error;
        }
    }

    // Batch requests
    async batch(requests) {
        const promises = requests.map(request => {
            switch (request.method.toLowerCase()) {
                case 'get':
                    return this.get(request.url, { ...request.options, showLoading: false });
                case 'post':
                    return this.post(request.url, request.data, { ...request.options, showLoading: false });
                case 'put':
                    return this.put(request.url, request.data, { ...request.options, showLoading: false });
                case 'delete':
                    return this.delete(request.url, { ...request.options, showLoading: false });
                default:
                    throw new Error(`Unsupported method: ${request.method}`);
            }
        });

        try {
            this.showGlobalLoading();
            const results = await Promise.all(promises);
            this.hideGlobalLoading();
            return results;
        } catch (error) {
            this.hideGlobalLoading();
            throw error;
        }
    }

    // Loading Management
    showLoading(config) {
        if (!config.showLoading) return;

        if (config.loadingSelector) {
            $(config.loadingSelector).addClass('loading-overlay');
        } else {
            this.showGlobalLoading();
        }
    }

    hideLoading(config) {
        if (!config.showLoading) return;

        if (config.loadingSelector) {
            $(config.loadingSelector).removeClass('loading-overlay');
        } else {
            this.hideGlobalLoading();
        }
    }

    showGlobalLoading() {
        if ($('#global-loading').length === 0) {
            $('body').append(`
                <div id="global-loading" class="global-loading">
                    <div class="loading-content">
                        <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                        <p class="mt-2 text-muted">Please wait...</p>
                    </div>
                </div>
            `);
        }
        $('#global-loading').fadeIn(200);
    }

    hideGlobalLoading() {
        $('#global-loading').fadeOut(200);
    }

    // Success Handler
    handleSuccess(response, config) {
        if (config.successMessage) {
            this.showToast('success', config.successMessage);
        } else if (response.message) {
            this.showToast('success', response.message);
        }
    }

    // Error Handler
    handleError(error, config) {
        if (!config.showErrors) return;

        let errorMessage = 'An unexpected error occurred.';

        if (error.responseJSON) {
            errorMessage = error.responseJSON.message || error.responseJSON.error || errorMessage;
        } else if (error.responseText) {
            try {
                const parsed = JSON.parse(error.responseText);
                errorMessage = parsed.message || parsed.error || errorMessage;
            } catch (e) {
                errorMessage = error.responseText;
            }
        } else if (error.statusText) {
            errorMessage = error.statusText;
        }

        this.showToast('error', errorMessage);
    }

    // Authorization Handlers
    handleUnauthorized() {
        this.showToast('warning', 'Your session has expired. Please log in again.');
        setTimeout(() => {
            window.location.href = '/Account/Login';
        }, 2000);
    }

    handleForbidden() {
        this.showToast('error', 'You do not have permission to perform this action.');
    }

    // Toast Notifications
    showToast(type, message) {
        // Using Bootstrap Toast (you can replace with your preferred notification library)
        const toastId = 'toast-' + Date.now();
        const toastHtml = `
            <div id="${toastId}" class="toast align-items-center text-white bg-${this.getBootstrapClass(type)} border-0" role="alert">
                <div class="d-flex">
                    <div class="toast-body">
                        <i class="fas ${this.getIcon(type)} me-2"></i>
                        ${message}
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
                </div>
            </div>
        `;

        if ($('#toast-container').length === 0) {
            $('body').append('<div id="toast-container" class="toast-container position-fixed top-0 end-0 p-3"></div>');
        }

        $('#toast-container').append(toastHtml);
        const toast = new bootstrap.Toast(document.getElementById(toastId));
        toast.show();

        // Auto remove after shown
        $(`#${toastId}`).on('hidden.bs.toast', function () {
            $(this).remove();
        });
    }

    getBootstrapClass(type) {
        const classes = {
            'success': 'success',
            'error': 'danger',
            'warning': 'warning',
            'info': 'info'
        };
        return classes[type] || 'primary';
    }

    getIcon(type) {
        const icons = {
            'success': 'fa-check-circle',
            'error': 'fa-exclamation-circle',
            'warning': 'fa-exclamation-triangle',
            'info': 'fa-info-circle'
        };
        return icons[type] || 'fa-info-circle';
    }
}

// Initialize global instance
const ajax = new AjaxHelper();

// jQuery plugin for easy form submission
$.fn.ajaxSubmit = function (options = {}) {
    return this.each(function () {
        const $form = $(this);
        const url = $form.attr('action') || window.location.href;
        const method = $form.attr('method') || 'POST';

        $form.on('submit', async function (e) {
            e.preventDefault();

            try {
                const formData = new FormData(this);
                const data = Object.fromEntries(formData.entries());

                if (method.toLowerCase() === 'post') {
                    await ajax.post(url, data, options);
                } else if (method.toLowerCase() === 'put') {
                    await ajax.put(url, data, options);
                }

                if (options.onSuccess) {
                    options.onSuccess();
                }

            } catch (error) {
                if (options.onError) {
                    options.onError(error);
                }
            }
        });
    });
};