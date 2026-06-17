using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class change_password : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        lblStatus.Visible = false;

    }
    protected void logout_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Cookies["ca_i"].Expires = TimeStamps.UTCTime().AddDays(-5);
            Session.Abandon();
            Session.Clear();
            Response.Redirect("/login");
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "lnkLogout_Click", ex.Message);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                lblStatus.Visible = true;
                UserDetails inputs = new UserDetails();
                inputs.UserGuid = Request.Cookies["ca_i"].Value;
                inputs.Password = txtOld.Text.Trim();
                string logins = UserDetails.ChangePassword(conGV, inputs, txtNew.Text.Trim());
                if (logins == "Success")
                {
                    lblStatus.Text = "Password updated successfully";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                }
                else if (logins == "MisMatch")
                {
                    lblStatus.Text = "Current password incorrect.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
                else if (logins == "Error")
                {
                    lblStatus.Text = "There is a problem. Please try again after some time.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
                else
                {
                    lblStatus.Text = "There is a problem. Please try again after some time.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Visible = true;
            lblStatus.Text = "There is a problem. Please try again after some time.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }

    }
}