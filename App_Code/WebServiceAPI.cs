using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

/// <summary>
/// Summary description for WebServiceAPI
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class WebServiceAPI : System.Web.Services.WebService
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public WebServiceAPI()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public List<CartDetails> GetUserCart()
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            newCart = CartDetails.GetAllCartDetails(conGV);
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserCart", ex.Message);
        }
        return newCart;
    }
    //public string GetUserCart()
    //{
    //    string ret = "";
    //    try
    //    {
    //        ret = CartDetails.GetCartQunatity(conGV);
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCartQuantity", ex.Message);
    //    }
    //    return ret;
    //}
    [WebMethod]
    public List<CartDetails> UpdateCart(string id, string qty)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            CartDetails details = new CartDetails();
            details.ProductId = Convert.ToInt32(id);
            details.Qty = Convert.ToInt32(qty);
            details.AddedOn = CommonModel.UTCTime();
            details.AddedIp = CommonModel.IPAddress();
            CartDetails.UpdateCart(conGV, details);
            newCart = CartDetails.GetAllCartDetails(conGV);
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCart", ex.Message);
        }

        return newCart;
    }

    [WebMethod]
    public List<CartDetails> AddToCart(string id, string qty)
    {
        List<CartDetails> cart = new List<CartDetails>();
        try
        {
            cart = CartDetails.GetAllCartDetails(conGV);
            string tp = "Save";
            for (int i = 0; i < cart.Count; i++)
            {
                var crt = cart[i];
                if (crt != null)
                {
                    if (crt.ProductId == Convert.ToInt32(id))
                    {
                        CartDetails details = new CartDetails();
                        details.ProductId = crt.ProductId;
                        details.Qty = Convert.ToInt32(qty) + crt.Qty;
                        details.AddedOn = CommonModel.UTCTime();
                        details.AddedIp = CommonModel.IPAddress();
                        CartDetails.UpdateCart(conGV, details);
                        tp = "Update";
                    }
                }
            }

            if (tp == "Save")
            {
                bool isUser = HttpContext.Current.Request.Cookies["ca_i"] == null ? false : true;
                string uid = HttpContext.Current.Request.Cookies["ca_i"] != null ? HttpContext.Current.Request.Cookies["ca_i"].Value : HttpContext.Current.Request.Cookies["ca_v"].Value;
                CartInputs ci = new CartInputs();
                ci.id = id;
                //ci.p_id = p_id;
                ci.qty = Convert.ToInt32(qty);
                ci.isUser = isUser;
                ci.uguid = uid;
                int x = CartDetails.SaveCart(conGV, ci);
            }
            cart = CartDetails.GetCartDetails(conGV, id);
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
        }

        return cart;
    }

    [WebMethod]
    public List<ProductDetails> GetProductDetails(string Sort, string Price, string Category, string typ, int Pno)
    {
        List<ProductDetails> Prop = new List<ProductDetails>();
        try
        {
            ProductListFilter filter = new ProductListFilter();
            filter.Sort = Sort;
            filter.Price = Price;
            filter.MinPrice = Price != null ? Price != "" ? Price.Trim().Split('-')[0] : "0" : "0";
            filter.MaxPrice = Price != null ? Price != "" ? Price.Trim().Split('-').Length > 1 ? Price.Trim().Split('-')[1] : "1000000" : "1000000" : "1000000";
            filter.category = Category;
            filter.categoryurl = Convert.ToString(CommonModel.urlval(typ.ToLower()));
            filter.pno = Pno;

            //filter.pno = pno == "" ? 1 : Convert.ToInt32(pno);
            Prop = ProductDetails.GetAllProductsListed(conGV, filter).ToList();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductList", ex.Message);
        }

        return Prop;
    }

    [WebMethod]
    public List<CartDetails> RemoveCart(string id)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            CartDetails.DeleteCart(conGV, id);
            newCart = CartDetails.GetAllCartDetails(conGV);
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveCart", ex.Message);
        }

        return newCart;
    }
}
