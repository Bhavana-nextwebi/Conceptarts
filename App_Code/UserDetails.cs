using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class UserDetails
{
    public int Id { set; get; }
    public string UserGuid { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string EmailId { get; set; }
    public string Password { get; set; }
    public string ContactNo { get; set; }
    public string Gender { get; set; }
    public string City { get; set; }
    public string DOB { get; set; }
    public string Subscribed { get; set; }
    public string ForgotId { get; set; }
    public DateTime LastLoggedIn { get; set; }
    public string LastLoggedIp { get; set; }
    public List<UserAddress> Address { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public DateTime AddedDateTime { get; set; }

    public string Status { set; get; }
    public string BirthDate { get; set; }
    public string BirthMonth { get; set; }
    public string AnniversaryDate { get; set; }
    public string AnniversaryMonth { get; set; }

    #region UserDetails Methods
    public static UserDetails CheckUserByEmail(SqlConnection conGV, string eMail)
    {
        UserDetails details = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("select FirstName,UserGuid,Status,EmailId from Customers where EmailId=@EmailId and Status != 'Deleted'", conGV))
            {
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = eMail;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    details.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                    details.EmailId = Convert.ToString(dt.Rows[0]["EmailId"]);
                    details.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
                    details.Status = Convert.ToString(dt.Rows[0]["Status"]);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckUserByEmail", ex.Message);
        }
        return details;
    }
    public static UserDetails CheckUserByMobile(SqlConnection conGV, string conTact)
    {
        UserDetails details = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("select FirstName,UserGuid,Status,EmailId,ContactNo from Customers where ContactNo=@ContactNo and Status != 'Deleted'", conGV))
            {
                cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = conTact;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    details.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                    details.EmailId = Convert.ToString(dt.Rows[0]["EmailId"]);
                    details.ContactNo = Convert.ToString(dt.Rows[0]["ContactNo"]);
                    details.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
                    details.Status = Convert.ToString(dt.Rows[0]["Status"]);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckUserByEmail", ex.Message);
        }
        return details;
    }
    public static int CreateUser(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("insert into Customers (UserGuid,Gender,FirstName,LastName,EmailId,ContactNo,Pwd,Status,Subscribed,ForgotId,AddedOn,AddedIp) values(@UserGuid,@Gender,@FirstName,@LastName,@EmailId,@ContactNo,@Pwd,@Status,@Subscribed,@ForgotId,@AddedOn,@AddedIp)", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = userDetails.FirstName;
            cmd.Parameters.AddWithValue("@Gender", SqlDbType.NVarChar).Value = userDetails.Gender;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = userDetails.LastName;
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = userDetails.EmailId;
            cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = userDetails.DOB;
            cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = userDetails.ContactNo;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = userDetails.Password;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = userDetails.Status;
            cmd.Parameters.AddWithValue("@Subscribed", SqlDbType.NVarChar).Value = userDetails.Subscribed;
            cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = userDetails.ForgotId;
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }
    public static UserDetails UserLoginWithMobile(SqlConnection conGV, string uid, string pwd)
    {
        UserDetails result = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd,UserGuid,Status,FirstName from Customers where ContactNo=@ContactNo and Pwd=@Pwd and Status != 'Deleted'", conGV);
            cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = uid;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = pwd;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                result.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                result.Status = Convert.ToString(dt.Rows[0]["Status"]);
                result.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserLogin", ex.Message);
        }
        return result;
    }
    public static UserDetails UserLoginWithEmail(SqlConnection conGV, string EmailId, string pwd)
    {
        UserDetails result = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd,UserGuid,Status,FirstName from Customers where EmailId=@EmailId and Pwd=@Pwd and Status != 'Deleted'", conGV);
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = EmailId;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = pwd;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                result.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                result.Status = Convert.ToString(dt.Rows[0]["Status"]);
                result.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserLogin", ex.Message);
        }
        return result;
    }
    public static UserDetails UserLogin(SqlConnection conGV, string uid, string pwd)
    {
        UserDetails result = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd,UserGuid,Status,FirstName from Customers where EmailId=@EmailId and Pwd=@Pwd and Status != 'Deleted'", conGV);
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = uid;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = pwd;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                result.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                result.Status = Convert.ToString(dt.Rows[0]["Status"]);
                result.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserLogin", ex.Message);
        }
        return result;
    }
    public static int UpdateLastLogDetails(SqlConnection conGV, string uid)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update Customers Set LastLoggedIn=@LastLoggedIn,LastLoggedIp=@LastLoggedIp Where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@LastLoggedIn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@LastLoggedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }
    public static int SetForgotId(SqlConnection conGV, string uid, string fId)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update Customers Set ForgotId=@ForgotId where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = fId;
                cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }
    public static List<UserDetails> GetAllCustomers(SqlConnection conGV, string uid)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from Customers where UserGuid=@uid Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@uid", SqlDbType.NVarChar).Value = uid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               Address = GetLoggedUserAddress(conGV, Convert.ToString(dr["UserGuid"])),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               Gender = Convert.ToString(dr["Gender"]),
                               AddedIp = Convert.ToString(dr["AddedIP"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }
    public static List<UserAddress> GetLoggedUserAddress(SqlConnection conGV, string uGuid)
    {
        List<UserAddress> details = new List<UserAddress>();
        try
        {
            string query = "Select cadd.*, c.ContactNo, c.EmailId,c.Pwd,c.Gender from CustomerAddress as cadd inner join Customers as c on c.UserGuid = cadd.UserGuid where c.UserGuid=@UserGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               AddedIp = Convert.ToString(dr["AddedIp"]),
                               AddressLine1 = Convert.ToString(dr["Address1"]),
                               AddressLine2 = Convert.ToString(dr["Address2"]),
                               City = Convert.ToString(dr["City"]),
                               Country = Convert.ToString(dr["Country"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               ShortName = Convert.ToString(dr["ShortName"]),
                               Zip = Convert.ToString(dr["Zip"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"]),
                               State = Convert.ToString(dr["State"]),
                               Email = Convert.ToString(dr["EmailId"]),
                               Phone = Convert.ToString(dr["ContactNo"]),
                               Landmark = Convert.ToString(dr["Landmark"]),
                               Password = Convert.ToString(dr["Pwd"]),
                               Gender = Convert.ToString(dr["Gender"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }
    public static int UpdateUserDetails(SqlConnection conGV, UserDetails uds)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update Customers Set FirstName=@FirstName,LastName=@LastName,EmailId=@EmailId,DOB=@DOB,Gender=@Gender,ContactNo=@ContactNo Where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uds.UserGuid;
                cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = uds.FirstName;
                cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = uds.LastName;
                cmd.Parameters.AddWithValue("@Gender", SqlDbType.NVarChar).Value = uds.Gender;
                cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = uds.ContactNo;
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = uds.EmailId;
                cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = uds.DOB;
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }
    public static int UpdateUserAddress(SqlConnection conGV, UserAddress uds)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update CustomerAddress Set FirstName=@FirstName,LastName=@LastName,Address1=@Address1,Address2=@Address2,City=@City,State=@State,Country=@Country,Zip=@Zip,ShortName=@ShortName,Landmark=@Landmark,Phone=@Phone,Email=@Email Where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uds.UserGuid;
                cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = uds.FirstName;
                cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = uds.LastName;
                cmd.Parameters.AddWithValue("@Address1", SqlDbType.NVarChar).Value = uds.AddressLine1;
                cmd.Parameters.AddWithValue("@Address2", SqlDbType.NVarChar).Value = uds.AddressLine2;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = uds.City;
                cmd.Parameters.AddWithValue("@State", SqlDbType.NVarChar).Value = uds.State;
                cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = uds.Country;
                cmd.Parameters.AddWithValue("@Zip", SqlDbType.NVarChar).Value = uds.Zip;
                cmd.Parameters.AddWithValue("@ShortName", SqlDbType.NVarChar).Value = uds.ShortName;
                cmd.Parameters.AddWithValue("@Landmark", SqlDbType.NVarChar).Value = uds.Landmark;
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = uds.Email;
                cmd.Parameters.AddWithValue("@Phone", SqlDbType.NVarChar).Value = uds.Phone;
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateUserAddress", ex.Message);
        }
        return x;
    }
    public static string ChangePassword(SqlConnection conGV, UserDetails details, string nPassword)
    {
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd from Customers where UserGuid=@UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = details.UserGuid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pwd = CommonModel.Decrypt(dt.Rows[0]["Pwd"].ToString());
                if (pwd == details.Password)
                {
                    SqlCommand cmdUpdate = new SqlCommand("Update Customers Set Pwd=@Pwd  Where UserGuid=@UserGuid ", conGV);
                    cmdUpdate.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = details.UserGuid;
                    cmdUpdate.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = CommonModel.Encrypt(nPassword);
                    conGV.Open();
                    int exec = cmdUpdate.ExecuteNonQuery();
                    conGV.Close();
                    x = exec > 0 ? "Success" : "Error";
                }
                else
                {
                    x = "MisMatch";
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePassword", ex.Message);
            x = "Error";
        }
        return x;
    }
    public static int AddUserAddress(SqlConnection conGV, UserAddress address)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("insert into CustomerAddress (UserGuid,FirstName,LastName,Address1,Address2,City,Country,Zip,ShortName,Status,LandMark,AddedOn,AddedIp,State,Email,Phone) values (@UserGuid,@FirstName,@LastName,@Address1,@Address2,@City,@Country,@Zip,@ShortName,@Status,@landmark,@AddedOn,@AddedIp,@State,@Email,@Phone)", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = address.UserGuid;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = address.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = address.LastName;
            cmd.Parameters.AddWithValue("@Address1", SqlDbType.NVarChar).Value = address.AddressLine1;
            cmd.Parameters.AddWithValue("@Address2", SqlDbType.NVarChar).Value = address.AddressLine2;
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = address.Email;
            cmd.Parameters.AddWithValue("@Phone", SqlDbType.NVarChar).Value = address.Phone;
            cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = address.City;
            cmd.Parameters.AddWithValue("@State", SqlDbType.NVarChar).Value = address.State;
            cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = address.Country;
            cmd.Parameters.AddWithValue("@Zip", SqlDbType.NVarChar).Value = address.Zip;
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
            cmd.Parameters.AddWithValue("@ShortName", SqlDbType.NVarChar).Value = address.ShortName;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = address.Status;
            cmd.Parameters.AddWithValue("@landmark", SqlDbType.NVarChar).Value = address.Landmark;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddUserAddress", ex.Message);
        }
        return x;
    }
    public static List<UserDetails> GetLoggedUser(SqlConnection conGV, string uGuid)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from Customers where UserGuid=@UserGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               Address = GetLoggedUserAddress(conGV, uGuid),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               AddedIp = Convert.ToString(dr["AddedIp"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : CommonModel.UTCTime(),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }
    public static int UpdateAsVerifed(SqlConnection conGV, string uGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update Customers Set Status='Verified' Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }
    public static string CheckPasswordResetId(SqlConnection conGV, string ForgotId)
    {
        string res = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select UserGuid from Customers where ForgotId=@ForgotId", conGV);
            cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = ForgotId;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                res = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckPasswordResetId", ex.Message);
        }
        return res;
    }
    public static string GetPasswordWithUserGuid(SqlConnection conGV, string UserGuid)
    {
        string res = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd from Customers where UserGuid=@UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = UserGuid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                res = Convert.ToString(dt.Rows[0]["Pwd"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckPasswordResetId", ex.Message);
        }
        return res;
    }
    public static string PasswordReset(SqlConnection conGV, string cPassword, string uGuid)
    {
        string res = "";
        try
        {
            SqlCommand cmdUpdate = new SqlCommand("Update Customers Set Pwd=@Pwd,ForgotId=@ForgotId, Status='Verified' Where UserGuid=@UserGuid ", conGV);
            cmdUpdate.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            cmdUpdate.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = "";
            cmdUpdate.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = cPassword;
            conGV.Open();
            int exec = cmdUpdate.ExecuteNonQuery();
            conGV.Close();
            res = exec > 0 ? "Updated" : "Error";
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePassword", ex.Message);
            res = ex.Message;
        }
        return res;
    }
    public static List<UserDetails> GetAllCustomers(SqlConnection conGV)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from Customers where Status!= 'Deleted' Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               BirthDate = Convert.ToString(dr["BirthDate"]),
                               BirthMonth = Convert.ToString(dr["BirthMonth"]),
                               AnniversaryDate = Convert.ToString(dr["AnniversaryDate"]),
                               AnniversaryMonth = Convert.ToString(dr["AnniversaryMonth"]),
                               AddedIp = Convert.ToString(dr["AddedIp"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               Gender = Convert.ToString(dr["Gender"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }


    public static string GetUserGuidWithEmail(SqlConnection conGV, string email)
    {
        string result = "";
        try
        {
            string cmdText = "Select * from Customers where EmailId=@EmailId and Status='Verified' ";
            SqlCommand sqlCommand = new SqlCommand(cmdText, conGV);
            sqlCommand.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = email;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                result = Convert.ToString(dataTable.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ResetPassword", ex.Message);
        }

        return result;
    }
    public static string GetUserNameWithGuid(SqlConnection conGV, string UserGuid)
    {
        string result = "";
        try
        {
            string cmdText = "Select * from Customers where UserGuid=@UserGuid and Status='Verified' ";
            SqlCommand sqlCommand = new SqlCommand(cmdText, conGV);
            sqlCommand.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = UserGuid;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                result = Convert.ToString(dataTable.Rows[0]["FirstName"]) + " " + Convert.ToString(dataTable.Rows[0]["LastName"]);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ResetPassword", ex.Message);
        }

        return result;
    }

    public static int SetForgotUserId(SqlConnection conGV, string uid, string ForgotId)
    {
        int r = 0;
        try
        {
            string query = "Update Customers Set ForgotId=@ForgotId,resetOn=@resetOn where UserGuid=@UserGuid ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@resetOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = ForgotId;
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                conGV.Open();
                r = cmd.ExecuteNonQuery();
                conGV.Close();

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SetRestId", ex.Message);
        }
        return r;
    }
    #endregion
}

public class UserAddress
{
    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Country { get; set; }
    public string Zip { get; set; }
    public string ShortName { get; set; }
    public string Landmark { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public string Password { get; set; }
    public string Gender { get; set; }
    public string ImageUrl { get; set; }

}