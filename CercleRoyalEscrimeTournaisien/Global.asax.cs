using System;
using System.IO;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace CercleRoyalEscrimeTournaisien
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private static System.Threading.Timer _cachePurgeTimer;
        protected void Application_Start()
        {
            var cachePath = Server.MapPath("~/App_Data/ftp-cache");
            Directory.CreateDirectory(cachePath);

            _cachePurgeTimer = new System.Threading.Timer(
                _ => FtpCacheCleaner.PurgeOlderThan(cachePath, TimeSpan.FromHours(24)),
                null,
                TimeSpan.Zero,
                TimeSpan.FromHours(24));

            Models.MainModel.ScreenToShow = Models.TypeScreenToShow.ScreenBannier;
            Models.MainModel.DateCurrent = DateTime.Now;
            Models.MainModel.NumeroAlbumCurrent = 12;
            Models.MainModel.NumeroPhotoOfAlbumCurrent = 1;
            Models.MainModel.HasPubAlreadyShowed = true;

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        protected void Application_End()
        {
            _cachePurgeTimer?.Dispose();
        }
    }
}