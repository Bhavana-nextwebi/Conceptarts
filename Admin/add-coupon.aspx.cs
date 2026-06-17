using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_add_coupon : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllCoupon();
        if (!IsPostBack)
        {
            txtDate.Attributes.Add("min", CommonModel.UTCTime().ToString("yyyy-MM-dd"));
            if (Request.QueryString["id"] != null)
            {
                GetCoupon();
            }
        }
    }
    public void GetAllCoupon()
    {
        try
        {
            strColors = "";
            List<CouponCode> couponCodes = CouponCode.GetAllCoupon(conGV).OrderByDescending(s => Convert.ToDateTime(s.AddedOn)).ToList();
            int i = 0;
            foreach (CouponCode coupon in couponCodes)
            {
                strColors += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + coupon.CType + @"</td><td>" + coupon.CValue + @"</td><td>" + coupon.CCode + @"</td><td>" + coupon.ExpiryDate.ToString("dd/MMM/yyyy") + @"</td>
                                                  <td><a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Added By : " + coupon.AddedBy + @"' >" + coupon.AddedOn.ToString("dd/MMM/yyyy hh:mm tt") + @"</a></td>  
                                                <td class='text-center'> 
                                                    <a href='add-coupon.aspx?id=" + coupon.Id + @"' class='bs-tooltip' data-id='" + coupon.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                         <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + coupon.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                         <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCoupon", ex.Message);
        }
    }
    public void GetCoupon()
    {
        try
        {
            CouponCode coupon = CouponCode.GetAllCoupon(conGV).Where(s => s.Id == Convert.ToInt32(Request.QueryString["id"])).FirstOrDefault();
            if (coupon != null)
            {
                btnSave.Text = "Update";
                addCoupon.Visible = true;
                txtCode.Text = coupon.CCode;
                txtDate.Text = coupon.ExpiryDate.ToString("dd/MMM/yyyy");
                txtValue.Text = coupon.CValue;
                ddlType.SelectedIndex = ddlType.Items.IndexOf(ddlType.Items.FindByText(coupon.CType));
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCoupon", ex.Message);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                lblStatus.Visible = true;
                if (Convert.ToInt32(txtValue.Text) != 0)
                {
                    if (ddlType.SelectedItem.Text == "Percentage")
                    {
                        if (Convert.ToInt32(txtValue.Text) > 100)
                        {
                            lblStatus.Text = "Percentage of offer cannot exceed 100%";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                            return;
                        }
                    }
                    string pageName = Path.GetFileName(Request.Path);
                    CouponCode coupon = new CouponCode();
                    coupon.CType = ddlType.SelectedItem.Text;
                    coupon.CCode = txtCode.Text;
                    coupon.CValue = txtValue.Text;
                    coupon.ExpiryDate = txtDate.Text == "" ? CommonModel.UTCTime() : Convert.ToDateTime(txtDate.Text);
                    coupon.UpdatedBy = Request.Cookies["ca_aid"].Value;

                    List<CouponCode> res = CouponCode.GetAllCoupon(conGV).Where(s => s.CCode.ToLower().ToString() == txtCode.Text.Trim().ToLower().ToString()).ToList();
                    if (btnSave.Text == "Update")
                    {
                        if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["ca_aid"].Value))
                        {
                            if (res.Count > 0 && res[0].Id != Convert.ToInt32(Request.QueryString["id"]))
                            {
                                lblStatus.Text = "Coupon already exist...";
                                lblStatus.Attributes.Add("class", "alert alert-danger");
                            }
                            else
                            {
                                coupon.Id = Convert.ToInt32(Request.QueryString["id"]);
                                int result = CouponCode.UpdateCouponCode(conGV, coupon);
                                if (result > 0)
                                {
                                    GetAllCoupon();
                                    lblStatus.Text = "Coupon updated successfully.";
                                    lblStatus.Attributes.Add("class", "alert alert-success");
                                }
                                else
                                {
                                    lblStatus.Text = "There is some problem now. Please try after some time";
                                    lblStatus.Attributes.Add("class", "alert alert-danger");
                                }
                            }
                        }
                        else
                        {
                            lblStatus.Text = "Access denied. Contact to your administrator";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["ca_aid"].Value))
                        {
                            coupon.AddedBy = Request.Cookies["ca_aid"].Value;
                            if (res.Count > 0)
                            {
                                lblStatus.Text = "Coupon already exist...";
                                lblStatus.Attributes.Add("class", "alert alert-danger");
                            }
                            else
                            {
                                int result = CouponCode.InsertCouponCode(conGV, coupon);
                                if (result > 0)
                                {
                                    GetAllCoupon();
                                    txtDate.Text = txtCode.Text = txtValue.Text = "";
                                    lblStatus.Text = "Coupon added successfully.";
                                    lblStatus.Attributes.Add("class", "alert alert-success");
                                }
                                else
                                {
                                    lblStatus.Text = "There is some problem now. Please try after some time";
                                    lblStatus.Attributes.Add("class", "alert alert-danger");
                                }
                            }
                        }
                        else
                        {
                            lblStatus.Text = "Access denied. Contact to your administrator";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                }
                else
                {
                    lblStatus.Text = "Coupon value must be Greater than 0";

                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }

            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-coupon.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                CouponCode cat = new CouponCode();
                cat.Id = Convert.ToInt32(id);
                cat.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                int exec = CouponCode.DeleteCouponCode(conGV, cat);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }

    protected void addCoupon_Click(object sender, EventArgs e)
    {
        Response.Redirect("add-coupon.aspx");
    }
}