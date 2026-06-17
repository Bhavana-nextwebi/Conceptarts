<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="notification-header.aspx.cs" Inherits="Admin_notification_header" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
                                <h4>Create User</h4>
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

                            <div class="col-lg-6">
                                <label>Notification Text<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Entered Text will be Display on home page '><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtNotification" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtNotification" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Email<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='All notifications will sent to assigned email'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtEmail" />
                                <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Invalid E-Mail Format" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Contact No<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='All notifications will sent to assigned conact number'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtContactNo" />
                                <asp:FilteredTextBoxExtender ID="ft1" runat="server" FilterType="Custom" ValidChars="+1234567890" TargetControlID="txtContactNo"></asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtContactNo" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-lg-5" style="margin-top: 8px;">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" />
                                <%--                                <asp:Button runat="server" ID="AddUser" CssClass="btn btn-primary" Text="Add User" Visible="false" OnClick="AddUser_Click" />--%>
                                <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
                            </div>
                            <div class="col-lg-12 mt-2">
                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Coupons</h4>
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
                                                <th>Notification Text</th>
                                                <th>Email</th>
                                                <th>MobileNo.</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbdy">
                                            <%=strDetails %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Notification Text</th>
                                                <th>Email</th>
                                                <th>MobileNo.</th>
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
        </div>--%>
    </div>
<%--    <script src="js/jquery-3.3.1.min.js"></script>--%>
    <%--<script type="text/javascript">
        $(document).ready(function () {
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
                        debugger;
                        $.ajax({
                            type: 'POST',
                            url: "notification-header.aspx/Delete",
                            data: "{id: '" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                debugger;
                                if (data2.d.toString() == "Success") {
                                    swal(
                                        'Deleted!',
                                        'Your file has been deleted.',
                                        'success'
                                    );
                                    setTimeout(function () {
                                        window.location.href = "notification-header.aspx";
                                    }, 1000);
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
                            }, error: function () {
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
    </script>--%>
</asp:Content>

