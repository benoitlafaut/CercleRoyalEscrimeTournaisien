using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Web.Hosting;

namespace LibrarySearchPDF
{
    public class ClassLibrarySearchPDF
    {
        public async Task<string> VoirPdf(string url)
        {
            string driverDir = GetDriverDirectory();
            var service = ChromeDriverService.CreateDefaultService(driverDir);
            service.HideCommandPromptWindow = true;

            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            using (var driver = new ChromeDriver(service, options))
            {
                driver.Navigate().GoToUrl(url);
                var href = driver.FindElement(By.CssSelector(".BrowserPreviewDownloadButton a"))
                                 .GetAttribute("href");
            }

            //var browserFetcher = new BrowserFetcher();
            ////await browserFetcher.DownloadAsync();
            //var browser = await Puppeteer.LaunchAsync(   new LaunchOptions { Headless = true });
            //var page = await browser.NewPageAsync();
            //await page.GoToAsync("https://os5.mycloud.com/action/share/baffc436-b587-4a5c-a99b-41f46165bceb");

            //await page.ScreenshotAsync(outputFile);

            //var browserFetcher = new BrowserFetcher();


            //var browser = await Puppeteer.LaunchAsync(
            //    new LaunchOptions { Headless = true });
            // var page = await browser.NewPageAsync();
            //await page.GoToAsync("http://www.google.com");
            //await page.ScreenshotAsync(outputFile);

            //await new BrowserFetcher().DownloadAsync();

            //// browser execution configs
            //var launchOptions = new LaunchOptions
            //{
            //    Headless = true, // = false for testing
            //};

            //// open a new page in the controlled browser
            //using (var browser = await Puppeteer.LaunchAsync(launchOptions))
            //using (var page = await browser.NewPageAsync())
            //{
            //    // visit the target page
            //    await page.GoToAsync("https://scrapingclub.com/exercise/list_infinite_scroll/");
            //    // retrieve the HTML source code and log it
            //    var html = await page.GetContentAsync();
            //    Console.WriteLine(html);
            //}

            return null;

            //using (var playwright = await Playwright.CreateAsync())
            //{
            //    var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            //    {
            //        Headless = true, // Passez à false pour observer le chargement / debug
            //        Channel = "chrome"
            //    });
            //    var context = await browser.NewContextAsync(new BrowserNewContextOptions
            //    {
            //        AcceptDownloads = true
            //    });
            //    var page = await context.NewPageAsync();
            //    page.SetDefaultTimeout(30000);

            //    await page.GotoAsync(url, new PageGotoOptions
            //    {
            //        WaitUntil = WaitUntilState.NetworkIdle
            //    });

            //    var button = page.Locator(".BrowserPreviewDownloadButton a");
            //    string fileToDownload = button.GetAttributeAsync("href").Result;

            //    return fileToDownload;
            //}
        }

        public string GetDriverDirectory()
        {
            if (HostingEnvironment.IsHosted)
            {
                return HostingEnvironment.MapPath("~/Chrome");
            }

            // Repli si exécuté hors contexte IIS/ASP.NET (ex. test unitaire)
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Drivers");
        }
    }
}
    