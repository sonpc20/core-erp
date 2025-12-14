function ManageJobTitles_Pers()
{
    $.extend(this, new FormAssignPermission());

    this.dataSave = function (data) { data.JobTitleId = this.res.Data.JobTitleId; };
}