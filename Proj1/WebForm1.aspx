<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Proj1.WebForm1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Proj1</title>
    <link href="Content/css/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/js/bootstrap.bundle.min.js"></script>
</head>
<body>
    <div class="container d-flex justify-content-center align-items-center min-vh-100 ">
        <form id="form1" runat="server" class="bg-light p-5 rounded shadow w-50 text-center">

            <!-- Name input -->
            <asp:Label ID="label" Text="Enter your name:" runat="server" CssClass="form-label mb-2"></asp:Label>
            <asp:TextBox ID="text_box" runat="server" CssClass="form-control mb-3 mx-auto d-block"></asp:TextBox>
            <asp:Button ID="button" Text="Submit" runat="server" OnClick="BtnClk" CssClass="btn btn-primary mb-3 d-block mx-auto" />
            <asp:Label ID="label1" runat="server" Text="" CssClass="fw-bold text-success d-block mb-4"></asp:Label>

            <!-- Checkbox -->
            <div class="form-check mb-3">
                <asp:CheckBox ID="check_box" Text="I agree to the terms and conditions" runat="server" CssClass="form-input me-auto" />
            </div>
            <asp:Button ID="button2" Text="Check Status" runat="server" OnClick="BtnChk" CssClass="btn btn-warning mb-3 d-block mx-auto" />
            <asp:Label ID="label2" runat="server" Text="" CssClass="fw-bold text-danger d-block mb-4"></asp:Label>
            <!-- Radio Buttons -->
            <asp:Label ID="label3" Text="Select Gender" runat="server" CssClass="form-label mb-2" />
            <div class ="mb-3">
                <asp:RadioButton ID="rdbtnMale" Text ="Male" runat="server" GroupName="Gender" CssClass="form-check-input me-2" />
                <asp:RadioButton ID="rdBtnfeMale" Text ="Female" runat="server" GroupName="Gender" CssClass="form-check-input me-2" />
                

            </div>
            <asp:Button ID="btnGender" Text="Submit Gender" runat="server" OnClick="BtnGender_Click" CssClass="btn btn-info mb-3 d-block mx-auto" />
            <asp:Label ID="lblGenderResult" runat="server" Text="" CssClass="fw-bold text-primary d-block"></asp:Label>

            <!--dropdown-->
            <asp:Label ID="country" Text="Select Country" runat="server" CssClass="form-label mb-2" ></asp:Label>
            <asp:DropDownList ID="dropdown" runat="server" CssClass="form-select mb-3 w-50 mx-auto d-block">
                <asp:ListItem Text="Select Country" Value="" />
                <asp:ListItem Text="USA" Value="USA" />
                <asp:ListItem Text="Canada" Value="Canada" />
                <asp:ListItem Text="UK" Value="UK" />
                <asp:ListItem Text="Australia" Value="Australia" />
            </asp:DropDownList>
            <asp:Button ID="btnCountry" Text="Submit Country" runat="server" OnClick="BtnCountry_Click" CssClass="btn btn-success mb-3 d-block mx-auto" />
            <asp:Label ID="lblCountryResult" runat="server" Text="" CssClass="fw-bold text-primary d-block mb-4"></asp:Label>
        </form>
    </div>
</body>
</html>
