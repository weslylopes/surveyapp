<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="wftestes.aspx.cs" Inherits="CamadaWEB.wftestes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btnSql" runat="server" Text="Button" OnClick="btnSql_Click" />
        <asp:TextBox ID="txtSql" TextMode="MultiLine" runat="server"></asp:TextBox>
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>
    </div>
    </form>
</body>
</html>
