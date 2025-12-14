<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePartners_FormEdit.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.CRM.Partners.ManagePartners_FormEdit" %>
<web:RowCols runat="server" RowCss="form-top">
    <web:FCol Width="600">
        <Content>
            <% var wLabel  = 95; %>
            <% var wLabel2 = 70; %>
            <%= Code(f => f.PartnerCode, wLabel, 90, ip => ip.ObjectType(ObjectType.Partner).Id(Entity.PartnerId).Enabled(false))
               .TextBox(f => f.PartnerName, 100) %>
            <%= TextBox(f => f.CompanyNameOfPartner, wLabel) %>
            <%= TextBox(f => f.TaxCode, wLabel) %>
            <%= TextBox(f => f.Address, wLabel) %>
            <%= TextBox(f => f.Phone, wLabel).TextBox(f => f.Email, wLabel2) %>

            <%= TextBox(f => f.Website, wLabel).DatePicker(f => f.Anniversary, wLabel2, line: ln => ln.TextLabel("Ngày sinh")) %>
                        
            <%= TextArea(f => f.Description, wLabel, input:ip => ip.Height(55).Options(op => op.Rows(3))).AlignCenter(false) %>
        </Content>
    </web:FCol>
    <web:FCol>
        <Content>
            <% var wLabel = 120; %>
            <%= With<PartnerTypeInput>(f => f.PartnerTypeId, wLabel) %>
            <%= With<PartnerSourceInput>(f => f.PartnerSourceId, wLabel) %>
            <%= With<PartnerGroupInput>(f => f.PartnerGroupId, wLabel) %>
            <%= TextBox(f => f.ContactName, wLabel) %>
            <%= TextBox(f => f.ContactPhone, wLabel) %>

            <%= With<CompanyBranchInput>(f => f.CompanyBranchId, wLabel) %>
            <%= With<DepartmentInput>(f => f.DepartmentId, wLabel) %>
            <%= Empty(wLabel).Checkbox(f => f.IsCustomer, 100).Checkbox(f => f.IsSupplier) %>
        </Content>
    </web:FCol>
</web:RowCols>
<web:Tabs runat="server">
    <Setting />
    <Items>
        <web:Tab Text="Người phụ trách" Icon="bi bi-person">
            <Content>
                <%= STable<PartnerUser.Item>().Deny().Data("PartnerUser").Options(op =>
                {                    
                    op.Name("gridPartnerUser").MinSpareRows(1);
                    op.ColumnUser(f => f.FulleNameEmployeeCode).Width(220).Duplicate(false);
                    op.ColumnText(f => f.Description);
                }) %>
            </Content>
        </web:Tab>
        <web:Tab Text="Liên hệ"   Icon="bi bi-telephone"></web:Tab>
        <web:Tab Text="Tài khoản" Icon="bi bi-person-lock"></web:Tab>
    </Items>
</web:Tabs>