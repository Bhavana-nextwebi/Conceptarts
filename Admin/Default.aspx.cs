using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

public partial class Admin_Default : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["ca_aid"] != null)
        {
            Response.Redirect("dashboard.aspx");
        }
        else
        {
            if (Request.Cookies["ca_lid"] != null)
            {
                Response.Redirect("lock-screen.aspx");
            }
        }
    }

    public void LockId()
    {
        if (Request.Cookies["ca_lid"] != null)
        {
            Response.Cookies["ca_lid"].Expires = CommonModel.UTCTime().AddDays(-5);
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                txtOTP.Text = "";
                CreateUser inputs = new CreateUser();
                inputs.UserId = txtUserName.Text.Trim();
                inputs.Password = CommonModel.Encrypt(txtPassword.Text.Trim());
                CreateUser logins = CreateUser.Login(con, inputs);
                if (logins.UserGuid != null)
                {
                    if (logins.Status == "Blocked")
                    {
                        lblStatus.Text = "User-Id is temporarily blocked by admin. Please contact to Admin ";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                    else if (logins.Status == "Active")
                    {
                        if (logins.UserRole.ToLower() == "admin")
                        {
                            LockId();
                       
                            HttpCookie cookie = new HttpCookie("ca_aid");
                            cookie.Value = logins.UserGuid;

                            //this cookie is to validate password key
                            HttpCookie cookie_pass_key = new HttpCookie("ca_pkv");
                            cookie_pass_key.Value = logins.PassKey;
                            if (chkLogKeep.Checked == true)
                            {
                                cookie.Expires = CommonModel.UTCTime().AddDays(15);
                                cookie_pass_key.Expires = CommonModel.UTCTime().AddDays(15);
                            }
                            else
                            {
                                cookie.Expires = CommonModel.UTCTime().AddDays(1);
                                cookie_pass_key.Expires = CommonModel.UTCTime().AddDays(1);
                            }
                            CreateUser.UpdateLastLoginTime(con, logins.UserGuid);
                            Response.Cookies.Add(cookie);
                            Response.Cookies.Add(cookie_pass_key);
                            lblStatus.Text = "Login success";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                            switch (logins.UserRole.ToLower())
                            {
                                case "admin":
                                    Response.Redirect("dashboard.aspx");
                                    break;
                                default:
                                    Response.Redirect("dashboard.aspx");
                                    break;
                            }
                        }
                        else
                        {
                            if (logins.ContactNo != "" && logins.ContactNo != null)
                            {
                                Random r = new Random();
                                var OTP = r.Next().ToString().Substring(0, 6);
                                //SMSServices.SendOTPSMS(logins.ContactNo, OTP);
                                CreateUser cr = new CreateUser();
                                cr.UserGuid = logins.UserGuid;
                                cr.OTP = OTP;
                                cr.OTPExpiry = CommonModel.UTCTime().AddMinutes(2).ToString();
                                int res = CreateUser.UpdateOTPDetails(con, cr);
                                if (res > 0)
                                {
                                    divOTP.Visible = true;
                                    lblStatus.Text = "OTP sent to registered mobile number.";
                                    lblStatus.Attributes.Add("class", "alert alert-success");
                                }
                            }
                            else
                            {
                                lblStatus.Text = "Contact Number is changed by admin. Please contact to Admin ";
                                lblStatus.Attributes.Add("class", "alert alert-danger");
                            }
                        }

                        #region Code before - 06/09/2022
                        //LockId();
                        //HttpCookie cookie = new HttpCookie("ca_aid");
                        //cookie.Value = logins.UserGuid;

                        ////this cookie is to validate password key
                        //HttpCookie cookie_pass_key = new HttpCookie("ca_pkv");
                        //cookie_pass_key.Value = logins.PassKey;
                        //if (chkLogKeep.Checked == true)
                        //{
                        //    cookie.Expires = CommonModel.UTCTime().AddDays(15);
                        //    cookie_pass_key.Expires = CommonModel.UTCTime().AddDays(15);
                        //}
                        //else
                        //{
                        //    cookie.Expires = CommonModel.UTCTime().AddDays(1);
                        //    cookie_pass_key.Expires = CommonModel.UTCTime().AddDays(1);
                        //}
                        //CreateUser.UpdateLastLoginTime(con, logins.UserGuid);
                        //Response.Cookies.Add(cookie);
                        //Response.Cookies.Add(cookie_pass_key);
                        //lblStatus.Text = "Login success";
                        //lblStatus.Attributes.Add("class", "alert alert-success");
                        //switch (logins.UserRole.ToLower())
                        //{
                        //    case "admin":
                        //        Response.Redirect("dashboard.aspx");
                        //        break;
                        //    default:
                        //        Response.Redirect("dashboard.aspx");
                        //        break;
                        //}
                        #endregion
                    }
                    else
                    {
                        lblStatus.Text = "User-Id or Password incorrect";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    lblStatus.Text = "User-Id or Password incorrect";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                var otp = txtOTP.Text.Trim();
                CreateUser logins = CreateUser.GetOTPDetails(con, otp);
                if (logins.UserGuid != null)
                {
                    if (logins.Status == "Blocked")
                    {
                        lblStatus.Text = "User-Id is temporarily blocked by admin. Please contact to Admin ";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                    else if (logins.Status == "Active")
                    {
                        var cdt = CommonModel.UTCTime();
                        if (cdt <= Convert.ToDateTime(logins.OTPExpiry))
                        {
                            LockId();
                            HttpCookie cookie = new HttpCookie("ca_aid");
                            cookie.Value = logins.UserGuid;

                            //this cookie is to validate password key
                            HttpCookie cookie_pass_key = new HttpCookie("ca_pkv");
                            cookie_pass_key.Value = logins.PassKey;
                            if (chkLogKeep.Checked == true)
                            {
                                cookie.Expires = CommonModel.UTCTime().AddDays(15);
                                cookie_pass_key.Expires = CommonModel.UTCTime().AddDays(15);
                            }
                            else
                            {
                                cookie.Expires = CommonModel.UTCTime().AddDays(1);
                                cookie_pass_key.Expires = CommonModel.UTCTime().AddDays(1);
                            }
                            CreateUser.UpdateLastLoginTime(con, logins.UserGuid);
                            Response.Cookies.Add(cookie);
                            Response.Cookies.Add(cookie_pass_key);
                            lblStatus.Text = "Login success";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                            switch (logins.UserRole.ToLower())
                            {
                                case "admin":
                                    Response.Redirect("dashboard.aspx");
                                    break;
                                default:
                                    Response.Redirect("dashboard.aspx");
                                    break;
                            }
                        }
                        else
                        {
                            lblStatus.Text = "OTP expired";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "User-Id or Password incorrect";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    lblStatus.Text = "Invalid OTP";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }
}