<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-coupon.aspx.cs" Inherits="Admin_add_coupon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .widget-content-area sup {
            color: red;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-10 col-md-10 col-sm-10 col-10">
                                <h4>Coupon Code</h4>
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
                            <div class="col-lg-3">
                                <label>Coupon Type<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Please select coupon type to validate coupon value'><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2" ID="ddlType">
                                    <asp:ListItem>Percentage</asp:ListItem>
                                    <asp:ListItem>Value</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-3">
                                <label>Coupon Value<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter coupon value to give discount'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox  runat="server" MaxLength="6" class="form-control mb-2 mr-sm-2 DecimalAcceptor" ID="txtValue" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtValue" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Coupon Code<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter coupon code for coupon to use at checkout page'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" MaxLength="50" class="form-control mb-2 mr-sm-2" ID="txtCode" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCode" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Expiry Date<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Please select expiry date'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 datepickerCurrent" ID="txtDate"/>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDate" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-12">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" Style="margin-top: 15px;" />
                                <asp:Button runat="server" ID="addCoupon" CssClass="btn btn-primary" Text="Add Coupon" Visible="false"  OnClick="addCoupon_Click" Style="margin-top: 15px;" />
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
                                                <th>Coupon Type</th>
                                                <th>Coupon Value</th>
                                                <th>Coupon Code</th>
                                                <th>Expiry Date</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbdy">
                                            <%=strColors %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Coupon Type</th>
                                                <th>Coupon Value</th>
                                                <th>Coupon Code</th>
                                                <th>Expiry Date</th>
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
    <script type="text/javascript">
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
                        $.ajax({
                            type: 'POST',
                            url: "add-coupon.aspx/Delete",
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
                            }, error: function () {
                                swal(
                                    'Error !',
                                    'There is some problem now. Please try after sometime.',
                                    'error'
                                ); }
                        });
                    }
                })
            });
        });
    </script>
</asp:Content>