using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class product_detail : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductType, StrCatUrl, Diaplay, strRat, strTop5Products, strRatingData, strTtlReviews, strSubmittedRevies, strMrp, strSize, strShape, strAddCart, strInfoDesc, strStock, StrPropId, StrCatName, strDesc, strcatType, StrProGallery, strProductSukCode, strDiscountPrice, strProductName = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        strProductType = Convert.ToString(RouteData.Values["PURL"]);
        strcatType = Convert.ToString(RouteData.Values["productType"]);
        strcatType = CommonModel.urlval(strcatType);

        bindProductDetail();
        if (!IsPostBack)
        {
            txtpid.Text = StrPropId;
        }
    }
    private void bindProductDetail()
    {
        try
        {
            var pDetail = ProductDetails.GetProductDetailsByUrl(con, strProductType, strcatType).ToList();
            if (pDetail.Count > 0)
            {
                bindRelatedProducts(pDetail[0].RelatedProducts.Replace('|', ','));

                //StrPropId = Convert.ToString(pDetail[0].Id);
                StrCatName = Convert.ToString(pDetail[0].Category);
                StrCatUrl = CommonModel.seourl(StrCatName);
                StrPropId = Convert.ToString(pDetail[0].Id);
                strProductName = pDetail[0].ProductName;
                strMrp = pDetail[0].ProductActualPrice;
                strDiscountPrice = pDetail[0].ProductDiscountPrice;
                strSize = pDetail[0].ProductSize;
                strShape = pDetail[0].ProductShape;
                strProductSukCode = pDetail[0].SKUCode;
                strDesc = pDetail[0].FullDesc;
                strInfoDesc = pDetail[0].InformationlDesc;
                strStock = pDetail[0].InStock == "Yes" ? "<span class='value stock'>In Stock</span>" : "<span class='value outofstock'>Out Of Stock</span>";
                strAddCart = pDetail[0].InStock == "Yes" ? "<div class='product-cart-favourate'>" +
                    "                                        <div class='product-cart'>" +
                    "                                            <a class='slider-btn slider-brd-btn btnAddToCartP' href='javascript:void(0)' data-id='" + pDetail[0].Id + "'>Add to Cart</a>" +
                    "                                        </div>" +
                    "                                        <div class='product-favourate'>" +
                    "                                            <a class='slider-btn btnAddToCartP' href='javascript:void(0)' data-id='" + pDetail[0].Id + "'>Buy Now</a>" +
                    "                                        </div>" +
                    "                                    </div>" : "";

                #region Review Code

                var ratingloop = ""; double avg = 0;
                double rtcnt = pDetail[0].productrvs.Count;
                double str1 = pDetail[0].productrvs.Where(s => s.Rating == "1").ToList().Count;
                double str2 = pDetail[0].productrvs.Where(s => s.Rating == "2").ToList().Count;
                double str3 = pDetail[0].productrvs.Where(s => s.Rating == "3").ToList().Count;
                double str4 = pDetail[0].productrvs.Where(s => s.Rating == "4").ToList().Count;
                double str5 = pDetail[0].productrvs.Where(s => s.Rating == "5").ToList().Count;
                double R = str1 + str2 + str3 + str4 + str5;
                avg = pDetail[0].productrvs.Count > 0 ? pDetail[0].productrvs.Average(x => Convert.ToDouble(x.Rating)) : 0;
                int avg2 = (int)Math.Round(avg);
                switch (avg2)
                {
                    case 1:
                        ratingloop += "<div class='star' style='width: 20%;'></div>";
                        break;
                    case 2:
                        ratingloop += "<div class='star' style='width: 40%;'></div>";
                        break;
                    case 3:
                        ratingloop += "<div class='star' style='width: 60%;'></div>";
                        break;
                    case 4:
                        ratingloop += "<div class='star' style='width: 80%;'></div>";
                        break;
                    case 5:
                        ratingloop += "<div class='star' style='width: 100%;'></div>";
                        break;

                }
                if (avg2 == 0)
                {
                    ratingloop += "<div class='star' style='width: 0%;'></div>";
                }
                strTtlReviews = Convert.ToString(rtcnt);
                strRatingData = ratingloop;


                if (pDetail[0].productrvs.Count > 0)
                {
                    foreach (ProductReviews r in pDetail[0].productrvs)
                    {

                        strSubmittedRevies += @"<li>
                                                  <div class='single-comment'>

                                                    <div class='comment-content'>
                                                      <div class='comment-name-date'>
                                                        <h5 class='name'>" + r.UserName + @"</h5>
                                                        <span class='date'>" + r.AddedOn.ToString("dd MMM, yyy") + @"</span>
                                                      </div>
                                                      <div class='comment-rating'>
                                                        <div class='rating-star' style='width: " + (Convert.ToInt32(r.Rating) * 20) + @"%;'></div>
                                                      </div>
                                                      <p>" + r.Message + @"</p>
                                                    </div>
                                                  </div>
                                                </li>";
                    }
                }

                #endregion

            }
            List<ProductGallery> PropGal = ProductGallery.GetProductGallery(con, StrPropId);
            if (PropGal.Count > 0)
            {
                for (int i = 0; i < PropGal.Count; i++)
                {
                    StrProGallery += "<div class='swiper-slide'>  <img src = '/" + PropGal[i].Images + @"' alt = '' > </div > ";
                }
            }
            else
            {
                StrProGallery += "<div class='swiper-slide'>  <img src = '/" + pDetail[0].ProductImage + @"' alt = '' > </div > ";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindProductDetail", ex.Message);
        }
    }
    private void bindRelatedProducts(string ids)
    {
        try
        {
            strTop5Products = "";
            var raing = strRatingData;
            DataTable products = ProductDetails.GetAllrelatedProducts(con, ids);
            //strCatName = products[0].Category;
            if (products.Rows.Count > 0)
            {
                for (int i = 0; i < products.Rows.Count; i++)
                {
                    decimal act = 0;
                    decimal dis = 0;
                    decimal.TryParse(Convert.ToString(products.Rows[i]["MRP"]), out act);
                    decimal.TryParse(Convert.ToString(products.Rows[i]["DiscountPrice"]), out dis);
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
                    string url = CommonModel.seourl(Convert.ToString(products.Rows[i]["ProductUrl"])).ToLower();

                    strTop5Products += "<div class='swiper-slide'>" +
                        "                                <div class='single-product'>" +
                        "                                    <div class='product-image'>" +
                        "                                        <a href='/" + CommonModel.seourl(strcatType) + "/" + url + "'>" +
                        "                                            <img src='/" + products.Rows[i]["ProductImage"] + @"' alt='product'>" +
                        "                                            <img class='hover-image' src='/" + products.Rows[i]["ProductHoverImage"] + @"' alt='product'>" +
                        "                                        </a>" +
                                                                        taggg +
                        "                                    </div>" +
                        "                                    <div class='product-content'>" +
                        "                                        <div class='product-category-action'>" +
                        "                                            <div class='product-category'>" +
                        "                                                <a href='javascript:void(0)'>" + products.Rows[i]["ProductTags"] + @"</a>" +
                        "                                            </div>" +
                        "                                            <div class='product-action'>" +
                        "                                                <a href='javascript:void(0)' class='action btnToCart' data-tooltip='tooltip' data-placement='top' title='Add to Cart' data-id='" + products.Rows[i]["id"] + "'><i class='fa fa-shopping-cart'></i></a>" +
                        "                                            </div>" +
                        "                                        </div>" +
                        "                                        <h4 class='product-title'><a href='/" + CommonModel.seourl(strcatType) + "/" + url + "'>" + products.Rows[i]["ProductName"] + @"</a></h4>" +
                        "                                        <div class='product-price'>" + disPrice +
                        "                                            <span class='sale-price'>₹" + dis.ToString("#,##,#0.00") + @"</span>" +
                        "                                        </div>" +
                        "                                    </div>" +
                        "                                </div>" +
                        "                            </div>";
                }

            }
            else
            {
                Diaplay = "style='Display:none'";
            }

        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "bindProducts", ex.Message);
        }
    }
    protected void submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                if (Request.Cookies["ca_i"] != null)
                {
                    ProductReviews addRatings = new ProductReviews();
                    addRatings.ProductId = txtpid.Text.ToString();
                    addRatings.UserName = txtName.Text;
                    addRatings.EmailId = txtEmail.Text;
                    addRatings.Message = txtMessage.Text;
                    addRatings.Rating = Rating.Value;
                    addRatings.AddedOn = TimeStamps.UTCTime();
                    addRatings.AddedIp = CommonModel.IPAddress();
                    addRatings.AddedBy = HttpContext.Current.Request.Cookies["ca_i"].Value;
                    addRatings.Status = "Active";
                    int exec = ProductReviews.InsertProductReviews(con, addRatings);
                    if (exec > 0)
                    {
                        //GetProductDetailsByCategory();
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Thank You, For Your ratings...!');", true);
                        lblStatus.Text = "Thank You, For Your ratings...!";
                        lblStatus.Attributes.Add("class", "alert alert-success");
                        txtName.Text = txtEmail.Text = txtMessage.Text = "";
                    }
                }
                else
                {
                    Response.Redirect("/login");
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(Request.Url.PathAndQuery, "btnRate_Click", ex.Message);
        }

    }
}