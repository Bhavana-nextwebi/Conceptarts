<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="product-listing.aspx.cs" Inherits="product_listing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">

                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="/">Home</a></li>
                    <li class="breadcrumb-item active"><%=StrCatName %></li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Page Banner End -->

    <!-- Shop Start -->
    <div class="section section-padding-02 mt-n10 pro-listing">
        <div class="container">
            <div class="row flex-row-reverse">
                <div class="col-lg-9">
                    <!-- Shop Top Bar Start -->
                    <div class="shop-to-bar">
                        <div class="shop-top-left">
                            <div class="section-title">
                                <h1 class="title"><%=StrCatName %></h1>
                            </div>

                        </div>
                        <div class="shop-top-right">
                            <select class="select sortby_product_list">
                                <option class="ChangeSortBy" data-text="Short by" value="0">sort by </option>
                                <option class="ChangeSortBy" data-text="Name, A to Z" value="1">Name, A to Z</option>
                                <option class="ChangeSortBy" data-text="Name, Z to A" value="2">Name, Z to A</option>
                                <option class="ChangeSortBy" data-text="Price, low to high" value="3">Price, low to high</option>
                                <option class="ChangeSortBy" data-text="Price, high to low" value="4">Price, high to low</option>
                            </select>
                        </div>
                    </div>
                    <!-- Shop Top Bar End -->

                    <div class="row plist">
                    
                    </div>

                    <!-- Page pagination End -->
                    <div class="page-pagination clsborder">
                        <ul class="pagination justify-content-center vPagination">
                            <%-- <li class="page-item "><a class="page-link " href="#">1</a></li>
                            <li class="page-item"><a class="page-link active" href="#">2</a></li>
                            <li class="page-item"><a class="page-link" href="#">3</a></li>
                            <li class="page-item"><a class="page-link" href="#">4</a></li>
                            <li class="page-item">...</li>
                            <li class="page-item"><a class="page-link" href="#">15</a></li>--%>
                        </ul>
                    </div>
                    <!-- Page pagination End -->
                </div>
                <div class="col-lg-3">
                    <!-- Sidebar Widget Start -->
                    <div class="sidebar-widget">
                        <!-- Widget Item Start -->
                        <div class="widget-item">
                            <h4 class="widget-title">Categories</h4>
                            <div class="widget-link product_subcat">
                                <ul>
                                    <%=StrCat %>
                                </ul>
                            </div>
                        </div>
                        <div class="widget-item">
                            <h4 class="widget-title">Price</h4>
                            <div class="widget-link product_price">
                                <ul>
                                    <li><a data-val="500-1000" class="js-Price" id="1" href="javascript:void(0)">₹500 - ₹1000</a></li>
                                    <li><a data-val="1000-1500" class="js-Price" id="2" href="javascript:void(0)">₹1000 - ₹1500</a></li>
                                    <li><a data-val="1500-2000" class="js-Price" id="3" href="javascript:void(0)">₹1500 - ₹2000</a></li>
                                    <li><a data-val="2000-2500" class="js-Price" id="4" href="javascript:void(0)">₹2000 - ₹2500</a></li>
                                    <li><a data-val="2201-5500" class="js-Price" id="5" href="javascript:void(0)">₹2201 - ₹5500</a></li>
                                    <li><a data-val="5501-10000" class="js-Price" id="6" href="javascript:void(0)">₹5501 - ₹10000</a></li>
                                </ul>
                            </div>
                        </div>
                        <!-- Widget Item End -->
                    </div>
                    <!-- Sidebar Widget End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Shop End -->
    <%--    //<script src="assets/js/CAcustom.js"></script>--%>
</asp:Content>

