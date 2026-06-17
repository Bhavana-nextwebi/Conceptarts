using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class cod_payment_status : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    public string payStatus = "", token = "", orderGuid = "", CODOrderGuid = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        CODOrderGuid = Request.QueryString["order"];
        try
        {
            Orders CODOrder = new Orders();
            if (CODOrderGuid != "")
            {
                string rId1 = UserCheckout.GetRMax(con);
                string Oid1 = UserCheckout.GetOrderId(con, CODOrderGuid);
                CODOrder.OrderGuid = CODOrderGuid;
                CODOrder.PaymentStatus = "COD";
                CODOrder.OrderStatus = "In-Process";
                CODOrder.PaymentId = "COD";
                CODOrder.hostedCheckoutId = "";
                CODOrder.RMax = rId1;
                CODOrder.ReceiptNo = "CAORDPR" + rId1;
                CODOrder.ShippingPrice = "0";
                int x = UserCheckout.UpdateUserOrder(con, CODOrder);
                if (x > 0)
                {
                    //int createOrder = ShipRocket.CreatShipRocketOrder(con, "cod", CODOrderGuid);
                    var uid = HttpContext.Current.Request.Cookies["ca_i"] != null ? HttpContext.Current.Request.Cookies["ca_i"].Value : HttpContext.Current.Request.Cookies["ca_v"].Value;
                    CartDetails.RemoveAllItemsFromCart(con, uid);
                    var mob = UserCheckout.GetUserDeliveryAddressByOrderGuid(con, CODOrderGuid);
                    UserCheckout.SendToUser(con, CODOrderGuid);
                    Response.Redirect("pay-success.aspx?o=" + Oid1);
                }
            }
        }
        catch (Exception ex)
        {

            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Cod-Payment-Status", ex.Message);
        }

    }
}