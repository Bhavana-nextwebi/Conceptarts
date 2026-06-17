using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
using System.Web;
//using static System.Net.Mime.MediaTypeNames;

public class ProductDetails
{
    public int Id { set; get; }
    public string Category { set; get; }
    public string SubCategory { set; get; }
    public string Brand { set; get; }
    public string PriceId { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string SKUCode { get; set; }
    public string ProductCount { get; set; }
    public string ProductActualPrice { get; set; }
    public string ProductDiscountPrice { get; set; }
    public string TaxGroup { get; set; }
    public string ProductGuid { get; set; }
    public string ProductName { get; set; }
    public string ProductTag { get; set; }
    public string ProductUrl { get; set; }
    public string ProductImage { get; set; }
    public string ProductHoverImage { get; set; }
    public string ProductTags { get; set; }
    public string ProductSize { get; set; }
    public string ProductShape { get; set; }
    public string InStock { get; set; }
    public string BestSeller { get; set; }
    public string Featured { get; set; }
    public List<ProductPrices> productprs { get; set; }
    public List<ProductGallery> productgly { get; set; }
    public List<ProductReviews> productrvs { get; set; }
    public int WishCount { get; set; }
    public string RelatedProducts { get; set; }
    public string ShortDesc { set; get; }
    public string FullDesc { set; get; }
    public string InformationlDesc { set; get; }
    public string DisplayOrder { set; get; }
    public string DisplayHome { set; get; }
    public string PageTitle { set; get; }
    public string MetaDesc { set; get; }
    public string MetaKey { set; get; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public DateTime UpdatedOn { set; get; }
    public DateTime ExpiryDate { get; set; }
    public string UpdatedIp { set; get; }
    public string UpdatedBy { set; get; }
    public string Status { set; get; }
    #region ProductDetails Methods
    public static DataTable GetAllrelatedProducts(SqlConnection conGV, string ids)
    {
        DataTable dt = new DataTable();
        try
        {
            string query = "select top 6 * from ProductDetails where Id in(" + ids + ") and Status='Active' order by productName";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                //productDetails = (from DataRow dr in dt.Rows
                //                  select new ProductDetails()
                //                  {
                //                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                //                      Category = Convert.ToString(dr["Category"]),
                //                      SubCategory = Convert.ToString(dr["SubCategory"]),
                //                      Brand = Convert.ToString(dr["Brand"]),
                //                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                //                      SKUCode = Convert.ToString(dr["SKUCode"]),
                //                      TaxGroup = Convert.ToString(dr["TaxGroup"]),
                //                      ProductName = Convert.ToString(dr["ProductName"]),
                //                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                //                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                //                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                //                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                //                      ProductTag = Convert.ToString(dr["ProductTags"]),
                //                      BestSeller = Convert.ToString(dr["BestSeller"]),
                //                      Featured = Convert.ToString(dr["Featured"]),
                //                      PageTitle = Convert.ToString(dr["PageTitle"]),
                //                      MetaKey = Convert.ToString(dr["MetaKey"]),
                //                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                //                      InStock = Convert.ToString(dr["InStock"]),
                //                      //UpdatedBy = Convert.ToString(dr["UpdatedBy1"]),
                //                      UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                //                      UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                //                      Status = Convert.ToString(dr["Status"]),
                //                      ProductImage = Convert.ToString(dr["ProductImage"]),
                //                      ProductHoverImage = Convert.ToString(dr["ProductHoverImage"]),
                //                      ProductActualPrice = Convert.ToString(dr["MRP"]),
                //                      ProductDiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                //                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                //                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return dt;
    }
    public static List<ProductDetails> GetAllProducts(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.UpdatedBy) UpdatedBy1 from ProductDetails where Status!='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                      SKUCode = Convert.ToString(dr["SKUCode"]),
                                      TaxGroup = Convert.ToString(dr["TaxGroup"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                                      ProductTag = Convert.ToString(dr["ProductTags"]),
                                      BestSeller = Convert.ToString(dr["BestSeller"]),
                                      Featured = Convert.ToString(dr["Featured"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKey = Convert.ToString(dr["MetaKey"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      UpdatedBy = Convert.ToString(dr["UpdatedBy1"]),
                                      UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                      UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductImage = Convert.ToString(dr["ProductImage"]),
                                      ProductHoverImage = Convert.ToString(dr["ProductHoverImage"]),
                                      ProductActualPrice = Convert.ToString(dr["MRP"]),
                                      ProductDiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return productDetails;
    }

    public static List<ProductDetails> GetAllProductsDetails(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select * from ProductDetails where Status!='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                      SKUCode = Convert.ToString(dr["SKUCode"]),
                                      TaxGroup = Convert.ToString(dr["TaxGroup"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      BestSeller = Convert.ToString(dr["BestSeller"]),
                                      Featured = Convert.ToString(dr["Featured"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKey = Convert.ToString(dr["MetaKey"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      //UpdatedBy = Convert.ToString(dr["UpdatedBy1"]),
                                      UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                      UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductImage = Convert.ToString(dr["ProductImage"]),
                                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return productDetails;
    }

    public static List<ProductDetails> GetAllProductsListed(SqlConnection conGV, ProductListFilter filter)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            decimal pageSize = 6;
            int page_no = filter.pno;
            string faci = "";
            //string type = filter.categoryurl == null ? "" : filter.categoryurl.Trim();
            string s_cats = filter.Sort == null ? "" : filter.Sort.Trim();
            string mcat = filter.category == null ? "" : filter.category.TrimEnd('|');
            decimal minPrice = 0, maxPrice = 100000;
            decimal.TryParse(filter.MinPrice, out minPrice);
            decimal.TryParse(filter.MaxPrice, out maxPrice);
            maxPrice = maxPrice == 0 ? 1000000 : maxPrice;
            string order = " ORDER BY ProductName ";
            if (filter.Sort == "Price, low to high")
            {
                order = " ORDER BY try_convert(decimal, DiscountPrice) ";
            }
            else if (filter.Sort == "Price, high to low")
            {
                order = " ORDER BY try_convert(decimal, DiscountPrice) desc ";
            }
            else if (filter.Sort == "Name, A to Z")
            {
                order = " ORDER BY ProductName ASC ";
            }
            else if (filter.Sort == "Name, Z to A")
            {
                order = " ORDER BY ProductName DESC ";
            }

            string category = filter.categoryurl == null ? "" : filter.categoryurl.ToLower() == "all" ? "" : filter.categoryurl;

            #region multi category

            faci = "";
            int lng = 0;
            for (int i = 0; i < mcat.Split('|').Length; i++)
            {
                if (mcat.Split('|')[i] != "")
                {
                    lng = 1;
                    string xi = (mcat.TrimEnd('|').Split('|').Length > (i + 1)) ? "" : "";
                    faci += "'" + mcat.Split('|')[i] + "" + xi.TrimEnd(',') + "',";
                }
            }

            #endregion

            if (filter.categoryurl == "all")
            {
                if (lng == 1)
                {
                    mcat = " and  Category In  (select CategoryName  from Category where Status='Active' and CategoryName In ('" + category + @"'," + faci.TrimEnd(',') + ") ";
                }
                else
                {
                    mcat = " and  Category In  (select CategoryName  from Category where Status='Active'";
                }
            }
            else
            {
                if (lng == 1)
                {
                    mcat = " and  Category In  (select CategoryName  from Category where Status='Active' and CategoryName In ('" + category + @"'," + faci.TrimEnd(',') + ") ";
                }
                else
                {
                    mcat = " and  Category In  (select CategoryName  from Category where Status='Active' and CategoryName In ('" + category + @"')";
                }
            }


            string query = "select *, " +
                "(Select Count(Id) From ProductDetails Where  Status='Active' " +
                 mcat +
                "and (try_convert(decimal, DiscountPrice) >= '" + minPrice + "' and try_convert(decimal, DiscountPrice) <= '" + maxPrice + "'))) as ProductCount " +

                "from ProductDetails where Status='Active' " + mcat + "" +
                "and (try_convert(decimal, DiscountPrice) >= '" + minPrice + "' and try_convert(decimal, DiscountPrice) <= '" + maxPrice + "'))  " + order + "  OFFSET " + ((page_no - 1) * pageSize) + " ROWS FETCH NEXT 6 ROWS ONLY";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = CommonModel.seourl(Convert.ToString(dr["Category"])),
                                      ProductCount = Convert.ToString(dr["ProductCount"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                      SKUCode = Convert.ToString(dr["SKUCode"]),
                                      TaxGroup = Convert.ToString(dr["TaxGroup"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                                      ProductTag = Convert.ToString(dr["ProductTags"]),
                                      BestSeller = Convert.ToString(dr["BestSeller"]),
                                      Featured = Convert.ToString(dr["Featured"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKey = Convert.ToString(dr["MetaKey"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                      UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductImage = Convert.ToString(dr["ProductImage"]),
                                      ProductHoverImage = Convert.ToString(dr["ProductHoverImage"]),
                                      ProductActualPrice = Convert.ToString(dr["MRP"]),
                                      ProductDiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {

        }
        return productDetails;
    }


    public static List<ProductDetails> GetAllTopSellerProducts(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select top 8 *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.UpdatedBy) UpdatedBy1 from ProductDetails where Status!='Deleted' and BestSeller='Yes'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                      SKUCode = Convert.ToString(dr["SKUCode"]),
                                      TaxGroup = Convert.ToString(dr["TaxGroup"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                                      ProductTag = Convert.ToString(dr["ProductTags"]),
                                      BestSeller = Convert.ToString(dr["BestSeller"]),
                                      Featured = Convert.ToString(dr["Featured"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKey = Convert.ToString(dr["MetaKey"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                      UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductImage = Convert.ToString(dr["ProductImage"]),
                                      ProductHoverImage = Convert.ToString(dr["ProductHoverImage"]),
                                      ProductActualPrice = Convert.ToString(dr["MRP"]),
                                      ProductDiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return productDetails;
    }
    public static ProductDetails GetProductDetailsById(SqlConnection conGV, int id)
    {
        ProductDetails pds = null;
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.UpdatedBy) UpdatedBy1 from ProductDetails where Status!='Deleted' and Id=@id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    pds = new ProductDetails();
                    pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    pds.Category = Convert.ToString(dt.Rows[0]["Category"]);
                    pds.SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]);
                    pds.Brand = Convert.ToString(dt.Rows[0]["Brand"]);
                    pds.ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]);
                    pds.SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]);
                    pds.TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]);
                    pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
                    pds.DisplayOrder = Convert.ToString(dt.Rows[0]["ProductOrder"]);
                    pds.ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]);
                    pds.ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]);
                    pds.FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]);
                    pds.ProductTags = Convert.ToString(dt.Rows[0]["ProductTags"]);
                    pds.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
                    pds.MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]);
                    pds.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
                    pds.InStock = Convert.ToString(dt.Rows[0]["InStock"]);
                    pds.BestSeller = Convert.ToString(dt.Rows[0]["BestSeller"]);
                    pds.UpdatedBy = Convert.ToString(dt.Rows[0]["UpdatedBy1"]);
                    pds.UpdatedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["UpdatedOn"]));
                    pds.UpdatedIp = Convert.ToString(dt.Rows[0]["UpdatedIp"]);
                    pds.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    pds.Featured = Convert.ToString(dt.Rows[0]["Featured"]);
                    pds.ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]);
                    pds.ProductTag = Convert.ToString(dt.Rows[0]["ProductTags"]);
                    pds.ProductSize = Convert.ToString(dt.Rows[0]["ProductSize"]);
                    pds.ProductShape = Convert.ToString(dt.Rows[0]["ProductShape"]);
                    pds.ProductActualPrice = Convert.ToString(dt.Rows[0]["MRP"]);
                    pds.ProductDiscountPrice = Convert.ToString(dt.Rows[0]["DiscountPrice"]);
                    pds.ProductHoverImage = Convert.ToString(dt.Rows[0]["ProductHoverImage"]);
                    pds.InformationlDesc = Convert.ToString(dt.Rows[0]["InformationDescription"]);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductDetailsById", ex.Message);
        }
        return pds;
    }

    public static List<ProductDetails> GetProductDetailsByUrl(SqlConnection conGV, string url, string Category)
    {
        List<ProductDetails> Products = new List<ProductDetails>();
        try
        {

            string query = "Select * from ProductDetails where Status!='Deleted' and ProductUrl=@ProductUrl and Category=@Category";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = url;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = Category;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    ProductDetails pds = new ProductDetails();
                    pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    pds.Category = Convert.ToString(dt.Rows[0]["Category"]);
                    pds.SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]);
                    pds.Brand = Convert.ToString(dt.Rows[0]["Brand"]);
                    pds.ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]);
                    pds.SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]);
                    pds.TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]);
                    pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
                    pds.DisplayOrder = Convert.ToString(dt.Rows[0]["ProductOrder"]);
                    pds.ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]);
                    pds.ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]);
                    pds.FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]);
                    pds.ProductTags = Convert.ToString(dt.Rows[0]["ProductTags"]);
                    pds.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
                    pds.MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]);
                    pds.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
                    pds.InStock = Convert.ToString(dt.Rows[0]["InStock"]);
                    pds.BestSeller = Convert.ToString(dt.Rows[0]["BestSeller"]);
                    pds.UpdatedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["UpdatedOn"]));
                    pds.UpdatedIp = Convert.ToString(dt.Rows[0]["UpdatedIp"]);
                    pds.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    pds.Featured = Convert.ToString(dt.Rows[0]["Featured"]);
                    pds.RelatedProducts = Convert.ToString(dt.Rows[0]["RelatedProducts"]);
                    pds.ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]);
                    pds.ProductTag = Convert.ToString(dt.Rows[0]["ProductTags"]);
                    pds.ProductSize = Convert.ToString(dt.Rows[0]["ProductSize"]);
                    pds.ProductShape = Convert.ToString(dt.Rows[0]["ProductShape"]);
                    pds.ProductActualPrice = Convert.ToString(dt.Rows[0]["MRP"]);
                    pds.ProductDiscountPrice = Convert.ToString(dt.Rows[0]["DiscountPrice"]);
                    pds.ProductHoverImage = Convert.ToString(dt.Rows[0]["ProductHoverImage"]);
                    pds.InformationlDesc = Convert.ToString(dt.Rows[0]["InformationDescription"]);
                    pds.productrvs = ProductReviews.GetProductReviews(conGV, Convert.ToString(dt.Rows[0]["Id"]));

                    Products.Add(pds);
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCategory", ex.Message);
        }
        return Products;
    }

    //public static ProductDetails GetProductDetailsByUrl(SqlConnection conGV, string url)
    //{
    //    ProductDetails pds = null;
    //    try
    //    {
    //        string query = "Select * from ProductDetails where Status!='Deleted' and ProductUrl=@ProductUrl";
    //        using (SqlCommand cmd = new SqlCommand(query, conGV))
    //        {
    //            cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.Int).Value = url;
    //            SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //            DataTable dt = new DataTable();
    //            sda.Fill(dt);
    //            if (dt.Rows.Count > 0)
    //            {
    //                pds = new ProductDetails();
    //                pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
    //                pds.Category = Convert.ToString(dt.Rows[0]["Category"]);
    //                pds.SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]);
    //                pds.Brand = Convert.ToString(dt.Rows[0]["Brand"]);
    //                pds.ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]);
    //                pds.SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]);
    //                pds.TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]);
    //                pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
    //                pds.DisplayOrder = Convert.ToString(dt.Rows[0]["ProductOrder"]);
    //                pds.ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]);
    //                pds.ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]);
    //                pds.FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]);
    //                pds.ProductTags = Convert.ToString(dt.Rows[0]["ProductTags"]);
    //                pds.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
    //                pds.MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]);
    //                pds.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
    //                pds.InStock = Convert.ToString(dt.Rows[0]["InStock"]);
    //                pds.BestSeller = Convert.ToString(dt.Rows[0]["BestSeller"]);
    //                pds.UpdatedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["UpdatedOn"]));
    //                pds.UpdatedIp = Convert.ToString(dt.Rows[0]["UpdatedIp"]);
    //                pds.Status = Convert.ToString(dt.Rows[0]["Status"]);
    //                pds.Featured = Convert.ToString(dt.Rows[0]["Featured"]);
    //                pds.ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductDetailsByUrl", ex.Message);
    //    }
    //    return dt;
    //}    //public static ProductDetails GetProductDetailsByUrl(SqlConnection conGV, string url)
    //{
    //    ProductDetails pds = null;
    //    try
    //    {
    //        string query = "Select * from ProductDetails where Status!='Deleted' and ProductUrl=@ProductUrl";
    //        using (SqlCommand cmd = new SqlCommand(query, conGV))
    //        {
    //            cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.Int).Value = url;
    //            SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //            DataTable dt = new DataTable();
    //            sda.Fill(dt);
    //            if (dt.Rows.Count > 0)
    //            {
    //                pds = new ProductDetails();
    //                pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
    //                pds.Category = Convert.ToString(dt.Rows[0]["Category"]);
    //                pds.SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]);
    //                pds.Brand = Convert.ToString(dt.Rows[0]["Brand"]);
    //                pds.ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]);
    //                pds.SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]);
    //                pds.TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]);
    //                pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
    //                pds.DisplayOrder = Convert.ToString(dt.Rows[0]["ProductOrder"]);
    //                pds.ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]);
    //                pds.ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]);
    //                pds.FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]);
    //                pds.ProductTags = Convert.ToString(dt.Rows[0]["ProductTags"]);
    //                pds.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
    //                pds.MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]);
    //                pds.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
    //                pds.InStock = Convert.ToString(dt.Rows[0]["InStock"]);
    //                pds.BestSeller = Convert.ToString(dt.Rows[0]["BestSeller"]);
    //                pds.UpdatedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["UpdatedOn"]));
    //                pds.UpdatedIp = Convert.ToString(dt.Rows[0]["UpdatedIp"]);
    //                pds.Status = Convert.ToString(dt.Rows[0]["Status"]);
    //                pds.Featured = Convert.ToString(dt.Rows[0]["Featured"]);
    //                pds.ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductDetailsByUrl", ex.Message);
    //    }
    //    return dt;
    //}

    public static int GetProductLastId(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = "Select Count(Id) as mid from ProductDetails";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    int mid = 0;
                    int.TryParse(Convert.ToString(dt.Rows[0]["mid"]), out mid);
                    x = (mid + 1);
                }
                else
                {
                    x = 1;
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductLastId", ex.Message);
        }
        return x;
    }
    public static int InsertProductDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ProductDetails (Brand,SKUCode,TaxGroup,Featured,ProductGuid,Category,SubCategory,ProductName,ProductUrl,ProductDesc,PageTitle,MetaKey,MetaDesc,InStock,AddedBy,AddedOn,AddedIp,UpdatedBy,UpdatedOn,UpdatedIp,Status,ProductOrder,BestSeller,ProductTags,ProductFullDesc,MRP,DiscountPrice,ProductSize,ProductShape,InformationDescription) values" +
                "(@Brand,@SKUCode,@TaxGroup,@Featured,@ProductGuid,@Category,@SubCategory,@ProductName,@ProductUrl,@ProductDesc,@PageTitle,@MetaKeys,@MetaDesc,@InStock,@AddedBy,@AddedOn,@AddedIp,@UpdatedBy,@UpdatedOn,@UpdatedIp,@Status,@ProductOrder,@BestSeller,@ProductTags,@ProductFullDesc," +
                "@MRP,@DiscountPrice,@ProductSize,@ProductShape,@InformationDescription) SELECT SCOPE_IDENTITY()";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SKUCode", SqlDbType.NVarChar).Value = cat.SKUCode;
                cmd.Parameters.AddWithValue("@TaxGroup", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@ProductGuid", SqlDbType.NVarChar).Value = cat.ProductGuid;
                cmd.Parameters.AddWithValue("@ProductOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = cat.Category;
                cmd.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = cat.ProductName;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = cat.ProductUrl;
                cmd.Parameters.AddWithValue("@ProductDesc", SqlDbType.NVarChar).Value = cat.ShortDesc;
                cmd.Parameters.AddWithValue("@ProductFullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@ProductTags", SqlDbType.NVarChar).Value = cat.ProductTag;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKey;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = cat.InStock;
                cmd.Parameters.AddWithValue("@BestSeller", SqlDbType.NVarChar).Value = cat.BestSeller;
                cmd.Parameters.AddWithValue("@Featured", SqlDbType.NVarChar).Value = cat.Featured;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@MRP", SqlDbType.NVarChar).Value = cat.ProductActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.ProductDiscountPrice;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = cat.ProductSize;
                cmd.Parameters.AddWithValue("@ProductShape", SqlDbType.NVarChar).Value = cat.ProductShape;
                cmd.Parameters.AddWithValue("@InformationDescription", SqlDbType.NVarChar).Value = cat.InformationlDesc;
                //cmd.Parameters.AddWithValue("@ProductHoverImage", SqlDbType.NVarChar).Value = cat.ProductHoverImage;
                conGV.Open();
                result = Convert.ToInt32(cmd.ExecuteScalar());
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductDetails", ex.Message);
        }
        return result;
    }
    public static int UpdateProductDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set Brand=@Brand, SKUCode=@SKUCode, TaxGroup=@TaxGroup,Featured=@Featured,Category=@Category,SubCategory=@SubCategory,ProductName=@ProductName,ProductUrl=@ProductUrl,ProductDesc=@ProductDesc,PageTitle=@PageTitle,MetaKey=@MetaKey,MetaDesc=@MetaDesc,InStock=@InStock,UpdatedBy=@UpdatedBy,UpdatedOn=@UpdatedOn," +
                "UpdatedIp=@UpdatedIp,BestSeller=@BestSeller,ProductTags=@ProductTags," +
                "ProductImage=@ProductImage,ProductFullDesc=@ProductFullDesc,Status=@sts,MRP=@MRP,DiscountPrice=@DiscountPrice,ProductSize=@ProductSize,ProductShape=@ProductShape,InformationDescription=@InformationDescription,ProductHoverImage=@ProductHoverImage Where Id=@Id";
            //MRP,DiscountPrice,ProductSize,ProductShape,InformationDescription
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = cat.Category;
                cmd.Parameters.AddWithValue("@TaxGroup", SqlDbType.NVarChar).Value = cat.TaxGroup;
                cmd.Parameters.AddWithValue("@SKUCode", SqlDbType.NVarChar).Value = cat.SKUCode;
                cmd.Parameters.AddWithValue("@sts", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = cat.SubCategory;
                cmd.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = cat.Brand;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = cat.ProductName;
                cmd.Parameters.AddWithValue("@ProductDesc", SqlDbType.NVarChar).Value = cat.ShortDesc;
                cmd.Parameters.AddWithValue("@ProductFullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = cat.ProductUrl;
                cmd.Parameters.AddWithValue("@ProductTags", SqlDbType.NVarChar).Value = cat.ProductTag;
                cmd.Parameters.AddWithValue("@ProductImage", SqlDbType.NVarChar).Value = cat.ProductImage;
                cmd.Parameters.AddWithValue("@ProductHoverImage", SqlDbType.NVarChar).Value = cat.ProductHoverImage;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKey", SqlDbType.NVarChar).Value = cat.MetaKey;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = cat.InStock;
                cmd.Parameters.AddWithValue("@BestSeller", SqlDbType.NVarChar).Value = cat.BestSeller;
                cmd.Parameters.AddWithValue("@Featured", SqlDbType.NVarChar).Value = cat.Featured;
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();

                cmd.Parameters.AddWithValue("@MRP", SqlDbType.NVarChar).Value = cat.ProductActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.ProductDiscountPrice;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = cat.ProductSize;
                cmd.Parameters.AddWithValue("@ProductShape", SqlDbType.NVarChar).Value = cat.ProductShape;
                cmd.Parameters.AddWithValue("@InformationDescription", SqlDbType.NVarChar).Value = cat.InformationlDesc;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductDetails", ex.Message);
        }
        return result;
    }
    public static int UpdateProductSeoDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set PageTitle=@PageTitle,MetaKey=@MetaKey,MetaDesc=@MetaDesc,UpdatedBy=@UpdatedBy,UpdatedOn=@UpdatedOn,UpdatedIp=@UpdatedIp Where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKey", SqlDbType.NVarChar).Value = cat.MetaKey;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductSeoDetails", ex.Message);
        }
        return result;
    }
    public static int AddProductImage(SqlConnection conGV, ProductDetails pds)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set ProductImage=@ProductImage,ProductHoverImage=@ProductHoverImage Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pds.Id;
                cmd.Parameters.AddWithValue("@ProductImage", SqlDbType.NVarChar).Value = pds.ProductImage;
                cmd.Parameters.AddWithValue("@ProductHoverImage", SqlDbType.NVarChar).Value = pds.ProductHoverImage;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddProductImage", ex.Message);
        }
        return result;
    }
    public static int DeleteProductDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set Status=@Status,UpdatedOn=@UpdatedOn,UpdatedIp=@UpdatedIp,UpdatedBy=@UpdatedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductDetails", ex.Message);
        }
        return result;
    }
    public static int UpdateProductOrder(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set ProductOrder=@ProductOrder Where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductOrder", SqlDbType.NVarChar).Value = pro.DisplayOrder;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductOrder", ex.Message);
        }
        return result;
    }
    public static int UpdateAlternateProducts(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set RelatedProducts=@RelatedProducts Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@RelatedProducts", SqlDbType.NVarChar).Value = cat.RelatedProducts;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductDetails", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return result;
    }
    #endregion
    #region Home Page Product Details
    public static DataTable GetAllProductListingsMenu(SqlConnection conGV)
    {
        DataTable dt = new DataTable();
        try
        {
            string query = "Select top 4 pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and pps.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active' and pds.BestSeller='Yes' order by try_convert(decimal,pds.ProductOrder)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListingsMenu", ex.Message);
        }
        return dt;
    }
    public static DataTable GetAllProductListingsMenuDecor(SqlConnection conGV)
    {
        DataTable dt = new DataTable();
        try
        {
            string query = "Select top 4 pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and pps.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active' and pds.Demand like '%Decor%' order by try_convert(decimal,pds.ProductOrder)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListingsMenuDecor", ex.Message);
        }
        return dt;
    }
    public static DataTable GetAllProductListingsMenuGifting(SqlConnection conGV)
    {
        DataTable dt = new DataTable();
        try
        {
            string query = "Select top 4 pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and pps.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active' and pds.Demand like '%Gifting%' order by try_convert(decimal,pds.ProductOrder)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListingsMenuGifting", ex.Message);
        }
        return dt;
    }
    public static List<ProductDetails> GetAllProductListings(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and pps.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      PriceId = Convert.ToString(dr["priceId"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                      SKUCode = Convert.ToString(dr["SKUCode"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      BestSeller = Convert.ToString(dr["BestSeller"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      ProductImage = Convert.ToString(dr["ProductImage"]),
                                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListings", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductDetails> GetAllRelatedProducts(SqlConnection conGV, string ids)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select pds.*,pps.Id priceId,pps.DiscountPrice,pps.ActualPrice from ProductDetails pds inner join ProductPrices pps on pps.ProductId=pds.Id and pps.Id= (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = try_convert(nvarchar,pds.Id) and pps.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) where pds.Status='Active' and pds.Id in (" + ids + ")";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      PriceId = Convert.ToString(dr["priceId"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                      SKUCode = Convert.ToString(dr["SKUCode"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      DisplayOrder = Convert.ToString(dr["ProductOrder"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ShortDesc = Convert.ToString(dr["ProductDesc"]),
                                      FullDesc = Convert.ToString(dr["ProductFullDesc"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      BestSeller = Convert.ToString(dr["BestSeller"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      ProductImage = Convert.ToString(dr["ProductImage"]),
                                      RelatedProducts = Convert.ToString(dr["RelatedProducts"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllRelatedProducts", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductListing> GetAllProductListedSearched(SqlConnection conGV, string qry)
    {
        List<ProductListing> products = new List<ProductListing>();
        try
        {
            string query = "Select * from (select ROW_NUMBER() OVER(ORDER BY pd.ProductName) RowNum, pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize,(Select Count(pd.id) from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and (pd.Category like '%'+@cat+'%' or pd.SubCategory like '%'+@cat+'%' or pd.ProductTags like '%'+@cat+'%' or pd.ProductOccasions like '%'+@cat+'%' or pd.ProductName like '%'+@cat+'%' or pd.Color like '%'+@cat+'%' or pd.Demand like '%'+@cat+'%' or pd.Spaces like '%'+@cat+'%') " +
              " ) as recordCount " +
              " from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id  and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and (pd.Category like '%'+@cat+'%' or pd.SubCategory like '%'+@cat+'%' or pd.ProductTags like '%'+@cat+'%' or pd.ProductOccasions like '%'+@cat+'%' or pd.ProductName like '%'+@cat+'%' or pd.Color like '%'+@cat+'%' or pd.Demand like '%'+@cat+'%' or pd.Spaces like '%'+@cat+'%') " +
              " ) as x WHERE RowNum > 0 ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = qry;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductListing()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductName = Convert.ToString(dr["ProductName"]),
                                ProductGuid = Convert.ToString(dr["ProductGuid"]),
                                //Category = Convert.ToString(dr["Category"]),
                                ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                //Demand = Convert.ToString(dr["Demand"]),
                                //Space = Convert.ToString(dr["Spaces"]),
                                //CategoryUrl = Convert.ToString(dr["CategoryUrl"]),
                                ItemNumber = Convert.ToString(dr["ItemNumber"]),
                                SKUCode = Convert.ToString(dr["SKUCode"]),
                                //TotalProducts = Convert.ToString(dr["recordCount"]),
                                //Tags = Convert.ToString(dr["ProductTags"]),
                                Stock = Convert.ToString(dr["InStock"]),
                                //Featured = Convert.ToString(dr["Featured"]),
                                ProductImage = Convert.ToString(dr["ProductImage"]),
                                PriceId = Convert.ToString(dr["Pid"]),
                                ProductSize = Convert.ToString(dr["ProductSize"]),
                                ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListed", ex.Message);
        }
        return products;
    }
    public static ProductDetails GetProductByGuid(SqlConnection conGV, string id)
    {
        ProductDetails pds = null;
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            if (uid != "")
            {
                string query = "Select *,(select Count(pid) cnt from Wishlist where UserGuid=@uid and Pid=ProductDetails.Id) WishCount from ProductDetails where Status='Active' and (ProductGuid=@id or ProductUrl=@id)";
                using (SqlCommand cmd = new SqlCommand(query, conGV))
                {
                    cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.AddWithValue("@uid", SqlDbType.Int).Value = uid;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        pds = new ProductDetails();
                        pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                        pds.Category = Convert.ToString(dt.Rows[0]["Category"]);
                        pds.SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]);
                        pds.Brand = Convert.ToString(dt.Rows[0]["Brand"]);
                        pds.ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]);
                        pds.SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]);
                        pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
                        pds.ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]);
                        pds.ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]);
                        pds.TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]);
                        pds.ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]);
                        pds.FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]);
                        pds.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
                        pds.MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]);
                        pds.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
                        pds.InStock = Convert.ToString(dt.Rows[0]["InStock"]);
                        pds.productprs = ProductPrices.GetProductPriceByPId(conGV, Convert.ToString(dt.Rows[0]["Id"])).OrderBy(s => Convert.ToDouble(s.DiscountPrice)).ToList();
                        pds.productgly = ProductGallery.GetProductGallery(conGV, Convert.ToString(dt.Rows[0]["Id"]));
                        pds.productrvs = ProductReviews.GetProductReviews(conGV, Convert.ToString(dt.Rows[0]["Id"]));
                        pds.WishCount = Convert.ToInt32(dt.Rows[0]["WishCount"]);
                        pds.RelatedProducts = Convert.ToString(dt.Rows[0]["RelatedProducts"]);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductByGuid", ex.Message);
        }
        return pds;
    }


    public static ProductDetails GetProductNameByGuid(SqlConnection conGV, string id)
    {
        ProductDetails pds = null;
        try
        {

            string query = "Select *  from ProductDetails where Status='Active' and ProductGuid=@id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    pds = new ProductDetails();
                    pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);

                }
            }
        }

        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductByGuid", ex.Message);
        }
        return pds;
    }

    public static ProductDetails GetProductById(SqlConnection conGV, string id)
    {
        ProductDetails pds = null;
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            if (uid != "")
            {
                string query = "Select *,(select Count(pid) cnt from Wishlist where UserGuid=@uid and Pid=ProductDetails.Id) WishCount from ProductDetails where Status='Active' and (Id=@id or ProductUrl=@id)";
                using (SqlCommand cmd = new SqlCommand(query, conGV))
                {
                    cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.AddWithValue("@uid", SqlDbType.Int).Value = uid;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        pds = new ProductDetails();
                        pds.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                        pds.Category = Convert.ToString(dt.Rows[0]["Category"]);
                        pds.SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]);
                        pds.Brand = Convert.ToString(dt.Rows[0]["Brand"]);
                        pds.ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]);
                        pds.SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]);
                        pds.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
                        pds.ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]);
                        pds.ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]);
                        pds.TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]);
                        pds.ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]);
                        pds.FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]);
                        pds.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
                        pds.MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]);
                        pds.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
                        pds.InStock = Convert.ToString(dt.Rows[0]["InStock"]);
                        pds.productprs = ProductPrices.GetProductPriceByPId(conGV, Convert.ToString(dt.Rows[0]["Id"])).OrderBy(s => Convert.ToDouble(s.DiscountPrice)).ToList();
                        pds.productgly = ProductGallery.GetProductGallery(conGV, Convert.ToString(dt.Rows[0]["Id"]));
                        pds.productrvs = ProductReviews.GetProductReviews(conGV, Convert.ToString(dt.Rows[0]["Id"]));
                        pds.WishCount = Convert.ToInt32(dt.Rows[0]["WishCount"]);
                        pds.RelatedProducts = Convert.ToString(dt.Rows[0]["RelatedProducts"]);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductByGuid", ex.Message);
        }
        return pds;
    }

    public static List<ProductDetails> GetPDetails(SqlConnection conGV, string id)
    {
        List<ProductDetails> categories = new List<ProductDetails>();
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";

            string query = "Select *,(select Count(pid) cnt from Wishlist where UserGuid=@uid and Pid=ProductDetails.Id) WishCount from ProductDetails where Status='Active' and (Id=@id)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@uid", SqlDbType.Int).Value = uid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductDetails()
                              {

                                  Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"])),
                                  Category = Convert.ToString(dt.Rows[0]["Category"]),
                                  SubCategory = Convert.ToString(dt.Rows[0]["SubCategory"]),
                                  Brand = Convert.ToString(dt.Rows[0]["Brand"]),
                                  ProductGuid = Convert.ToString(dt.Rows[0]["ProductGuid"]),
                                  SKUCode = Convert.ToString(dt.Rows[0]["SKUCode"]),
                                  ProductName = Convert.ToString(dt.Rows[0]["ProductName"]),
                                  ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]),
                                  ProductImage = Convert.ToString(dt.Rows[0]["ProductImage"]),
                                  TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]),
                                  ShortDesc = Convert.ToString(dt.Rows[0]["ProductDesc"]),
                                  FullDesc = Convert.ToString(dt.Rows[0]["ProductFullDesc"]),
                                  PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]),
                                  MetaKey = Convert.ToString(dt.Rows[0]["MetaKey"]),
                                  MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]),
                                  InStock = Convert.ToString(dt.Rows[0]["InStock"]),
                                  productprs = ProductPrices.GetProductPriceByPId(conGV, Convert.ToString(dt.Rows[0]["Id"])).OrderBy(s => Convert.ToDouble(s.DiscountPrice)).ToList(),
                                  productgly = ProductGallery.GetProductGallery(conGV, Convert.ToString(dt.Rows[0]["Id"])),
                                  productrvs = ProductReviews.GetProductReviews(conGV, Convert.ToString(dt.Rows[0]["Id"])),
                                  WishCount = Convert.ToInt32(dt.Rows[0]["WishCount"]),
                                  RelatedProducts = Convert.ToString(dt.Rows[0]["RelatedProducts"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategory", ex.Message);
        }
        return categories;
    }

    #endregion
}
public class ProductPrices
{
    public int Id { set; get; }
    public string ProductId { get; set; }
    public string ProductSize { get; set; }
    public string ProductCcode { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public DateTime UpdatedOn { set; get; }

    public string UpdatedIp { set; get; }
    public string UpdatedBy { set; get; }
    public string Status { set; get; }
    #region Product Prices Methods
    public static List<ProductPrices> GetAllProductPrices(SqlConnection conGV)
    {
        List<ProductPrices> categories = new List<ProductPrices>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.AddedBy) AddedBy1,(Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.UpdatedBy) UpdatedBy1 from ProductPrices where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductPrices()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  ProductSize = Convert.ToString(dr["ProductSize"]),
                                  ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                  DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIP"]),
                                  UpdatedBy = Convert.ToString(dr["UpdatedBy1"]),
                                  UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                  UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return categories;
    }
    public static List<ProductPrices> GetProductPriceByPId(SqlConnection conGV, string id)
    {
        List<ProductPrices> categories = new List<ProductPrices>();
        try
        {
            string query = "Select*,(Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.AddedBy) AddedBy1,(Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.UpdatedBy) UpdatedBy1  from ProductPrices where Status='Active' and ProductId=@id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = Convert.ToInt32(id);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductPrices()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  ProductSize = Convert.ToString(dr["ProductSize"]),
                                  ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                  DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIP"]),
                                  UpdatedBy = Convert.ToString(dr["UpdatedBy1"]),
                                  UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                  UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return categories;
    }

    public static List<ProductPrices> GetProductPriceByPriceId(SqlConnection conGV, int id)
    {
        List<ProductPrices> categories = new List<ProductPrices>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.AddedBy) AddedBy1,(Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.UpdatedBy) UpdatedBy1  from ProductPrices where Status='Active' and id=@id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductPrices()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  ProductSize = Convert.ToString(dr["ProductSize"]),
                                  ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                  DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIP"]),
                                  UpdatedBy = Convert.ToString(dr["UpdatedBy1"]),
                                  UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                  UpdatedIp = Convert.ToString(dr["UpdatedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return categories;
    }
    public static int InsertProductPrice(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ProductPrices (ProductId,DiscountPrice,ActualPrice,ProductSize,AddedBy,AddedOn,AddedIp,Status,UpdatedBy,UpdatedOn,UpdatedIp) values(@ProductId,@DiscountPrice,@ActualPrice,@ProductSize,@AddedBy,@AddedOn,@AddedIp,@Status,@UpdatedBy,@UpdatedOn,@UpdatedIp)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = cat.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.DiscountPrice;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = cat.ProductSize;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductPrice", ex.Message);
        }
        return result;
    }
    public static int UpdateProductPrice(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductPrices Set ProductId=@ProductId,ProductSize=@ProductSize,DiscountPrice=@DiscountPrice,ActualPrice=@ActualPrice,UpdatedBy=@UpdatedBy,UpdatedOn=@UpdatedOn,UpdatedIp=@UpdatedIp where Id=@Id and ProductId=@ProductId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = cat.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.DiscountPrice;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = cat.ProductSize;
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductPrice", ex.Message);
        }
        return result;
    }
    public static int DeleteProductPrice(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductPrices Set Status=@Status,UpdatedOn=@UpdatedOn,UpdatedIp=@UpdatedIp,UpdatedBy=@UpdatedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductPrice", ex.Message);
        }
        return result;
    }
    #endregion
}
public class ProductGallery
{
    public int Id { set; get; }
    public string ProductId { get; set; }
    public string Images { get; set; }
    public string GType { get; set; }
    public string GalleryOrder { get; set; }
    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public DateTime UpdatedOn { set; get; }
    public DateTime ExpiryDate { get; set; }
    public string UpdatedIp { set; get; }
    public string UpdatedBy { set; get; }
    public string Status { set; get; }
    #region Admin ProductGallery region
    public static List<ProductGallery> GetAllProductGallery(SqlConnection conGV)
    {
        List<ProductGallery> categories = new List<ProductGallery>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductGallery.AddedBy) AddedBy1 from ProductGallery where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductGallery()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  Images = Convert.ToString(dr["Images"]),
                                  GType = Convert.ToString(dr["Type"]),
                                  GalleryOrder = Convert.ToString(dr["GalleryOrder"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductGallery", ex.Message);
        }
        return categories;
    }
    public static List<ProductGallery> GetProductGallery(SqlConnection conGV, string pdid)
    {
        List<ProductGallery> categories = new List<ProductGallery>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductGallery.AddedBy) AddedBy1 from ProductGallery where Status='Active' and ProductId=@pdid order by GalleryOrder";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@pdid", SqlDbType.NVarChar).Value = pdid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductGallery()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  Images = Convert.ToString(dr["Images"]),
                                  GType = Convert.ToString(dr["Type"]),
                                  GalleryOrder = Convert.ToString(dr["GalleryOrder"]) == "" ? "0" : Convert.ToString(dr["GalleryOrder"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductGallery", ex.Message);
        }
        return categories;
    }
    public static int InsertProductGallery(SqlConnection conGV, ProductGallery cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ProductGallery (ProductId,Images,AddedBy,AddedOn,AddedIp,Status,GalleryOrder,Type) values (@ProductId,@Images,@AddedBy,@AddedOn,@AddedIp,@Status,@GalleryOrder,@type)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@Images", SqlDbType.NVarChar).Value = cat.Images;
                cmd.Parameters.AddWithValue("@GalleryOrder", SqlDbType.NVarChar).Value = cat.GalleryOrder;
                cmd.Parameters.AddWithValue("@type", SqlDbType.NVarChar).Value = cat.GType;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductGallery", ex.Message);
        }
        return result;
    }
    public static int DeleteProductGallery(SqlConnection conGV, ProductGallery cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductGallery Set Status=@Status,AddedOn=@AddedOn,AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductGallery", ex.Message);
        }
        return result;
    }
    public static int UpdateProductGalleryOrder(SqlConnection conGV, ProductGallery cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductGallery Set GalleryOrder=@GalleryOrder,AddedOn=@AddedOn,AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@GalleryOrder", SqlDbType.NVarChar).Value = cat.GalleryOrder;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductGallery", ex.Message);
        }
        return result;
    }
    #endregion
}
public class ProductReviews
{
    public int Id { set; get; }

