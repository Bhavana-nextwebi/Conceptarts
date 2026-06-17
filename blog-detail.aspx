<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="blog-detail.aspx.cs" Inherits="blog_detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner page-banner1 section">
        <div class="container">
            <div class="page-banner-wrapper">

                <ul class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item"><a href="blogs.aspx">Blogs</a></li>
                    <li class="breadcrumb-item active"><%=strBlogName %>.</li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Page Banner End -->
    <section class="section ptb-50">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-10">
                    <!-- Blog Details Wrapper Start -->
                    <div class="blog-details-wrapper">
                        <h1 class="title"><%=strBlogName %>.</h1>

                        <!-- Blog Details Tags/Share Start -->
                        <div class="blog-details-tags-share">
                            <div class="blog-details-tags">

                                <ul class="tag-list">
                                    <li><%=strPostedBy %></li>
                                    <li><%=strPostedOn %></li>
                                </ul>
                            </div>
                            <div class="blog-details-share">
                                <span class="title">Share -</span>
                                <div class="social">
                                    <a href="#"><i class="fa fa-facebook-f"></i></a>
                                    <a href="#"><i class="fa fa-twitter"></i></a>
                                    <a href="#"><i class="fa fa-instagram"></i></a>
                                </div>
                            </div>
                        </div>
                        <!-- Blog Details Tags/Share End -->
                        <div class="blogd-imgsec">
                            <img src="<%=strBlogImage %>" alt="Blog details">
                        </div>
                        <div class="blog-main-detail">
                            <%=strBlogDesc %>
                            <%-- <p>
                                Proin convallis feugiat quam et ultricies. Etiam dapibus, nulla non dapibus finibus, orci magna dapibus diam, vel pretium urna nibh in sem. Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia curae; Sed finibus varius porta. Donec a dui ultrices, facilisis odio quis, fermentum nulla. Nunc fringilla pharetra finibus. Praesent vitae enim a arcu scelerisque congue. Suspendisse dui leo, facilisis sed mollis accumsan, tristique id turpis. Curabitur bibendum vitae erat in facilisis. Nullam tortor eros, placerat in ex et, efficitur congue tortor. Mauris id commodo orci.
                            </p>
                            <p>
                                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Etiam a diam vel urna ornare ultrices. Mauris a velit in leo scelerisque tempus. Proin et cursus libero, sit amet efficitur turpis. Integer sodales aliquam ligula sed venenatis. Donec sit amet pulvinar massa. Nullam vitae facilisis arcu, vitae lobortis eros.


                            </p>
                            <p>
                                Aliquam tincidunt lorem ligula, in facilisis ante luctus et. Quisque tristique libero vitae faucibus interdum. Vivamus fringilla tellus id dui vestibulum varius. Fusce dui lectus, pretium vitae orci non, pulvinar gravida metus. Sed vulputate risus nibh, vitae vulputate mi dapibus nec. Nam in nunc in sem gravida tincidunt et a erat. In eu mi nec mi blandit accumsan. Vestibulum lacus lectus, efficitur sit amet magna quis, venenatis placerat libero. Mauris sit amet tincidunt turpis. Nam augue nisl, ornare eget sem a, mollis eleifend tortor. Praesent accumsan eros non laoreet sollicitudin.


                            </p>
                            <h4>Accusamus et iusto odio dignissimos ducimus qui blanditiis</h4>

                            <ul>
                                <li>Et harum quidem rerum facilis est et expedita distinctio. Nam libero tempore, cum soluta nobis est eligendi.</li>
                                <li>Optio cumque nihil impedit quo minus id quod maxime placeat facere possimus, omnis voluptas assumenda est.</li>
                                <li>Omnis dolor repellendus. Temporibus autem quibusdam et aut officiis debitis aut rerum necessitatibus saepe eveniet ut et voluptates repudiandae.</li>
                                <li>Sint et molestiae non recusandae. Itaque earum rerum hic tenetur a sapiente delectus, ut aut reiciendis voluptatibus maiores alias.</li>
                                <li>Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.</li>
                                <li>Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.</li>
                            </ul>
                            <h3>Accusamus et iusto odio dignissimos ducimus qui blanditiis</h3>
                            <p>
                                Aliquam tincidunt lorem ligula, in facilisis ante luctus et. Quisque tristique libero vitae faucibus interdum. Vivamus fringilla tellus id dui vestibulum varius. Fusce dui lectus, pretium vitae orci non, pulvinar gravida metus. Sed vulputate risus nibh, vitae vulputate mi dapibus nec. Nam in nunc in sem gravida tincidunt et a erat. In eu mi nec mi blandit accumsan. Vestibulum lacus lectus, efficitur sit amet magna quis, venenatis placerat libero. Mauris sit amet tincidunt turpis. Nam augue nisl, ornare eget sem a, mollis eleifend tortor. Praesent accumsan eros non laoreet sollicitudin.


                            </p>--%>
                        </div>

                    </div>
                    <!-- Blog Details Wrapper End -->


                </div>
            </div>
        </div>
    </section>
    <section class="section pb-50">
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-lg-10">
                    <h2 class="fw-bold">You may also like</h2>
                    <div class="linesec"></div>
                    <div class="row">
                        <%=strTop5Blogs %>
                        <%--<div class='col-lg-4 col-md-6'>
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
            </div>
        </div>
    </section>
</asp:Content>

