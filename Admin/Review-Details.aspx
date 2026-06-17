<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="Review-Details.aspx.cs" Inherits="Admin_ReviewD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Product Reviews</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table class="table table-hover myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Product Name</th>
                                                <th>User Name</th>
                                                <th>Stars</th>
                                                <th>Message</th>
                                                <th>Gallery</th>
                                                <th>Status</th>
                                                <th>Is-Featured</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbdy">
                                            <%=strUserDetails %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Product Name</th>
                                                <th>User Name</th>
                                                <th>Stars</th>
                                                <th>Message</th>
                                                <th>Gallery</th>
                                                <th>Status</th>
                                                <th>Is-Featured</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $('.deleteItem').on('click', function () {
                var elem = $(this);
                var id = elem.attr('data-id');
                swal({
                    title: 'Are you sure to delete?',
                    text: "You won't be able to revert this!",
                    type: 'question',
                    showCancelButton: true,
                    confirmButtonText: 'Delete',
                    padding: '2em'
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            type: 'POST',
                            url: "Review-Details.aspx/UpdateReview",
                            data: "{id: '" + id + "',sts:'Delete'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (data2.d.toString() == "S") {
                                    swal(
                                        'Deleted!',
                                        'Your file has been deleted.',
                                        'success'
                                    );
                                    elem.parent().parent().remove();
                                    if ($("#tbdy").children().length == 0) {
                                        $("#tbdy").append("<tr class=''><td valign='top' colspan='7' class='dataTables_empty'>No data available in table</td></tr>");
                                    }
                                }
                                else if (data2.d.toString() == "P") {
                                    swal(
                                        'Error !',
                                        'Permission denied. Please contact to your administrator',
                                        'error'
                                    );
                                }
                                else {
                                    swal(
                                        'Error !',
                                        'There is some problem now.',
                                        'error'
                                    );
                                }
                            }
                        });
                    }
                })
            });
            $('.btn-approve').on('click', function () {
                var id = $(this).attr('data-id');
                Update(id, "Approve");
            });
            $('.btn-reject').on('click', function () {
                var id = $(this).attr('data-id');
                Update(id, "Reject");
            });
            $('.ReviewFeatured').on('change', function () {
                var id = $(this).attr('data-id');
                var ftr = $(this).prop("checked") ? "Yes" : "No";
                $.ajax({
                    type: 'POST',
                    url: "Review-Details.aspx/ReviewFeatured",
                    data: "{id: '" + id + "',ftr: '" + ftr + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {
                            const toast = swal.mixin({
                                toast: true,
                                position: 'top-end',
                                showConfirmButton: false,
                                timer: 3000,
                                padding: '2em'
                            });
                            if (ftr == "Yes") {
                                toast({
                                    type: 'success',
                                    title: 'Review featured successfully',
                                    padding: '2em',
                                })
                            } else if(ftr=="No") {
                                toast({
                                    type: 'success',
                                    title: 'Review excluded successfully',
                                    padding: '2em',
                                })
                            }
                         
                        }
                        else if (data2.d.toString() == "Permission") {
                            swal(
                                'Error !',
                                'Permission denied. Please contact to your administrator',
                                'error'
                            );
                        }
                        else {
                            swal(
                                'Error !',
                                'There is some problem now.',
                                'error'
                            );
                        }
                    },
                    error: function (err) {
                        swal(
                            'Error !',
                            'There is some problem now. Please try after sometime.',
                            'error'
                        );
                    }
                });
            });
        });
        function Update(id, sts) {
            const toast = swal.mixin({
                toast: true,
                position: 'top-end',
                showConfirmButton: false,
                timer: 3000,
                padding: '2em'
            });
            $.ajax({
                type: 'POST',
                url: "Review-Details.aspx/UpdateReview",
                data: "{id: '" + id + "',sts:'" + sts + "'}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data2) {
                    if (data2.d.toString() == "S") {
                        if (sts === "Approve") {
                            toast({
                                type: 'success',
                                title: 'Review approved.',
                                padding: '2em',
                            });
                            $("#sts_" + id).attr("class", "");
                            $("#sts_" + id).attr("class", "badge outline-badge-success shadow");
                            $("#sts_" + id).text("Approved");
                        }
                        else if (sts === "Reject") {
                            toast({
                                type: 'success',
                                title: 'Review rejected.',
                                padding: '2em',
                            });
                            $("#sts_" + id).attr("class", "");
                            $("#sts_" + id).attr("class", "badge outline-badge-danger shadow");
                            $("#sts_" + id).text("Rejected");
                        }
                    }
                    else if (data2.d.toString() == "P") {
                        swal(
                            'Error !',
                            'Permission denied. Please contact to your administrator',
                            'error'
                        );
                    }
                    else {
                        swal(
                            'Error !',
                            'There is some problem now.',
                            'error'
                        );
                    }
                },
                error: function (res) {
                    swal(
                        'Error !',
                        'There is some problem now.',
                        'error'
                    );
                }
            });
        }
    </script>
</asp:Content>
