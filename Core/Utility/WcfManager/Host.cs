using Core.Extensions;
using System;
using System.IdentityModel.Selectors;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
namespace Core.Utility.WcfManager
{
    public class Host
    {
        private ServiceHost serviceHost = null;
        public void SetService(ServiceHost serviceHost) => this.serviceHost = serviceHost;
        public ServiceHost GetService() => serviceHost;
        public CommunicationState State => serviceHost == null ? CommunicationState.Closed : serviceHost.State;
        public TimeSpan CloseTimeout => serviceHost == null ? TimeSpan.Zero : serviceHost.CloseTimeout;
        public TimeSpan OpenTimeout => serviceHost == null ? TimeSpan.Zero : serviceHost.OpenTimeout;
        public string Name { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
        public string TcpService { get; set; } = string.Empty;
        public string HttpService { get; set; } = string.Empty;

        private ServiceInfoAttribute serviceInfo = null;
        public ServiceInfoAttribute ServiceInfo
        {
            set => serviceInfo = value;
        }

        /// <summary>
        /// Thiết lập thông tin Service
        /// </summary>
        /// <param name="si"></param>
        public void SetServiceInfo(ServiceInfoAttribute si)
        {
            // Thông tin Host
            serviceInfo = si;

            // Tên Service
            Name = serviceInfo.Name;

            // Type Service
            TypeName = serviceInfo.TypeName;

            // Lấy ra địa chỉ hiện thời của máy đang chạy
            string ip = si.Ip.WhenEmpty(() => CurrentDns.Inst.GetAddress());

            // Địa chỉ tcpService
            TcpService = tcpServiceTemp.Frmat(ip, this.serviceInfo.Name, si.TcpPort);

            // Địa chỉ Http Service
            HttpService = httpServiceTemp.Frmat(ip, this.serviceInfo.Name, si.HttpPort);
        }

        /// <summary>
        /// Khởi tạo một service Host
        /// </summary>
        private void Create()
        {
            // Nếu đã tồn tại rồi thì hủy
            if (serviceHost != null) serviceHost.Abort();

            // TcpBinding
            // The binding is where we can choose what transport layer we want to use. HTTP, TCP ect.            
            NetTcpBinding tcpBinding = new NetTcpBinding();
            tcpBinding.TransactionFlow = false;
            tcpBinding.Security.Transport.ProtectionLevel = serviceInfo.ProtectionLevel; //ProtectionLevel.EncryptAndSign;
            tcpBinding.Security.Transport.ClientCredentialType = serviceInfo.TcpClientCredentialType; //TcpClientCredentialType.Windows;
            tcpBinding.Security.Mode = serviceInfo.SecurityMode; //SecurityMode.None; // <- Very crucial

            tcpBinding.CloseTimeout = tcpBinding.SendTimeout = tcpBinding.ReceiveTimeout = new TimeSpan(0, 3, 0);
            tcpBinding.MaxBufferPoolSize = tcpBinding.MaxReceivedMessageSize = tcpBinding.MaxBufferSize = tcpBinding.ReaderQuotas.MaxStringContentLength = 2147483647;

            // Khởi tạo Service Host
            serviceHost = new ServiceHost(serviceInfo.Type);

            // Có provider kiểm tra username và password không
            if (serviceInfo.TypeValidateUserName != null)
            {
                tcpBinding.Security.Mode = SecurityMode.TransportWithMessageCredential;
                tcpBinding.Security.Message.ClientCredentialType = MessageCredentialType.UserName;
                tcpBinding.Security.Transport.ClientCredentialType = TcpClientCredentialType.Certificate;
                serviceHost.Credentials.UserNameAuthentication.UserNamePasswordValidationMode = UserNamePasswordValidationMode.Custom;
                serviceHost.Credentials.UserNameAuthentication.CustomUserNamePasswordValidator = serviceInfo.TypeValidateUserName.CreateInstance<UserNamePasswordValidator>();
                serviceHost.Credentials.ServiceCertificate.SetCertificate(StoreLocation.LocalMachine, StoreName.My, X509FindType.FindByThumbprint, serviceInfo.FindValue);
            }

            serviceHost.CloseTimeout = new TimeSpan(0, 3, 0);

            // Add a endpoint
            serviceHost.AddServiceEndpoint(serviceInfo.Type.GetInterfaces()[0], tcpBinding, TcpService);

            // A channel to describe the service. Used with the proxy scvutil.exe tool
            ServiceMetadataBehavior metadataBehavior = serviceHost.Description.Behaviors.Find<ServiceMetadataBehavior>();

            // Nếu Null
            if (metadataBehavior == null)
            {
                // This is how I create the proxy object that is generated via the svcutil.exe tool
                metadataBehavior = new ServiceMetadataBehavior();
                metadataBehavior.HttpGetUrl = new Uri(HttpService);
                metadataBehavior.HttpGetEnabled = true;
                serviceHost.Description.Behaviors.Add(metadataBehavior);
            }

            // if not found ServiceDebugBehavior - add behavior with setting turned on 
            ServiceDebugBehavior debug = serviceHost.Description.Behaviors.Find<ServiceDebugBehavior>();
            if (debug == null) serviceHost.Description.Behaviors.Add(new ServiceDebugBehavior() { IncludeExceptionDetailInFaults = true });

            // make sure setting is turned ON
            else if (!debug.IncludeExceptionDetailInFaults) debug.IncludeExceptionDetailInFaults = true;

            ContractDescription cd = serviceHost.Description.Endpoints[0].Contract;
            foreach (var f in cd.Operations)
            {
                DataContractSerializerOperationBehavior serializerBehavior = f.Behaviors.Find<DataContractSerializerOperationBehavior>();
                if (serializerBehavior == null)
                {
                    serializerBehavior = new DataContractSerializerOperationBehavior(f);
                    f.Behaviors.Add(serializerBehavior);
                }
                serializerBehavior.MaxItemsInObjectGraph = 2147483647;
            }

            ServiceThrottlingBehavior throttlingBehavior = new ServiceThrottlingBehavior
            {
                MaxConcurrentCalls = 16,
                MaxConcurrentInstances = int.MaxValue,
                MaxConcurrentSessions = 10
            };
            serviceHost.Description.Behaviors.Add(throttlingBehavior);
        }

        // Mấu tcp Service
        private string tcpServiceTemp = "net.tcp://{0}:{2}/{1}";

        // Mẫu http Service
        private string httpServiceTemp = "http://{0}:{2}/{1}";

        /// <summary>
        /// Mở Host
        /// </summary>
        public void Open()
        {
            // Nếu chưa có serviceHost hoặc đã đóng rồi thì tạo service mới và bind lại event
            if (serviceHost.IsNull() || State == CommunicationState.Closed)
            {
                Create();
                BindEvent();
            }

            // Mở Host
            serviceHost.Open();
        }

        /// <summary>
        /// Hủy bỏ sự kiện
        /// </summary>
        public void ClearEvent()
        {
            if (serviceHost.IsNull()) return;
            if (!IsNullChangeState)
            {
                serviceHost.Closed -= ChangeState;
                serviceHost.Opened -= ChangeState;
                ChangeState = null;
            }
        }

        /// <summary>
        /// Bind sự kiện
        /// </summary>
        public void BindEvent()
        {
            if (serviceHost.IsNotNull())
            {
                serviceHost.Closed += ChangeState;
                serviceHost.Opened += ChangeState;
            }
        }

        /// <summary>
        /// Đóng host -- Anh Sơn tội lỗi : Không start dc Service sẽ bị lỗi
        /// </summary>
        public void Close()
        {
            if (serviceHost.State != CommunicationState.Closed)
            {
                //try { this.serviceHost.Close(); }
                try { serviceHost.Abort(); }
                catch { }
            }
        }

        /// <summary>
        /// Kiểm tra xem sự kiện thay đổi State có hay không
        /// </summary>
        public bool IsNullChangeState => ChangeState.IsNull();

        /// <summary>
        /// Sự kiện thay đổi trạng thái
        /// </summary>
        public EventHandler ChangeState;
    }
}
