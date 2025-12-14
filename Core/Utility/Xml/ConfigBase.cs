using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;
namespace Core.Utility.Xml
{
    /// <summary>
    /// Class Base để đọc file config do lập trình viên định nghĩa
    /// </summary>
    public abstract class ConfigBase
    {        
        public virtual string GetPath() => GetType().FullName + ".config";
        public virtual void AfterLoad() { }
        [Serializable] public class XmlBase
        {
            [XmlAnyAttribute] public List<XmlAttribute> Settings { get; set; }
            public TValue GetSetting<TValue>(string name)
            {
                var setting = Settings.FirstOrDefault(s => s.Name == name);
                return setting == null ? default : setting.Value.To<TValue>();
            }
        }
        public virtual XmlSerializerNamespaces GetNamespaces() => null;
    }
    public abstract class ConfigBase<TConfig> : ConfigBase where TConfig : ConfigBase, new()
    {
        public static TConfig Load(Action<TConfig> action = null) => ReadConfig<TConfig>.Load(action);
    }
}
