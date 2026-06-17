using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class contact_us : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void submit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = false;
        try
        {
            if (Page.IsValid)
            {
                lblStatus.Visible = true;
                if (Convert.ToString(Session["captchanum"]) != txtCaptcha.Text.Trim())
                {
                    lblStatus.Text = "Invalid capcha!";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                else
                {
                    ContactUs cat = new ContactUs();
                    cat.UserName = txtName.Text.Trim();
                    cat.EmailId = txtEmail.Text.Trim();
                    cat.ContactNo = txtphone.Text.Trim();
                    cat.city = txtCity.Text.Trim();
                    cat.Message = txtMessage.Text.Trim();
                    int result = ContactUs.InserContactUs(con, cat);
                    if (result > 0)
                    {
                        txtName.Text = txtEmail.Text = txtphone.Text = txtCity.Text = txtMessage.Text = "";
                        Emails.ContactRequest(cat);
                        lblStatus.Text = "Your query posted successfully. We will get back you soon...";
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
        catch (Exception ex)
        {
            lblStatus.Visible = true;
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }
    void FillCapctha()
    {
        try
        {
            Image1.ImageUrl = "capcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {
            throw;
        }
    }
}