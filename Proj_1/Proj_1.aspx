<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Proj_1.aspx.cs" Inherits="Proj_1.Proj_1" %>

    <!DOCTYPE html>

    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">
        <link href="Content/css/bootstrap.min.css" rel="stylesheet" />
        <script src="Script/js/bootstrap.bundle.min.js"></script>
        <title>WEB FORM </title>
    </head>

    <body>
        <form id="form1" runat="server">
            <div class="container d-grid ">
                <div class="border rounderd-5 justify-content-center">
                    <asp:label id="Label1" runat="server" Text="Form"
                        CssClass="row text-center d-flex justify-content-center  m-auto  "></asp:Label>
                    <!-- THE TEXT BOXES -->
                    <div class="d-flex m-auto align-items-center justify-content-center gap-3">
                        <asp:TextBox ID="nmtext" runat="server" CssClass="form-control w-25"> </asp:TextBox>
                        <asp:TextBox ID="Clstext" runat="server" CssClass="form-control w-25"> </asp:TextBox>
                    </div>
                    <!-- BUTTONS -->
                    <div class="d-flex m-auto align-items-center justify-content-center gap-3 my-3">
                        <asp:Button ID="btn1" runat="server" Text="Submit" CssClass="btn btn-primary"
                            OnClick="Btn1_Click" />
                    </div>
                    <!-- Result Display  -->
                    <div>
                        <asp:Label ID="Label2" runat="server" Text=""
                            CssClass="row text-center d-flex justify-content-center  m-auto  "></asp:Label>
                    </div>
                    <!-- Show Data  -->

                </div>
                <div runat="server" class="border rounded-5">
                    <div runat="server">
                        <asp:Label ID="Label3" runat="server" Text="Data from Database"
                            CssClass="row text-center d-flex justify-content-center  m-auto  "></asp:Label>
                        <asp:Button ID="btn2" runat="server" Text="Show Data"
                            CssClass="btn btn-primary my-3 d-flex m-auto align-items-center justify-content-center gap-3"
                            OnClick="Btn2_Click" />
                        <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered"
                            AutoGenerateColumns="false " DataKeyNames="id" OnRowEditing="Grdvw1_REdt"
                            OnRowUpdating="grdvwR1updtng" OnRowCancelingEdit="grdvwR1CnclEdt"
                            OnRowDeleting="grdvwR1Delete">
                            <Columns>
                                <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="true" />
                                <asp:BoundField DataField="name" HeaderText="Name" />
                                <asp:BoundField DataField="class" HeaderText="Class" />
                                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                            </Columns>

                        </asp:GridView>
                    </div>
                </div>


            </div>
        </form>

    </html>