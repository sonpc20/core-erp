function GridHot_Inputs()
{
    this.createColumnUser = function (options) { options = this.createNewOption(options, "UserId", "FulleNameEmployeeCode", "FulleNameEmployeeCode", "90px", "Tài khoản nhân viên", "Tài khoản nhân viên", "Web.Projects.Core.Inputs.UserInput", "ManageUsers"); return this.columnAutocomplete(options); };
}