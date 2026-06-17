using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class my_profile : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["ca_i"] == null)
        {
            Response.Redirect("/login.aspx");
        }
        if (!IsPostBack)
        {
            GetUserDetails();
        }
    }
    public void GetUserDetails()
    {
        try
        {
            //List<UserDetails> uds = UserDetails.GetAllCustomers(conGV, Request.Cookies["ca_i"].Value);
            List<UserDetails> uds = UserDetails.GetAllCustomers(conGV, HttpContext.Current.Request.Cookies["ca_i"].Value);
            if (uds.Count > 0)
            {
                //UserName.InnerText = uds.FirstName + " " + uds.LastName;
                //string val = uds.Gender == "" ? ddlgender.SelectedValue = "0" : uds.Gender;
                if (uds[0].Gender != "")
                {
                    rblTitle.SelectedIndex = uds[0].Gender == "Male" ? 0 : 1;

                }
                txtFName.Text = uds[0].FirstName;
                txtLName.Text = uds[0].LastName;
                txtMobile.Text = uds[0].ContactNo;
                txtEmail.Text = uds[0].EmailId;
                txtEmail.ReadOnly = true;
                txtDate.Text = Convert.ToDateTime(uds[0].DOB).ToString("yyyy-MM-dd");
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(Request.Url.PathAndQuery, "GetUserDetails", ex.Message);
        }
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
    protected void Update_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {

                UserDetails uds = new UserDetails();
                uds.UserGuid = Request.Cookies["ca_i"].Value;
                uds.FirstName = txtFName.Text.Trim();
                uds.LastName = txtLName.Text.Trim();
                uds.ContactNo = txtMobile.Text.Trim();
                uds.Gender = rblTitle.SelectedItem.Text;
                uds.EmailId = txtEmail.Text;

                uds.DOB = Convert.ToString(txtDate.Text);
                int i = UserDetails.UpdateUserDetails(conGV, uds);
                if (i > 0)
                {
                    lblStatus.Text = "Profile updated successfully...";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                }
                else
                {
                    lblStatus.Text = "There is some problem now. Please try after some time.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Visible = true;
            lblStatus.Text = "There is some problem now. Please try after some time.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}