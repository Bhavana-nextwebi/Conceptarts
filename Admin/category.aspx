<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="category.aspx.cs" Inherits="Admin_category" %>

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
                                <h4>Category</h4>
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
                                <label>Category<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Category will be displayed in home page'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtProdName" ID="txtCategory" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtCategory" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                <%--                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Enter a valid Name." ValidationExpression="^[a-zA-Z ]*$" ControlToValidate="txtCategory" ValidationGroup="Contact" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers" ValidChars="-" TargetControlID="txtCategory"></asp:FilteredTextBoxExtender>--%>
                            </div>
                            <div class="col-lg-6">
                                <label>Category Url<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Automatically it will take the url no need to add'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                <asp:RequiredFieldValidator ID="reqProductUrl" runat="server" ControlToValidate="txtURL" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Enter a valid Name." ValidationExpression="^[a-zA-Z ]*$" ControlToValidate="txtUrl" ValidationGroup="Contact" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers" ValidChars="-" TargetControlID="txtUrl"></asp:FilteredTextBoxExtender>

                            </div>
                            <div class="col-lg-6">
                                <label>Page Title</label>
                                <asp:TextBox runat="server" data-id="Title" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtPageTitle" />
                            </div>
                            <div class="col-lg-6">
                                <label>Meta Desc</label>
                                <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMetaDesc" />
                            </div>
                            <div class="col-lg-6">
                                <label>Meta Keys</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtMetaKeys" />
                            </div>
                            <div class="col-lg-3">
                                <label>Display Order<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Entered display order will be assigned for the category'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox ID="txtDisplayOrder" MaxLength="5" runat="server" CssClass="form-control mb-2 mr-sm-2" onkeypress="return isNumber(event)"></asp:TextBox>
                            </div>
                            <div class="col-lg-3">
                                <label>Display Home ?<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the category is to be shown in Home please select the checkbox'><i style="color: blue;">info</i></small></label>
                                <asp:CheckBox CssClass="form-control" ID="chbDispHome" runat="server" />
                            </div>
                            <div class="col-lg-12 d-none">
                                <label>Short Description<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Short Description'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" Style="height: 50px !important;" ID="txtShortDesc" />
                            </div>
                            <div class="col-lg-12 d-none">
                                <label>Full Description<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Full Description'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" Style="height: 100px !important;" ID="txtCategoryDesc" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-4">
                                <label>Category Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected image will be displayed in Home'><i style="color: blue;">info</i></small></label>
                                <asp:FileUpload CssClass="form-control" ID="FileUpload1" runat="server" />
                                <small style="color: red;">.png, .jpeg, .jpg formats to be uploaded and size should be 370 × 370 px</small>
                                <br />
                                <br />
                                <%=strCatImage %>
                            </div>
                        </div>
                        <div class="row">


                            <div class="col-lg-8">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" Style="margin-top: 2.3rem !important;" />
                                <asp:Button runat="server" ID="btnAddCategory" CssClass="btn btn-primary" Text="Add Category" Visible="false" OnClick="btnAddCategory_Click" Style="margin-top: 2.3rem !important;" />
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

    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

<%--            $(document).on("keypress", function (e) {
           
                if (e.which == 13) { document.getElementById("<%=btnSave.ClientID %>").click(); }
            });--%>

            $(".txtProdName").change(function () {
                $(".txtURL").val($(".txtProdName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '-').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\//g, '-').replace(/\ /g, '-'));
            });

            $(".textcount1").on('keyup', function (event) {
                var elem = $(this);
                var tps = elem.attr("data-id");
                var len = elem.val().length;
                elem.siblings('span').text("Character count : " + len);
                if (tps === "Title") {
                    if (len > 60) {
                        elem.siblings('span').css("color", "red");
                    }
                    else {
                        elem.siblings('span').css("color", "green");
                    }
                }
                else if (tps === "MetaDesc") {
                    if (len > 160) {
                        elem.siblings('span').css("color", "red");
                    }
                    else {
                        elem.siblings('span').css("color", "green");
                    }
                }
            });


        });
    </script>
</asp:Content>
