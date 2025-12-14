<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageCurrencies.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Accounts.Currencies.ManageCurrencies" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.Name).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.Name).ClickEdit());
            op.Col(c => c.For(f => f.Text, 100).ClickEdit());
            op.Col(c => c.For(f => f.Code, 80).TextAlign(Align.Center));
            op.Col(c => c.For(f => f.Symbol, 80).TextAlign(Align.Center));

            op.ColAuthor();            
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>