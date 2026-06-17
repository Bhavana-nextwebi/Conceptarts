<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Slider Section Start -->
    <div class="slider-section section slider-active">
        <div class="swiper-container">
            <div class="swiper-wrapper">
                <!-- Slider Slider Start -->
                <div class="single-slider swiper-slide animation-style-01">
                    <div class="container">
                        <div class="slider-wrapper">
                            <div class="row">
                                <div class="col-sm-6 align-self-center">
                                    <!-- Slider Content Start -->
                                    <div class="slider-content">
                                        <img class="shape-1" src="assets/img/slider-shape/shape-1.svg" alt="">
                                        <h4 class="sub-title">Finest paintings by artists</h4>
                                        <h2 class="main-title">Collection of recent paintings</h2>
                                        <p>
                                            Explore the world by purchasing original paintings.
                                        </p>
                                        <a class="slider-btn" href="/shop/all">Explore More<span class="material-icons">arrow_right_alt</span></a>
                                    </div>
                                    <!-- Slider Content End -->
                                </div>
                                <div class="col-sm-6">
                                    <!-- Slider Image Start -->
                                    <div class="slider-image">
                                        <img src="assets/img/banner3.png" alt="">

                                        <%--                                        <div class="slider-imgaes-shape">
                                            <div class="shape shape-1">
                                                <img src="assets/img/slider-shape/shape-2.svg" alt="">
                                            </div>
                                            <div class="shape shape-2">
                                                <img src="assets/img/slider-shape/shape-3.svg" alt="">
                                            </div>
                                            <div class="shape shape-3">
                                                <img src="assets/img/slider-shape/shape-4.svg" alt="">
                                            </div>
                                        </div>--%>
                                    </div>
                                    <!-- Slider Image End -->
                                </div>
                            </div>


                        </div>
                    </div>
                </div>
                <!-- Slider Slider Start -->

                <!-- Slider Slider Start -->
                <div class="single-slider swiper-slide animation-style-01">
                    <div class="container">
                        <div class="slider-wrapper">
                            <div class="row">
                                <div class="col-sm-6 align-self-center">
                                    <!-- Slider Content Start -->
                                    <div class="slider-content">
                                        <img class="shape-1" src="assets/img/slider-shape/shape-1.svg" alt="">
                                        <h4 class="sub-title">Finest paintings by artists</h4>
                                        <h2 class="main-title">Collection of recent paintings</h2>
                                        <p>
                                            Explore the world by purchasing original paintings.
                                        </p>
                                        <a class="slider-btn" href="/shop/all">Explore More<span class="material-icons">arrow_right_alt</span></a>

                                    </div>
                                    <!-- Slider Content End -->
                                </div>
                                <div class="col-sm-6">
                                    <!-- Slider Image Start -->
                                    <div class="slider-image">
                                        <img src="assets/img/banner2.png" alt="">

                                        <%--   <div class="slider-imgaes-shape">
                                            <div class="shape shape-1">
                                                <img src="assets/img/slider-shape/shape-2.svg" alt="">
                                            </div>
                                            <div class="shape shape-4">
                                                <img src="assets/img/slider-shape/shape-3.svg" alt="">
                                            </div>
                                            <div class="shape shape-3">
                                                <img src="assets/img/slider-shape/shape-4.svg" alt="">
                                            </div>
                                        </div>--%>
                                    </div>
                                    <!-- Slider Image End -->
                                </div>
                            </div>


                        </div>
                    </div>
                </div>
                <!-- Slider Slider Start -->
            </div>
            <!-- Add Arrows -->
            <div class="swiper-button-next"><span class="material-icons">trending_flat</span></div>
            <div class="swiper-button-prev"><span class="material-icons">trending_flat</span></div>
        </div>
    </div>
    <!-- Slider Section End -->

    <section class="section ptb-50">
        <div class="container">
            <div class="row">
                <div class="col-lg-12 text-center">
                    <div class="section-title line-1">
                        <h2 class="title"><span class="head">Best selling products
                        </span></h2>
                    </div>
                </div>
                <div class="col-lg-12">
                    <div class="product-active">
                        <div class="swiper-container">
                            <div class="swiper-wrapper">
                                <%=BestSellingProducts %>
                                <%--<div class='swiper-slide'>
                                    <div class='single-product'>
                                        <div class='product-image'>
                                            <a href='product-detail.aspx'>
                                                <img src='assets/img/products/products-lists/pro1.webp' alt='product'>
                                                <img class='hover-image' src='assets/img/products/products-lists/pro1-hover.webp' alt='product'>
                                            </a>
                                            <span class='product-label percentage'>-10%</span>
                                        </div>
                                        <div class='product-content'>
                                            <div class='product-category-action'>
                                                <div class='product-category'>
                                                    <a href='#'>Abstract painting</a>
                                                </div>
                                                <div class='product-action'>
                                                    <a href='#' class='action' data-tooltip='tooltip' data-placement='top' title='Add to Cart'><i class='fa fa-shopping-cart'></i></a>
                                                </div>
                                            </div>
                                            <h4 class='product-title'><a href='product-detail.aspx'>Beautiful seven running horses canvas big wall painting</a></h4>
                                            <div class='star-rating' data-rating='5.0'>
                                                <div class='rating-counter'>(23 reviews)</div>
                                                <span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span>
                                            </div>
                                            <div class='product-price'>
                                                <span class='old-price'>₹2000</span>
                                                <span class='sale-price'>₹1500</span>
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                                <%-- <div class='swiper-slide'>
                                    <div class='single-product'>
                                        <div class='product-image'>
                                            <a href='product-detail.aspx'>
                                                <img src='assets/img/products/products-lists/pro2.webp' alt='product'>
                                                <img class='hover-image' src='assets/img/products/products-lists/pro2-hover.webp' alt='product'>
                                            </a>

                                        </div>
                                        <div class='product-content'>
                                            <div class='product-category-action'>
                                                <div class='product-category'>
                                                    <a href='#'>Abstract painting</a>
                                                </div>
                                                <div class='product-action'>
                                                    <a href='#' class='action' data-tooltip='tooltip' data-placement='top' title='Add to Cart'><i class='fa fa-shopping-cart'></i></a>
                                                </div>
                                            </div>
                                            <h4 class='product-title'><a href='product-detail.aspx'>Lord buddha meditating statue canvas wall painting</a></h4>
                                            <div class='star-rating' data-rating='5.0'>
                                                <div class='rating-counter'>(23 reviews)</div>
                                                <span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span>
                                            </div>
                                            <div class='product-price'>
                                                <span class='old-price'>₹3000</span>
                                                <span class='sale-price'>₹2500</span>
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                                <%-- <div class="swiper-slide">
                                    <!-- Single-Product Start -->
                                    <div class="single-product">
                                        <div class="product-image">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro3.webp" alt="product">
                                                <img class="hover-image" src="assets/img/products/products-lists/pro3-hover.webp" alt="product">
                                            </a>

                                        </div>
                                        <div class="product-content">
                                            <div class="product-category-action">
                                                <div class="product-category">
                                                    <a href="#">Realism painting</a>
                                                </div>
                                                <div class="product-action">
                                                    <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                                </div>
                                            </div>
                                            <h4 class="product-title"><a href="product-detail.aspx">Lord shiva with moon on the head wall painting</a></h4>
                                            <div class="star-rating" data-rating="5.0">
                                                <div class="rating-counter">(23 reviews)</div>
                                                <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                            </div>
                                            <div class="product-price">
                                                <span class="old-price">₹4000</span>
                                                <span class="sale-price">₹3500</span>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- Single-Product End -->
                                </div>--%>
                                <%--<div class="swiper-slide">
                                    <!-- Single-Product Start -->
                                    <div class="single-product">
                                        <div class="product-image">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro4.webp" alt="product">
                                                <img class="hover-image" src="assets/img/products/products-lists/pro4-hover.webp" alt="product">
                                            </a>
                                            <span class="product-label percentage">-10%</span>
                                        </div>
                                        <div class="product-content">
                                            <div class="product-category-action">
                                                <div class="product-category">
                                                    <a href="#">Abstract painting</a>
                                                </div>
                                                <div class="product-action">
                                                    <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                                </div>
                                            </div>
                                            <h4 class="product-title"><a href="product-detail.aspx">Shahada islamic calligraphy wall painting</a></h4>
                                            <div class="star-rating" data-rating="5.0">
                                                <div class="rating-counter">(33 reviews)</div>
                                                <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                            </div>
                                            <div class="product-price">
                                                <span class="old-price">₹2000</span>
                                                <span class="sale-price">₹1500</span>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- Single-Product End -->
                                </div>--%>
                                <%--<div class="swiper-slide">
                                    <!-- Single-Product Start -->
                                    <div class="single-product">
                                        <div class="product-image">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro5.webp" alt="product">
                                                <img class="hover-image" src="assets/img/products/products-lists/pro5-hover.webp" alt="product">
                                            </a>

                                        </div>
                                        <div class="product-content">
                                            <div class="product-category-action">
                                                <div class="product-category">
                                                    <a href="#">Abstract painting</a>
                                                </div>
                                                <div class="product-action">
                                                    <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                                </div>
                                            </div>
                                            <h4 class="product-title"><a href="product-detail.aspx">Lord krishna playing flute premium wall painting</a></h4>
                                            <div class="star-rating" data-rating="5.0">
                                                <div class="rating-counter">(100 reviews)</div>
                                                <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                            </div>
                                            <div class="product-price">
                                                <span class="old-price">₹5000</span>
                                                <span class="sale-price">₹4000</span>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- Single-Product End -->
                                </div>--%>

                                <%--<div class="swiper-slide">
                                    <!-- Single-Product Start -->
                                    <div class="single-product">
                                        <div class="product-image">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro6.webp" alt="product">
                                                <img class="hover-image" src="assets/img/products/products-lists/pro6-hover.webp" alt="product">
                                            </a>

                                        </div>
                                        <div class="product-content">
                                            <div class="product-category-action">
                                                <div class="product-category">
                                                    <a href="#">Abstract painting</a>
                                                </div>
                                                <div class="product-action">
                                                    <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                                </div>
                                            </div>
                                            <h4 class="product-title"><a href="product-detail.aspx">Luxury golden art monstera leaves canvas wall painting</a></h4>
                                            <div class="star-rating" data-rating="5.0">
                                                <div class="rating-counter">(80 reviews)</div>
                                                <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                            </div>
                                            <div class="product-price">
                                                <span class="old-price">₹4000</span>
                                                <span class="sale-price">₹3000</span>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- Single-Product End -->
                                </div>--%>

                                <%--<div class="swiper-slide">
                                    <!-- Single-Product Start -->
                                    <div class="single-product">
                                        <div class="product-image">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro7.webp" alt="product">
                                                <img class="hover-image" src="assets/img/products/products-lists/pro7-hover.webp" alt="product">
                                            </a>

                                        </div>
                                        <div class="product-content">
                                            <div class="product-category-action">
                                                <div class="product-category">
                                                    <a href="#">Abstract painting</a>
                                                </div>
                                                <div class="product-action">
                                                    <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                                </div>
                                            </div>
                                            <h4 class="product-title"><a href="product-detail.aspx">Colors of imagination and graphic design abstract wall painting</a></h4>
                                            <div class="star-rating" data-rating="5.0">
                                                <div class="rating-counter">(80 reviews)</div>
                                                <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                            </div>
                                            <div class="product-price">
                                                <span class="old-price">₹4000</span>
                                                <span class="sale-price">₹3000</span>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- Single-Product End -->
                                </div>--%>


                                <%--                                <div class="swiper-slide">
                                    <!-- Single-Product Start -->
                                    <div class="single-product">
                                        <div class="product-image">
                                            <a href="product-detail.aspx">
                                                <img src="assets/img/products/products-lists/pro8.webp" alt="product">
                                                <img class="hover-image" src="assets/img/products/products-lists/pro8-hover.webp" alt="product">
                                            </a>

                                        </div>
                                        <div class="product-content">
                                            <div class="product-category-action">
                                                <div class="product-category">
                                                    <a href="#">Abstract painting</a>
                                                </div>
                                                <div class="product-action">
                                                    <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                                </div>
                                            </div>
                                            <h4 class="product-title"><a href="product-detail.aspx">Seven running horses wall painting in water</a></h4>
                                            <div class="star-rating" data-rating="5.0">
                                                <div class="rating-counter">(70 reviews)</div>
                                                <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                            </div>
                                            <div class="product-price">
                                                <span class="old-price">₹8000</span>
                                                <span class="sale-price">₹7000</span>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- Single-Product End -->
                                </div>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>


    <section class="section ptb-50 trending-sec">
        <div class="container">
            <div class="row">
                <div class="col-lg-12 text-center">
                    <div class="section-title line-1">
                        <h2 class="title"><span class="head">Shop by Category
                        </span></h2>
                    </div>
                </div>
                <div class="clearfix"></div>
                <%=strCategory %>
                <%--<div class='col-lg-4'>
                    <div class='banner-item'>
                        <div class='imgsec'>
                            <a href='product-detail.aspx'>
                                <img src='assets/img/products/products-lists/craft-1.webp' alt='Hexagon arts'>
                            </a>
                        </div>
                        <div class='textsec text-center'>
                            <h3>Hexagon arts</h3>
                            <a class='slider-btn slider-brd-btn' href='about-us.aspx'>Explore More<span class='material-icons'>arrow_right_alt</span></a>
                        </div>
                    </div>
                </div>--%>

                <%--<div class="col-lg-4">
                    <div class="banner-item">
                        <div class="imgsec">
                            <a href="product-detail.aspx">
                                <img src="assets/img/products/products-lists/craft-2.webp" alt="banner">
                            </a>
                        </div>
                        <div class="textsec text-center">
                            <h3>Beautiful canvas arts</h3>
                            <a class="slider-btn slider-brd-btn" href="about-us.aspx">Explore More<span class="material-icons">arrow_right_alt</span></a>
                        </div>
                    </div>
                </div>--%>


                <%--<div class="col-lg-4">
                    <div class="banner-item">
                        <div class="imgsec">
                            <a href="product-detail.aspx">
                                <img src="assets/img/products/products-lists/craft-3.webp" alt="Pieces canvas art">
                            </a>
                        </div>
                        <div class="textsec text-center">
                            <h3>Pieces canvas art</h3>
                            <a class="slider-btn slider-brd-btn" href="about-us.aspx">Explore More<span class="material-icons">arrow_right_alt</span></a>
                        </div>
                    </div>
                </div>--%>
            </div>

        </div>
    </section>
    <section class="section ptb-50">
        <div class="container">
            <div class="row">
                <div class="col-lg-12 text-center">
                    <div class="section-title line-1">
                        <h2 class="title"><span class="head">New arrivals in art
                        </span></h2>
                    </div>
                </div>

            </div>
            <div class="row">
                <%=top8Product %>
                <%--<div class="col-lg-3 col-sm-6">
                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro1.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro1-hover.webp" alt="product">
                                </a>
                                <span class="product-label percentage">-10%</span>
                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Beautiful seven running horses canvas big wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(23 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹2000</span>
                                    <span class="sale-price">₹1500</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">

                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro2.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro2-hover.webp" alt="product">
                                </a>

                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Lord buddha meditating statue canvas wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(23 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹3000</span>
                                    <span class="sale-price">₹2500</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">

                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro3.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro3-hover.webp" alt="product">
                                </a>

                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Realism painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Lord shiva with moon on the head wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(23 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹4000</span>
                                    <span class="sale-price">₹3500</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">

                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro4.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro4-hover.webp" alt="product">
                                </a>
                                <span class="product-label percentage">-10%</span>
                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Shahada islamic calligraphy wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(33 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹2000</span>
                                    <span class="sale-price">₹1500</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">
                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro5.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro5-hover.webp" alt="product">
                                </a>

                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Lord krishna playing flute premium wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(100 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹5000</span>
                                    <span class="sale-price">₹4000</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">

                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro6.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro6-hover.webp" alt="product">
                                </a>

                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Luxury golden art monstera leaves canvas wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(80 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹4000</span>
                                    <span class="sale-price">₹3000</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">

                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro7.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro7-hover.webp" alt="product">
                                </a>

                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Colors of imagination and graphic design abstract wall painting</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(80 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹4000</span>
                                    <span class="sale-price">₹3000</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
                <%--<div class="col-lg-3 col-sm-6">
                    <div class="swiper-slide">
                        <!-- Single-Product Start -->
                        <div class="single-product">
                            <div class="product-image">
                                <a href="product-detail.aspx">
                                    <img src="assets/img/products/products-lists/pro8.webp" alt="product">
                                    <img class="hover-image" src="assets/img/products/products-lists/pro8-hover.webp" alt="product">
                                </a>

                            </div>
                            <div class="product-content">
                                <div class="product-category-action">
                                    <div class="product-category">
                                        <a href="#">Abstract painting</a>
                                    </div>
                                    <div class="product-action">
                                        <a href="#" class="action" data-tooltip="tooltip" data-placement="top" title="Add to Cart"><i class="fa fa-shopping-cart"></i></a>
                                    </div>
                                </div>
                                <h4 class="product-title"><a href="product-detail.aspx">Seven running horses wall painting in water</a></h4>
                                <div class="star-rating" data-rating="5.0">
                                    <div class="rating-counter">(70 reviews)</div>
                                    <span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span><span class="icofont-star"></span>
                                </div>
                                <div class="product-price">
                                    <span class="old-price">₹8000</span>
                                    <span class="sale-price">₹7000</span>
                                </div>
                            </div>
                        </div>
                        <!-- Single-Product End -->
                    </div>
                </div>--%>
            </div>
        </div>



    </section>


    <section class="home-bg section">
        <div class="container">
            <div class="row align-items-center">
                <div class="col-lg-5">
                    <div class="baner-textsec">
                        <h3 class="fw-bold">Our latest collections of Original Artworks & Paintings</h3>
                        <p>
                            At vero eos et accusamus et iusto odio dignissimos ducimus qui blanditiis praesentium voluptatum deleniti atque corrupti quos dolores et quas molestias excepturi sint occaecati cupiditate non provident.
                        </p>
                        <a class="slider-btn" href="/shop/all">Explore More<span class="material-icons">arrow_right_alt</span></a>
                    </div>
                </div>
                <div class="col-lg-7">

                    <img src="assets/img/banner4.png" alt="Alternate Text" class="img-fluid mmt-5" />
                </div>
            </div>
        </div>

    </section>

    <section class="blogs-sec ptb-50 section">
        <div class="container">
            <div class="row">
                <div class="col-lg-12 text-center">
                    <div class="section-title line-1">
                        <h2 class="title"><span class="head">Latest blogs
                        </span></h2>
                    </div>
                </div>
            </div>
            <div class="row">
                <%=strBlog %>
                <%--<div class="col-lg-4 col-md-6">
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
                </div>--%>
                <%--<div class="col-lg-4 col-md-6">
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
                </div>--%>
                <%--<div class="col-lg-4 col-md-6">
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

