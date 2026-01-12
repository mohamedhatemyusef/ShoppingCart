var dtable;

function loadDataTable() {
    dtable = $('#myTable').DataTable({
        ajax: {
            url: `/Admin/Product/AllProducts`,
        },
        columns: [
            { data: 'name', width: '20%' },
            { data: 'description', width: '20%' },
            { data: 'price', width: '15%' },
            { data: 'category.name', width: '20%' },
            {
                data: 'id',
                render: function (data) {
                    return `
                        <div class="btn-group">
                            <a href="/Admin/Product/CreateUpdate?id=${data}" class="btn btn-sm btn-warning">
                                <i class="bi bi-pencil-square"></i>
                            </a>
                            <button onclick="RemoveProduct(${data}, this)" class="btn btn-sm btn-danger">
                                <i class="bi bi-trash"></i>
                            </button>
                        </div>
                    `;
                },
                width: '15%'
            }
        ],
        dom:
            "<'row mb-3'<'col-sm-12 col-md-6'l><'col-sm-12 col-md-6'f>>" +
            "<'row'<'col-sm-12'tr>>" +
            "<'row mt-3'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
        responsive: true,
        language: {
            processing: "<div class='spinner-border text-primary' role='status'><span class='visually-hidden'>Loading...</span></div>"
        },
        processing: true
    });
}

function RemoveProduct(id, btn) {
    Swal.fire({
        title: 'Are you sure?',
        text: "This product will be permanently deleted.",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Yes, delete it!',
        showLoaderOnConfirm: true,
        preConfirm: () => {
            return fetch(`/Admin/Product/Delete/${id}`, { method: 'DELETE' })
                .then(response => response.json())
                .catch(() => {
                    Swal.showValidationMessage(`❌ Failed to delete product`);
                });
        },
        allowOutsideClick: () => !Swal.isLoading()
    }).then((result) => {
        if (result.isConfirmed && result.value) {
            const data = result.value;
            if (data.success) {
                // Smooth fade-out effect on row
                const row = $(btn).closest('tr');
                row.css('background-color', '#f8d7da');
                row.fadeOut(600, function () {
                    dtable.ajax.reload(null, false);
                });

                Swal.fire({
                    icon: 'success',
                    title: 'Deleted!',
                    text: data.message,
                    timer: 1200,
                    showConfirmButton: false
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: data.message
                });
            }
        }
    });
}
