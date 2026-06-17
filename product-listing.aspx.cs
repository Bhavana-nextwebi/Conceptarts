using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class product_listing : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductType, CategoryName, strCatName, StrCat, strProductsList, StrCatName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        strProductType = Convert.ToString(RouteData.Values["PTypeURL"]);
        strProductType = CommonModel.urlval(strProductType);
        Getcatname(strProductType);

        //bindProducts();
        bindProductsList();
    }
    private void Getcatname(string strProductType)
    {
        try
        {
            StrCatName = "";
            List<Category> cat = Category.GetCategory(con, strProductType).ToList();
            if (cat.Count > 0)
            {
                StrCatName = cat[0].CategoryName;
            }
            else
            {
                StrCatName = "All Products";

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Getcatname", ex.Message);

        }
    }
    private void bindProductsList()
    {
        try
        {
            int a = 0;
            List<Category> list = Category.GetAllCategory(con);
            foreach (Category am in list)
            {
                StrCat += "<li data-val='" + am.CategoryName + @"' class='clschk'>" +
                    "        <input type='checkbox' data-id ='" + am.CategoryName + "'>" +
                    "         <label>" + am.CategoryName + @"</label>" +
                    "     </li>";
                a++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindProductsList", ex.Message);
        }

    }

    //private void bindProducts()
    //{
    //    try
    //    {

    //        var products = ProductDetails.GetAllProducts(con).Where(x => x.Category.ToLower() == strProductType.ToLower()).ToList();
    //        strCatName = products[0].Category;
    //        for (int i = 0; i < products.Count; i++)
    //        {
    //            string url = CommonModel.seourl(products[i].ProductUrl).ToLower();
    //            strProductsList += "<div class='col-lg-4 col-sm-6'>" + " <div class='single-product'>" +
    //                "                                <div class='product-image'>" +
    //                "                                    <a href='/" + strProductType.ToLower().Replace(" ", "-") + @"/" + url + @"'>" +
    //                "                                        <img src='/" + products[i].ProductImage + @"' alt='product'>" +
    //                "                                        <img class='hover-image' src='/" + products[i].ProductHoverImage + @"' alt='product'>" +
    //                "                                    </a>" +
    //                "                                    <span class='product-label percentage'>-10%</span>" +
    //                "                                </div>" +
    //                "                                <div class='product-content'>" +
    //                "                                    <div class='product-category-action'>" +
    //                "                                        <div class='product-category'>" +
    //                "                                            <a href='#'>" + products[i].ProductTag + @"</a>" +
    //                "                                        </div>" +
    //                "                                        <div class='product-action'>" +
    //                "                                            <a href='#' class='action' data-tooltip='tooltip' data-placement='top' title='Add to Cart'><i class='fa fa-shopping-cart'></i></a>" +
    //                "                                        </div>" +
    //                "                                    </div>" +
    //                "                                    <h4 class='product-title'><a href='/" + strProductType.ToLower().Replace(" ", "-") + @"/" + url + @"'>" + products[i].ProductName + @"</a></h4>" +
    //                "                                    <div class='star-rating' data-rating='5.0'>" +
    //                "                                        <div class='rating-counter'>(23 reviews)</div>" +
    //                "                                        <span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span><span class='icofont-star'></span>" +
    //                "                                    </div>" +
    //                "                                    <div class='product-price'>" +
    //                "                                        <span class='old-price'>₹" + products[i].ProductActualPrice + @"</span>" +
    //                "                                        <span class='sale-price'>₹" + products[i].ProductDiscountPrice + @"</span>" +
    //                "                                    </div>" +
    //                "                                </div>" +
    //                "                            </div>" +
    //                "                            </div>";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindProducts", ex.Message);
    //    }
    //}
}