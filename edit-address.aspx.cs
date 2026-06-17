using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class edit_address : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        lblStatus.Visible = false;
        if (!IsPostBack)
        {
            GetUserAddress();
        }
    }
    public void GetUserAddress()
    {
        try
        {
            List<UserAddress> address = UserDetails.GetLoggedUserAddress(conGV, Request.Cookies["ca_i"].Value);
            if (address.Count > 0)
            {
                txtLName.Text = address[0].LastName;
                txtZip.Text = address[0].Zip;
                txtAddress1.Text = address[0].AddressLine1;
                txtAddress2.Text = address[0].AddressLine2;
                txtCity.Text = address[0].City;
                txtState.Text = address[0].State;
                txtCountry.Text = address[0].Country;
                txtFName.Text = address[0].FirstName;
                txtEmail.Text = address[0].Email;
                txtMobile.Text = address[0].Phone;
                txtland.Text = address[0].Landmark;
                btnSubmit.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserAddress", ex.Message);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                lblStatus.Visible = true;
                UserAddress ua = new UserAddress();
                ua.FirstName = txtFName.Text.Trim();
                ua.LastName = txtLName.Text.Trim();
                ua.ShortName = "My Address";
                ua.Status = "Active";
                ua.UserGuid = Request.Cookies["ca_i"].Value;
                ua.Zip = txtZip.Text.Trim();
                ua.Email = txtEmail.Text.Trim();
                ua.Phone = txtMobile.Text.Trim();
                ua.AddedOn = TimeStamps.UTCTime();
                ua.AddedIp = CommonModel.IPAddress();
                ua.AddressLine1 = txtAddress1.Text.Trim();
                ua.AddressLine2 = txtAddress2.Text.Trim();
                ua.City = txtCity.Text.Trim();
                ua.Country = txtCountry.Text.Trim();
                ua.State = txtState.Text.Trim();
                ua.Landmark = txtland.Text.Trim();
                int exAD = UserDetails.UpdateUserAddress(conGV, ua);
                if (exAD > 0)
                {
                    lblStatus.Text = "Address updated successfully";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                }
                else
                {
                    lblStatus.Text = "There is some problem now. Please try after some time";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Visible = true;
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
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
}