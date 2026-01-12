using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Litium.Accelerator.Constants;
using Litium.Accelerator.ViewModels.Framework;
using Litium.FieldFramework;
using Litium.FieldFramework.FieldTypes;
using Litium.Products;
using Litium.Runtime.AutoMapper;
using Litium.Web;
using Litium.Web.Models;
using Litium.Web.Routing;
using Litium.Websites;

namespace Litium.Accelerator.Builders.Framework
{
    /// <summary>
    /// This Model builder is creating the open graph.
    /// See http://ogp.me/ for more info about Open Graph.
    /// </summary>
    public class OpenGraphViewModelBuilder : IViewModelBuilder<OpenGraphViewModel>
    {
        private readonly MetaService _metaService;
        private string _baseUrl;
        private readonly UrlService _urlService;
        private readonly RouteRequestLookupInfoAccessor _routeRequestLookupInfoAccessor;
        
        public OpenGraphViewModelBuilder(MetaService metaService, UrlService urlService, RouteRequestLookupInfoAccessor routeRequestLookupInfoAccessor)
        {
            _metaService = metaService;
            _urlService = urlService;
            _routeRequestLookupInfoAccessor = routeRequestLookupInfoAccessor;
        }

        public OpenGraphViewModel Build(Website website, Page page, Category category, BaseProduct baseProduct, Variant variant)
        {
            var model = new OpenGraphViewModel
            {
                Locale = CultureInfo.CurrentUICulture.IetfLanguageTag.Replace("-", "_"),
                MetaDescription = _metaService.GetDescription(page, category, baseProduct, variant)
            };

            SetPageData(model, page, category, baseProduct, variant);
            SetLogotypeImage(model, website);

            return model;
        }

        private string GetBaseUrl()
        {
            return _baseUrl != null
                ? _baseUrl
                : (_baseUrl = _urlService.GetUrl(_routeRequestLookupInfoAccessor.RouteRequestLookupInfo.DomainName));
        }

        private string GetImageUrl(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                return url.Contains("//") ? url : GetBaseUrl() + url.TrimStart('~');
            }

            return string.Empty;
        }

        private void SetLogotypeImage(OpenGraphViewModel model, Website website)
        {
            var imageUrl = website.Fields.GetValue<Guid?>(AcceleratorWebsiteFieldNameConstants.LogotypeMain)?.MapTo<ImageModel>().GetUrlToImage(System.Drawing.Size.Empty, System.Drawing.Size.Empty).Url;
            model.LogotypeImageUrl = HttpUtility.HtmlEncode(GetImageUrl(imageUrl));
            model.LogotypeVisible = !string.IsNullOrEmpty(model.LogotypeImageUrl);
        }

        private void SetPageData(OpenGraphViewModel model, Page page, Category category, BaseProduct baseProduct, Variant variant)
        {
            if (baseProduct != null)
            {
                SetProductPageData(model, baseProduct, variant);
            }
            else if (category != null)
            {
                SetCategoryPageData(model, category);
            }
            else
            {
                SetStandardPageData(model, page);
            }

            model.Title = _metaService.GetTitle(page, category, baseProduct, variant);
            model.WebSiteTitle = "site.title".AsWebsiteText();
        }

        private void SetProductPageData(OpenGraphViewModel model, BaseProduct baseProduct, Variant variant)
        {
            model.Url = _urlService.GetUrl(baseProduct, options: options => options.AbsoluteUrl = true);
            var displayImages = variant?.Fields.GetValue<IList<Guid>>(SystemFieldDefinitionConstants.Images) ?? 
                         baseProduct.Fields.GetValue<IList<Guid>>(SystemFieldDefinitionConstants.Images);
            AddOpenGraphImages(model, displayImages);
        }

        private void SetCategoryPageData(OpenGraphViewModel model, Category category)
        {
            model.Url = _urlService.GetUrl(category, options: options => options.AbsoluteUrl = true);
            var displayImages = category.Fields.GetValue<IList<Guid>>(SystemFieldDefinitionConstants.Images);
            AddOpenGraphImages(model, displayImages);
        }

        private void SetStandardPageData(OpenGraphViewModel model, Page page)
        {
            model.Url = _urlService.GetUrl(page, options: options => options.AbsoluteUrl = true);
            AddOpenGraphImages(model, GetPageImageSystemIds(page));
        }

        private List<Guid> GetPageImageSystemIds(Page page)
        {
            var imageSystemIds = page.Fields.GetValue<IList<PointerItem>>(SystemFieldDefinitionConstants.SeoImages, CultureInfo.CurrentUICulture)?
                                    .Select(x => x.EntitySystemId).ToList();
                
            if (imageSystemIds is null)
            {
                var legacySeoImage = page.Fields.GetValue<Guid?>(PageFieldNameConstants.Image);
                if (legacySeoImage != null)
                {
                    imageSystemIds = new List<Guid> { legacySeoImage.Value };
                }
            }
            
            return imageSystemIds;
        }

        private void AddOpenGraphImages(OpenGraphViewModel model, IList<Guid> displayImages, System.Drawing.Size defaultSize = default)
        {
            if (displayImages != null && displayImages.Any())
            {
                foreach (var displayImage in displayImages)
                {
                    var imageModel = displayImage.MapTo<ImageModel>();
                    if (imageModel is null)
                    {
                        continue;
                    }

                    var imageData = imageModel.GetUrlToImage(defaultSize, defaultSize);
                    if (imageData != null)
                    {
                        var ogImage = new OpenGraphImage();
                        var imageUrl = GetImageUrl(imageData.Url);
                        if (!string.IsNullOrEmpty(imageUrl))
                        {
                            var encodedUrl = imageUrl.Contains("//")
                            ? HttpUtility.HtmlEncode(imageUrl)
                            : HttpUtility.HtmlEncode(GetBaseUrl() + imageUrl);
                            ogImage.Url = encodedUrl;
                            if (imageData.Dimension is System.Drawing.Size s && !s.IsEmpty)
                            {
                                ogImage.Width = s.Width.ToString();
                                ogImage.Height = s.Height.ToString();
                            }
                            if (!string.IsNullOrEmpty(imageModel.Alt))
                            {
                                ogImage.Alt = imageModel.Alt;
                            }

                            if (!string.IsNullOrEmpty(imageModel.ContentType))
                            {
                                ogImage.ContentType = imageModel.ContentType;
                            }
                            model.Images.Add(ogImage);
                        }
                    }
                }
            }
           
        }
    }
}