    public string UserName { get; set; }
    public string ProductId { get; set; }
    public string CategoryName { get; set; }
    public string ProductName { get; set; }
    public string ProductUrl { get; set; }
    public string MobileNo { get; set; }
    public string EmailId { get; set; }
    public string Message { get; set; }
    public string Rating { get; set; }
    public string ImageUrl { get; set; }

    public string ReviewUrl { get; set; }
    public string ReviewFeatured { get; set; }

    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public string UpdatedBy { set; get; }

    public string Status { set; get; }
    #region Admin category region
    public static DataTable GetAllFeaturedReviews(SqlConnection conGV)
    {
        DataTable dt = new DataTable();
        try
        {
            string query = "Select top 5 prs.*,cs.EmailId  Email2, cs.FirstName+' '+cs.LastName AddedBy1,cs.ImageUrl,pds.ProductName,pds.ProductUrl from ProductReviews prs left outer join Customers cs on cs.UserGuid=prs.UserGuid left outer join ProductDetails pds on pds.Id=prs.ProductId where prs.Status='Approved' and prs.Featured='Yes'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllFeaturedReviews", ex.Message);
        }
        return dt;
    }
    public static List<ProductReviews> GetAllProductReviews(SqlConnection conGV)
    {
        List<ProductReviews> categories = new List<ProductReviews>();
        try
        {
            string query = "Select prs.*,cs.EmailId Email2, cs.FirstName+' '+cs.LastName AddedBy1,cs.ImageUrl,pds.ProductName,pds.ProductUrl,pds.Category from ProductReviews prs left outer join Customers cs on cs.UserGuid=prs.UserGuid left outer join ProductDetails pds on pds.Id=prs.ProductId where prs.Status!='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductReviews()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  CategoryName = Convert.ToString(dr["Category"]).Trim(),
                                  ProductName = Convert.ToString(dr["ProductName"]),
                                  ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                  MobileNo = Convert.ToString(dr["MobileNo"]),
                                  EmailId = Convert.ToString(dr["Email2"]),
                                  Message = Convert.ToString(dr["Message"]),
                                  Rating = Convert.ToString(dr["Rating"]),
                                  ReviewFeatured = Convert.ToString(dr["Featured"]),
                                  ImageUrl = Convert.ToString(dr["ImageUrl"]),
                                  ReviewUrl = Convert.ToString(dr["RevUrl"]),
                                  UserName = Convert.ToString(dr["UName"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductReviews", ex.Message);
        }
        return categories;
    }
    public static List<ProductReviews> GetProductReviews(SqlConnection conGV, string pdid)
    {
        List<ProductReviews> categories = new List<ProductReviews>();
        try
        {
            string query = "Select prs.*,cs.EmailId  Email2,  cs.FirstName+' '+cs.LastName AddedBy1,cs.ImageUrl from ProductReviews prs left outer join Customers cs on cs.UserGuid=prs.AddedBy where prs.Status='Approved' and prs.ProductId=@pdid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@pdid", SqlDbType.NVarChar).Value = pdid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductReviews()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  MobileNo = Convert.ToString(dr["MobileNo"]),
                                  EmailId = Convert.ToString(dr["Email2"]),
                                  Message = Convert.ToString(dr["Message"]),
                                  Rating = Convert.ToString(dr["Rating"]) == "" ? "0" : Convert.ToString(dr["Rating"]),
                                  ImageUrl = Convert.ToString(dr["ImageUrl"]),
                                  UserName = Convert.ToString(dr["UName"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductReviews", ex.Message);
        }
        return categories;
    }
    public static int InsertProductReviews(SqlConnection conGV, ProductReviews cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ProductReviews (ProductId,UName,MobileNo,Email,Message,Rating,AddedBy,AddedOn,AddedIp,Status,RevUrl,UserGuid,Featured) values (@ProductId,@UName,@MobileNo,@Email,@Message,@Rating,@AddedBy,@AddedOn,@AddedIp,@Status,@RevUrl,@UserGuid,@Featured)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@UName", SqlDbType.NVarChar).Value = cat.UserName;
                cmd.Parameters.AddWithValue("@MobileNo", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = cat.EmailId;
                cmd.Parameters.AddWithValue("@Rating", SqlDbType.NVarChar).Value = cat.Rating;
                cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = cat.Message;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@Featured", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@RevUrl", SqlDbType.NVarChar).Value = "";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductReviews", ex.Message);
        }
        return result;
    }
    public static int UpdateProductReviews(SqlConnection conGV, ProductReviews cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductReviews Set Status=@Status,AddedOn=@AddedOn,AddedIp=@AddedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductReviews", ex.Message);
        }
        return result;
    }
    public static int ChangeReviewFeatured(SqlConnection conGV, ProductReviews cat)
    {
        int result = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand(@"Update ProductReviews Set Featured=@Featured,AddedOn=@UpdatedOn,AddedIp=@UpdatedIp  Where Id=@Id ", conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Featured", SqlDbType.NVarChar).Value = cat.ReviewFeatured;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@UpdatedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@UpdatedBy", SqlDbType.NVarChar).Value = cat.UpdatedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangeReviewFeatured", ex.Message);
        }
        return result;
    }
    #endregion
}
public class ProductNotifyMe
{
    public int Id { set; get; }
    public string ProductId { get; set; }
    public string UserGuid { get; set; }

