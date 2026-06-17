using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

public partial class Admin_write_blog : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "", strThumbImage2 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        //lblStatus.Visible = false;
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetBlogDetails();
            }
        }
    }

    public void GetBlogDetails()
    {
        try
        {
            List<Blogs> pro = Blogs.GetBlogById(conGV, Convert.ToInt32(Request.QueryString["id"]));
            if (pro.Count > 0)
            {
                btnSave.Text = "Update";
                addBlog.Visible = true;
                txtBlogName.Text = pro[0].Title;
                txtURL.Text = pro[0].Url;
                txtDesc.Text = pro[0].FullDesc;
                txtPostedBy.Text = pro[0].PostedBy;
                txtPageTitle.Text = pro[0].PageTitle;
                txtMetaKeys.Text = pro[0].MetaKey;
                txtMetaDesc.Text = pro[0].MetaDesc;
                txtShortDesc.Text = pro[0].ShortDesc;
                txtDesc.Text = pro[0].FullDesc;
                txtDate.Text = pro[0].PostedOn.ToString("dd/MMM/yyyy");
                if (pro[0].ImageUrl.Trim() != "")
                {
                    strThumbImage = "<img src='/" + pro[0].ImageUrl.Trim() + "' style='max-height:60px;' />";
                    lblThumb.Text = pro[0].ImageUrl.Trim();
                    reqFileUpload1.Visible = false;
                }
                if (pro[0].DetailImage.Trim() != "")
                {
                    strThumbImage2 = "<img src='/" + pro[0].DetailImage.Trim() + "' style='max-height:60px;' />";
                    lblThumb1.Text = pro[0].DetailImage.Trim();
                    reqFileUpload2.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlogDetails", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            lblStatus.Visible = false;

            if (Page.IsValid)
            {
                lblStatus.Visible = true;
                string resmsg = CheckImageFormat();
                if (resmsg == "Format")
                {
                    lblStatus.Text = "Invalid image format.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                else if (resmsg == "Size")
                {
                    lblStatus.Text = "Thumb image size should be 368*300 px";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;

                }

                string resmsg1 = CheckImageFormat1();
                if (resmsg1 == "Format")
                {
                    lblStatus.Text = "Invalid image format.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                else if (resmsg1 == "Size")
                {
                    lblStatus.Text = "Detail image size should be 970*451 px";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;

                }

                string pageName = Path.GetFileName(Request.Path);
                Blogs pro = new Blogs();
                pro.Title = txtBlogName.Text.Trim();
                pro.Url = Regex.Replace(txtURL.Text.Trim(), @"[^0-9a-zA-Z-]+", "-");
                pro.PostedBy = txtPostedBy.Text.Trim();
                pro.PostedOn = txtDate.Text == "" ? CommonModel.UTCTime() : Convert.ToDateTime(txtDate.Text);
                pro.PageTitle = txtPageTitle.Text;
                pro.MetaKey = txtMetaKeys.Text;
                pro.MetaDesc = txtMetaDesc.Text;
                pro.FullDesc = txtDesc.Text;
                pro.ShortDesc = txtShortDesc.Text;
                pro.ImageUrl = UploadImage();
                pro.DetailImage = UploadImage1();
                string aid = Request.Cookies["ca_aid"].Value;
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", aid))
                    {
                        pro.Id = Convert.ToInt32(Request.QueryString["id"]);
                        pro.UpdatedBy = aid;
                        int result = Blogs.UpdateBlog(conGV, pro);
                        if (result > 0)
                        {
                            lblStatus.Text = "Blog updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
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
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", aid))
                    {
                        pro.AddedBy = aid;
                        pro.Status = "Active";
                        pro.AddedIp = CommonModel.IPAddress();
                        pro.AddedOn = CommonModel.UTCTime();
                        int result = Blogs.WriteBlog(conGV, pro);
                        if (result > 0)
                        {
                            //pro.Id = result;
                            txtBlogName.Text = txtDesc.Text = txtPostedBy.Text = txtDate.Text = txtMetaDesc.Text = txtMetaKeys.Text = txtPageTitle.Text = txtShortDesc.Text = txtURL.Text = "";
                            lblStatus.Text = "Blog added successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                GetBlogDetails();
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

    public string CheckImageFormat()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload1.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower());

            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                if (fileExtension == ".webp")
                {
                    return thumbImage;
                }
                else
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload1.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    if (bmpPostedImageBig.Height != 368 && bmpPostedImageBig.Width != 300)
                    {
                        return "Size";
                    }
                }

            }
            else
            {
                return "Format";
            }
        }
        #endregion
        return thumbImage;
    }

    public string UploadImage()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload1.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-blogThumb".Replace(" ", "-").Replace(".", "");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            try
            {
                if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblThumb.Text))))
                {
                    File.Delete(Server.MapPath("~/" + Convert.ToString(lblThumb.Text)));
                }
            }
            catch (Exception eeex)
            {
                CommonModel.CaptureException(Request.Url.PathAndQuery, "CategoryUploadImage", eeex.Message);
                return lblThumb.Text;
            }

            if (fileExtension == ".webp")
            {
                FileUpload1.SaveAs(iconPath);

            }
            else if (fileExtension == ".gif")
            {
                FileUpload1.SaveAs(iconPath);

            }
            else
            {
                System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload1.PostedFile.InputStream);
                System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                if (fileExtension == ".png")
                {
                    CommonModel.Savepng(iconPath, objImagesmallBig, 99);
                }
                else { CommonModel.SaveJpeg(iconPath, objImagesmallBig, 99); }
            }
            thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
        }
        else
        {
            thumbImage = lblThumb.Text;
        }
        #endregion
        return thumbImage;
    }

    public string CheckImageFormat1()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload2.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload2.PostedFile.FileName.ToLower());

            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                if (fileExtension == ".webp")
                {

                    return thumbImage;
                }
                else
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload2.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    if (bmpPostedImageBig.Height != 451 && bmpPostedImageBig.Width != 970)
                    {
                        return "Size";
                    }
                }

            }
            else
            {
                return "Format";
            }
        }
        #endregion
        return thumbImage;
    }

    public string UploadImage1()
    {
        #region upload image
        string thumbImage = "";
        if (FileUpload2.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload2.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-blogDetail".Replace(" ", "-").Replace(".", "");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            try
            {
                if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblThumb1.Text))))
                {
                    File.Delete(Server.MapPath("~/" + Convert.ToString(lblThumb1.Text)));
                }
            }
            catch (Exception eeex)
            {
                CommonModel.CaptureException(Request.Url.PathAndQuery, "CategoryUploadImage", eeex.Message);
                return lblThumb1.Text;
            }

            if (fileExtension == ".webp")
            {
                FileUpload2.SaveAs(iconPath);

            }
            else if (fileExtension == ".gif")
            {
                FileUpload2.SaveAs(iconPath);

            }
            else
            {
                System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload2.PostedFile.InputStream);
                System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                if (fileExtension == ".png")
                {
                    CommonModel.Savepng(iconPath, objImagesmallBig, 99);
                }
                else { CommonModel.SaveJpeg(iconPath, objImagesmallBig, 99); }
            }
            thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
        }
        else
        {
            thumbImage = lblThumb1.Text;
        }
        #endregion
        return thumbImage;
    }


    protected void addBlog_Click(object sender, EventArgs e)
    {
        Response.Redirect("write-blog.aspx");
    }
}