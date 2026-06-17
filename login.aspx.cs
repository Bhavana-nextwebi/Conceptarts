using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class login : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    public string strProductName = "", strPrices = "", strCheckOut = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");

        if (Request.QueryString["c"] != null)
        {
            strCheckOut = "?c=yes";
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                UserDetails ud = UserDetails.UserLogin(conGV, txtEmail.Text.Trim(), CommonModel.Encrypt(txtPassword.Text));
                if (ud.UserGuid != null)
                {
                    if (ud.Status == "Verified")
                    {
                        string uid = HttpContext.Current.Request.Cookies["ca_v"].Value;

                        UserDetails.UpdateLastLogDetails(conGV, ud.UserGuid);

                        lblStatus.Text = "Logged-in successfully.";
                        lblStatus.Attributes.Add("class", "alert alert-success");

                        //Storing user details in cookie
                        HttpCookie cookie = new HttpCookie("ca_i");
                        cookie.Value = Convert.ToString(ud.UserGuid);
                        cookie.Expires = TimeStamps.UTCTime().AddDays(30);
                        Response.Cookies.Add(cookie);
                        CartDetails.UpdateCartAfterLogin(conGV, uid, ud.UserGuid);

                        if (Request.QueryString["c"] != null)
                        {
                            Response.Redirect("/checkout.aspx");
                        }
                        else
                        {
                            Response.Redirect("/my-profile.aspx");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "E-mail address is not verified";
                        lblStatus.Attributes.Add("class", "alert alert-warning");
                    }
                }
                else
                {
                    lblStatus.Text = "E-mail address or password incorrect.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }


        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}