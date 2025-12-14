using Core.Business.Entities;
using Core.Business.Identitier;
using Core.Extensions;
using Core.Sites.Libraries.Attributes;
using Core.Types;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
namespace Core.Sites.Libraries.SControls
{
    public class SCodeInput<T> : SInputBase<T, SCodeInput<T>> 
    {
        [JsonProperty("objectType")]  protected ObjectType _objectType { set; get; } = Core.Business.Entities.ObjectType.Unknown;
        [JsonProperty("id")]          protected object     _id         { set; get; }
        [JsonProperty("companyId")]   protected int        _companyId  { set; get; }
        [JsonProperty("enabled")]     protected bool?      _enabled    { set; get; } = true;                              

        [JsonProperty("name")]        protected string     _name        => NameInput;
        [JsonProperty("placeholder")] protected string     _placeholder => PlaceholderInput;
        
        public SCodeInput<T> ObjectType(ObjectType objectType) => Chain(t => t._objectType = objectType);
        public SCodeInput<T> Id        (object id            ) => Chain(t => t._id         = id        );
        public SCodeInput<T> CompanyId (int companyId        ) => Chain(t => t._companyId  = companyId );
        public SCodeInput<T> Enabled   (bool? enabled        ) => Chain(t => t._enabled    = enabled   );

        protected override string Build()
        {
            if (_enabled == null)
            {
                var typeOfId = _id.GetType();

                if (typeOfId == typeof(int))
                {
                    if ((int)_id > 0) Enabled(false);
                }
                else if (typeOfId == typeof(StwId))
                {
                    if (((StwId)_id).Value != Guid.Empty) Enabled(false);
                }
            }

            return $"<div data-element='codeinput' hidden {(WidthInput == 0 ? string.Empty : $"style='min-width:{WidthInput}px'")}>" +
                $"<input autocomplete='off' {GetDataAttribute()} />" +
                $"<div hidden>{this.ToJson2()}</div>" +
                $"</div>";
        }
    }

    public class CodeInputHelper : IAjax
    {
        public void GetCode([NeedValidateCompany] int companyId, ObjectType type) => this.SetData("Code", type.CreateNewIdentityCode(companyId).GetCode());
    }
}