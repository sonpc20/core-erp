function ManagePackageServices_Pers()
{
    $.extend(this, new FormAssignPermission());

    this.whenButtons(function (buttons)
    {
        buttons.splice(1, 0, this.newButton("Lưu và cho boss", "bi bi-save", Css.primary, "saveAndAssignBoss"));
    });

    this.dataSave          = function (data) { data.PackageServiceId = this.res.Data.PackageServiceId; };
    this.saveAndAssignBoss = function (    ) { this.doSave(data => data.AssignForBoss = true); };
}