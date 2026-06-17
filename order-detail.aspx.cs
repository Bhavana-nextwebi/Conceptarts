using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class order_detail : System.Web.UI.Page
{

    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserOrders = "", strSubTotal = "", strDelivery = "", strFinal = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        BindOrderDetails();
    }
    public void BindOrderDetails()
    {
        try
        {
            List<OrderItems> report = Reports.GetOrderItemsDetails(con, Request.QueryString["o"]);
            if (report.Count > 0)
            {
                decimal fPrice = 0;
                for (int i = 0; i < report.Count; i++)
                {
                    decimal price = 0, qty = 0;
                    decimal.TryParse(report[i].Quantity, out qty);
                    decimal.TryParse(report[i].Price, out price);
                    fPrice += (qty * price);
                    strUserOrders += @"<tr style='border: 2px solid #d8d2d2;'>
                                          <td><a href='/" + report[i].CategoryUrl + @"/" + report[i].ProductUrl + @"' target='_blank'>" + report[i].ProductName + @"</a></td>
                                            <td style='text-align:center;'>₹" + report[i].Price + @"</td>
                                            <td style='text-align:center;'>" + report[i].Quantity + @"</td>
                                            <td style='text-align:center;'>₹" + (qty * price).ToString(".##") + @"</td>
                                        </tr>";
                }
            }
            else
            {
                Response.Redirect("/orders");
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindOrderDetails", ex.Message);
        }
    }

}