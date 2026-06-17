<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-user.aspx.cs" Inherits="Admin_add_user" %>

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
                            <div class="col-lg-3">
                                <label>User Role<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected role will be assigned for user'><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlRole">
                                    <asp:ListItem Value="">User Role</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="reqddlRole" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Please select user role"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>User Name<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Entered name will be assigned for user'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtName" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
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
                            <div class="col-lg-3">
                                <label>Login Id<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='User will signup with assigned login id'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtUserId" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtUserId" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Password<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='User will signup with assigned password'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 " ID="txtPassword" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtPassword" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-5" style="margin-top: 8px;">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" />
                                <asp:Button runat="server" ID="AddUser" CssClass="btn btn-primary" Text="Add User" Visible="false" OnClick="AddUser_Click" />
                            </div>
                            <div class="col-lg-12 mt-2">
                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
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
        });
    </script>
</asp:Content>
