<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePartners.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.CRM.Partners.ManagePartners" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
        <web:OrgFilters runat="server" />
        <%= JSearch.With<PartnerGroupInput>(ip => ip.Name("PartnerGroupId")).More() %>
        <%= JSearch.With<PartnerSourceInput>(ip => ip.Name("PartnerSourceId")).More() %>
        <%= JSearch.With<PartnerTypeInput>(ip => ip.Name("PartnerTypeId")).More() %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(Can(Pers.Add)).CanExport(Can(Pers.Export)).FieldTitle(f => f.PartnerName).Options(op => 
        {
            op.Frozen(3).Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRowColor();

            op.Col(c => c.For(f => f.PartnerCode, 100).ClickEdit());
            op.Col(c => c.For(f => f.PartnerName, 200).ClickEdit());

            op.Col(c => c.For(f => f.Phone, 100));
            op.Col(c => c.For(f => f.Email, 150));
            op.Col(c => c.For(f => f.TaxCode, 150));

            op.Col(c => c.For(f => f.CompanyNameOfPartner, 200));
            op.Col(c => c.For(f => f.ContactName, 150));
            op.Col(c => c.For(f => f.ContactPhone, 130));

            op.Col(c => c.For(f => f.Anniversary, 130));
            op.Col(c => c.For(f => f.Website, 130));
                      
            op.ColAuthor();
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>