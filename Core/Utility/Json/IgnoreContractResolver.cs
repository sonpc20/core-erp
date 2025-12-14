using Core.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Utility.Json
{
    public class IgnoreContractResolver : DefaultContractResolver
    {
        private readonly string[] ignoreProperties;

        public IgnoreContractResolver(params string[] ignoreProperties) => this.ignoreProperties = ignoreProperties;
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization) => base.CreateProperties(type, memberSerialization).FindNewItems(ignoreProperties, p => p.PropertyName, ip => ip).ToList();
    }
}
