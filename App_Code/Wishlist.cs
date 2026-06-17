using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class Wishlist
{
    public string UserGuid { get; set; }
    public string ProductGuid { get; set; }
    public string ProductName { get; set; }
    public string brand { get; set; }
    public string ProductUrl { get; set; }
    public string ProductImage { get; set; }
    public string InStock { get; set; }
    public string TotalRecords { get; set; }
    public string PriceId { get; set; }
    public string ProductId { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }

    #region Admin Wishlist region
    public static string GetWishlistQunatity(SqlConnection con)
    {
        string qty = "";
        try
        {
            string uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            if (uid != "")
            {
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("select count(UserGuid) cnt from Wishlist where UserGuid=@uid", con);
                cmd.Parameters.AddWithValue("@uid", SqlDbType.NVarChar).Value = uid;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    qty = Convert.ToString(dt.Rows[0]["cnt"]) == "0" ? "" : Convert.ToString(dt.Rows[0]["cnt"]);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetWishlistQunatity", ex.Message);
        }
        return qty;
    }
    public static List<Wishlist> GetUserWishlistByUid(SqlConnection conGV, string uid, int PageNo)
    {
        List<Wishlist> categories = new List<Wishlist>();
        try
        {
            decimal pageSize = 12;
            string query = "Select  * from (select ROW_NUMBER() OVER(ORDER BY Try_Convert(datetime, wl.AddedOn) desc) RowNum,wl.*,pds.ProductUrl,pds.ProductGuid,pds.brand,pds.ProductImage,pds.ProductName,pds.priceId,pds.DiscountPrice,pds.ActualPrice,pds.InStock,(select Count(wl.UserGuid) from Wishlist wl inner join (Select pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and pps.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active') pds on pds.Id=try_convert(int,Pid) where wl.UserGuid='2d1d9449-a5d6-4ec5-b84c-3fe35f70e565') recordcnt from Wishlist wl inner join (Select pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active') pds on pds.Id=try_convert(int,Pid) where wl.UserGuid='2d1d9449-a5d6-4ec5-b84c-3fe35f70e565') x WHERE RowNum > " + (pageSize * (PageNo - 1));
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@uid", SqlDbType.NVarChar).Value = uid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Wishlist()
                              {
                                  ProductId = Convert.ToString(dr["Pid"]),
                                  ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                  ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                  brand = Convert.ToString(dr["brand"]),
                                  ProductImage = Convert.ToString(dr["ProductImage"]),
                                  ProductName = Convert.ToString(dr["ProductName"]),
                                  InStock = Convert.ToString(dr["InStock"]),
                                  PriceId = Convert.ToString(dr["priceId"]),
                                  DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                  ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                  UserGuid = Convert.ToString(dr["UserGuid"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  TotalRecords = Convert.ToString(dr["recordcnt"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserWishlistByUid", ex.Message);
        }
        return categories;
    }
    public static Wishlist GetUserWishlistByUidPid(SqlConnection conGV, string uid, string pid)
    {
        Wishlist categories = null;
        try
        {
            string query = "Select * from Wishlist where UserGuid=@uid and Pid=@pid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@uid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@pid", SqlDbType.NVarChar).Value = pid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    categories = new Wishlist();
                    categories.ProductId = Convert.ToString(dt.Rows[0]["Pid"]);
                    categories.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
                    categories.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
                    categories.AddedIp = Convert.ToString(dt.Rows[0]["AddedIp"]);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserWishlists", ex.Message);
        }
        return categories;
    }
    public static int InsertWishlist(SqlConnection conGV, Wishlist cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into Wishlist (Pid,UserGuid,AddedOn,AddedIp) values (@Pid,@UserGuid,@AddedOn,@AddedIp)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Pid", SqlDbType.NVarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = cat.UserGuid;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertWishlist", ex.Message);
        }
        return result;
    }
    public static int DeleteWishlist(SqlConnection conGV, string uid, string pid)
    {
        int result = 0;
        try
        {
            string query = "delete from Wishlist Where UserGuid=@uid and Pid=@pid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@uid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@pid", SqlDbType.NVarChar).Value = pid;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteWishlist", ex.Message);
        }
        return result;
    }
    public static int UpdateWishlistAfterLogin(SqlConnection conGV, string uid, string nGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Wishlist Set UserGuid=@NUserId Where UserGuid=@UserId", conGV);
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = uid;
            cmd.Parameters.AddWithValue("@NUserId", SqlDbType.NVarChar).Value = nGuid;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateWishlistAfterLogin", ex.Message);
        }
        return x;
    }
    #endregion
}