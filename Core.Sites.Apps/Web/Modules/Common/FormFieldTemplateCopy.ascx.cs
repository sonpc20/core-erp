using Core.Attributes;
using Core.Business.Services.Templates;
using Core.Extensions;
using Core.Reflectors;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System;
using System.Linq;

namespace Core.Sites.Apps.Web.Modules.Common
{
    [Js("/Web/Modules/Common/FormFieldTemplateCopy.js")]
    [Module]
    public partial class FormFieldTemplateCopy : PortalModule
    {
        public string TypeObject { set; get; }

        protected override void OnInitData()
        {
            var type = Type.GetType(TypeObject);
            var fields = ReflectTypeListPropertyWithAttribute<PropertyInfoAttribute>.Inst[type];
            var templates = ReflectTypeListPropertyWithAttribute<TemplateAttribute>.Inst[type];
            var items = fields.Join(templates, f => f.T1.Name, t => t.T1.Name, (f, t) => new Item { FieldName = f.T1.Name, FieldTitle = f.T2.Name.Translate() }).ToList();
            items.Set("Items");
        }

        public class Item
        {
            [PropertyInfo("Trường dữ liệu")] public string FieldName  { set; get; }
            [PropertyInfo("Tên trường")] public string FieldTitle { set; get; }
        }
    }
}