using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_order_report : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strOrders = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnCancel.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnCancel, null) + ";");
        btnDelete.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDelete, null) + ";");
        btnDelivered.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDelivered, null) + ";");
        btnDispatch.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDispatch, null) + ";");
        btnExport.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnExport, null) + ";");
        if (!IsPostBack)
        {
            BindDetailedReport();
        }
    }
    public List<Orders> BindDetailedReport()
    {
        List<Orders> orders = null;
        try
        {
            strOrders = "";
            if (txtSearch.Text != "" || ddlStatus.SelectedIndex > 0 || ddlDay.SelectedIndex > 0 || txtFrom.Text != "" || txtTo.Text != "")
            {
                DateTime startDate = CommonModel.UTCTime().AddDays(-30);
                DateTime endDate = CommonModel.UTCTime();
                if (ddlDay.SelectedIndex > 0)
                {
                    switch (ddlDay.SelectedIndex)
                    {
                        case 1:
                            startDate = CommonModel.UTCTime().AddDays(-1);
                            endDate = CommonModel.UTCTime();
                            break;
                        case 2:
                            startDate = CommonModel.UTCTime().AddDays(-7);
                            endDate = CommonModel.UTCTime();
                            break;
                        case 3:
                            startDate = CommonModel.UTCTime().AddDays(-30);
                            endDate = CommonModel.UTCTime();
                            break;
                    }
                }
                if (txtFrom.Text != "" && txtTo.Text != "")
                {
                    orders = Reports.GetaAllOrders(conGV).Where(s => (txtSearch.Text == "" || s.OrderId == txtSearch.Text || s.UserName.Contains(txtSearch.Text) || s.EmailId.Contains(txtSearch.Text) || s.Contact.Contains(txtSearch.Text)) && (s.OrderOn.Date >= Convert.ToDateTime(txtFrom.Text).Date && s.OrderOn.Date <= Convert.ToDateTime(txtTo.Text).Date) && (ddlDay.SelectedItem.Value == "" || (s.OrderOn.Date >= startDate.Date && s.OrderOn.Date <= endDate.Date)) && (ddlStatus.SelectedItem.Value == "" || s.OrderStatus == ddlStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();
                }
                else
                {
                    orders = Reports.GetaAllOrders(conGV).Where(s => (txtSearch.Text == "" || s.OrderId == txtSearch.Text || s.UserName.Contains(txtSearch.Text) || s.EmailId.Contains(txtSearch.Text) || s.Contact.Contains(txtSearch.Text)) && (ddlDay.SelectedItem.Value == "" || (s.OrderOn.Date >= startDate.Date && s.OrderOn.Date <= endDate.Date)) && (ddlStatus.SelectedItem.Value == "" || s.OrderStatus == ddlStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();
                }
            }
            else
            {
                orders = Reports.GetaAllOrders(conGV).OrderByDescending(s => s.Id).ToList();
            }
            if (orders.Count > 0)
            {
                msg.Visible = false;

                myTable.DataSource = orders;
                myTable.DataBind();
                myTable.Visible = true;
            }
            else
            {
                myTable.Visible = false;
                msg.Visible = true;
                msg.Text = "<span style='margin-top:35px !important;'>Data not Found...</span>";

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindDetailedReport", ex.Message);
        }
        return orders;
    }
    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_RowDeleting", ex.Message);
        }
    }
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            myTable.PageIndex = e.NewPageIndex;
            BindDetailedReport();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_PageIndexChanging", ex.Message);
        }
    }
    protected void myTable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = myTable.DataKeys[e.Row.RowIndex].Values["OrderStatus"].ToString();
                Label lbl = (Label)e.Row.FindControl("lblOrderStatus");
                lbl.Text = status;
                switch (status)
                {
                    case "Initiated":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-warning");
                        break;
                    case "In-Process":
                        lbl.Attributes.Add("class", " badge outline-badge-info shadow");
                        break;
                    case "Cancelled":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-danger");
                        break;
                    case "Dispatched":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-primary");
                        break;
                    case "Delivered":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-success");
                        break;
                }
                string ps = myTable.DataKeys[e.Row.RowIndex].Values["PaymentStatus"].ToString();
                Label lblps = (Label)e.Row.FindControl("lblPaymentStatus");
                lblps.Text = ps;
                string cls = "";
                switch (ps)
                {
                    case "Initiated":
                        cls = "shadow badge badge-warning";
                        break;
                    case "Paid":
                        cls = "shadow badge badge-success";
                        break;
                    case "Not Paid":
                        cls = "shadow badge badge-primary";
                        break;
                    case "Failed":
                        cls = "shadow badge badge-danger";
                        break;
                }
                lblps.Attributes.Add("class", cls);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "myTable_RowDataBound", ex.Message);
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindDetailedReport();
    }
    protected void btnDispatch_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                int i = 0;
                foreach (GridViewRow gd in myTable.Rows)
                {
                    CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                    if (chk.Checked)
                    {
                        string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                        i += Reports.DispatchOrder(conGV, oGuid, txtDeliveryPersonName.Text.Trim(), txtDeliveryPersonNumber.Text.Trim(), txtLink.Text.Trim());
                        Reports.SendToUserMail(conGV, oGuid, "dispatch", txtDeliveryPersonName.Text.Trim(), txtDeliveryPersonNumber.Text.Trim(), txtLink.Text.Trim());
                    }
                }
                lblStatus.Text = i + " Rows updated";
                lblStatus.Attributes.Add("class", "alert alert-success");
                txtDeliveryPersonName.Text = ""; txtDeliveryPersonNumber.Text = "";
                BindDetailedReport();
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDispatch_Click", ex.Message);
        }
    }
    protected void btnDelivered_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                int i = 0;
                foreach (GridViewRow gd in myTable.Rows)
                {
                    CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                    if (chk.Checked)
                    {
                        string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                        i += Reports.DeliveredOrder(conGV, oGuid, Convert.ToDateTime(txtDeliveredDate.Text.Trim()));
                        Reports.SendToUserMail(conGV, oGuid, "deliver", "", "", "");
                    }
                }
                lblStatus.Text = i + " Rows updated";
                lblStatus.Attributes.Add("class", "alert alert-success");
                BindDetailedReport();
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelivered_Click", ex.Message);
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                    i += Reports.CancelOrder(conGV, oGuid);
                    Reports.SendToUserMail(conGV, oGuid, "cancel", "", "", "");
                }
            }
            if (i > 0)
            {
                lblStatus.Text = i + " Rows Cancelled";
                lblStatus.Attributes.Add("class", "alert alert-success");
                BindDetailedReport();
            }
            else
            {
                lblStatus.Text = " Please select the Rows";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }


        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnCancel_Click", ex.Message);
        }
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                    i += Reports.DeleteOrder(conGV, oGuid);
                }
            }
            if (i > 0)
            {
                lblStatus.Text = i + " Rows updated";
                lblStatus.Attributes.Add("class", "alert alert-success");
                BindDetailedReport();
            }
            else
            {
                lblStatus.Text = " Please select the Rows";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelete_Click", ex.Message);
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Orders.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView GridView1 = new GridView();

            GridView1.AllowPaging = false;
            GridView1.DataSource = BindDetailedReport();
            GridView1.DataBind();

            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnExport_Click", ex.Message);
        }
    }
}