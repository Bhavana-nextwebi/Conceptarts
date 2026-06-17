using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string BestSellingProducts, strBlog, strCategory, top8Product = ""
; protected void Page_Load(object sender, EventArgs e)
    {
        bestSellingProducts();
        top8Products();
        bindBlog();
        bindCategory();
    }
    private void bindCategory()
    {
        try
        {
            strCategory = "";
            var cat = Category.GetAllCategory(con).Take(3).ToList();
            for (int i = 0; i < cat.Count; i++)
            {
                string url = "/Shop/" + CommonModel.seourl(cat[i].CategoryUrl.ToLower());
                strCategory += "<div class='col-lg-4'>" +
                    "                    <div class='banner-item'>" +
                    "                        <div class='imgsec'>" +
                    "                            <a href='" + url + @"'>" +
                    "                                <img src='" + cat[i].ImageUrl + @"' alt='" + cat[i].CategoryName + @"'>" +
                    "                            </a>" +
                    "                        </div>" +
                    "                        <div class='textsec text-center'>" +
                    "                            <h3>" + cat[i].CategoryName + @"</h3>" +
                    "                            <a class='slider-btn slider-brd-btn' href='" + url + @"'>Shop Now<span class='material-icons'>arrow_right_alt</span></a>" +
                    "                        </div>" +
                    "                    </div>" +
                    "                </div>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindCategory", ex.Message);
        }
    }
    private void top8Products()
    {
        try
        {
            top8Product = "";
            var product = ProductDetails.GetAllProducts(con).Take(8).OrderByDescending(x => x.UpdatedOn).ToList();
            for (int i = 0; i < product.Count; i++)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(Convert.ToString(product[i].ProductActualPrice), out act);
                decimal.TryParse(Convert.ToString(product[i].ProductDiscountPrice), out dis);
                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price'>₹" + act.ToString("#,##,#0.00") + "</span>";
                    taggg = "<span class='product-label percentage'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='product-label'>New</span>";
                }
                var cartButton = product[i].InStock == "Yes" ? "<a href='javascript:void(0)' class='action btnToCart' data-tooltip='tooltip' data-placement='top' title='Add to Cart' data-id='" + product[i].Id + "'><i class='fa fa-shopping-cart'></i></a>" : "<a href='javascript:void(0)' class='action outstock' data-tooltip='tooltip' data-placement='top' title='Out of stock' data-id='" + product[i].Id + "'><i class='fa fa-shopping-cart'></i></a>";
                string url = CommonModel.seourl(Convert.ToString(product[i].ProductUrl).ToLower());
                string url1 = CommonModel.seourl(Convert.ToString(product[i].Category).ToLower());
                top8Product += "<div class='col-lg-3 col-sm-6''>" +
                    "                               <div class='swiper-slide'>" +
                    "                                    <div class='single-product'>" +
                    "                                        <div class='product-image'>" +
                    "                                            <a href='/" + url1 + @"/" + url + @"'>" +
                    "                                                <img src='" + product[i].ProductImage + @"' alt='product'>" +
                    "                                                <img class='hover-image' src='" + product[i].ProductHoverImage + @"' alt='product'>" +
                    "                                            </a>" +
                                                             taggg +
                    "                                        </div>" +
                    "                                        <div class='product-content'>" +
                    "                                            <div class='product-category-action'>" +
                    "                                                <div class='product-category'>" +
                    "                                                    <a href='javascript:void(0)'>" + product[i].ProductTag + @"</a>" +
                    "                                                </div>" +
                    "                                                <div class='product-action'>" +
                                                                       cartButton +
                    "                                                </div> " +
                    "                                           </div>" +
                    "                                            <h4 class='product-title'><a href='/" + url1 + @"/" + url + @"'>" + product[i].ProductName + @"</a></h4>" +
                    "                                            <div class='product-price'>" +
                                                                   disPrice +
                    "                                                 <span class='sale-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>" +
                    "                                            </div>" +
                    "                                        </div>" +
                    "                                    </div>" +
                    "                                    </div>" +
                    "                                </div>";
            }


        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "top8Products", ex.Message);

        }
    }
    private void bestSellingProducts()
    {
        try
        {
            BestSellingProducts = "";

            var product = ProductDetails.GetAllTopSellerProducts(con).Take(8).ToList();
            for (int i = 0; i < product.Count; i++)
            {
                decimal act = 0;
                decimal dis = 0;
                decimal.TryParse(Convert.ToString(product[i].ProductActualPrice), out act);
                decimal.TryParse(Convert.ToString(product[i].ProductDiscountPrice), out dis);
                string taggg = "", disPrice = "";

                decimal per = Math.Round(Convert.ToDecimal(100) - (Convert.ToDecimal(dis) / (Convert.ToDecimal(act) / Convert.ToDecimal(100))));
                if (per > 0)
                {
                    disPrice = "<span class='old-price'>₹" + act.ToString("#,##,#0.00") + "</span>";
                    taggg = "<span class='product-label percentage'>-" + per + "%</span>";
                }
                else
                {
                    taggg = "<span class='product-label'>New</span>";
                }
                var cartButton = product[i].InStock == "Yes" ? "<a href='javascript:void(0)' class='action btnToCart' data-tooltip='tooltip' data-placement='top' title='Add to Cart' data-id='" + product[i].Id + "'><i class='fa fa-shopping-cart'></i></a>" : "<a href='javascript:void(0)' class='action outstock' data-tooltip='tooltip' data-placement='top' title='Out of stock' data-id='" + product[i].Id + "'><i class='fa fa-shopping-cart'></i></a>";
                string url = CommonModel.seourl(Convert.ToString(product[i].ProductUrl).ToLower());
                string url1 = CommonModel.seourl(Convert.ToString(product[i].Category).ToLower());
                BestSellingProducts += "<div class='swiper-slide'>" +
                    "                                    <div class='single-product'>" +
                    "                                        <div class='product-image'>" +
                    "                                            <a href='/" + url1 + @"/" + url + @"'>" +
                    "                                                <img src='" + product[i].ProductImage + @"' alt='product'>" +
                    "                                                <img class='hover-image' src='" + product[i].ProductHoverImage + @"' alt='product'>" +
                    "                                            </a>" +
                                                             taggg +
                    "                                        </div>" +
                    "                                        <div class='product-content'>" +
                    "                                            <div class='product-category-action'>" +
                    "                                                <div class='product-category'>" +
                    "                                                    <a href='javascript:void(0)'>" + product[i].ProductTag + @"</a>" +
                    "                                                </div>" +
                    "                                                <div class='product-action'>" +
                                                                       cartButton +
                    "                                                </div> " +
                    "                                           </div>" +
                    "                                            <h4 class='product-title'><a href='/" + url1 + @"/" + url + @"'>" + product[i].ProductName + @"</a></h4>" +
                    "                                            <div class='product-price'>" +
                                                                   disPrice +
                    "                                                 <span class='sale-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>" +
                    "                                            </div>" +
                    "                                        </div>" +
                    "                                    </div>" +
                    "                                </div>";
            }

        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bestSellingProducts", ex.Message);
        }
    }
    private void bindBlog()
    {
        try
        {
            strBlog = "";
            var blog = Blogs.GetAllBlogs(con).Take(3).ToList(); ;

            for (int i = 0; i <= blog.Count; i++)
            {
                string url = "/blog/" + CommonModel.seourl(blog[i].Url.ToLower());

                strBlog += " <div class='col-lg-4 col-md-6'>" +
                    "                      <div class='single-blog'>" +
                    "                        <div class='blog-image'>" +
                    "                            <a href='" + url + @"'>" +
                    "                                <img src='" + blog[i].ImageUrl + @"' alt='Blog'>" +
                    "                            </a>" +
                    "                        </div>" +
                    "                        <div class='blog-content'>" +
                    "                            <div class='blog-meta'>" +
                    "                                <a href='javascript:void(0)'>" + blog[i].PostedBy + @"</a>" +
                    "                                <span>" + Convert.ToDateTime(blog[i].PostedOn).ToString("dd MMM, yyyy") + @"</span>" +
                    "                            </div>" +
                    "                            <h4 class='title'><a href='" + url + @"'>" + blog[i].Title + @".</a></h4>" +
                    "                        </div>" +
                    "                    </div>" +
                    "                    </div>";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindBlog", ex.Message);
        }
    }
}