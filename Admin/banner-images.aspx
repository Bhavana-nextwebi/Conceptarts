<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="banner-images.aspx.cs" Inherits="banner_images" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .custom-file-container__image-preview {
            margin-top: 0px;
            margin-bottom: 0px;
            /*width: 20% !important;*/
        }

        .widget-content-area sup {
            color: red;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Upload Banner Images </h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-6">
                                <label>Banner Title<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Banner title will be displayed in home page,when we mouse hover on banner image'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtTitle" />
                                <asp:RequiredFieldValidator ID="reqProductUrl" runat="server" ControlToValidate="txtTitle" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                          
                                </div>
                            <div class="col-sm-6">
                                <label>External Link<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='External link will work when we click on banner images of home page'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtlink" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtlink" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                           
                                </div>
                            <div class="col-sm-6">
                                <label>Desktop Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected banner image will be displayed in home page'><i style="color: blue;">info</i></small></label>
                                <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control"></asp:FileUpload>
                                <small style="color: red;">.png, .jpeg, .jpg, .gif, .webp formats are required, Image Size Should be 1600*500 px</small><br />
                                <%=strThumbImage %>
                            </div>
                            <div class="col-sm-6">
                                <label>Mobile Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected banner image will be displayed in home page'><i style="color: blue;">info</i></small></label>
                                <asp:FileUpload ID="FileUpload2" runat="server" CssClass="form-control"></asp:FileUpload>
                                <small style="color: red;">.png, .jpeg, .jpg, .gif, .webp formats are required, Image Size Should be 400*500 px</small><br />
                                <%=strThumbImage1 %>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-lg-5">
                                <asp:Button runat="server" ID="btnUpload" CssClass="btn btn-primary" ValidationGroup="Save" Text="Save" Style="margin-top: 5px;" OnClick="btnUpload_Click" />
                                <asp:Button runat="server" ID="addBanner" CssClass="btn btn-primary" Visible="false"  Text="Add Banner" Style="margin-top: 5px;" OnClick="addBanner_Click" />
                                <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblThumb1" runat="server" Visible="false"></asp:Label>
                            </div>
                            <div class="col-lg-12 mt-2">
                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table class="table table-hover myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Banner Title</th>
                                                <th>Desktop Image</th>
                                                <th>Mobile Image</th>
                                                <th>Updated On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbdy">
                                            <%=strImages %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Banner Title</th>
                                                <th>Desktop Image</th>
                                                <th>Mobile Image</th>
                                                <th>Updated On</th>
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
          $(document.body).on("keypress", function (e) {

                if (e.which == 13) { e.preventDefault(); document.getElementById("<%=btnUpload.ClientID %>").click(); }
            });
            $('.deleteItem').on('click', function () {
                var elem = $(this);
                var id = $(this).attr('data-id');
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
                            url: "banner-images.aspx/Delete",
                            data: "{id: '" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (data2.d.toString() == "Success") {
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
                                        'There is some problem now. Please try after sometime.',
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
                    }
                })
            });
        });
    </script>
</asp:Content>
