<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Routing" %>


<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup
        RegisterProducts(RouteTable.Routes);
    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }
    void RegisterProducts(RouteCollection routes)
    {
        routes.Clear();
        routes.Ignore("{resource}.axd/{*pathInfo}");
        routes.MapPageRoute("/Login", "login", "~/login.aspx");
        routes.MapPageRoute("/Blog", "blog/{BName}", "~/blog-detail.aspx");
        routes.MapPageRoute("/productType", "Shop/{PTypeURL}", "~/product-listing.aspx");
        routes.MapPageRoute("/productDetail", "{productType}/{PURL}", "~/product-detail.aspx");
        routes.MapPageRoute("/MyProfile", "account", "~/my-profile.aspx");
        routes.MapPageRoute("/MyOrders", "orders", "~/my-orders.aspx");
        routes.MapPageRoute("/OrderDetails", "orderdetails", "~/order-detail.aspx");
        routes.MapPageRoute("/MyAddress", "address", "~/my-addresses.aspx");
        routes.MapPageRoute("/EditAddress", "editaddress", "~/edit-address.aspx");
        routes.MapPageRoute("/MyPassword", "changepassword", "~/change-password.aspx");
    }


    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs

    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }

</script>
