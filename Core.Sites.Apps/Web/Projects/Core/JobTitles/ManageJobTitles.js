function ManageJobTitles()
{
    $.extend(this, new ModuleGrid());

    this.assignPermission = function (data)
    {
        Core.showPopupModule("ManageJobTitles_Pers", { data: { JobTitleId: data.JobTitleId } });
    }
}