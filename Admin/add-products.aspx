<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-products.aspx.cs" Inherits="_add_products" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .sortablev {
            list-style-type: none;
            margin: 0;
            float: left;
            margin-right: 10px;
            background-color: #ffffff;
            border: 1px solid #ccc;
            padding: 5px;
            width: 100%;
            min-height: 300px;
            border-radius: 5px;
        }

        .btnAlign {
            margin-top: 41px;
        }

        .sortablev span {
            font-size: 13px;
        }

        .sortablev li .maindiv {
            margin: 5px;
            /*   padding: 5px;*/
            font-size: 1.2em;
            width: 100%;
            cursor: pointer;
            background: #cccccc; /*linear-gradient(to right, #292611 0%, #ff9900 100%);*/
            color: #fff;
            border-radius: 5px;
            box-shadow: 5px 10px 8px #888888;
        }


            .sortablev li .maindiv div {
                width: 100%;
                text-align: center;
                padding: 8px 0px;
            }

            .sortablev li .maindiv img {
                width: 100%;
                border-radius: 0px;
                height: auto !important;
                border: none;
                max-height: 246px;
            }
            .sortablev li .maindiv embed {
                width: 100%;
                border-radius: 0px;
                height: auto !important;
                border: none;
                max-height: 246px;
            }


        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default, .ui-button, html .ui-button.ui-state-disabled:hover, html .ui-button.ui-state-disabled:active {
            border: none;
            background: none;
            padding: 5px;
        }

        @media only screen and (max-width: 767px) {
            .sortablev li .maindiv {
                height: auto !important;
            }

                .sortablev li .maindiv img {
                    height: auto !important;
                }
        }

        .widget-content-area sup {
            color: red;
        }

        .fs-wrap {
            width: 100%;
        }

        .fs-dropdown {
            width: 100%;
        }

        a {
            color: blue;
            font-weight: 700;
        }

        li .deleteGalleryItem {
            color: red !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="container">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Product</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="new-tab">
                            <div class="tabs tabs-bottom tabs-center tabs-simple">
                                <ul class="nav nav-tabs">
                                    <li class="nav-item active">
                                        <a class="nav-link active" href="#tabsNavigationSimple1" data-toggle="tab">General Info</a>
                                    </li>
                                    <%-- <li class="nav-item " id="idTabPrices" runat="server" visible="false">
                                        <a class="nav-link idTabPrices" href="#tabsNavigationSimple2" data-toggle="tab">Prices</a>
                                    </li>--%>
                                    <li class="nav-item" id="idTabSeo" runat="server" visible="false">
                                        <a class="nav-link idTabSeo" href="#tabsNavigationSimple3" data-toggle="tab">SEO</a>
                                    </li>
                                    <li class="nav-item" id="idTabGallery" runat="server" visible="false">
                                        <a class="nav-link idTabGallery" href="#tabsNavigationSimple4" data-toggle="tab">Gallery</a>
                                    </li>
                                </ul>
                                <div class="tab-content">
                                    <div class="tab-content">
                                        <div class="tab-pane active" id="tabsNavigationSimple1">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server"
                                                UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <div class="row">
                                                        <div class="col-lg-12">
                                                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-4">
                                                            <label>Category<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the category name from the dropdown menu'><i style="color: blue;">info</i></small></label>
                                                            <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic SubCategory" ID="ddlCategory" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                                                                <asp:ListItem Value="">Select Category</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlCategory" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                        <div class="col-lg-4 d-none">
                                                            <label>SubCategory<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the subcategory name from the dropdown menu'><i style="color: blue;">info</i></small></label>
                                                            <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlSubCategory">
                                                                <asp:ListItem Value="">Select SubCategory</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <%--                                                            <asp:RequiredFieldValidator ID="reqCategory" runat="server" ControlToValidate="ddlSubCategory" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                        <div class="col-lg-4 d-none">
                                                            <label>Brands<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the Brand name from the dropdown menu'><i style="color: blue;">info</i></small></label>
                                                            <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlBrand">
                                                                <asp:ListItem Value="">Select Brand</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <%--                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlBrand" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>Product Name<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Product Name'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtProdName" ID="txtProdName" />
                                                            <asp:RequiredFieldValidator ID="reqProductName" runat="server" ControlToValidate="txtProdName" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>Product Url<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Automatically it will take the url no need to add'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                                            <asp:RequiredFieldValidator ID="reqProductUrl" runat="server" ControlToValidate="txtURL" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Enter a valid Name." ValidationExpression="^[a-zA-Z ]*$" ControlToValidate="txtUrl" ValidationGroup="Contact" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
                                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers" ValidChars="-" TargetControlID="txtUrl"></asp:FilteredTextBoxExtender>

                                                        </div>
                                                    </div>
                                                    <div class="row">

                                                        <div class="col-lg-6 d-none">
                                                            <label>Short Description<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Short Description'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" Style="height: 100px !important;" ID="txtShort" />
                                                        </div>

                                                        <div class="col-lg-4 d-none">
                                                            <label>Tags<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product have tags please select from the dropdown'><i style="color: blue;">info</i></small></label>
                                                            <asp:ListBox ID="drpTag" runat="server" CssClass="form-control lvTest  mb-2 mr-sm-2" SelectionMode="Multiple" MaxLength="100"></asp:ListBox>
                                                        </div>

                                                        <div class="col-lg-4">
                                                            <label>Product Tag</label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtTag" />
                                                        </div>

                                                        <div class="col-lg-4">
                                                            <label>Product  Size</label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtSize" />
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>Product  Shape</label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtShape" />
                                                        </div>

                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-4">
                                                            <label>SKU Code </label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtSKUCode" />
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>MRP<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Actual price of a product'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 DecimalAcceptor" ID="txtactual" />
                                                            <asp:RequiredFieldValidator ID="reqtxtactual" runat="server" Style="color: Red;" ControlToValidate="txtactual" ValidationGroup="Price" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>Offer Price<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Discount price of a product'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 DecimalAcceptor" ID="txtdiscount" />
                                                            <asp:RequiredFieldValidator ID="reqtxtdiscount" runat="server" Style="color: Red;" ControlToValidate="txtdiscount" ValidationGroup="Price" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-12">
                                                            <label>Full Description<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Full Description'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" Style="height: 100px !important;" ID="txtProductDesc" />
                                                        </div>
                                                        <div class="col-lg-12">
                                                            <label>Information Description<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Information Description'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" Style="height: 100px !important;" ID="txtInformationDesc" />
                                                        </div>
                                                    </div>

                                                    <div class="row">


                                                        <div class="col-lg-3">
                                                            <label>In Stock<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is in stock please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                            <asp:CheckBox CssClass="form-control" ID="chkInStock" runat="server" />
                                                            <span></span>
                                                        </div>
                                                        <div class="col-lg-3">
                                                            <label>Display Home ?<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product to be shown in Home please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                            <asp:CheckBox CssClass="form-control" ID="chbDispHome" runat="server" />
                                                            <span></span>
                                                        </div>
                                                        <div class="col-lg-3">
                                                            <label>Best Seller<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is in best seller please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                            <asp:CheckBox CssClass="form-control" ID="chkBestSeller" runat="server" />
                                                        </div>
                                                        <div class="col-lg-3">
                                                            <label>Featured<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is in featured please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                            <asp:CheckBox CssClass="form-control" ID="chkFeatured" runat="server" />
                                                        </div>
                                                        <%--<div class="col-lg-2">
                                                            <label>Display Order<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Entered display order will be assigned for the product'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox ID="txtDisplayOrder" runat="server" CssClass="form-control mb-2 mr-sm-2"></asp:TextBox>
                                                        </div>--%>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-6">
                                                            <label>Thumb Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected image will display in Home'><i style="color: blue;">info</i></small></label>
                                                            <asp:FileUpload CssClass="form-control" ID="FileUpload1" runat="server" />
                                                            <small style="color: red;">.png, .jpeg, .jpg, .gif, .webp formats to be uploaded and size should be 270 × 270 px</small>
                                                            <br />
                                                            <br />
                                                            <%=strBannerImage %>
                                                        </div>
                                                        <div class="col-lg-6">
                                                            <label>Hover  Image<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected image will display in Home'><i style="color: blue;">info</i></small></label>
                                                            <asp:FileUpload CssClass="form-control" ID="FileUpload2" runat="server" />
                                                            <small style="color: red;">.png, .jpeg, .jpg, .gif, .webp formats to be uploaded and size should be 270 × 270 px</small>
                                                            <br />
                                                            <br />
                                                            <%=strHoverImage %>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-12">
                                                            <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" />
                                                            <asp:Button runat="server" ID="addProduct" CssClass="btn btn-primary" Text="Add Product" Visible="false" OnClick="addProduct_Click" />
                                                            <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
                                                            <asp:Label ID="lblThumb1" runat="server" Visible="false"></asp:Label>
                                                            <input type="hidden" id="idPid" runat="server" />
                                                        </div>
                                                        <div class="col-lg-12 mt-2">
                                                            <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:PostBackTrigger ControlID="btnSave" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </div>
                                        <%--<div class="tab-pane" id="tabsNavigationSimple2">
                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server"
                                                UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <div class="row">
                                                        <div class="col-lg-12">
                                                            <label id="lblProdPrices" style="width: 100%;" class="d-none"></label>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                   
                                                        <div class="col-lg-4">
                                                            <label>Product Type/Size<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter product size of a product'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtSize" />
                                                            <asp:RequiredFieldValidator ID="rfvtxtSize" runat="server" Style="color: Red;" ValidationGroup="Price" ControlToValidate="txtSize" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>MRP<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Actual price of a product'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 DecimalAcceptor" ID="txtactual" />
                                                            <asp:RequiredFieldValidator ID="reqtxtactual" runat="server" Style="color: Red;" ControlToValidate="txtactual" ValidationGroup="Price" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <label>Offer Price<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Discount price of a product'><i style="color: blue;">info</i></small></label>
                                                            <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 DecimalAcceptor" ID="txtdiscount" />
                                                            <asp:RequiredFieldValidator ID="reqtxtdiscount" runat="server" Style="color: Red;" ControlToValidate="txtdiscount" ValidationGroup="Price" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                        </div>
                                                        <div class="col-lg-4">
                                                            <a id="idBtnProdPrices" class="btn btn-primary">Save</a>
                                                            <a id="cancel" class="btn btn-danger" style="display: none;">Cancel</a>
                                                            <input type="hidden" id="hdPrId" runat="server" />
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-12 mt-2">
                                                            <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-12 layout-top-spacing">
                                                            <div class="statbox widget box box-shadow">
                                                                <div class="widget-header">
                                                                    <div class="row">
                                                                        <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                                                            <h4>Manage Prices</h4>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="widget-content widget-content-area">
                                                                    <div class="row">
                                                                        <div class="col-lg-12">
                                                                            <div class="table-responsive mb-4 mt-4">
                                                                                <table class="table table-hover myTable" style="width: 100%;">
                                                                                    <thead>
                                                                                        <tr>
                                                                                            <th>#</th>
                                                                                            <th>Product Size</th>
                                                                                            <th>Actual Price</th>
                                                                                            <th>Discount Price</th>
                                                                                            <th>Updated On</th>
                                                                                            <th class="text-center">Action</th>
                                                                                        </tr>
                                                                                    </thead>
                                                                                    <tbody id="tbdy">
                                                                                    </tbody>
                                                                                    <tfoot>
                                                                                        <tr>
                                                                                            <th>#</th>
                                                                                            <th>Product Size</th>
                                                                                            <th>Actual Price</th>
                                                                                            <th>Discount Price</th>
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
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>--%>
                                        <div class="tab-pane" id="tabsNavigationSimple3">
                                            <asp:UpdatePanel ID="UpdatePanel7" runat="server"
                                                UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <div class="row">
                                                        <div class="col-lg-12">
                                                            <asp:Label ID="lblProdSeo" runat="server" TextMode="MultiLine" Visible="false" Width="100%"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-6">
                                                            <label>Page Title</label>
                                                            <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtPTitle" />
                                                            <%--<asp:RequiredFieldValidator ID="req1" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Seo" ControlToValidate="txtPTitle" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                        <div class="col-lg-6">
                                                            <label>Meta Desc</label>
                                                            <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMetaDesc" />
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="Seo" SetFocusOnError="true" ControlToValidate="txtMetaDesc" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-6">
                                                            <label>Meta Keys</label>
                                                            <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMKeys" />
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ValidationGroup="Seo" SetFocusOnError="true" ControlToValidate="txtMKeys" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-5">
                                                            <asp:Button runat="server" ID="btnSeo" CssClass="btn btn-primary" Text="Update" OnClick="btnSeo_Click" />
                                                        </div>
                                                        <div class="col-lg-12 mt-2">
                                                            <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="btnSeo" EventName="Click" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="tab-pane" id="tabsNavigationSimple4">
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <asp:Label ID="lblProdImg" runat="server" Visible="false" Width="100%"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row">

                                                <div class="col-lg-4">
                                                    <label>Gallery Type<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Selected gallery type will be assigned for the product'><i style="color: blue;">info</i></small></label>
                                                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control mb-2 mr-sm-2 galleryType">
                                                        <asp:ListItem Value="Image">Image</asp:ListItem>
                                                        <asp:ListItem Value="Video">Video</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-4" id="divVideo" style="display: none !important;">
                                                    <label>Embedded Link<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Entered link will be assigned for the product'><i style="color: blue;">info</i></small></label>
                                                    <asp:TextBox ID="txtLink" runat="server" CssClass="form-control mb-2 mr-sm-2"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-10" id="divImage">
                                                    <div class="custom-file-container" data-upload-id="mySecondImage">
                                                        <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                                        <label class="custom-file-container__custom-file">
                                                            <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp" multiple>
                                                            <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                                            <span class="custom-file-container__custom-file__custom-file-control"></span>
                                                        </label>
                                                        <span class="text-danger">.png, .jpeg, .jpg, .gif, .webp formats are required, Image Size Should be 560 × 560 px</span>
                                                        <div class="custom-file-container__image-preview"></div>
                                                    </div>
                                                </div>
                                                <div class="col-lg-2">
                                                    <a id="btnSave1" class="btn btn-primary btnAlign">Upload</a>
                                                </div>
                                            </div>
                                            <div class="row mt-2">
                                                <div class="col-lg-12">
                                                    <ul id='left-defaults' class='dragula sortablev row'>
                                                    </ul>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <input type="button" style="margin-top: 10px;" value="Update Image Order" id="UpdateImgOrder" class="btn btn-primary" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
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

            $(document.body).on("click", ".idTabGallery", function () {
                BindGalleryImages($('#<%=idPid.ClientID %>').val());
            });

            $(document.body).on("click", ".idTabPrices", function () {
                BindAllPrices($('#<%=idPid.ClientID %>').val());
            });

            $('.lvTest').fSelect();

            $('.bs-tooltip').tooltip();

            $('.fs-label').text("Select Options");

            $(".txtProdName").change(function () {
                $(".txtURL").val($(".txtProdName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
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

            $('.DecimalAcceptor').keypress(function (event) {
                var $this = $(this);
                if ((event.which != 46 || $this.val().indexOf('.') != -1) &&
                    ((event.which < 48 || event.which > 57) &&
                        (event.which != 0 && event.which != 8))) {
                    event.preventDefault();
                }

                var text = $(this).val();
                if ((event.which == 46) && (text.indexOf('.') == -1)) {
                    setTimeout(function () {
                        if ($this.val().substring($this.val().indexOf('.')).length > 3) {
                            $this.val($this.val().substring(0, $this.val().indexOf('.') + 3));
                        }
                    }, 1);
                }

                if ((text.indexOf('.') != -1) &&
                    (text.substring(text.indexOf('.')).length > 2) &&
                    (event.which != 0 && event.which != 8) &&
                    ($(this)[0].selectionStart >= text.length - 2)) {
                    event.preventDefault();
                }
            });

            $('.DecimalAcceptor').bind("paste", function (e) {
                var text = e.originalEvent.clipboardData.getData('Text');
                if ($.isNumeric(text)) {
                    if ((text.substring(text.indexOf('.')).length > 3) && (text.indexOf('.') > -1)) {
                        e.preventDefault();
                        $(this).val(text.substring(0, text.indexOf('.') + 3));
                    }
                }
                else {
                    e.preventDefault();
                }
            });

            $(document.body).on('click', '.EditPrice', function () {
                var elem = $(this);
                var id = $(this).attr('data-id');
                var size = $(this).attr('data-size');
                var act = $(this).attr('data-act');
                var disc = $(this).attr('data-disc');
                var desc = $(this).attr('data-desc');
                var clr = $(this).attr('data-clr');
               <%-- $('#<%=hdPrId.ClientID %>').val(id);
                $('#<%=txtSize.ClientID %>').val(size);
                $('#<%=txtactual.ClientID %>').val(act);
                $('#<%=txtdiscount.ClientID %>').val(disc);--%>
                $('#idBtnProdPrices').val("Update");
                $('#idBtnProdPrices').text("Update");
                $('#cancel').removeAttr('style');
            });

            $(document.body).on('click', "#cancel", function () {
              <%--  $('#<%=hdPrId.ClientID %>').val('');
                $('#<%=txtSize.ClientID %>').val('');
                $('#<%=txtactual.ClientID %>').val('');
                $('#<%=txtdiscount.ClientID %>').val('');--%>
                $('#idBtnProdPrices').val("Save");
                $('#idBtnProdPrices').text("Save");
                $('#cancel').attr('style', 'display:none;');
            });

            $(document.body).on('click', '.deleteppItem', function () {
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
                            url: "add-products.aspx/DeleteProductPrices",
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

            $(document.body).on('click', "#UpdateImgOrder", function (e) {
                var product = "";
                var elem = $(this);
                elem.empty();
                elem.val("Please wait...")
                e.preventDefault();
                $.each($('#left-defaults').find('li'), function () {
                    if (product == "") {
                        product = product + $(this).attr("data-id");
                    }
                    else {
                        product = product + "|" + $(this).attr("data-id");
                    }
                });
                if (product != "") {
                    ArrengeCategory(product);
                }
                else {
                    elem.empty();
                    elem.val("Update Image Order")
                }
            });

            $(document.body).on('change', '.galleryType', function () {
                var txt = $(this).val();
                if (txt.toLowerCase() === "video") {
                    $("#divVideo").removeAttr("style");
                    $("#divImage").attr("style", "display:none !important;");
                }
                else {
                    $("#divVideo").attr("style", "display:none !important;");
                    $("#divImage").removeAttr("style");
                }
            });

            $(document.body).on('click', '#btnSave1', function () {
                var pid = $('#<%=idPid.ClientID %>').val();
                var type = $('#<%=ddlType.ClientID %>').val();
                var lnk = $('#<%=txtLink.ClientID %>').val().trim();
                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });

                var elem = $(this);
                elem.empty();
                elem.append("Please wait...");
                if (type.toLowerCase() === "video") {
                    if (lnk === "") {
                        elem.empty();
                        elem.append("Upload");
                        toast({
                            type: 'error',
                            title: 'Please enter embedded link to upload',
                            padding: '2em',
                        });
                        return false;
                    }
                    $.ajax({
                        url: "add-products.aspx/InsertGallery",
                        type: "POST",
                        data: "{pid:'" + pid + "',lnk:'" + lnk + "',tp:'" + type + "'}",
                        contentType: 'application/json; charset=utf-8',
                        dataType: "json",
                        async: false,
                        success: function (result) {
                            if (result.d.toString() == "Success") {
                                elem.empty();
                                elem.append("Upload");
                                $('#<%=txtLink.ClientID %>').val("");
                                BindGalleryImages($('#<%=idPid.ClientID %>').val());
                                toast({
                                    type: 'success',
                                    title: 'Uploaded successfully',
                                    padding: '2em',
                                })
                            }
                            else if (result.d.toString() == "Permission") {
                                elem.empty();
                                elem.append("Upload");
                                toast({
                                    type: 'error',
                                    title: 'Permission denied. Please contact to your administrator',
                                    padding: '2em',
                                })
                            }
                            else {
                                elem.empty();
                                elem.append("Upload");
                                toast({
                                    type: 'error',
                                    title: 'There is some problem now. Please try after sometime.',
                                    padding: '2em',
                                })
                            }
                        },
                        error: function (err) {
                            elem.empty();
                            elem.append("Upload");
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after some time',
                                padding: '2em',
                            });
                        }
                    });
                }
                else {
                    var fileUpload = $("#fileUp").get(0);
                    var files = fileUpload.files;
                    var data = new FormData();
                    for (var i = 0; i < files.length; i++) {
                        data.append(files[i].name, files[i]);
                    }
                    data.append("pid", pid);
                    data.append("tp", type);
                    if (files.length == 0) {
                        elem.empty();
                        elem.append("Upload");
                        toast({
                            type: 'error',
                            title: 'Please select atleast one file to upload',
                            padding: '2em',
                        });
                        return false;
                    }
                    $.ajax({
                        url: "product-images.ashx",
                        type: "POST",
                        data: data,
                        contentType: false,
                        processData: false,
                        success: function (result) {
                            if (result.split('|')[0] == "Success") {
                                elem.empty();
                                elem.append("Upload");
                                BindGalleryImages($('#<%=idPid.ClientID %>').val());
                                toast({
                                    type: 'success',
                                    title: 'Uploaded successfully',
                                    padding: '2em',
                                })
                            }
                            else if (result.split('|')[0] == "Error") {
                                elem.empty();
                                elem.append("Upload");
                                toast({
                                    type: 'error',
                                    title: 'Entered Resolution is invalid Please Enter Valid Resolution',
                                    padding: '2em',
                                })
                            }
                            else if (result.split('|')[0] == "Permission") {
                                elem.empty();
                                elem.append("Upload");
                                toast({
                                    type: 'error',
                                    title: 'Permission denied. Please contact to your administrator',
                                    padding: '2em',
                                })
                            }
                            else {
                                elem.empty();
                                elem.append("Upload");
                                toast({
                                    type: 'error',
                                    title: 'There is some problem now. Please try after sometime.',
                                    padding: '2em',
                                })
                            }
                        },
                        error: function (err) {
                            elem.empty();
                            elem.append("Upload");
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after some time',
                                padding: '2em',
                            });
                        }
                    });
                }
            });

            $(document.body).on('click', '.deleteGalleryItem', function () {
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
                            url: "add-products.aspx/Delete",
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
                                    elem.parent().parent().parent().parent().remove();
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

        <%--    $(document.body).on('click', '#idBtnProdPrices', function () {


                var elem = $(this);
                var err = "";
                var size = $('#<%=txtSize.ClientID%>').val();
                var act = parseFloat($('#<%=txtactual.ClientID%>').val());
                var dis = parseFloat($('#<%=txtdiscount.ClientID%>').val());
                if (size === "") {
                    err = "E";
                    $('#<%= rfvtxtSize.ClientID %>').removeAttr("style");
                    $('#<%= rfvtxtSize.ClientID %>').attr('style', 'color:Red;');
                }
                else {
                    $('#<%= rfvtxtSize.ClientID %>').removeAttr("style");
                    $('#<%= rfvtxtSize.ClientID %>').attr('style', 'color:Red;visibility:hidden;');
                }
                if (isNaN(act)) {
                    err = "E";
                    $('#<%= reqtxtactual.ClientID %>').removeAttr("style");
                    $('#<%= reqtxtactual.ClientID %>').attr('style', 'color:Red;');
                } else {
                    $('#<%= reqtxtactual.ClientID %>').removeAttr("style");
                    $('#<%= reqtxtactual.ClientID %>').attr('style', 'color:Red;visibility:hidden;');
                }
                if (isNaN(dis)) {
                    err = "E";
                    $('#<%= reqtxtdiscount.ClientID %>').removeAttr("style");
                    $('#<%= reqtxtdiscount.ClientID %>').attr('style', 'color:Red;');
                } else {
                    $('#<%= reqtxtdiscount.ClientID %>').removeAttr("style");
                    $('#<%= reqtxtdiscount.ClientID %>').attr('style', 'color:Red;visibility:hidden;');
                }
                if (parseFloat(act) < parseFloat(dis)) {
                    err = "E";
                    $("#lblProdPrices").removeAttr('class');
                    $("#lblProdPrices").attr('class', 'alert alert-danger d-block');
                    $("#lblProdPrices").text('Actual price should not be less than Discount price');
                }
                else {
                    $("#lblProdPrices").removeAttr('class');
                    $("#lblProdPrices").attr('class', 'd-none');
                    $("#lblProdPrices").text('');
                }
                if (err != "") {
                    return false;
                }

                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });
        

                var txt = elem.text();
                elem.empty();
                elem.append("Please Wait...");
                var pdid = $("#<%=idPid.ClientID%>").val();
                var prid = $("#<%=hdPrId.ClientID%>").val();
                $.ajax({
                    type: 'POST',
                    url: "add-products.aspx/AddPrices",
                    data: "{pdid:'" + pdid + "',prid:'" + prid + "',sz: '" + size + "',act:'" + act + "',dis:'" + dis + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Inserted") {
                            $('#<%=txtSize.ClientID%>').val('');
                            $('#<%=txtactual.ClientID%>').val('');
                            $('#<%=txtdiscount.ClientID%>').val('');
                            elem.empty();
                            elem.append("Save");
                            toast({
                                type: 'success',
                                title: 'Price added successfully',
                                padding: '2em',
                            });
                        }
                        else if (data2.d.toString() == "Updated") {
                            elem.empty();
                            elem.append("Update");
                            toast({
                                type: 'success',
                                title: 'Price updated successfully',
                                padding: '2em',
                            });
                        }
                        else if (data2.d.toString() == "Permission") {
                            if (txt === "Update") {
                                elem.empty();
                                elem.append("Update");
                            } else {
                                elem.empty();
                                elem.append("Save");
                            }
                            toast({
                                type: 'error',
                                title: 'Permission denied. Please contact to your administrator',
                                padding: '2em',
                            });
                        }
                        else {
                            if (txt === "Update") {
                                elem.empty();
                                elem.append("Update");
                            } else {
                                elem.empty();
                                elem.append("Save");
                            }
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after sometime.',
                                padding: '2em',
                            });
                        }
                    },
                    error: function (err) {
                        if (txt === "Update") {
                            elem.empty();
                            elem.append("Update");
                        } else {
                            elem.empty();
                            elem.append("Save");
                        }
                        toast({
                            type: 'error',
                            title: 'There is some problem now. Please try after sometime.',
                            padding: '2em',
                        });
                    }
                });
                BindAllPrices($('#<%=idPid.ClientID %>').val());
            });--%>

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);

            function EndRequestHandler(sender, args) {

                BindGalleryImages($('#<%=idPid.ClientID %>').val());

                BindAllPrices($('#<%=idPid.ClientID %>').val());

                $('.lvTest').fSelect();

                $('.fs-label').text("Select Options");

                $('.bs-tooltip').tooltip();

                $('.summernote').summernote({
                    height: 200
                });

                $(".txtProdName").change(function () {
                    $(".txtURL").val($(".txtProdName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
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

                $('.DecimalAcceptor').keypress(function (event) {
                    var $this = $(this);
                    if ((event.which != 46 || $this.val().indexOf('.') != -1) &&
                        ((event.which < 48 || event.which > 57) &&
                            (event.which != 0 && event.which != 8))) {
                        event.preventDefault();
                    }

                    var text = $(this).val();
                    if ((event.which == 46) && (text.indexOf('.') == -1)) {
                        setTimeout(function () {
                            if ($this.val().substring($this.val().indexOf('.')).length > 3) {
                                $this.val($this.val().substring(0, $this.val().indexOf('.') + 3));
                            }
                        }, 1);
                    }

                    if ((text.indexOf('.') != -1) &&
                        (text.substring(text.indexOf('.')).length > 2) &&
                        (event.which != 0 && event.which != 8) &&
                        ($(this)[0].selectionStart >= text.length - 2)) {
                        event.preventDefault();
                    }
                });

                $('.DecimalAcceptor').bind("paste", function (e) {
                    var text = e.originalEvent.clipboardData.getData('Text');
                    if ($.isNumeric(text)) {
                        if ((text.substring(text.indexOf('.')).length > 3) && (text.indexOf('.') > -1)) {
                            e.preventDefault();
                            $(this).val(text.substring(0, text.indexOf('.') + 3));
                        }
                    }
                    else {
                        e.preventDefault();
                    }
                });
            };
        });

        function BindGalleryImages(id) {
            $.ajax({
                type: 'POST',
                url: "add-products.aspx/GetGalleryImage",
                data: "{id: '" + id + "'}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data2) {
                    var lnt = data2.d;
                    var strL = "";
                    var str = "";
                    for (var i = 0; i < lnt.length; i++) {
                        var del = "";
                        var strtype = "";
                        if (lnt[i].GType === "Video") {
                            strtype = "<embed src='" + lnt[i].Images + "' class='img-responsive' style='max-width:100%;'>";
                        }
                        else {
                            strtype = "<img src='/" + lnt[i].Images + "' class='img-responsive' style='max-width:100%;' />";
                        }
                        del += "<a href='javascript:void(0);' class='bs-tooltip deleteGalleryItem' data-id='" + lnt[i].Id + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>";
                        del += "<svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>";
                        str = str + "<li data-id='" + lnt[i].Id + "' class='ui-state-default media  d-md-flex d-block text-sm-left text-center col-md-3'><div class='maindiv'>" + strtype + "<div><span>" + del + "</span></div></div></li>";
                    }
                    $("#left-defaults").html(str);
                }
            });
        }

        function ArrengeCategory(product) {
            var parameter = { "id": product };
            const toast = swal.mixin({
                toast: true,
                position: 'top-end',
                showConfirmButton: false,
                timer: 3000,
                padding: '2em'
            });
            $.ajax({
                type: 'POST',
                url: "add-products.aspx/ImageOrderUpdate",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                success: function (data) {
                    if (data.d == 0) {
                        $("#UpdateImgOrder").val("Update Image Order");
                        toast({
                            type: 'success',
                            title: 'Image arraged successfully',
                            padding: '2em',
                        });
                        BindGalleryImages($('#<%=idPid.ClientID %>').val());
                    }
                    else {
                        $("#UpdateImgOrder").val("Update Image Order");
                        toast({
                            type: 'error',
                            title: 'There is some problem now. Please try after some time',
                            padding: '2em',
                        });
                    }
                },
                error: function (error) {
                    $("#UpdateImgOrder").val("Update Image Order");
                    toast({
                        type: 'error',
                        title: 'There is some problem now. Please try after some time',
                        padding: '2em',
                    });
                }
            });
        }

        function BindAllPrices(id) {
            $.ajax({
                type: 'POST',
                url: "add-products.aspx/GetEditedProductPrices",
                data: "{idPid: '" + id + "'}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data2) {
                    var lnt = data2.d;
                    var loop = "";
                    var x = 1;
                    for (var i = 0; i < lnt.length; i++) {
                        var re = /-?\d+/;
                        var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                        var pOn = re.exec(lnt[i].AddedOn);
                        var addedOn = new Date(parseInt(pOn[0]));
                        //var addedOn2 = addedOn.getDate() + "/" + months[addedOn.getMonth()] + "/" + addedOn.getFullYear() + ", " + addedOn.toLocaleTimeString();
                        var pOn1 = re.exec(lnt[i].UpdatedOn);
                        var updatedOn = new Date(parseInt(pOn1[0]));
                        var updatedOn2 = updatedOn.getDate() + "/" + months[updatedOn.getMonth()] + "/" + updatedOn.getFullYear() + ", " + updatedOn.toLocaleTimeString();
                        loop += "<tr><td>" + x + "</td><td>" + lnt[i].ProductSize + "</td><td>" + lnt[i].ActualPrice + "</td><td>" + lnt[i].DiscountPrice + "</td><td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Updated By:" + lnt[i].UpdatedBy + "'>" + updatedOn2 + "</span></td><td class='text-center'><a href='javascript:void(0);' class='bs-tooltip EditPrice' data-id='" + lnt[i].Id + "' data-size='" + lnt[i].ProductSize + "' data-act='" + lnt[i].ActualPrice + "' data-disc='" + lnt[i].DiscountPrice + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'><svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a><a href='javascript:void(0);' class='bs-tooltip deleteppItem warning confirm' data-id='" + lnt[i].Id + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'><svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='red' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a></td></tr>";
                        x++;
                    }
                    $("#tbdy").html(loop);
                }
            });
        }
    </script>
</asp:Content>
