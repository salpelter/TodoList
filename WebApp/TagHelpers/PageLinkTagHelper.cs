using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using WebApp.ViewModels;

namespace WebApp.TagHelpers;

// this attribute tells asp.net core that this tag helper
// applies to <div> elements with a "page-model" attribute.
[HtmlTargetElement("div", Attributes = "page-model")]
public class PageLinkTagHelper : TagHelper
{
    private readonly IUrlHelperFactory urlHelperFactory;

    public PageLinkTagHelper(IUrlHelperFactory helperFactory)
    {
        this.urlHelperFactory = helperFactory;
    }

    // these public properties are converted to kebab-case
    // and used as attributes in the tag helper
    public bool PageClassesEnabled { get; set; }

    public string PageClass { get; set; } = string.Empty;

    public string PageClassNormal { get; set; } = string.Empty;

    public string PageClassSelected { get; set; } = string.Empty;

    [HtmlAttributeName(DictionaryAttributePrefix = "page-url-")]
    public Dictionary<string, object> PageUrlValues { get; } = new Dictionary<string, object>();

    public string? PageRoute { get; set; }

    [ViewContext] // special injection attribute in asp.net core which automatically injects the current ViewContext into the tag helper
    [HtmlAttributeNotBound] // prevents this property from being set via an HTML attribute
    public ViewContext? ViewContext { get; set; }

    public PagingInfo? PageModel { get; set; }

    public string? PageAction { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (this.ViewContext is not null && this.PageModel is not null && output is not null)
        {
            // this is an *instance* of the IUrlHelper class. it looks like an interface here,
            // but in reality there's an underlying concrete class there - from the factory.
            // it contains information about the current request, routing configuration, etc.
            IUrlHelper urlHelper = this.urlHelperFactory.GetUrlHelper(this.ViewContext);
            var result = new TagBuilder("div");

            // iterate over the total number of pages and dynamically create a link tag for each page
            for (var i = 1; i <= this.PageModel.TotalPages; i++)
            {
                var tag = new TagBuilder("a");

                this.PageUrlValues[key: "page"] = i;

                tag.Attributes[key: "href"] = urlHelper.Action(
                    action: this.PageAction,
                    values: this.PageUrlValues);

                // Append is used to append plain text to the tag's content
                _ = tag.InnerHtml.Append(i.ToString(CultureInfo.InvariantCulture));

                // AppendHtml is used to append HTML markup to the tag's content, including nested tags
                _ = result.InnerHtml.AppendHtml(tag);

                if (this.PageClassesEnabled)
                {
                    tag.AddCssClass(this.PageClass);
                    tag.AddCssClass(i == this.PageModel.CurrentPage
                        ? this.PageClassSelected : this.PageClassNormal);
                }
            }

            _ = output.Content.AppendHtml(result.InnerHtml);
        }
    }
}
