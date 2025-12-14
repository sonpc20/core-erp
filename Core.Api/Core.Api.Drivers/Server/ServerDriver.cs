using Core.Api.Drivers.Server.Entities;
using Core.Api.Drivers.Utilities;

namespace Core.Api.Drivers.Server
{
    public class ServerDriver : ApiDriverBase
    {
        private const string ApiResetConfigByCompany                           = "api/ResetConfigByCompany";
        private const string ApiResetConfigByCore                              = "api/ResetConfigByCore";
        private const string ApiSendNewLabel                                   = "api/SendNewLabel";
        private const string ApiResetGlobalConfig                              = "api/ResetGlobalConfig";
        private const string ApiReloadUser                                     = "api/ReloadUser";
        private const string ApiReloadPermissionOfUser                         = "api/ReloadPermissionOfUser";
        private const string ApiReloadPermisionsOfCompany                      = "api/ReloadPermisionsOfCompany";
        private const string ApiSendNotificationByPermissions                  = "api/SendNotificationByPermissions";

        public ResetConfigByCompany.Response          ResetConfigByCompany(ResetConfigByCompany.Request request)                   => Call<ResetConfigByCompany.Request, ResetConfigByCompany.Response>(ApiResetConfigByCompany, request);  
        public ResetConfigByCore.Response             ResetConfigByCore(ResetConfigByCore.Request request)                         => Call<ResetConfigByCore.Request, ResetConfigByCore.Response>(ApiResetConfigByCore, request);  
        public SendNewLabel.Response                  SendNewLabel(SendNewLabel.Request request)                                   => Call<SendNewLabel.Request, SendNewLabel.Response>(ApiSendNewLabel, request);  
        public ResetGlocalConfig.Response             ResetGlocalConfig(ResetGlocalConfig.Request request)                         => Call<ResetGlocalConfig.Request, ResetGlocalConfig.Response>(ApiResetGlobalConfig, request);         
        public ReloadUser.Response                    ReloadUser(ReloadUser.Request request)                                       => Call<ReloadUser.Request, ReloadUser.Response>(ApiReloadUser, request);
        public ReloadPermissionOfUser.Response        ReloadPermissionOfUser(ReloadPermissionOfUser.Request request)               => Call<ReloadPermissionOfUser.Request, ReloadPermissionOfUser.Response>(ApiReloadPermissionOfUser, request);
        public ReloadPermisionsOfCompany.Response     ReloadPermisionsOfCompany(ReloadPermisionsOfCompany.Request request)         => Call<ReloadPermisionsOfCompany.Request, ReloadPermisionsOfCompany.Response>(ApiReloadPermisionsOfCompany, request);
        public SendNotificationByPermissions.Response SendNotificationByPermissions(SendNotificationByPermissions.Request request) => Call<SendNotificationByPermissions.Request, SendNotificationByPermissions.Response>(ApiSendNotificationByPermissions, request);
    }
}