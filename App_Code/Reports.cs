using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

public class Reports
{
    public static List<Orders> GetaAllOrders(SqlConnection conGV)
    {
        List<Orders> orders = new List<Orders>();
        try
        {
            string query = "Select o.*, " +
               " b.FirstName+' '+b.LastName name1, b.EmailId email1, b.Mobile mobile1, b.Address1 address11, b.Address2 address12, b.City city1, b.Country country1, b.Zip zip1, b.State state1,b.Landmark landmark1,b.Block blblock," +
               " d.FirstName+' '+d.LastName name2, d.Email email2,d.Mobile mobile2,d.Address1 address21, d.Address2 address22, d.City city2, d.Country country2, d.Zip zip2,d.State state2,d.Landmark landmark2,d.Block dlblock,d.Apartment" +
               "  from Orders o inner join UserBillingAddress b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress d on d.OrderGuid = o.OrderGuid Where (o.Status != 'Deleted' or o.Status is null) order by o.id desc";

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
                              SubTotalWithoutTax = Convert.ToString(dr["SubTotalWithoutTax"]),
                              Tax = Convert.ToString(dr["Tax"]),
                              Discount = Convert.ToString(dr["Discount"]),
                              AddDiscount = Convert.ToString(dr["AddDiscount"]),

                              TotalPrice = Convert.ToString(dr["TotalPrice"]),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              UserType = Convert.ToString(dr["UserType"]),
                              UserName = Convert.ToString(dr["name1"]),
                              EmailId = Convert.ToString(dr["email1"]),
                              Contact = Convert.ToString(dr["Mobile1"]),
                              BillingAddress = Convert.ToString(dr["name1"]) + "| " + Convert.ToString(dr["email1"]) + "| " + Convert.ToString(dr["mobile1"]) + "| " + Convert.ToString(dr["blblock"]) + "| " + Convert.ToString(dr["address11"]) + "| " + Convert.ToString(dr["address12"]) + "| " + Convert.ToString(dr["city1"]) + "| " + Convert.ToString(dr["state1"]) + "-" + Convert.ToString(dr["zip1"]),
                              DeliveryAddress = Convert.ToString(dr["name2"]) + "| " + Convert.ToString(dr["email2"]) + "| " + Convert.ToString(dr["mobile2"]) + "| " + Convert.ToString(dr["Apartment"]) + "| " + Convert.ToString(dr["dlblock"]) + "| " + Convert.ToString(dr["address21"]) + "| " + Convert.ToString(dr["address22"]) + "| " + Convert.ToString(dr["city2"]) + "| " + Convert.ToString(dr["state2"]) + "-" + Convert.ToString(dr["zip2"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetaAllOrders", ex.Message);
        }
        return orders;
    }
    public static List<Orders> GetaAllUserOrders(SqlConnection conGV, string UserGuid)
    {
        List<Orders> orders = new List<Orders>();
        try
        {
            string query = "Select o.*, " +
               " b.FirstName+' '+b.LastName name1, b.EmailId email1, b.Mobile mobile1, b.Address1 address11, b.Address2 address12, b.City city1, b.Country country1, b.Zip zip1, b.State state1,b.Landmark landmark1,b.Block blblock,b.CustomerGSTN,b.CompanyName," +
               " d.FirstName+' '+d.LastName name2, d.Email email2,d.Mobile mobile2,d.Address1 address21, d.Address2 address22, d.City city2, d.Country country2, d.Zip zip2,d.State state2,d.Landmark landmark2,d.Block dlblock,d.Apartment" +
               "  from Orders o inner join UserBillingAddress b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress d on d.OrderGuid = o.OrderGuid Where (o.Status != 'Deleted' or o.Status is null) and o.OrderStatus !='Initiated' and o.UserGuid=@UserGuid order by o.id desc";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = UserGuid;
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
                              SubTotalWithoutTax = Convert.ToString(dr["SubTotalWithoutTax"]),
                              Tax = Convert.ToString(dr["Tax"]),
                              Discount = Convert.ToString(dr["Discount"]),
                              AddDiscount = Convert.ToString(dr["AddDiscount"]),

                              TotalPrice = Convert.ToString(dr["TotalPrice"]),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              UserType = Convert.ToString(dr["UserType"]),
                              UserName = Convert.ToString(dr["name1"]),
                              EmailId = Convert.ToString(dr["email1"]),
                              Contact = Convert.ToString(dr["Mobile1"]),
                              BillAdd = new UserBillingAddress()
                              {
                                  FirstName = Convert.ToString(dr["name1"]),
                                  EmailId = Convert.ToString(dr["email1"]),
                                  Mobile = Convert.ToString(dr["mobile1"]),
                                  Address1 = Convert.ToString(dr["address11"]),
                                  City = Convert.ToString(dr["city1"]),
                                  State = Convert.ToString(dr["state1"]),
                                  Zip = Convert.ToString(dr["zip1"]),
                                  CustomerGSTN = Convert.ToString(dr["CustomerGSTN"]),
                                  CompanyName = Convert.ToString(dr["CompanyName"]),
                                  Country = Convert.ToString(dr["country1"]),
                              },
                              BillingAddress = Convert.ToString(dr["name1"]) + "| " + Convert.ToString(dr["email1"]) + "| " + Convert.ToString(dr["mobile1"]) + "| " + Convert.ToString(dr["blblock"]) + "| " + Convert.ToString(dr["address11"]) + "| " + Convert.ToString(dr["address12"]) + "| " + Convert.ToString(dr["city1"]) + "| " + Convert.ToString(dr["state1"]) + "-" + Convert.ToString(dr["zip1"]),
                              DeliveryAddress = Convert.ToString(dr["name2"]) + "| " + Convert.ToString(dr["email2"]) + "| " + Convert.ToString(dr["mobile2"]) + "| " + Convert.ToString(dr["Apartment"]) + "| " + Convert.ToString(dr["dlblock"]) + "| " + Convert.ToString(dr["address21"]) + "| " + Convert.ToString(dr["address22"]) + "| " + Convert.ToString(dr["city2"]) + "| " + Convert.ToString(dr["state2"]) + "-" + Convert.ToString(dr["zip2"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetaAllOrders", ex.Message);
        }
        return orders;
    }
    public static List<Orders> GetSingleOrderDetails(SqlConnection conGV, string oGuid)
    {
        List<Orders> orders = new List<Orders>();
        UserBillingAddress billingAdd = new UserBillingAddress();
        UserDeliveryAddress deliveryAdd = new UserDeliveryAddress();
        try
        {
            string query = "Select o.*, " +
               " b.FirstName+' '+b.LastName name1, b.EmailId email1, b.Mobile mobile1, b.Address1 address11, b.Address2 address12, b.City city1, b.Country country1, b.Zip zip1, b.State state1,b.Landmark landmark1,b.Block blblock,b.CustomerGSTN,b.CompanyName," +
               "d.FirstName+' '+d.LastName name2, d.Email email2,d.Mobile mobile2,d.Address1 address21, d.Address2 address22, d.City city2, d.Country country2, d.Zip zip2,d.State state2,d.Landmark landmark2,d.Block dlblock,d.Apartment" +
               "  from Orders o inner join UserBillingAddress b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress d on d.OrderGuid = o.OrderGuid Where (o.Status != 'Deleted' or o.Status is null) and o.OrderGuid=@OrderGuid order by o.id desc";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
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
                              OState = Convert.ToString(dr["state1"]),
                              PaymentId = Convert.ToString(dr["PaymentId"]),
                              PaymentMode = Convert.ToString(dr["PaymentMode"]),
                              PaymentStatus = Convert.ToString(dr["PaymentStatus"]),
                              PromoCode = Convert.ToString(dr["PromoCode"]),
                              ReceiptNo = Convert.ToString(dr["ReceiptNo"]),
                              RMax = Convert.ToString(dr["RMax"]),
                              ShippingPrice = Convert.ToString(dr["ShippingPrice"]),
                              ShippingType = Convert.ToString(dr["ShippingType"]),
                              SubTotal = Convert.ToString(dr["SubTotal"]),
                              SubTotalWithoutTax = Convert.ToString(dr["SubTotalWithoutTax"]),
                              Tax = Convert.ToString(dr["Tax"]),
                              Discount = Convert.ToString(dr["Discount"]),
                              AddDiscount = Convert.ToString(dr["AddDiscount"]),

                              TotalPrice = Convert.ToString(dr["TotalPrice"]),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              UserType = Convert.ToString(dr["UserType"]),
                              UserName = Convert.ToString(dr["name1"]),
                              EmailId = Convert.ToString(dr["email1"]),
                              Contact = Convert.ToString(dr["Mobile1"]),
                              CODAmount = Convert.ToString(dr["CODAmount"]),
                              AdvAmount = Convert.ToString(dr["AdvAmount"]),
                              BalAmount = Convert.ToString(dr["BalAmount"]),

                              BillAdd = new UserBillingAddress()
                              {
                                  FirstName = Convert.ToString(dr["name1"]),
                                  EmailId = Convert.ToString(dr["email1"]),
                                  Mobile = Convert.ToString(dr["mobile1"]),
                                  Address1 = Convert.ToString(dr["address11"]),
                                  City = Convert.ToString(dr["city1"]),
                                  State = Convert.ToString(dr["state1"]),
                                  Zip = Convert.ToString(dr["zip1"]),
                                  CustomerGSTN = Convert.ToString(dr["CustomerGSTN"]),
                                  CompanyName = Convert.ToString(dr["CompanyName"]),
                                  Country = Convert.ToString(dr["country1"]),
                              }
                              ,
                              BillingAddress = Convert.ToString(dr["name1"]) + "| " + Convert.ToString(dr["email1"]) + "| " + Convert.ToString(dr["mobile1"]) + "| " + Convert.ToString(dr["blblock"]) + "| " + Convert.ToString(dr["address11"]) + "| " + Convert.ToString(dr["address12"]) + "| " + Convert.ToString(dr["city1"]) + "| " + Convert.ToString(dr["state1"]) + "-" + Convert.ToString(dr["zip1"]),

                              DeliveryAddress = Convert.ToString(dr["name2"]) + "| " + Convert.ToString(dr["email2"]) + "| " + Convert.ToString(dr["mobile2"]) + "| " + Convert.ToString(dr["Apartment"]) + "| " + Convert.ToString(dr["dlblock"]) + "| " + Convert.ToString(dr["address21"]) + "| " + Convert.ToString(dr["address22"]) + "| " + Convert.ToString(dr["city2"]) + "| " + Convert.ToString(dr["state2"]) + "-" + Convert.ToString(dr["zip2"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetaAllOrders", ex.Message);
        }
        return orders;
    }
    public static List<OrderItems> GetOrderItems(SqlConnection conGV, string oGuid)
    {
        List<OrderItems> orders = new List<OrderItems>();
        try
        {
            string query = "select * from OrderItems where OrderGuid=@OrderGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new OrderItems()
                          {
                              Id = Convert.ToString(dr["Id"]),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              ProductGuid = Convert.ToString(dr["ProductGuid"]),
                              Quantity = Convert.ToString(dr["Qty"]),
                              OrderGuid = Convert.ToString(dr["OrderGuid"]),
                              ProductImage = Convert.ToString(dr["ProductImage"]),
                              Size = Convert.ToString(dr["Size"]),
                              TaxPercent = Convert.ToString(dr["TaxGroup"]),
                              Price = Convert.ToString(dr["Price"]),
                              ActualPrice = Convert.ToString(dr["ActualPrice"]),
                              ProductUrl = Convert.ToString(dr["ProductUrl"])
                          }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderItems", ex.Message);
        }
        return orders;
    }

    public static List<OrderItems> GetOrderItemsDetails(SqlConnection conGV, string oGuid)
    {
        List<OrderItems> orders = new List<OrderItems>();
        try
        {
            string query = "select *,(select categoryUrl from Category where Id=OrderItems.ProductId)as CategoryUrl from OrderItems where OrderGuid=@OrderGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new OrderItems()
                          {
                              Id = Convert.ToString(dr["Id"]),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              ProductGuid = Convert.ToString(dr["ProductGuid"]),
                              Quantity = Convert.ToString(dr["Qty"]),
                              OrderGuid = Convert.ToString(dr["OrderGuid"]),
                              ProductImage = Convert.ToString(dr["ProductImage"]),
                              Size = Convert.ToString(dr["Size"]),
                              TaxPercent = Convert.ToString(dr["TaxGroup"]),
                              Price = Convert.ToString(dr["Price"]),
                              ActualPrice = Convert.ToString(dr["ActualPrice"]),
                              ProductUrl = Convert.ToString(dr["ProductUrl"]),
                              CategoryUrl = Convert.ToString(dr["CategoryUrl"])
                          }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderItems", ex.Message);
        }
        return orders;
    }

    public static int DispatchOrder(SqlConnection conGV, string oGuid, string cName, string trkCode, string cLink)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,CourierName=@CourierName,TrackingCode=@TrackingCode,TrackingLink=@TrackingLink,LastUpdatedIp=@LastUpdatedIp Where OrderGuid=@id and OrderStatus='In-Process'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Dispatched";
            cmd.Parameters.AddWithValue("@CourierName", SqlDbType.NVarChar).Value = cName;
            cmd.Parameters.AddWithValue("@TrackingCode", SqlDbType.NVarChar).Value = trkCode;
            cmd.Parameters.AddWithValue("@TrackingLink", SqlDbType.NVarChar).Value = cLink;
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@LastUpdatedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DispatchOrder", ex.Message);
        }
        return x;
    }
    public static int DeliveredOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,LastUpdatedIp=@LastUpdatedIp Where OrderGuid=@id and OrderStatus='Dispatched'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Delivered";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@LastUpdatedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeliveredOrder", ex.Message);
        }
        return x;
    }
    public static int DeliveredOrder(SqlConnection conGV, string oGuid, DateTime DeliveryDate)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus, DeliveryDate=@DeliveryDate, LastUpdatedOn=@LastUpdatedOn,LastUpdatedIp=@LastUpdatedIp Where OrderGuid=@id and OrderStatus='Dispatched'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@DeliveryDate", SqlDbType.NVarChar).Value = DeliveryDate;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Delivered";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@LastUpdatedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeliveredOrder", ex.Message);
        }
        return x;
    }
    public static int CancelOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,LastUpdatedIp=@LastUpdatedIp Where OrderGuid=@id and OrderStatus!='Delivered'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Cancelled";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@LastUpdatedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CancelOrder", ex.Message);
        }
        return x;
    }
    public static int ReturnOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,LastUpdatedIp=@LastUpdatedIp Where OrderGuid=@id and OrderStatus='Delivered'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Returned";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@LastUpdatedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ReturnOrder", ex.Message);
        }
        return x;
    }
    public static int DeleteOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set Status=@Status,LastUpdatedOn=@LastUpdatedOn,LastUpdatedIp=@LastUpdatedIp Where OrderGuid=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@LastUpdatedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteOrder", ex.Message);
        }
        return x;
    }
    public static void SendToUserMail(SqlConnection conGV, string oGuid, string type, string delprname, string delprnumber, string link)
    {
        try
        {
            string query = "Select o.*, " +
               " b.FirstName+' '+b.LastName name1, b.EmailId email1, b.Mobile Mobile1, b.Address1  Address11, b.Address2 Address21, b.City City1, b.Country Country1, b.Zip Zip1, b.State state1,b.Landmark landmark1," +
               " d.FirstName+' '+d.LastName name2, d.Email email2,d.Mobile Mobile2,d.Address1 as Address12, d.Address2 as Address22, d.City City2, d.Country Country2, d.Zip as Zip2,d.State state2,d.Landmark landmark2,d.Block,d.Apartment" +
               "  from Orders o inner join UserBillingAddress b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress d on d.OrderGuid = o.OrderGuid where o.OrderGuid=@OrderGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pType = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                string pTable = UserCheckout.ProductDetails(conGV, oGuid);
                string address1 = "" + Convert.ToString(dt.Rows[0]["name1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Apartment"]) + "<br>" + Convert.ToString(dt.Rows[0]["Block"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address11"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address21"]) + "<br>" + Convert.ToString(dt.Rows[0]["landmark2"]) + "<br>" + Convert.ToString(dt.Rows[0]["City1"]) + "," + Convert.ToString(dt.Rows[0]["state1"]) + "-" + Convert.ToString(dt.Rows[0]["Zip1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile1"]) + "<br>" + Convert.ToString(dt.Rows[0]["email1"]);
                string address2 = "" + Convert.ToString(dt.Rows[0]["name2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address12"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address22"]) + "<br>" + Convert.ToString(dt.Rows[0]["City2"]) + "," + Convert.ToString(dt.Rows[0]["Country2"]) + "-" + Convert.ToString(dt.Rows[0]["Zip2"]) + "<br>" + Convert.ToString(dt.Rows[0]["state2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile2"]) + "<br>" + Convert.ToString(dt.Rows[0]["email2"]);
                string table = pTable + "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Sub Total </th><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["SubTotal"]) + "</th></tr>" +
                     "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Tax </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Tax"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                     "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Shipping </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["ShippingPrice"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Discount </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Discount"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'>  Grand Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["TotalPrice"]) + "</th></tr>";
                if (type.ToLower() == "dispatch")
                {
                    Emails.OrderDispatched(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["name1"]), Convert.ToString(dt.Rows[0]["email1"]), Convert.ToString(dt.Rows[0]["Mobile1"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), pType, delprname, delprnumber, link, address2);
                }
                else if (type.ToLower() == "deliver")
                {
                    Emails.OrderDelivered(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["name1"]), Convert.ToString(dt.Rows[0]["email1"]), Convert.ToString(dt.Rows[0]["Mobile1"]), pType, address2, Convert.ToString(dt.Rows[0]["TotalPrice"]));
                }
                else if (type.ToLower() == "cancel")
                {
                    Emails.CancellationMail(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["name1"]), Convert.ToString(dt.Rows[0]["email1"]), Convert.ToString(dt.Rows[0]["Mobile1"]), pType, address2, Convert.ToString(dt.Rows[0]["OrderOn"]));
                }
                else if (type.ToLower() == "return")
                {
                    Emails.ReturnMail(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["name1"]), Convert.ToString(dt.Rows[0]["email1"]), Convert.ToString(dt.Rows[0]["Mobile1"]), pType, address2, Convert.ToString(dt.Rows[0]["OrderOn"]));
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendToUser", ex.Message);
        }
    }

    public static void SendToAdminMail(SqlConnection conGV, string oGuid, string type, string delprname, string delprnumber, string link)
    {
        try
        {
            string query = "Select o.*, " +
               " b.FirstName+' '+b.LastName name1, b.EmailId email1, b.Mobile Mobile1, b.Address1  Address11, b.Address2 Address21, b.City City1, b.Country Country1, b.Zip Zip1, b.State state1,b.Landmark landmark1," +
               " d.FirstName+' '+d.LastName name2, d.Email email2,d.Mobile Mobile2,d.Address1 as Address12, d.Address2 as Address22, d.City City2, d.Country Country2, d.Zip as Zip2,d.State state2,d.Landmark landmark2,d.Block,d.Apartment" +
               "  from Orders o inner join UserBillingAddress b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress d on d.OrderGuid = o.OrderGuid where o.OrderGuid=@OrderGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pType = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                string pTable = UserCheckout.ProductDetails(conGV, oGuid);
                string address1 = "" + Convert.ToString(dt.Rows[0]["name1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Apartment"]) + "<br>" + Convert.ToString(dt.Rows[0]["Block"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address11"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address21"]) + "<br>" + Convert.ToString(dt.Rows[0]["landmark2"]) + "<br>" + Convert.ToString(dt.Rows[0]["City1"]) + "," + Convert.ToString(dt.Rows[0]["state1"]) + "-" + Convert.ToString(dt.Rows[0]["Zip1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile1"]) + "<br>" + Convert.ToString(dt.Rows[0]["email1"]);
                string address2 = "" + Convert.ToString(dt.Rows[0]["name2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address12"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address22"]) + "<br>" + Convert.ToString(dt.Rows[0]["City2"]) + "," + Convert.ToString(dt.Rows[0]["Country2"]) + "-" + Convert.ToString(dt.Rows[0]["Zip2"]) + "<br>" + Convert.ToString(dt.Rows[0]["state2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile2"]) + "<br>" + Convert.ToString(dt.Rows[0]["email2"]);
                string table = pTable + "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Sub Total </th><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["SubTotal"]) + "</th></tr>" +
                     "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Tax </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Tax"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                     "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Shipping </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["ShippingPrice"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Discount </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Discount"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'>  Grand Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["TotalPrice"]) + "</th></tr>";
                if (type.ToLower() == "return")
                {
                    Emails.BookingRetrurnAdmin(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["name1"]), Convert.ToString(dt.Rows[0]["email1"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), pType, address1, address2);
                }
                else if (type.ToLower() == "cancel")
                {
                    Emails.BookingCancelledAdmin(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["name1"]), Convert.ToString(dt.Rows[0]["email1"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), pType, address1, address2);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendToAdminMail", ex.Message);
        }
    }
}

public class OrderItems
{
    public string Id { get; set; }
    public string OrderGuid { get; set; }
    public string ProductGuid { get; set; }
    public string ProductId { get; set; }
    public string ProductUrl { get; set; }
    public string CategoryUrl { get; set; }
    public string PriceId { get; set; }
    public string ProductImage { get; set; }
    public string Size { get; set; }
    public string ProductName { get; set; }
    public string TaxPercent { get; set; }
    public string Quantity { get; set; }
    public string Price { get; set; }
    public string ActualPrice { get; set; }
    public DateTime AddedOn { get; set; }

}