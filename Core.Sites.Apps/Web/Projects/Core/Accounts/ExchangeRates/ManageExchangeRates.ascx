<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ManageExchangeRates.ascx.cs" Inherits="Core.Sites.Apps.Web.Projects.Core.Accounts.ExchangeRates.ManageExchangeRates" %>
<web:FormSearch runat="server">
    <Inputs>
        <%= InputKeyword() %>
    </Inputs>
    <Content>
        <%= SGrid.CanAdd(HasPers(Pers.Add)).CanExport(HasPers(Pers.Export)).FieldTitle(f => f.CurrencyName).Options(op => 
        {
            op.Sort(sort => sort.Desc(f => f.CreatedDate));

            op.ColRow();
            op.Col(c => c.For(f => f.CurrencyName).ClickEdit());
            op.Col(c => c.For(f => f.Rate, 100).ClickEdit());            

            op.ColAuthor();            
            op.ColDelete();
        }) %>
    </Content>
</web:FormSearch>