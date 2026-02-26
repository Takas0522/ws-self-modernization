<%@ Page Title="タスク編集" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Inherits="TodoApp.Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2><asp:Literal ID="PageTitle" runat="server" /></h2>

    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="validation-summary" />

    <div class="form-group">
        <label for="<%= txtTitle.ClientID %>">タイトル</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator ID="rfvTitle" runat="server"
            ControlToValidate="txtTitle"
            ErrorMessage="タイトルは必須です。"
            Display="Dynamic"
            CssClass="field-validation-error" />
    </div>

    <div class="form-group">
        <label for="<%= txtDescription.ClientID %>">説明</label>
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" />
    </div>

    <div class="form-group">
        <label for="<%= txtDueDate.ClientID %>">期限日時</label>
        <asp:TextBox ID="txtDueDate" runat="server" TextMode="SingleLine" CssClass="form-control" type="datetime-local" />
    </div>

    <div class="form-group">
        <label for="<%= ddlPriority.ClientID %>">優先度</label>
        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
            <asp:ListItem Text="低" Value="0" />
            <asp:ListItem Text="中" Value="1" Selected="True" />
            <asp:ListItem Text="高" Value="2" />
        </asp:DropDownList>
    </div>

    <div class="form-actions">
        <asp:Button ID="btnSave" runat="server" Text="保存" OnClick="btnSave_Click" CssClass="btn btn-primary" />
        <asp:Button ID="btnCancel" runat="server" Text="キャンセル" OnClick="btnCancel_Click" CausesValidation="false" CssClass="btn btn-secondary" />
    </div>
</asp:Content>
