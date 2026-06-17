<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="write-blog.aspx.cs" Inherits="Admin_write_blog" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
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
                                <h4>Write Blog</h4>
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
                                <label>Blog Title<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Blog title'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtName" ID="txtBlogName" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtBlogName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6">
                                <label>Blog URL<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Blog URL will be automatically genarated'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtURL" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Enter a valid Name." ValidationExpression="^[a-zA-Z ]*$" ControlToValidate="txtUrl" ValidationGroup="Contact" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers" ValidChars="-" TargetControlID="txtUrl"></asp:FilteredTextBoxExtender>

                            </div>
                            <div class="col-lg-6">
                                <label>Page Title</label>
                                <asp:TextBox runat="server" data-id="Title" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtPageTitle" />
                                <span></span>
                            </div>
                            <div class="col-lg-6">
                                <label>Meta Descriptions</label>
                                <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMetaDesc" />
                                <span></span>
                            </div>
                            <div class="col-lg-6">
                                <label>Metakeys</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtMetaKeys" />
                            </div>
                            <div class="col-lg-2">
                                <label>Categories Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtPostedBy" />
                            </div>
                            <div class="col-lg-2">
                                <label>Posted On</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 datepicker" ID="txtDate" />
                            </div>
                            <div class="col-lg-6 d-none">
                                <label>Short Description<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Short description will be displayed in blog listing page'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" data-id="Title" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtShortDesc" />
                            </div>
                            <div class="col-lg-12">
                                <label>Full Descriptions<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Full description will be displayed in blog detail page'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtDesc" />
                                <asp:RequiredFieldValidator ID="reqtxtDesc" runat="server" ControlToValidate="txtDesc" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-4">
                                <label>Thumb Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected image will be displayed in blog listing page'><i style="color: blue;">info</i></small></label>
                                <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control"></asp:FileUpload>
                                <small style="color: red;">.png, .jpeg, .jpg , .gif ,.webp  formats are required, Image Size Should be 300*368 px</small>
                                <br />
                                <asp:RequiredFieldValidator ID="reqFileUpload1" runat="server" ControlToValidate="FileUpload1" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Please select file to upload"></asp:RequiredFieldValidator>
                                <%=strThumbImage %>
                            </div>
                            <div class="col-lg-4">
                                <label>Detail Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected image will be displayed in blog detail page'><i style="color: blue;">info</i></small></label>
                                <asp:FileUpload ID="FileUpload2" runat="server" CssClass="form-control"></asp:FileUpload>
                                <small style="color: red;">.png, .jpeg, .jpg , .gif ,.webp  formats are required, Image Size Should be 	970*451 px</small>

                                <br />
                                <asp:RequiredFieldValidator ID="reqFileUpload2" runat="server" ControlToValidate="FileUpload2" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Please select file to upload"></asp:RequiredFieldValidator>
                                <%=strThumbImage2 %>
                            </div>

                            <div class="col-lg-12" style="margin-top: 8px;">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" Style="margin-top: 5px;" />
                                <asp:Button runat="server" ID="addBlog" CssClass="btn btn-primary" Text="Add Blog" OnClick="addBlog_Click" Visible="false" Style="margin-top: 5px;" />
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
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script type="text/javascript"> 
        $(document).on("keypress", function (e) {
            if (e.which == 13) { document.getElementById("<%=btnSave.ClientID%>").click(); }
        });
        $(".txtName").change(function () {
            $(".txtURL").val($(".txtName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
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
    </script>
</asp:Content>
