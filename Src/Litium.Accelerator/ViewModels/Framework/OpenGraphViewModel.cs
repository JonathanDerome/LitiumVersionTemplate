using System;
using System.Collections.Generic;
using System.Drawing;
using Litium.Accelerator.Builders;

namespace Litium.Accelerator.ViewModels.Framework
{
    public class OpenGraphViewModel : IViewModel
    {
        [Obsolete("Use Images instead.")]
        public string ImageUrl { get; set; }

        [Obsolete("Use Images for checking image visible instead.")]
        public bool ImageVisible { get; set; }
        public string Locale { get; set; }
        public string LogotypeImageUrl { get; set; }
        public bool LogotypeVisible { get; set; }
        public string MetaDescription { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string WebSiteTitle { get; set; }
        public List<OpenGraphImage> Images { get; set; } = new List<OpenGraphImage>();
    }

    public class OpenGraphImage
    {
        public string Url { get; set; }
        public string Title { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string Alt { get; set; }
        public string ContentType { get; set; }
    }
}
