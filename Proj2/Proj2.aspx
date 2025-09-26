<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Proj2.aspx.cs" Inherits="Proj2.Proj2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <!-- link files -->
    <link href="Content/css/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/js/bootstrap.bundle.min.js"></script>

    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container d-grid mt-5">
            <asp:Label runat="server" ID="label1" CssClass ="row m-auto"> Hey </asp:Label>
            <div class="d-flex container align-items-center justify-content-center ">
            <asp:TextBox runat="server" ID="TextBox1" CssClass="row m-1 rounded-2"  placeholder ="First Name"></asp:TextBox>
            <asp:TextBox runat="server" ID="TextBox2" CssClass="row m-1 rounded-2" placeholder="Last Name"></asp:TextBox>
            </div>
            <asp:Button CssClass="btn btn-primary row m-auto" Text="Click Me" runat="server" OnClick="Button1_Click" />  

            <asp:Label runat="server" ID="label2" CssClass="row m-auto" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
