using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class DashBoard
{
    #region DashBoard Mehtods
    public static List<UserBillingAddress> GetBillingAddress(SqlConnection conGV, string oGuid)
    {
        List<UserBillingAddress> address = new List<UserBillingAddress>();
        try
        {
            string query = " Select * from UserBillingAddress Where OrderGuid = @OrderGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                address = (from DataRow dr in dt.Rows
                           select new UserBillingAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               Block = Convert.ToString(dr["Block"]),
                               Landmark = Convert.ToString(dr["Landmark"]),
                               Address1 = Convert.ToString(dr["Address1"]),
                               Address2 = Convert.ToString(dr["Address2"]),
                               City = Convert.ToString(dr["City"]),
                               Country = Convert.ToString(dr["Country"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Mobile = Convert.ToString(dr["Mobile"]),
                               OrderGuid = Convert.ToString(dr["OrderGuid"]),
                               State = Convert.ToString(dr["State"]),
                               CustomerGSTN = Convert.ToString(dr["CustomerGSTN"]),
                               Zip = Convert.ToString(dr["Zip"]),
                           }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBillingAddress", ex.Message);
        }
        return address;
    }

    public static List<UserDeliveryAddress> GetDeliveryAddress(SqlConnection conGV, string oGuid)
    {
        List<UserDeliveryAddress> address = new List<UserDeliveryAddress>();
        try
        {
            string query = " Select * from UserDeliveryAddress Where OrderGuid = @OrderGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                address = (from DataRow dr in dt.Rows
                           select new UserDeliveryAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               Email = Convert.ToString(dr["Email"]),
                               Block = Convert.ToString(dr["Block"]),
                               Apartment = Convert.ToString(dr["Apartment"]),
                               Address1 = Convert.ToString(dr["Address1"]),
                               Address2 = Convert.ToString(dr["Address2"]),
                               State = Convert.ToString(dr["State"]),
                               City = Convert.ToString(dr["City"]),
                               Country = Convert.ToString(dr["Country"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Mobile = Convert.ToString(dr["Mobile"]),
                               OrderGuid = Convert.ToString(dr["OrderGuid"]),
                               Zip = Convert.ToString(dr["Zip"]),
                               Landmark = Convert.ToString(dr["Landmark"])
                           }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetDeliveryAddress", ex.Message);
        }
        return address;
    }

    public static decimal GetTotalSales(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = "Select Sum(try_convert(decimal, TotalPrice)) as TotalPrice from Orders Where OrderStatus!='Cancelled' and OrderStatus!='Deleted' and OrderStatus!='Initiated'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["TotalPrice"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }

    public static int GetProductCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from ProductDetails Where  Status!= 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductCount", ex.Message);
        }
        return x;
    }

    public static int GetOrderCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from Orders Where  OrderStatus!= 'Initiated'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderCount", ex.Message);
        }
        return x;
    }

    public static int GetCustomerCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from Customers Where Status!= 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCustomerCount", ex.Message);
        }
        return x;
    }

    public static decimal NoOfBlogs(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) cntB from Blogs Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }

    public static decimal ContactUs(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = "Select Count(Id) as cntB from ContactUs";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ContactUs", ex.Message);
        }
        return x;
    }

    public static List<Orders> GetLast10Orders(SqlConnection conGV)
    {
        List<Orders> orders = new List<Orders>();
        try
        {
            string query = "Select top 10 o.*, " +
               " b.FirstName+' '+b.LastName name1, b.EmailId email1, b.Mobile Mobile1, b.Address1  Address11, b.Address2 Address21, b.City City1, b.Country Country1, b.Zip Zip1, b.State state1,b.Landmark landmark1," +
               " d.FirstName+' '+d.LastName name2, d.Email email2,d.Mobile Mobile2,d.Address1 as Address12, d.Address2 as Address22, d.City City2, d.Country Country2, d.Zip as Zip2,d.State state2,d.Landmark landmark2,d.Block,d.Apartment" +
               "  from Orders o inner join UserBillingAddress b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress d on d.OrderGuid = o.OrderGuid Where (o.Status != 'Deleted' or o.Status is  null) order by o.id desc";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new Orders()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              OrderOn = Convert.ToDateTime(Convert.ToString(dr["OrderOn"])),
                              LastUpdatedOn = Convert.ToString(dr["LastUpdatedOn"]) == "" ? Convert.ToDateTime(Convert.ToString(dr["OrderOn"])) : Convert.ToDateTime(Convert.ToString(dr["LastUpdatedOn"])),
                              OrderedIp = Convert.ToString(dr["OrderedIp"]),
                              OrderGuid = Convert.ToString(dr["OrderGuid"]),
                              OrderId = Convert.ToString(dr["OrderId"]),
                              OrderMax = Convert.ToString(dr["OrderMax"]),
                              OrderStatus = Convert.ToString(dr["OrderStatus"]),
                              PaymentId = Convert.ToString(dr["PaymentId"]),
                              PaymentMode = Convert.ToString(dr["PaymentMode"]),
                              PaymentStatus = Convert.ToString(dr["PaymentStatus"]),
                              PromoCode = Convert.ToString(dr["PromoCode"]),
                              ReceiptNo = Convert.ToString(dr["ReceiptNo"]),
                              RMax = Convert.ToString(dr["RMax"]),
                              ShippingPrice = Convert.ToString(dr["ShippingPrice"]),
                              ShippingType = Convert.ToString(dr["ShippingType"]),
                              SubTotal = Convert.ToString(dr["SubTotal"]),
                              Tax = Convert.ToString(dr["Tax"]),
                              Discount = Convert.ToString(dr["Discount"]),
                              TotalPrice = Convert.ToString(dr["TotalPrice"]),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              UserType = Convert.ToString(dr["UserType"]),
                              UserName = Convert.ToString(dr["name1"]),
                              EmailId = Convert.ToString(dr["email1"]),
                              Contact = Convert.ToString(dr["Mobile1"]),
                              BillingAddress = Convert.ToString(dr["Address11"]) + "| " + Convert.ToString(dr["Address21"]) + "| " + Convert.ToString(dr["City1"]) + "| " + Convert.ToString(dr["state1"]) + " - " + Convert.ToString(dr["Zip1"]),
                              DeliveryAddress = Convert.ToString(dr["Name2"]) + "| " + Convert.ToString(dr["Mobile2"]) + "| " + Convert.ToString(dr["email2"]) + "| " + Convert.ToString(dr["Apartment"]) + "| " + Convert.ToString(dr["Block"]) + "| " + Convert.ToString(dr["Address12"]) + "| " + Convert.ToString(dr["Address22"]) + "| " + Convert.ToString(dr["City2"]) + "| " + Convert.ToString(dr["state2"]) + " - " + Convert.ToString(dr["Zip2"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLast10Orders", ex.Message);
        }
        return orders;
    }

    public static MonthlyChart GetMonthlyValue(SqlConnection conGV)
    {
        MonthlyChart chart = new MonthlyChart();
        try
        {
            int[] oSts = new int[6];
            int initiated = 0, inprocess = 0, dispatched = 0, delivered = 0, cancelled = 0,deleted = 0;
            DateTime toDayDate = CommonModel.UTCTime();
            DateTime stDate = toDayDate.AddMonths(-11);
            DateTime newStDate = new DateTime(stDate.Year, stDate.Month, 1);
            string query1 = @"Select top 1 (Select Count(Id) from Orders Where OrderStatus='Initiated') Initiated,
	                            (Select Count(Id) from Orders Where OrderStatus='Delivered') Delivered, 
	                            (Select Count(Id) from Orders Where OrderStatus='In-Process') InProcess, 
	                        	(Select Count(Id) from Orders Where OrderStatus='Dispatched') Dispatched, 
	                        	(Select Count(Id) from Orders Where OrderStatus='Deleted') Deleted, 
		                        (Select Count(Id) from Orders Where OrderStatus='Cancelled') Cancelled from Orders ";
            SqlCommand cmd1 = new SqlCommand(query1, conGV);
            SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                int.TryParse(Convert.ToString(dt1.Rows[0]["Initiated"]), out initiated);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Delivered"]), out delivered);
                int.TryParse(Convert.ToString(dt1.Rows[0]["InProcess"]), out inprocess);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Dispatched"]), out dispatched);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Cancelled"]), out cancelled);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Deleted"]), out deleted);
                oSts[0] = initiated;
                oSts[1] = inprocess;
                oSts[2] = dispatched;
                oSts[3] = delivered;
                oSts[4] = cancelled;
                oSts[5] = deleted;
            }
            else
            {
                oSts[0] = 0;
                oSts[1] = 0;
                oSts[2] = 0;
                oSts[3] = 0;
                oSts[4] = 0;
                oSts[5] = 0;
            }
            chart.OrderStatus = oSts;

            string query = "Select Sum(TRY_CONVERT(decimal(10,2), TotalPrice)) SaleAmount, Month(OrderOn) Month_, Year(OrderOn) Year_ from Orders Where (OrderOn Between @StartDate and @EndDate) and (OrderStatus !='Deleted' or OrderStatus is null) and OrderStatus !='Cancelled' and OrderStatus !='Pending' and OrderStatus !='Initiated'  and OrderStatus != 'Failed' Group By Month(OrderOn),  Year(OrderOn)  order by Year(OrderOn) Desc, Month(OrderOn) desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@StartDate", SqlDbType.NVarChar).Value = newStDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@EndDate", SqlDbType.NVarChar).Value = toDayDate.AddDays(1).ToString("dd/MMM/yyyy");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                string[] dmons = new string[12];
                decimal[] sMts = new decimal[12];
                for (DateTime dtts = newStDate; dtts <= toDayDate;)
                {
                    var calls = dt.AsEnumerable().Where(v => ((v.Field<int>("Month_") == dtts.Month) && (v.Field<int>("Year_") == dtts.Year)));
                    if (calls.Count() > 0)
                    {
                        var sl = calls.Select(x => new { SaleAmount = x.Field<decimal>("SaleAmount") }).FirstOrDefault();

                        decimal saleAmt = sl != null ? sl.SaleAmount : 0;
                        dmons[i] = dtts.ToString("MMM yy");
                        sMts[i] = saleAmt;
                    }
                    else
                    {
                        dmons[i] = dtts.ToString("MMM yy");
                        sMts[i] = 0;
                    }
                    i++;
                    dtts = dtts.AddMonths(1);
                }

                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;
            }
            else
            {
                string[] dmons = null;
                decimal[] sMts = null;
                int i = 0;
                for (DateTime dtts = newStDate; dtts <= toDayDate; dtts.AddMonths(1))
                {
                    dmons[i] = dtts.ToString("MMM yy");
                    sMts[i] = 0;
                    i++;
                }
                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetMonthlyValue", ex.Message);
        }
        return chart;
    }

    #endregion
}

public class MonthlyChart
{
    public string[] MonthNYear { get; set; }
    public decimal[] MonthNYearSale { get; set; }
    public int[] OrderStatus { get; set; }

}