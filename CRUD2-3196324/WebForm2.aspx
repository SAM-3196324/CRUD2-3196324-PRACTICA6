<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="CRUD2_3196324.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1"/>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet"/>
    <title>CRUD 2 3196324 HECHO POR SAM JIJI</title>
    <style type="text/css">
        body {
            background-color: darkgreen;
        }
        .auto-style1 {
            width: 67%;
            height: 142px;
        }
        .auto-style2 {
            font-size: medium;
            width: 418px;
        }
        .auto-style3 {
            font-size: medium;
            height: 23px;
            width: 418px;
        }
        .auto-style4 {
            font-size: medium;
            height: 23px;
            width: 65px;
        }
        .auto-style5 {
            font-size: medium;
            width: 65px;
        }
        .auto-style6 {
            font-size: medium;
            height: 23px;
            width: 323px;
        }
        .auto-style7 {
            font-size: medium;
            width: 323px;
        }
        .auto-style8 {
            font-size: medium;
            font-weight: bold;
        }
        .auto-style9 {
            text-align: center;
        }
        .nuevoEstilo1 {
            font-family: "Javanese Text";
            text-transform: uppercase;
            font-variant: inherit;
            font-style: normal;
            visibility: collapse;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">
        <div>
            <center>
                <h1 style="color:gold;">REGISTRO DE MATERIAS</h1>
                    <table class="auto-style1" border="4">
                        <tr>
                            <td class="auto-style6" style="color:gold;"><span class="nuevoEstilo1">CODIGO MATERIA</span></td>
                            <td class="auto-style4">:</td>
                            <td class="auto-style3">
                                <asp:TextBox ID="txtCodigo" runat="server" CssClass="form-control form-control-sm d-inline-block w-auto"></asp:TextBox>
                                <asp:Button ID="Button6" runat="server" Text="SEARCH" Width="93px" OnClick="Button6_Click" style="font-weight: 700; font-size: medium" BackColor="#FF9900" BorderColor="Black" BorderWidth="4px" CssClass="btn btn-warning btn-sm fw-bold" CausesValidation="false" />
                                <asp:RequiredFieldValidator ID="rfvCodigo" runat="server" ControlToValidate="txtCodigo" ErrorMessage="Ingrese el código de la materia." CssClass="text-danger small" Display="Dynamic" ValidationGroup="Materia"></asp:RequiredFieldValidator>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style7" style="color:gold;">NOMBRE MATERIA</td>
                            <td class="auto-style5">:</td>
                            <td class="auto-style2">
                                <asp:TextBox ID="txtNombreMat" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNombreMat" runat="server" ControlToValidate="txtNombreMat" ErrorMessage="Ingrese el nombre de la materia." CssClass="text-danger small" Display="Dynamic" ValidationGroup="Materia"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style7" style="color:gold;">UV</td>
                            <td class="auto-style5">:</td>
                            <td class="auto-style2">
                                <asp:TextBox ID="txtUV" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUV" runat="server" ControlToValidate="txtUV" ErrorMessage="Ingrese las UV." CssClass="text-danger small" Display="Dynamic" ValidationGroup="Materia"></asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="rvUV" runat="server" ControlToValidate="txtUV" ErrorMessage="Las UV deben ser un número entre 1 y 10." CssClass="text-danger small" Display="Dynamic" MinimumValue="1" MaximumValue="10" Type="Integer" ValidationGroup="Materia"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style7" style="color:gold;">PRE-REQUISITOS</td>
                            <td class="auto-style5">:</td>
                            <td class="auto-style2">
                                <asp:TextBox ID="txtRequisitos" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvRequisitos" runat="server" ControlToValidate="txtRequisitos" ErrorMessage="Ingrese los prerequisitos." CssClass="text-danger small" Display="Dynamic" ValidationGroup="Materia"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        
                    </table>
            </center>
        </div>
        <p class="auto-style9">
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger" ValidationGroup="Materia" HeaderText="Revise los siguientes datos:" />
            <asp:Button ID="Button1" runat="server" CssClass="btn btn-secondary btn-sm fw-bold" OnClick="Button1_Click" Text="NEW" Width="75px" BackColor="#FF9900" BorderColor="Black" BorderStyle="Outset" BorderWidth="4px" CausesValidation="false" />
            <asp:Button ID="Button2" runat="server" CssClass="btn btn-success btn-sm fw-bold" OnClick="Button2_Click" Text="SAVE" BackColor="#FF9900" BorderWidth="4px" ValidationGroup="Materia" />
            <asp:Button ID="Button3" runat="server" CssClass="btn btn-primary btn-sm fw-bold" Text="UPDATE" OnClick="Button3_Click" BackColor="#FF9900" BorderWidth="4px" ValidationGroup="Materia" />
            <asp:Button ID="Button4" runat="server" CssClass="btn btn-danger btn-sm fw-bold" OnClick="Button4_Click" Text="DELETE" BackColor="#FF9900" BorderWidth="4px" CausesValidation="false" />
            <asp:Button ID="Button5" runat="server" CssClass="btn btn-info btn-sm fw-bold" OnClick="Button5_Click" Text="SHOW" BackColor="#FF9900" BorderWidth="4px" CausesValidation="false" />
            <asp:Button ID="Button7" runat="server" CssClass="btn btn-warning btn-sm fw-bold" OnClick="Button7_Click" Text="WEB 1" BackColor="#FF9900" BorderWidth="4px" CausesValidation="false" />
            
        </p>
        <p class="auto-style9">
            <asp:GridView ID="GridView1" runat="server" CssClass="table table-striped table-bordered table-sm" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="3px" CellPadding="4" CellSpacing="2" ForeColor="Black" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" style="text-align: center; font-weight: 700" Width="420px">
                <FooterStyle BackColor="#CCCCCC" />
                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
                <RowStyle BackColor="White" />
                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                <SortedAscendingHeaderStyle BackColor="#808080" />
                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                <SortedDescendingHeaderStyle BackColor="#383838" />
            </asp:GridView>
            
        </p>
    </form>
</body>
</html>

