<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AsignarTurno.aspx.cs" Inherits="Vistas.WebForm6" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 409px;
        }
        </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Asignar Turno"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblUsuarioActual" runat="server" Text="Usuario: Nombre Apellido"></asp:Label>
        </div>
        <p>
        <asp:HyperLink ID="hlMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">Volver al menu</asp:HyperLink>
        </p>
        <p>
            &nbsp;</p>
        <table class="auto-style1">
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblEsp" runat="server" Text="Especialidad"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlEsp" runat="server" Width="228px" AutoPostBack="True" OnSelectedIndexChanged="ddlEsp_SelectedIndexChanged">
                        <asp:ListItem Value="O">--Seleccionar--</asp:ListItem>
                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                        <asp:ListItem Value="0">Otro</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblMed" runat="server" Text="Medico"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlMed" runat="server" Width="228px" AutoPostBack="True" OnSelectedIndexChanged="ddlMed_SelectedIndexChanged">
                        <asp:ListItem Value="O">--Seleccionar--</asp:ListItem>
                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                        <asp:ListItem Value="0">Otro</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblDia" runat="server" Text="Fecha"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtDia" runat="server" Width="220px" OnTextChanged="txtDia_TextChanged" TextMode="Date" AutoPostBack="True"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblHorario" runat="server" Text="Horario"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlHorario" runat="server" Width="228px" AutoPostBack="True">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblPac" runat="server" Text="Paciente"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlPaciente" runat="server" Width="228px">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <br />
                </td>
                <td>
                    <br />
                    <asp:Button ID="btnAsignar" runat="server" OnClick="btnAsignar_Click" Text="Asignar" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnLimpiar" runat="server" OnClick="btnLimpiar_Click" Text="Limpiar" />
                    <br />
                    <br />
                    <br />
                    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </form>
</body>
</html>
