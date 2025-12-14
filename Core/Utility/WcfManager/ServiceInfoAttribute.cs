using Core.Attributes;
using System;
using System.Net.Security;
using System.ServiceModel;
namespace Core.Utility.WcfManager
{
    /// <summary>
    /// Thông tin về Service
    /// </summary>
    public class ServiceInfoAttribute : ClassInfoAttribute
    {
        public string Name { get; } = string.Empty;
        public ServiceInfoAttribute(string name) => Name = name;
        public string Ip { get; set; } = string.Empty;
        public int TcpPort { get; set; } = 3011;
        public int HttpPort { get; set; } = 3002;
        public ProtectionLevel ProtectionLevel { get; set; } = ProtectionLevel.EncryptAndSign;
        public TcpClientCredentialType TcpClientCredentialType { get; set; } = TcpClientCredentialType.Windows;
        public SecurityMode SecurityMode { get; set; } = SecurityMode.None;
        public Type TypeValidateUserName { set; get; }
        public string FindValue { set; get; }
    }
}