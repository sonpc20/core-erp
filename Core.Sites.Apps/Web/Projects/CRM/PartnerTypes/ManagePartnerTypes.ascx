<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManagePartnerTypes.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.CRM.PartnerTypes.ManagePartnerTypes" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword()  %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.PartnerTypeName).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRowColor();
            op.Col(c => c.For(f => f.PartnerTypeName, 200).ClickEdit());            
            op.Col(c => c.For(f => f.Description).AllowSorting(false));

            op.Col(c => c.For(f => f.TotalPartner, 90));

            op.ColAuthor();            
            op.ColDelete();
        }) %>
    </Content>    
</web:FormSearch>