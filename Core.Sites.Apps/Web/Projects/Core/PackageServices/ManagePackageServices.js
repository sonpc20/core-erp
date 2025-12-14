function ManagePackageServices()
{
    $.extend(this, new ModuleGrid());

    this.assignPermission = function (data)
    {
        Core.showPopupModule("ManagePackageServices_Pers", { data: { PackageServiceId: data.PackageServiceId } });
    }
}