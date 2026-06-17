using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _add_products : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "", strHoverImage = "", strMobileImage = "", strCourseSylabus = "", strInternImage1 = "", strInternImage2 = "", strCertImage = "", strCourseImage = "", strBannerImage = "", strCategory = "";
    public string strProdSeo = "", strProdFaqs = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        btnSeo.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSeo, null) + ";");
        if (!IsPostBack)
        {
            BindCategories();
            idPid.Value = Guid.NewGuid().ToString();
            if (Request.QueryString["id"] != null)
            {
                idTabGallery.Visible = idTabSeo.Visible = true;
                idPid.Value = Request.QueryString["id"];
                GetProductDetails();
            }
        }
    }

    #region Product region
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        //BindSubCategories();
        if (Request.QueryString["id"] != null)
        {
            idTabGallery.Visible = idTabSeo.Visible = true;
            idPid.Value = Request.QueryString["id"];
            GetEditProductDetails();
        }
    }

    public void BindCategories()
    {
        try
        {
            List<Category> comps = Category.GetAllCategory(conGV);
            if (comps.Count > 0)
            {
                ddlCategory.Items.Clear();
                ddlCategory.DataSource = comps;
                ddlCategory.DataValueField = "CategoryName";
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataBind();
            }
            ddlCategory.Items.Insert(0, new ListItem("Select Category", ""));
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCategories", ex.Message);
        }
    }
    public void GetProductDetails()
    {
        try
        {
            ProductDetails pds = ProductDetails.GetProductDetailsById(conGV, Convert.ToInt32(Request.QueryString["id"]));
            if (pds != null)
            {
                btnSave.Text = "Update";
                addProduct.Visible = true;
                ddlCategory.SelectedIndex = ddlCategory.Items.IndexOf(ddlCategory.Items.FindByValue(pds.Category));
                ddlBrand.SelectedIndex = ddlBrand.Items.IndexOf(ddlBrand.Items.FindByValue(pds.Brand));
                txtProdName.Text = pds.ProductName;
                txtURL.Text = pds.ProductUrl;
                txtShort.Text = pds.ShortDesc;
                txtProductDesc.Text = pds.FullDesc;
                txtPTitle.Text = pds.PageTitle;
                txtMetaDesc.Text = pds.MetaDesc;
                txtMKeys.Text = pds.MetaKey;
                txtSKUCode.Text = pds.SKUCode;
                txtTag.Text = pds.ProductTag;
                txtSize.Text = pds.ProductSize;
                txtShape.Text = pds.ProductShape;
                txtactual.Text = pds.ProductActualPrice;
                txtdiscount.Text = pds.ProductDiscountPrice;
                txtInformationDesc.Text = pds.InformationlDesc;


                chkInStock.Checked = pds.InStock == "Yes" ? true : false;
                chbDispHome.Checked = pds.Status == "Active" ? true : false;
                chkFeatured.Checked = pds.Featured == "Yes" ? true : false;
                chkBestSeller.Checked = pds.BestSeller == "Yes" ? true : false;



                if (pds.ProductImage != "")
                {
                    strBannerImage = "<img src='/" + pds.ProductImage + "' style='max-height:60px;margin-bottom:10px;' />";
                    lblThumb.Text = pds.ProductImage;
                }
                if (pds.ProductHoverImage != "")
                {
                    strHoverImage = "<img src='/" + pds.ProductHoverImage + "' style='max-height:60px;margin-bottom:10px;' />";
                    lblThumb1.Text = pds.ProductHoverImage;
                }
                ddlSubCategory.SelectedIndex = ddlSubCategory.Items.IndexOf(ddlSubCategory.Items.FindByValue(pds.SubCategory));
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCategory", ex.Message);
        }
    }
    public void GetEditProductDetails()
    {
        try
        {
            ProductDetails pds = ProductDetails.GetProductDetailsById(conGV, Convert.ToInt32(Request.QueryString["id"]));
            if (pds != null)
            {
                if (pds.ProductImage != "")
                {
                    strBannerImage = "<img src='/" + pds.ProductImage + "' style='max-height:60px;margin-bottom:10px;' />";
                    lblThumb.Text = pds.ProductImage;
                }
                if (pds.ProductHoverImage != "")
                {
                    strHoverImage = "<img src='/" + pds.ProductHoverImage + "' style='max-height:60px;margin-bottom:10px;' />";
                    lblThumb1.Text = pds.ProductHoverImage;
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetEditProductDetails", ex.Message);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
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
                    lblStatus.Text = "Thumb image size should be 270*270 px";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;

                }
                string resmsg2 = CheckImageFormat2();
                if (resmsg2 == "Format")
                {
                    lblStatus.Text = "Invalid image format.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                else if (resmsg2 == "Size")
                {
                    lblStatus.Text = "Detail image size should be 270*270 px";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;

                }

                string pageName = Path.GetFileName(Request.Path);
                ProductDetails cat = new ProductDetails();
                cat.Category = ddlCategory.SelectedItem.Value;
                cat.ProductName = txtProdName.Text.Trim();
                cat.ProductUrl = Regex.Replace(txtURL.Text.Trim(), @"[^0-9a-zA-Z-]+", "-");
                cat.ProductTag = txtTag.Text.Trim();
                cat.ProductSize = txtSize.Text.Trim();
                cat.ProductShape = txtShape.Text.Trim();
                cat.SKUCode = txtSKUCode.Text.Trim();
                cat.ProductActualPrice = txtactual.Text.Trim();
                cat.ProductDiscountPrice = txtdiscount.Text.Trim();
                cat.FullDesc = txtProductDesc.Text.Trim();
                cat.InformationlDesc = txtInformationDesc.Text.Trim();
                cat.InStock = chkInStock.Checked ? "Yes" : "No";
                cat.Featured = chkFeatured.Checked ? "Yes" : "No";
                cat.BestSeller = chkBestSeller.Checked ? "Yes" : "No";
                cat.Status = chbDispHome.Checked ? "Active" : "Draft";
                cat.PageTitle = txtPTitle.Text;
                cat.MetaKey = txtMKeys.Text;
                cat.MetaDesc = txtMetaDesc.Text;
                cat.DisplayOrder = "10000";
                cat.UpdatedBy = Request.Cookies["ca_aid"].Value;
                string tags = "";
                cat.SubCategory = ddlSubCategory.SelectedItem.Value == "" ? "" : "";
                cat.Brand = ddlBrand.SelectedItem.Value == "" ? "" : "";
                cat.ShortDesc = "";
                cat.TaxGroup = "";



                cat.ProductTags = tags;

                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["ca_aid"].Value))
                    {
                        cat.Id = Convert.ToInt32(idPid.Value);
                        cat.ProductImage = UploadImage();
                        cat.ProductHoverImage = UploadImage2();
                        int result = ProductDetails.UpdateProductDetails(conGV, cat);
                        if (result > 0)
                        {
                            lblStatus.Text = "Product updated successfully.";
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
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["ca_aid"].Value))
                    {
                        if (!FileUpload1.HasFile)
                        {
                            lblStatus.Text = "Please select a product image to upload!";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                            return;
                        }
                        string pGuid = Guid.NewGuid().ToString();
                        cat.ProductGuid = pGuid;
                        cat.UpdatedOn = CommonModel.UTCTime();
                        cat.UpdatedIp = CommonModel.IPAddress();
                        int result = ProductDetails.InsertProductDetails(conGV, cat);
                        if (result > 0)
                        {
                            cat.ProductImage = UploadImage();
                            cat.ProductHoverImage = UploadImage2();
                            cat.Id = result;
                            ProductDetails.AddProductImage(conGV, cat);
                            ddlCategory.ClearSelection();
                            txtProdName.Text = txtURL.Text = txtPTitle.Text = txtMetaDesc.Text = txtMetaDesc.Text = "";
                            chbDispHome.Checked = false; chkInStock.Checked = false;

                            Response.Redirect("add-products.aspx?id=" + result);
                            lblStatus.Text = "Product added successfully.";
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
            }
            GetProductDetails();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    public string getLastId()
    {
        string id = "";
        int lid = ProductDetails.GetProductLastId(conGV);
        id = "ARP" + (lid.ToString().Length < 3 ? lid.ToString("000") : lid.ToString());
        return id;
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
                    if (bmpPostedImageBig.Height != 270 && bmpPostedImageBig.Width != 270)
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
            string fileExtension = Path.GetExtension(FileUpload1.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-Pro_img".Replace(" ", "-").Replace(".", "");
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

    public string CheckImageFormat2()
    {
        #region upload image
        string thumbImage1 = "";
        if (FileUpload2.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload2.PostedFile.FileName.ToLower());

            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                if (fileExtension == ".webp")
                {
                    return thumbImage1;
                }
                else
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(FileUpload2.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    if (bmpPostedImageBig.Height != 270 && bmpPostedImageBig.Width != 270)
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
        return thumbImage1;
    }
    public string UploadImage2()
    {
        #region upload image
        string thumbImage1 = "";
        if (FileUpload2.HasFile)
        {
            string fileExtension = Path.GetExtension(FileUpload2.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-Pro_img1".Replace(" ", "-").Replace(".", "");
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
            thumbImage1 = "UploadImages/" + ImageGuid1 + "" + fileExtension;
        }
        else
        {
            thumbImage1 = lblThumb1.Text;
        }
        #endregion
        return thumbImage1;
    }


    #endregion

    #region Product Prices
    [WebMethod(EnableSession = true)]
    public static List<ProductPrices> GetEditedProductPrices(string idPid)
    {
        List<ProductPrices> lpps = null;
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            lpps = ProductPrices.GetProductPriceByPId(conGV, idPid).OrderByDescending(s => Convert.ToDateTime(s.UpdatedOn)).ToList();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetEditedProductPrices", ex.Message);
        }
        return lpps;
    }

    [WebMethod(EnableSession = true)]
    public static string AddPrices(string pdid, string prid, string sz, string act, string dis)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            _add_products apds = new _add_products();
            ProductPrices cat = new ProductPrices();
            cat.ProductId = pdid;
            cat.ProductSize = sz;
            cat.ActualPrice = act;
            cat.DiscountPrice = dis;
            if (prid != "")
            {
                if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Edit", HttpContext.Current.Request.Cookies["ca_aid"].Value))
                {
                    cat.Id = Convert.ToInt32(prid);
                    cat.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                    int result = ProductPrices.UpdateProductPrice(conGV, cat);
                    if (result > 0)
                    {
                        x = "Updated";
                    }
                }
                else
                {
                    x = "permission";
                }
            }
            else
            {
                if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Add", HttpContext.Current.Request.Cookies["ca_aid"].Value))
                {
                    cat.AddedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                    cat.AddedIp = CommonModel.IPAddress();
                    cat.AddedOn = CommonModel.UTCTime();
                    cat.Status = "Active";
                    int result = ProductPrices.InsertProductPrice(conGV, cat);
                    if (result > 0)
                    {
                        x = "Inserted";
                    }
                }
                else
                {
                    x = "permission";
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
            return "";
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteProductPrices(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                ProductPrices pro = new ProductPrices();
                pro.Id = Convert.ToInt32(id);
                pro.Status = "Deleted";
                pro.UpdatedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                int exec = ProductPrices.DeleteProductPrice(conGV, pro);
                if (exec > 0)
                {
                    x = "Success";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductPrices", ex.Message);
        }
        return x;
    }
    #endregion

    #region product Seo
    protected void btnSeo_Click(object sender, EventArgs e)
    {
        lblProdSeo.Visible = true;
        try
        {
            string pageName = Path.GetFileName(Request.Path);
            ProductDetails cat = new ProductDetails();
            if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["ca_aid"].Value))
            {
                cat.Id = Convert.ToInt32(idPid.Value);
                cat.PageTitle = txtPTitle.Text;
                cat.MetaKey = txtMKeys.Text;
                cat.MetaDesc = txtMetaDesc.Text;
                cat.UpdatedBy = Request.Cookies["ca_aid"].Value;
                int result = ProductDetails.UpdateProductSeoDetails(conGV, cat);
                if (result > 0)
                {
                    lblProdSeo.Text = "Product SEO Updated successfully.";
                    lblProdSeo.Attributes.Add("class", "alert alert-success");
                }
                else
                {
                    lblProdSeo.Text = "There is some problem now. Please try after some time";
                    lblProdSeo.Attributes.Add("class", "alert alert-danger");
                }
            }
            else
            {
                lblProdSeo.Text = "Access denied. Contact to your administrator";
                lblProdSeo.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            lblProdSeo.Text = "There is some problem now. Please try after some time";
            lblProdSeo.Attributes.Add("class", "alert alert-danger");
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    #endregion

    #region product images
    [WebMethod]
    public static List<ProductGallery> GetGalleryImage(string id)
    {
        List<ProductGallery> tr = new List<ProductGallery>();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            tr = ProductGallery.GetProductGallery(conGV, id).OrderBy(x => Convert.ToInt32(x.GalleryOrder)).ToList();
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetGalleryImage", ex.Message);
        }
        return tr;
    }

    [WebMethod(EnableSession = true)]
    public static int ImageOrderUpdate(string id)
    {
        int status = 1;
        try
        {
            string[] str = id.Split('|');
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Edit", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    ProductGallery catG = new ProductGallery();
                    catG.Id = str[i] == "" ? 0 : Convert.ToInt32(str[i]);
                    catG.GalleryOrder = Convert.ToString(i);
                    catG.AddedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                    ProductGallery.UpdateProductGalleryOrder(conGV, catG);
                }
                status = 0;
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ImageOrderUpdate", ex.Message);
            status = 1;
        }

        return status;
    }

    [WebMethod(EnableSession = true)]
    public static string InsertGallery(string pid, string lnk, string tp)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Add", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                ProductGallery pi = new ProductGallery();
                pi.AddedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                pi.ProductId = Convert.ToString(pid);
                pi.GType = tp;
                pi.GalleryOrder = "1000";
                pi.Images = lnk;
                pi.Status = "Active";
                int res = ProductGallery.InsertProductGallery(conGV, pi);
                if (res > 0)
                {
                    x = "Success";
                }
            }
            else
            {
                x = "permission";
            }
        }
        catch (Exception ex)
        {
            x = "";
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ImageOrderUpdate", ex.Message);
        }

        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["ca_aid"].Value))
            {
                ProductGallery productGallery = new ProductGallery();
                productGallery.Id = Convert.ToInt32(id);
                productGallery.AddedBy = HttpContext.Current.Request.Cookies["ca_aid"].Value;
                productGallery.Status = "Deleted";
                int exec = ProductGallery.DeleteProductGallery(conGV, productGallery);
                if (exec > 0)
                {
                    x = "Success";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }
    #endregion

    protected void addProduct_Click(object sender, EventArgs e)
    {
        Response.Redirect("add-products.aspx");
    }
}