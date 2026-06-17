using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
public class CouponCode
{
    public int Id { set; get; }
    public string CType { get; set; }
    public string CValue { get; set; }
    public string CCode { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public DateTime UpdatedOn { set; get; }
    public string UpdatedIp { set; get; }
    public string UpdatedBy { set; get; }
    public DateTime ExpiryDate { get; set; }
    public string Status { set; get; }
    #region CouponCode Mehtods
    public static List<CouponCode> GetAllCoupon(SqlConnection conGV)
    {
        List<CouponCode> coupons = new List<CouponCode>();
        try
        {
            string query = "Select *,(select UserName from CreateUser where UserGuid=CouponCode.AddedBy) adby from CouponCode where Status='Active' ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                coupons = (from DataRow dr in dt.Rows
                          select new CouponCode()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              CCode = Convert.ToString(dr["CCode"]),
                              ExpiryDate = Convert.ToDateTime(Convert.ToString(dr["ExpiryDate"])),
                              CType =  Convert.ToString(dr["CType"]),
                              CValue = Convert.ToString(dr["CValue"]),
                              AddedIp = Convert.ToString(dr["AddedIp"]),
                              AddedBy = Convert.ToString(dr["adby"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              Status = Convert.ToString(dr["Status"])
                          }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCoupon", ex.Message);
        }
        return coupons;
    }

    public static List<CouponCode> GetCouponById(SqlConnection conGV)
    {
        List<CouponCode> coupons = new List<CouponCode>();
        try
        {
            string query = "Select *,(select UserName from CreateUser where UserGuid=CouponCode.AddedBy) adby from CouponCode where Status='Active' ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                coupons = (from DataRow dr in dt.Rows
                           select new CouponCode()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               CCode = Convert.ToString(dr["CCode"]),
                               ExpiryDate = Convert.ToDateTime(Convert.ToString(dr["ExpiryDate"])),
                               CType = Convert.ToString(dr["CType"]),
                               CValue = Convert.ToString(dr["CValue"]),
                               AddedIp = Convert.ToString(dr["AddedIp"]),
                               AddedBy = Convert.ToString(dr["adby"]),
                               AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCoupon", ex.Message);
        }
        return coupons;
    }
    public static int InsertCouponCode(SqlConnection conGV, CouponCode coupon)
    {
        int result = 0;

        try
        {
            string query = "Insert Into CouponCode (CType,CValue,ExpiryDate,CCode,Status,AddedOn,AddedIp,AddedBy,UpdatedOn,UpdatedIp,UpdatedBy) values (@CType,@CValue, @ExpiryDate,@CCode,@Status,@AddedOn,@AddedIp,@AddedBy,@UpdatedOn,@UpdatedIp,@UpdatedBy)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CType", SqlDbType.NVarChar).Value = coupon.CType;
                cmd.Parameters.AddWithValue("@CValue", SqlDbType.NVarChar).Value = coupon.CValue;
                cmd.Parameters.AddWithValue("@ExpiryDate", SqlDbType.NVarChar).Value = coupon.ExpiryDate;
                cmd.Parameters.AddWithValue("@CCode", SqlDbType.NVarChar).Value = coupon.CCode; 
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = coupon.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = coupon.AddedBy;
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCouponCode", ex.Message);
        }
        return result;
    }
    public static int UpdateCouponCode(SqlConnection conGV, CouponCode coupon)
    {
        int result = 0;
        try
        {
            string query = "Update CouponCode Set CType=@CType,CValue=@CValue,ExpiryDate=@ExpiryDate,CCode=@CCode,UpdatedOn=@UpdatedOn,UpdatedBy=@UpdatedBy,UpdatedIp=@UpdatedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CType", SqlDbType.NVarChar).Value = coupon.CType;
                cmd.Parameters.AddWithValue("@CValue", SqlDbType.NVarChar).Value = coupon.CValue;
                cmd.Parameters.AddWithValue("@ExpiryDate", SqlDbType.NVarChar).Value = coupon.ExpiryDate;
                cmd.Parameters.AddWithValue("@CCode", SqlDbType.NVarChar).Value = coupon.CCode; 
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.DateTime).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = coupon.UpdatedBy;
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = coupon.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCouponCode", ex.Message);
        }
        return result;
    }
    public static int DeleteCouponCode(SqlConnection conGV, CouponCode coupon)
    {
        int result = 0;
        try
        {
            string query = "Update CouponCode Set Status=@Status,UpdatedOn=@UpdatedOn,UpdatedBy=@UpdatedBy,UpdatedIp=@UpdatedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = coupon.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value ="Deleted";
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = coupon.UpdatedBy;
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value =CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteCouponCode", ex.Message);
        }
        return result;
    }
    #endregion
}