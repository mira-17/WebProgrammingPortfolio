using System.Web;
using System.Web.Optimization;

namespace WebProgrammingPortfolio
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            // Our CSS files: the shared layout first, then one file per page.
            // (Bootstrap's CSS is not used, so the site looks like the instructor's.)
            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/Site.css",
                      "~/Content/main.css",
                      "~/Content/about.css",
                      "~/Content/contact.css",
                      "~/Content/blog.css"));
        }
    }
}