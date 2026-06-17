using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class register : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public bool CheckEmail()
    {
        lblStatus.Visible = true;
        bool result = false;
        try
        {
            UserDetails ud = UserDetails.CheckUserByEmail(conGV, txtEmail.Text);
            if (ud.UserGuid != null)
            {
                if (ud.Status == "Unverified")
                {
                    lblStatus.Text = "Please confirm your email address to complete sign up process.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    Emails.SendEmailVerifyLink(txtEmail.Text, ud.FirstName, ConfigurationManager.AppSettings["domain"] + "/verify-email.aspx?u=" + ud.UserGuid);
                    result = true;
                }
                else
                {
                    lblStatus.Text = "Email Already registered. Try with a different email id";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    result = true;
                }

            }

        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindYears", ex.Message);
        }
        return result;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                if (CheckEmail() == false)
                {
                    string uGuid = Guid.NewGuid().ToString();

                    DateTime dts = TimeStamps.UTCTime();

                    //txtUGuid.Value = uGuid;
                    UserDetails ud = new UserDetails();
                    ud.UserGuid = uGuid;
                    ud.Gender = "";
                    ud.Gender = "";
                    ud.FirstName = txtFName.Text.Trim();
                    ud.LastName = txtLName.Text.Trim();
                    ud.ContactNo = txtMobile.Text.Trim();
                    ud.EmailId = txtEmail.Text.Trim();
                    ud.Password = CommonModel.Encrypt(txtPassword.Text);
                    //ud.DOB = txtDob.Text;
                    ud.DOB = "";
                    ud.Subscribed = "";
                    ud.AddedIp = CommonModel.IPAddress();
                    ud.AddedOn = TimeStamps.UTCTime();
                    ud.ForgotId = "";
                    ud.LastLoggedIn = TimeStamps.UTCTime();
                    ud.LastLoggedIp = CommonModel.IPAddress();
                    ud.Status = "Unverified";
                    int exUD = UserDetails.CreateUser(conGV, ud);
                    if (exUD > 0)
                    {
                        UserAddress ua = new UserAddress();
                        ua.FirstName = txtFName.Text.Trim();
                        ua.LastName = txtLName.Text.Trim();
                        ua.Phone = txtMobile.Text.Trim();
                        ua.Email = txtEmail.Text.Trim();
                        ua.ShortName = "My Address";
                        ua.Status = "Active";
                        ua.UserGuid = uGuid;
                        ua.Zip = "";
                        ua.AddedOn = TimeStamps.UTCTime();
                        ua.AddedIp = CommonModel.IPAddress();
                        ua.AddressLine1 = "";
                        ua.AddressLine2 = "";
                        //ua.City = txtCity.Text;
                        ua.City = "";
                        ua.State = "";
                        ua.Landmark = "";
                        ua.Country = "India";
                        int exAD = UserDetails.AddUserAddress(conGV, ua);
                        if (exAD > 0)
                        {
                             Emails.SendEmailVerifyLink(txtEmail.Text, txtFName.Text, ConfigurationManager.AppSettings["domain"] + "/verify-email.aspx?u=" + uGuid);

                            txtMobile.Text = txtEmail.Text = txtFName.Text = txtLName.Text = txtMobile.Text = "";

                            lblStatus.Text = "Successfully registered. Please confirm your email address to complete sign up process.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}