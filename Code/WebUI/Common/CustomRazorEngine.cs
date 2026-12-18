using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DejaVu.Common
{
    public class CustomRazorEngine : RazorViewEngine
    {

        private static readonly string[] NEW_PARTIAL_VIEW_FORMATS = new[] {
            "~/Views/Shared/Components/Page/{0}.cshtml",
            "~/Views/Shared/Components/Grid/{0}.cshtml"
        };

        public CustomRazorEngine()
        {
            // Keep existing locations in sync
            base.PartialViewLocationFormats = base.PartialViewLocationFormats.Union(NEW_PARTIAL_VIEW_FORMATS).ToArray();
        }
    }
}