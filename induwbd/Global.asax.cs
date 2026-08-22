using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace induwbd
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // --- Base de datos (Entity Framework) ---
            // Descomenta estas dos líneas DESPUÉS de ejecutar "Enable-Migrations"
            // (ver MIGRACION_BASE_DATOS.md). Hace que la base de datos se cree
            // y se actualice automáticamente a la última migración al arrancar.
            //
            // System.Data.Entity.Database.SetInitializer(
            //     new System.Data.Entity.MigrateDatabaseToLatestVersion<
            //         induwbd.Models.IndukitchenContext,
            //         induwbd.Migrations.Configuration>());
        }
    }
}
