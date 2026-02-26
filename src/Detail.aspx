<%@ Page Title="ToDo詳細" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Detail.aspx.cs" Inherits="TodoApp.Detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>ToDo詳細</h2>

    <dl>
        <div class="detail-group">
            <dt>タイトル</dt>
            <dd><asp:Label ID="lblTitle" runat="server" /></dd>
        </div>
        <div class="detail-group">
            <dt>説明</dt>
            <dd><asp:Label ID="lblDescription" runat="server" /></dd>
        </div>
        <div class="detail-group">
            <dt>作成日時</dt>
            <dd><asp:Label ID="lblCreatedAt" runat="server" /></dd>
        </div>
        <div class="detail-group">
            <dt>期限日時</dt>
            <dd><asp:Label ID="lblDueDate" runat="server" /></dd>
        </div>
        <div class="detail-group">
            <dt>優先度</dt>
            <dd><asp:Label ID="lblPriority" runat="server" /></dd>
        </div>
        <div class="detail-group">
            <dt>状態</dt>
            <dd><asp:Label ID="lblStatus" runat="server" /></dd>
        </div>
    </dl>

    <div class="action-bar">
        <div>
            <asp:Button ID="btnEdit" runat="server" Text="編集" CssClass="btn btn-primary" OnClick="btnEdit_Click" />
            <asp:Button ID="btnToggle" runat="server" CssClass="btn btn-success" OnClick="btnToggle_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="削除" CssClass="btn btn-danger" OnClick="btnDelete_Click"
                OnClientClick="return confirm('本当に削除しますか？');" />
        </div>
        <a href="Default.aspx">一覧に戻る</a>
    </div>
</asp:Content>
