// Configuración inicial de DataTables
$(document).ready(function () {
    if ($.fn.DataTable) {
        $('.dt-responsive').DataTable({
            responsive: true,
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.4/i18n/es-MX.json'
            },
            pageLength: 10,
            dom: '<"row"<"col-sm-12 col-md-6"l><"col-sm-12 col-md-6"f>>rtip'
        });
    }
});

// Helper para alertas SweetAlert2
function showSuccessAlert(title, message) {
    Swal.fire({
        icon: 'success',
        title: title,
        text: message,
        confirmButtonColor: '#198754',
        confirmButtonText: 'Aceptar',
        customClass: {
            confirmButton: 'btn btn-success rounded-pill px-4'
        },
        buttonsStyling: false
    });
}

function showErrorAlert(title, message) {
    Swal.fire({
        icon: 'error',
        title: title,
        text: message,
        confirmButtonColor: '#dc3545',
        confirmButtonText: 'Cerrar',
        customClass: {
            confirmButton: 'btn btn-danger rounded-pill px-4'
        },
        buttonsStyling: false
    });
}

function showWarningAlert(title, message) {
    Swal.fire({
        icon: 'warning',
        title: title,
        text: message,
        confirmButtonColor: '#ffc107',
        confirmButtonText: 'Entendido',
        customClass: {
            confirmButton: 'btn btn-warning rounded-pill px-4 text-dark'
        },
        buttonsStyling: false
    });
}
