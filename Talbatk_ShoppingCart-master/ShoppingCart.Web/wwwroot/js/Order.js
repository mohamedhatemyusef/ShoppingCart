var dataTable;
$(document).ready(function () {
    let url = window.location.search;

    if (url.includes("pending")) loadDataTable("Pending");
    else if (url.includes("approved")) loadDataTable("Approved");
    else if (url.includes("inprocess")) loadDataTable("InProcess");
    else if (url.includes("shipped")) loadDataTable("Shipped");
    else loadDataTable("all");
});

function loadDataTable(status) {
    dataTable = $('#myTable').DataTable({
        ajax: {
            url: `/Admin/Order/AllOrders?status=${status}`,
        },
        columns: [
            { data: 'name', width: '20%' },
            { data: 'phone', width: '20%' },
            { data: 'orderStatus', width: '20%' },
            {
                data: 'orderTotal',
                render: function (data) {
                    return `EGP${data.toFixed(2)}`;
                },
                width: '15%'
            },
            {
                data: 'id',
                render: function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Admin/Order/Details/${data}" class="btn btn-info btn-sm">
                                <i class="bi bi-eye"></i> Details
                            </a>
                        </div>`;
                },
                width: '15%'
            }
        ],
        dom:
            "<'row mb-3'<'col-sm-12 col-md-6'l><'col-sm-12 col-md-6'f>>" +
            "<'row'<'col-sm-12'tr>>" +
            "<'row mt-3'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
        responsive: true
    });
}

