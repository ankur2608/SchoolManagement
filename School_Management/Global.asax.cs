using System;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace School_Management
{
    public class MvcApplication : System.Web.HttpApplication
    {

        protected void Application_Start()
        {

            // Register application areas, filters, routes, and bundles
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}