    public string ProductName { get; set; }
    public string PriceId { get; set; }
    public string ContactNo { get; set; }
    public string ProductUrl { get; set; }
    public string Title { get; set; }
    public string EmailId { get; set; }
    public string NUserName { get; set; }
    public string UserName { get; set; }
    public string NEmail { get; set; }
    public string NPhone { get; set; }
    public string NMessage { get; set; }

    public DateTime AddedOn { set; get; }
    public string AddedIp { set; get; }
    public string AddedBy { set; get; }
    public string UpdatedBy { set; get; }

    public string Status { set; get; }

    #region Admin category region
    public static List<ProductNotifyMe> GetAllProductNotifyMe(SqlConnection conGV)
    {
        List<ProductNotifyMe> categories = new List<ProductNotifyMe>();
        try
        {
            string query = "Select prs.*,cs.FirstName+' '+cs.LastName UserName,cs.EmailId,cs.ContactNo,cs.ImageUrl,pds.ProductName,pds.ProductUrl from NotifyMe prs left outer join Customers cs on cs.UserGuid=prs.UserGuid left outer join ProductDetails pds on pds.Id=prs.PId where prs.Status!='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductNotifyMe()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ProductId = Convert.ToString(dr["PId"]),
                                  PriceId = Convert.ToString(dr["PrId"]),
                                  ProductName = Convert.ToString(dr["ProductName"]),
                                  ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                  EmailId = Convert.ToString(dr["EmailId"]),
                                  ContactNo = Convert.ToString(dr["ContactNo"]),
                                  UserName = Convert.ToString(dr["UserName"]),
                                  NUserName = Convert.ToString(dr["NUserName"]),
                                  NEmail = Convert.ToString(dr["NEmail"]),
                                  NPhone = Convert.ToString(dr["NPhone"]),
                                  NMessage = Convert.ToString(dr["NMessage"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductNotifyMe", ex.Message);
        }
        return categories;
    }
    public static int InsertProductNotifyMe(SqlConnection conGV, ProductNotifyMe cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into NotifyMe (PId,PrId,UserGuid,AddedOn,AddedIp,Status,NUserName,NEmail,NPhone,NMessage) values (@PId,@PrId,@uid,@AddedOn,@AddedIp,@Status,@NUserName,@NEmail,@NPhone,@NMessage)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@PId", SqlDbType.NVarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@NUserName", SqlDbType.NVarChar).Value = cat.NUserName;
                cmd.Parameters.AddWithValue("@NEmail", SqlDbType.NVarChar).Value = cat.NEmail;
                cmd.Parameters.AddWithValue("@NPhone", SqlDbType.NVarChar).Value = cat.NPhone;
                cmd.Parameters.AddWithValue("@NMessage", SqlDbType.NVarChar).Value = cat.NMessage;
                cmd.Parameters.AddWithValue("@PrId", SqlDbType.NVarChar).Value = cat.PriceId;
                cmd.Parameters.AddWithValue("@uid", SqlDbType.NVarChar).Value = cat.UserGuid;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductNotifyMe", ex.Message);
        }
        return result;
    }
    public static int DeleteProductNotifyme(SqlConnection conGV, ProductNotifyMe cat)
    {
        int result = 0;
        try
        {
            string query = "Update NotifyMe Set Status=@Status,AddedOn=@AddedOn,AddedIp=@AddedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonModel.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductNotifyme", ex.Message);
        }
        return result;
    }
    #endregion
}
public class ProductListingFilter
{
    public string Type { get; set; }
    public string CategoryUrl { get; set; }
    public string SubCats { get; set; }
    public string MinPrice { get; set; }
    public string MaxPrice { get; set; }
    public string SortBy { get; set; }
    public string PageNo { get; set; }
}
public class ProductListing
{
    public int Id { get; set; }
    public string ItemNumber { get; set; }
    public string SKUCode { get; set; }
    public string ProductGuid { get; set; }
    public string Category { get; set; }
    public string CategoryUrl { get; set; }
    public string ProductName { get; set; }
    public string ProductUrl { get; set; }
    public int ProductOrder { get; set; }
    public string SubCategory { get; set; }
    public string Tags { get; set; }
    public string Brand { get; set; }
    public string Stock { get; set; }
    public string Demand { get; set; }
    public string Space { get; set; }
    public string ProductOccasions { get; set; }
    public string Featured { get; set; }
    public string ProductImage { get; set; }
    public string PriceId { get; set; }
    public string ProductSize { get; set; }
    public string PriceDesc { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string TotalProducts { get; set; }
    public string Rating { get; set; }
    public string ReviewCount { get; set; }

    public int WishCount { get; set; }
    public static List<ProductListing> GetAllRelatedProducts(SqlConnection conGV, string AllId)
    {
        List<ProductListing> productDetails = new List<ProductListing>();
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            if (uid != "")
            {
                string IdQuery = "pd.id=''";
                if (AllId != "")
                {
                    IdQuery = "";
                    List<string> ids = AllId.Split('|').ToList();
                    if (ids.Count == 1)
                    {
                        IdQuery += "pd.id=" + ids[0];

                    }
                    else if (ids.Count > 1)
                    {
                        int i = 1;
                        foreach (string id in ids)
                        {
                            if (i == ids.Count)
                            {
                                IdQuery += "pd.id=" + id;
                            }
                            else
                            {
                                IdQuery += "pd.id=" + id + " or ";

                            }
                            i++;
                        }
                    }

                }


                string query = "Select * from (select ROW_NUMBER() OVER(ORDER BY pd.ProductName) RowNum, (select Count(pid) cnt from Wishlist where UserGuid=@UserGuid and pid=pd.Id ) as WishCount,pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize,(Select Count( pd.id ) from ProductDetails as pd inner join ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active') as recordCount from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id =(SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and(" + IdQuery + @")) as x";
                using (SqlCommand cmd = new SqlCommand(query, conGV))
                {
                    cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    productDetails = (from DataRow dr in dt.Rows
                                      select new ProductListing()
                                      {
                                          Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                          ProductName = Convert.ToString(dr["ProductName"]),
                                          Brand = Convert.ToString(dr["Brand"]),
                                          ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                          SubCategory = Convert.ToString(dr["SubCategory"]),
                                          SKUCode = Convert.ToString(dr["SKUCode"]),
                                          TotalProducts = Convert.ToString(dr["recordCount"]),
                                          Stock = Convert.ToString(dr["InStock"]),
                                          Featured = Convert.ToString(dr["Featured"]),
                                          ProductImage = Convert.ToString(dr["ProductImage"]),
                                          PriceId = Convert.ToString(dr["Pid"]),
                                          ProductSize = Convert.ToString(dr["ProductSize"]),
                                          ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                          ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                          DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                          WishCount = Convert.ToInt32(Convert.ToString(dr["WishCount"])),
                                      }).ToList();

                }
            }

        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTopSellerProductsList", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductListing> GetAllTopSellerProductsList(SqlConnection conGV)
    {
        List<ProductListing> productDetails = new List<ProductListing>();
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            if (uid != "")
            {
                string query = "Select * from (select ROW_NUMBER() OVER(ORDER BY pd.ProductName) RowNum, (select Count(pid) cnt from Wishlist where UserGuid=@UserGuid and pid=pd.Id ) as WishCount,pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize,(Select Count( pd.id ) from ProductDetails as pd inner join ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active') as recordCount from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id =(SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and pd.BestSeller='Yes') as x";
                using (SqlCommand cmd = new SqlCommand(query, conGV))
                {
                    cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    productDetails = (from DataRow dr in dt.Rows
                                      select new ProductListing()
                                      {
                                          Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                          ProductName = Convert.ToString(dr["ProductName"]),
                                          Brand = Convert.ToString(dr["Brand"]),
                                          ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                          SubCategory = Convert.ToString(dr["SubCategory"]),
                                          SKUCode = Convert.ToString(dr["SKUCode"]),
                                          TotalProducts = Convert.ToString(dr["recordCount"]),
                                          Stock = Convert.ToString(dr["InStock"]),
                                          Featured = Convert.ToString(dr["Featured"]),
                                          ProductImage = Convert.ToString(dr["ProductImage"]),
                                          PriceId = Convert.ToString(dr["Pid"]),
                                          ProductSize = Convert.ToString(dr["ProductSize"]),
                                          ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                          ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                          DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                          WishCount = Convert.ToInt32(Convert.ToString(dr["WishCount"])),
                                      }).ToList();

                }
            }

        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTopSellerProductsList", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductListing> GetAllSearchProductListed(SqlConnection conGV, ProductListingFilter filter)
    {
        List<ProductListing> products = new List<ProductListing>();
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            int pNo = 0, pageN = 12;
            int.TryParse(filter.PageNo, out pNo);




            string parameter = "";
            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                parameter = filter.SortBy;

            }


            string query = "";
            if (parameter != "")
            {
                query = @"Select top 12 * from (select ROW_NUMBER() OVER (ORDER BY pd.ProductName) RowNum, pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize,(Select Count( pd.id ) from ProductDetails as pd inner join ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active'  and (pd.ProductName like '%'+@para+'%' or pd.Category like '%'+@para+'%' or pd.Brand like '%'+@para+'%' or pd.SubCategory like '%'+@para+'%' or pd.ProductTags like '%'+@para+'%') 
              ) as recordCount,( select Count(pid) cnt from Wishlist where UserGuid=@UserGuid and pid=pd.Id ) as WishCount
              from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id  and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and (pd.ProductName like '%'+@para+'%' or pd.Category like '%'+@para+'%' or pd.Brand like '%'+@para+'%' or pd.SubCategory like '%'+@para+'%' or pd.ProductTags like '%'+@para+'%')
              ) as x WHERE RowNum >" + (pageN * (pNo - 1));
            }


            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@para", SqlDbType.NVarChar).Value = parameter;
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                products = (from DataRow dr in dt.Rows
                            select new ProductListing()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductName = Convert.ToString(dr["ProductName"]),
                                Category = Convert.ToString(dr["Category"]),
                                Brand = Convert.ToString(dr["Brand"]),
                                ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                SubCategory = Convert.ToString(dr["SubCategory"]),
                                SKUCode = Convert.ToString(dr["SKUCode"]),
                                TotalProducts = Convert.ToString(dr["recordCount"]),
                                Stock = Convert.ToString(dr["InStock"]),
                                Featured = Convert.ToString(dr["Featured"]),
                                ProductImage = Convert.ToString(dr["ProductImage"]),
                                PriceId = Convert.ToString(dr["Pid"]),
                                ProductSize = Convert.ToString(dr["ProductSize"]),
                                ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                WishCount = Convert.ToInt32(Convert.ToString(dr["WishCount"])),
                            }).ToList();
            }


        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSearchProductListed", ex.Message);
        }
        return products;
    }
    public static List<ProductListing> GetAllProductListed(SqlConnection conGV, ProductListingFilter filter)
    {
        List<ProductListing> products = new List<ProductListing>();
        try
        {
            var uid = HttpContext.Current.Request.Cookies["d2c_i"] != null ? HttpContext.Current.Request.Cookies["d2c_i"].Value : HttpContext.Current.Request.Cookies["d2c_v"] != null ? HttpContext.Current.Request.Cookies["d2c_v"].Value : "";
            int pNo = 0, pageN = 12;
            int.TryParse(filter.PageNo, out pNo);



            string s_cats = filter.SubCats == null ? "" : filter.SubCats.Trim().TrimEnd('|');
            string tps = filter.Type == null ? "" : filter.Type;
            string cats = filter.CategoryUrl == null ? "" : filter.CategoryUrl.Split('?')[0];
            string order = " ORDER BY pd.ProductName ";
            if (filter.SortBy == "Low to High")
            {
                order = " ORDER BY try_convert(decimal, pp.DiscountPrice) ";
            }
            else if (filter.SortBy == "High to Low")
            {
                order = " ORDER BY try_convert(decimal, pp.DiscountPrice) desc ";
            }

            string featured = "", bestSelling = "";
            if (filter.SortBy == "Featured")
            {
                featured = " and Featured = 'Yes' ";
            }
            if (filter.SortBy == "Best Selling")
            {
                bestSelling = " and BestSeller = 'Yes' ";
            }
            string query = "";
            if (tps.ToLower() == "sub-category")
            {
                query = @"Select top 12 * from (select ROW_NUMBER() OVER(" + order + @") RowNum, pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize,ct.Category CategoryName,(Select Count( pd.id ) from ProductDetails as pd inner join Category as c on c.CategoryName = pd.Category inner join SubCategory ct on ct.SubCategory=pd.SubCategory and ct.Category = c.CategoryName inner join ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and ct.Status='Active' and (ct.SubCategoryUrl=@SubCategory) and (c.CategoryUrl=@Category)" + featured + bestSelling + @"
              ) as recordCount,( select Count(pid) cnt from Wishlist where UserGuid=@UserGuid and pid=pd.Id ) as WishCount
              from ProductDetails as pd inner join Category as c on c.CategoryName = pd.Category inner join SubCategory ct on ct.SubCategory=pd.SubCategory and ct.Category = c.CategoryName inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id  and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and ct.Status='Active' and (ct.SubCategoryUrl=@SubCategory) and (c.CategoryUrl=@Category)" + featured + @" " + bestSelling + @"
              ) as x WHERE RowNum >  " + (pageN * (pNo - 1));
            }
            else if (tps == "brand")
            {
                query = @"Select top 12 * from (select ROW_NUMBER() OVER(" + order + @") RowNum, pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize, br.BrandName,(Select Count( pd.id ) from ProductDetails as pd inner join Brand br on br.BrandName=pd.Brand inner join ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and br.Status='Active' and (br.BrandUrl=@Brand)" + featured + bestSelling + @"
              ) as recordCount,( select Count(pid) cnt from Wishlist where UserGuid=@UserGuid and pid=pd.Id ) as WishCount
              from ProductDetails as pd inner join brand br on br.BrandName=pd.Brand inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id  and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and br.Status='Active' and (br.BrandUrl=@Brand)" + featured + bestSelling + @"
              ) as x WHERE RowNum >  " + (pageN * (pNo - 1));
            }
            else
            {
                query = @"Select top 12 * from (select ROW_NUMBER() OVER(" + order + @") RowNum, pd.*, pp.Id Pid,pp.ActualPrice,pp.DiscountPrice,pp.ProductSize, ct.CategoryName,(Select Count( pd.id ) from ProductDetails as pd inner join category ct on ct.CategoryName=pd.Category inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and ct.Status='Active' and (ct.CategoryUrl=@Category)" + featured + bestSelling + @"
              ) as recordCount,( select Count(pid) cnt from Wishlist where UserGuid=@UserGuid and pid=pd.Id ) as WishCount
              from ProductDetails as pd inner join category ct on ct.CategoryName=pd.Category inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id  and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) Where pd.Status='Active' and ct.Status='Active' and (ct.CategoryUrl=@Category)" + featured + bestSelling + @"
              ) as x WHERE RowNum >  " + (pageN * (pNo - 1));
            }

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = cats;
                cmd.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = cats;
                cmd.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = s_cats;
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (tps == "brand")
                {
                    products = (from DataRow dr in dt.Rows
                                select new ProductListing()
                                {
                                    Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                    ProductName = Convert.ToString(dr["ProductName"]),
                                    Brand = Convert.ToString(dr["Brand"]),
                                    ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                    SubCategory = Convert.ToString(dr["SubCategory"]),
                                    SKUCode = Convert.ToString(dr["SKUCode"]),
                                    TotalProducts = Convert.ToString(dr["recordCount"]),
                                    Stock = Convert.ToString(dr["InStock"]),
                                    Featured = Convert.ToString(dr["Featured"]),
                                    ProductImage = Convert.ToString(dr["ProductImage"]),
                                    PriceId = Convert.ToString(dr["Pid"]),
                                    ProductSize = Convert.ToString(dr["ProductSize"]),
                                    ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                    ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                    DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                    WishCount = Convert.ToInt32(Convert.ToString(dr["WishCount"])),
                                }).ToList();
                }
                else
                {
                    products = (from DataRow dr in dt.Rows
                                select new ProductListing()
                                {
                                    Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                    ProductName = Convert.ToString(dr["ProductName"]),
                                    Category = Convert.ToString(dr["CategoryName"]),
                                    Brand = Convert.ToString(dr["Brand"]),
                                    ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                    SubCategory = Convert.ToString(dr["SubCategory"]),
                                    SKUCode = Convert.ToString(dr["SKUCode"]),
                                    TotalProducts = Convert.ToString(dr["recordCount"]),
                                    Stock = Convert.ToString(dr["InStock"]),
                                    Featured = Convert.ToString(dr["Featured"]),
                                    ProductImage = Convert.ToString(dr["ProductImage"]),
                                    PriceId = Convert.ToString(dr["Pid"]),
                                    ProductSize = Convert.ToString(dr["ProductSize"]),
                                    ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                    ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                    DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                    WishCount = Convert.ToInt32(Convert.ToString(dr["WishCount"])),
                                }).ToList();
                }

            }
        }
        catch (Exception ex)
        {
            CommonModel.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListed", ex.Message);
        }
        return products;
    }
}
public class ProductListFilter
{
    public string categoryurl { get; set; }
    public string Sort { get; set; }
    public string Price { get; set; }
    public string category { get; set; }
    public string MinPrice { get; set; }
    public string MaxPrice { get; set; }
    public int pno { get; set; }
}