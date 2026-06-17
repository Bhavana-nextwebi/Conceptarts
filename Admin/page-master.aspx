<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="page-master.aspx.cs" Inherits="Admin_page_master" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .widget-content-area sup {
            color: red;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Add Page</h4>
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
                            <div class="col-lg-2">
                                <label>Page Group<sup>*</sup></label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlGroup">
                                    <asp:ListItem Value="">Group Name</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-2">
                                <label>Show in Menu</label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlShow">
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="0">No</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-2">
                                <label>Page Name<sup>*</sup></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtName" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Page Link<sup>*</sup></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtLink" />
                                <asp:RequiredFieldValidator ID="rfvtxtLink" runat="server" ControlToValidate="txtLink" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Page Desc</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtDesc" />
                            </div>
                            <div class="col-lg-12">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" />
                                <asp:Button runat="server" ID="addPageMaster" CssClass="btn btn-primary" Text="Add Page Master" Visible="false" OnClick="addPageMaster_Click"  />
                            </div>
                            <div class="col-lg-12 mt-2">
                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Pages</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table id="myTable" class="table table-hover myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Group</th>
                                                <th>Show In Menu</th>
                                                <th>Page Name</th>
                                                <th>Page Link</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbdy">
                                            <%=strPage %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Group</th>
                                                <th>Show In Menu</th>
                                                <th>Page Name</th>
                                                <th>Page Link</th>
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
            $(document).on("keypress", function (e) {
                if (e.which == 13) { document.getElementById("<%=btnSave.ClientID %>").click(); }
            });
            $(document.body).on('click', '.deleteItem', function () {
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
                            url: "page-master.aspx/Delete",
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
                    }
                })
            });
        });
    </script>
</asp:Content>
