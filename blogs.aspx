<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="blogs.aspx.cs" Inherits="blogs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">

                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Blogs</li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Page Banner End -->
    <section class="ptb-50 section">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div class="section-title">
                        <h1 class="title">Blogs</h1>
                    </div>

                </div>


            </div>
            <div class="row">
                <%=strBlog %>
                <%--<div class="col-lg-4 col-md-6">
                    <!-- Single Blog Start -->
                    <div class='single-blog'>
                        <div class='blog-image'>
                            <a href='blog-detail.aspx'>
                                <img src='assets/img/products/products-lists/5.webp' alt='Blog'>
                            </a>
                        </div>
                        <div class='blog-content'>
                            <div class='blog-meta'>
                                <a href='#'>Abstract</a>
                                <span>13 Nov, 2022 </span>
                            </div>
                            <h4 class='title'><a href='blog-detail.aspx'>Ut sed felis pulvinar, pretium diam in, efficitur metus.</a></h4>
                        </div>
                    </div>
                    <!-- Single Blog End -->
                </div>
                <div class="col-lg-4 col-md-6">
                    <!-- Single Blog Start -->
                    <div class="single-blog">
                        <div class="blog-image">
                            <a href="blog-detail.aspx">
                                <img src="assets/img/products/products-lists/1.webp" alt="Blog">
                            </a>
                        </div>
                        <div class="blog-content">
                            <div class="blog-meta">
                                <a href="#">Pop Art</a>
                                <span>13 Nov, 2022 </span>
                            </div>
                            <h4 class="title"><a href="blog-detail.aspx">Sed efficitur dui sed mauris convallis, a porttitor metus viverra</a></h4>
                        </div>
                    </div>
                    <!-- Single Blog End -->
                </div>
                <div class="col-lg-4 col-md-6">
                    <!-- Single Blog Start -->
                    <div class="single-blog">
                        <div class="blog-image">
                            <a href="blog-detail.aspx">
                                <img src="assets/img/products/products-lists/2.webp" alt="Blog">
                            </a>
                        </div>
                        <div class="blog-content">
                            <div class="blog-meta">
                                <a href="#">Pop Art</a>
                                <span>13 Nov, 2022 </span>
                            </div>
                            <h4 class="title"><a href="blog-detail.aspx">Sed efficitur dui sed mauris convallis, a porttitor metus viverra</a></h4>
                        </div>
                    </div>
                    <!-- Single Blog End -->
                </div>



                <div class="col-lg-4 col-md-6">
                    <!-- Single Blog Start -->
                    <div class="single-blog">
                        <div class="blog-image">
                            <a href="blog-detail.aspx">
                                <img src="assets/img/products/products-lists/5.webp" alt="Blog">
                            </a>
                        </div>
                        <div class="blog-content">
                            <div class="blog-meta">
                                <a href="#">Abstract</a>
                                <span>13 Nov, 2022 </span>
                            </div>
                            <h4 class="title"><a href="blog-detail.aspx">Ut sed felis pulvinar, pretium diam in, efficitur metus.</a></h4>
                        </div>
                    </div>
                    <!-- Single Blog End -->
                </div>
                <div class="col-lg-4 col-md-6">
                    <!-- Single Blog Start -->
                    <div class="single-blog">
                        <div class="blog-image">
                            <a href="blog-detail.aspx">
                                <img src="assets/img/products/products-lists/1.webp" alt="Blog">
                            </a>
                        </div>
                        <div class="blog-content">
                            <div class="blog-meta">
                                <a href="#">Pop Art</a>
                                <span>13 Nov, 2022 </span>
                            </div>
                            <h4 class="title"><a href="blog-detail.aspx">Sed efficitur dui sed mauris convallis, a porttitor metus viverra</a></h4>
                        </div>
                    </div>
                    <!-- Single Blog End -->
                </div>
                <div class="col-lg-4 col-md-6">
                    <!-- Single Blog Start -->
                    <div class="single-blog">
                        <div class="blog-image">
                            <a href="blog-detail.aspx">
                                <img src="assets/img/products/products-lists/2.webp" alt="Blog">
                            </a>
                        </div>
                        <div class="blog-content">
                            <div class="blog-meta">
                                <a href="#">Pop Art</a>
                                <span>13 Nov, 2022 </span>
                            </div>
                            <h4 class="title"><a href="blog-detail.aspx">Sed efficitur dui sed mauris convallis, a porttitor metus viverra</a></h4>

                        </div>
                    </div>
                    <!-- Single Blog End -->
                </div>--%>
            </div>
        </div>
    </section>
</asp:Content>

