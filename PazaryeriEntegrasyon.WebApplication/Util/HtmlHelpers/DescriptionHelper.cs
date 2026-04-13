using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.HtmlHelpers
{
    using System;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Razor.TagHelpers;

    /// <summary>
    /// <see cref="ITagHelper"/> Attribute'a ait description ile tooltip yaratmak için kullanılır.
    /// </summary>
    //[HtmlTargetElement("span", Attributes = DescriptionForAttributeName)]
    [HtmlTargetElement("description-tooltip", TagStructure = TagStructure.WithoutEndTag)]
    public class DescriptionTooltipHelper : TagHelper
    {
        private const string DescriptionForAttributeName = "description-for";

        public DescriptionTooltipHelper(IHtmlGenerator generator)
        {
            Generator = generator;
        }

        [HtmlAttributeNotBound]
        [ViewContext]
        public ViewContext ViewContext { get; set; }

        protected IHtmlGenerator Generator { get; }

        [HtmlAttributeName(DescriptionForAttributeName)]
        public ModelExpression DescriptionFor { get; set; }


        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            var metadata = DescriptionFor.Metadata;

            if (metadata == null)
            {
                throw new InvalidOperationException(string.Format("No provided metadata ({0})", DescriptionForAttributeName));
            }

            if (!string.IsNullOrWhiteSpace(metadata.Description))
            {
                output.TagName = "a";
                output.TagMode = TagMode.StartTagAndEndTag;
                var sb = new StringBuilder();
                sb.AppendFormat("<span class=\"fa fa-question-circle\" data-toggle=\"tooltip\" data-original-title=\"{0}\" style=\"color:#407de8\" ></span>", metadata.Description);
                output.PreContent.SetHtmlContent(sb.ToString());
            }
        }
    }
}
