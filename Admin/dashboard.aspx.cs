using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;

public partial class Admin_dashboard : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strTotalSales = "", strTotalProduct = "", strContact = "", strTotalOrder = "", strTotalCustomer = "", strOrders = "", strReviews = "", strBlogs = "", strEmails = "";
    public string strDemo = "", strQEnroll = "", strTrainer = "", strLeadTimeline = "", strMonthEnquiry = "", strToday = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            strTotalSales = DashBoard.GetTotalSales(con).ToString(".##");
            strTotalProduct = DashBoard.GetProductCount(con).ToString();
            strTotalOrder = DashBoard.GetOrderCount(con).ToString();
            strTotalCustomer = DashBoard.GetCustomerCount(con).ToString();
            strBlogs = DashBoard.NoOfBlogs(con).ToString();
            strContact = DashBoard.ContactUs(con).ToString();
            BindTop10();
            //strDemo = DashBoard.DemoRequest(con).ToString();
            //strQEnroll = DashBoard.QuickEnroll(con).ToString();
            //strMonthEnquiry = DashBoard.ContactUs(con).ToString();
            //strToday = DashBoard.TodaysRequest(con, TimeStamps.UTCTime().ToString("dd/MMM/yyyy")).ToString();
            //strMonthEnquiry = DashBoard.MonthRequest(con, TimeStamps.UTCTime().ToString("MM"), TimeStamps.UTCTime().ToString("yyyy")).ToString();
            //strLeadTimeline = TimeStamps.UTCTime().AddMonths(-1).AddDays(1).ToString("dd MMMM yyyy") + " - " + TimeStamps.UTCTime().ToString("dd MMMM yyyy");
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Page_Load", ex.Message);
        }
    }

    public void BindTop10()
    {
        try
        {
            strOrders = "";
            List<Orders> orders = DashBoard.GetLast10Orders(con);
            int i = 0;
            foreach (Orders ord in orders)
            {
                string oStatus = "";
                switch (ord.OrderStatus)
                {
                    case "Initiated":
                        oStatus = "<span class='shadow badge outline-badge-warning'>" + ord.OrderStatus + "</span>";
                        break;
                    case "In-Process":
                        oStatus = "<span class='shadow badge outline-badge-info shadow'>" + ord.OrderStatus + "</span>";
                        break;
                    case "Cancelled":
                        oStatus = "<span class='shadow badge outline-badge-danger'>" + ord.OrderStatus + "</span>";
                        break;
                    case "Dispatched":
                        oStatus = "<span class='shadow badge outline-badge-primary'>" + ord.OrderStatus + "</span>";
                        break;
                    case "Delivered":
                        oStatus = "<span class='shadow badge outline-badge-success'>" + ord.OrderStatus + "</span>";
                        break;
                }
                string pStatus = "";
                switch (ord.PaymentStatus)
                {
                    case "Initiated":
                        pStatus = "<span class='shadow badge badge-warning'>" + ord.PaymentStatus + "</span>";
                        break;
                    case "Paid":
                        pStatus = "<span class='shadow badge badge-success'>" + ord.PaymentStatus + "</span>";
                        break;   
                    case "Not Paid":
                        pStatus = "<span class='shadow badge badge-primary'>" + ord.PaymentStatus + "</span>";
                        break;
                    case "Failed":
                        pStatus = "<span class='shadow badge badge-danger'>" + ord.PaymentStatus + "</span>";
                        break;

                }
                string shp = ord.ShippingPrice == "" ? "0" : ord.ShippingPrice;
                string dis = ord.Discount == "" ? "0" : ord.Discount;
                strOrders += @"<tr>
                                 <td>" + (i + 1) + @"</td>
                                 <td><a class='shadow-none badge outline-badge-primary' target='_blank' href='/receipt.aspx?o=" + ord.OrderGuid + @"'>" + ord.OrderId + @"</a></td>
                                 <td>" + ord.UserName + @"</td> 
                                 <td>" + ord.EmailId + @"</td>
                                 <td>" + ord.Contact + @"</td> 
                                 <td>₹" + ord.SubTotal + @"</td> 
                                 <td>₹" + shp + @"</td>
                                 <td>₹" + dis + @"</td>
                                 <td>₹" + ord.Tax + @"</td>
                                 <td>₹" + ord.TotalPrice + @"</td>
                                <td>" + oStatus + @"</td>
                                <td>" + pStatus + @"</td>
                                <td>" + ord.PaymentId + @"</td>
                                <td>" + ord.OrderOn.ToString("dd/MMM/yyyy hh:mm tt") + @"</td>
                              </tr>";
                i++;

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop10", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static MonthlyChart DashBoardD()
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        MonthlyChart slp = DashBoard.GetMonthlyValue(conGV);
        return slp;
    }
}