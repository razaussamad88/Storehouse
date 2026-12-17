using System.Web;
using System.Web.Optimization;

namespace DejaVu
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            string scriptDir = "~/Scripts/", stylesDir = "~/Styles/";


            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        scriptDir + "jquery-{version}.js",
                        scriptDir + "jquery.min.js")
                        );

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      scriptDir + "bootstrap.js",
                        scriptDir + "metisMenu.js",
                        scriptDir + "morris.js",
                        scriptDir + "morris-data.js",
                        scriptDir + "raphael.js",
                        scriptDir + "sb-admin-2.js")
                      );


            // STYLES
            bundles.Add(new StyleBundle("~/Styles/css").Include(
                      stylesDir + "bootstrap.css",
                      stylesDir + "font-awesome.css",
                      stylesDir + "metisMenu.css",
                      stylesDir + "morris.css",
                      stylesDir + "sb-admin-2.css")
                      );
        }
    }
}
