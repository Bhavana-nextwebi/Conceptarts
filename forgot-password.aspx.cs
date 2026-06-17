using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class forgot_password : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductName = "", strPrices = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                UserDetails details = UserDetails.CheckUserByEmail(conGV, txtEmail.Text.Trim());
                if (details.UserGuid != null)
                {
                    string forgot_id = Guid.NewGuid().ToString();
                    int exec = UserDetails.SetForgotId(conGV, details.UserGuid, forgot_id);
                    if (exec > 0)
                    {
                        int flag = Emails.SendPasswordReset(details.FirstName.Trim(), details.EmailId.Trim(), forgot_id);
                        if (flag == 1 && exec > 0)
                        {
                            lblStatus.Text = "Password reset link sent to your registered email address";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                }
                else
                {
                    lblStatus.Text = "E-mail address is not registered. ";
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