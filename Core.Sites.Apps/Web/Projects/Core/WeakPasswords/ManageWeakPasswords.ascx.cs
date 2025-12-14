using Core.Business.Entities;
using Core.Business.Entities.Admin;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.WeakPasswords
{
    [ManageModulePers(Add = Per.P_111, Edit = Per.P_112, Delete = Per.P_113)]    
    public partial class ManageWeakPasswords : GridModule<WeakPassword, WeakPassword.QueryBase>
    {
        
    }
}