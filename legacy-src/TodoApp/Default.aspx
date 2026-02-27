<%@ Page Title="ToDo一覧" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TodoApp.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>ToDo一覧</h2>
    <div class="actions">
        <a href="Edit.aspx" class="btn">新規タスク追加</a>
    </div>

    <div class="filters">
        <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
            <asp:ListItem Text="すべて" Value="" />
            <asp:ListItem Text="未完了" Value="incomplete" />
            <asp:ListItem Text="完了済み" Value="completed" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlPriorityFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
            <asp:ListItem Text="すべての優先度" Value="" />
            <asp:ListItem Text="低" Value="low" />
            <asp:ListItem Text="中" Value="medium" />
            <asp:ListItem Text="高" Value="high" />
        </asp:DropDownList>
        <asp:Button ID="btnFilter" runat="server" Text="フィルター" OnClick="Filter_Changed" />
    </div>

    <div class="sort-controls">
        <asp:DropDownList ID="ddlSortField" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
            <asp:ListItem Text="作成日時" Value="createdAt" />
            <asp:ListItem Text="優先度" Value="priority" />
            <asp:ListItem Text="期限日時" Value="duedate" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlSortDirection" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
            <asp:ListItem Text="昇順" Value="ASC" />
            <asp:ListItem Text="降順" Value="DESC" />
        </asp:DropDownList>
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <p>タスクがありません。</p>
    </asp:Panel>

    <asp:Repeater ID="rptTodos" runat="server" OnItemCommand="rptTodos_ItemCommand">
        <HeaderTemplate>
            <table class="todo-list">
                <thead>
                    <tr>
                        <th>タイトル</th>
                        <th>期限</th>
                        <th>優先度</th>
                        <th>状態</th>
                        <th>操作</th>
                    </tr>
                </thead>
                <tbody>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td><a href='Detail.aspx?id=<%# Eval("Id") %>'><%# Server.HtmlEncode(Eval("Title").ToString()) %></a></td>
                <td><%# Eval("DueDate") != null ? ((DateTime)Eval("DueDate")).ToString("yyyy/MM/dd") : "-" %></td>
                <td><span class='<%# "priority-" + Eval("Priority").ToString().ToLower() %>'><%# GetPriorityText((TodoApp.Models.Priority)Eval("Priority")) %></span></td>
                <td>
                    <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleComplete" CommandArgument='<%# Eval("Id") %>'>
                        <%# (bool)Eval("IsCompleted") ? "✔ 完了" : "未完了" %>
                    </asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" CommandArgument='<%# Eval("Id") %>'
                        OnClientClick="return confirm('このタスクを削除してもよろしいですか？');">削除</asp:LinkButton>
                </td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
                </tbody>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</asp:Content>
