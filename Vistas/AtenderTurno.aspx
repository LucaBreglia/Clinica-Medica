<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AtenderTurno.aspx.cs" Inherits="Vistas.WebForm9" %>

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
            width: 212px;
        }
        .auto-style3 {
            width: 211px;
        }
        .auto-style4 {
            width: 212px;
            height: 49px;
        }
        .auto-style5 {
            height: 49px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Atender turno"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblUsuario" runat="server" Text="Usuario: Nombre y Apellido"></asp:Label>
            <br />
            <br />
            <br />
            <br />
        </div>
        <table class="auto-style1">
            <tr>
                <td class="auto-style4">
                    <asp:Label ID="lblPaciente" runat="server" Font-Bold="True" Text="Paciente"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style5">
                    <asp:Label ID="lblPaciente1" runat="server" Text="Nombre y Apellido"></asp:Label>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style4">
                    <asp:Label ID="lblFecha" runat="server" Font-Bold="True" Text="Fecha y Hora"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style5">
                    <asp:Label ID="lblFecha1" runat="server" Text="20/11/2026 - 10:00"></asp:Label>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblAsistencia" runat="server" Font-Bold="True" Text="Asistencia"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlAsistencia" runat="server" Width="228px">
                        <asp:ListItem>--Seleccionar--</asp:ListItem>
                        <asp:ListItem Value="1">Presente</asp:ListItem>
                        <asp:ListItem Value="0">Ausente</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2" style="vertical-align: top">
                    <asp:Label ID="lblObservaciones" runat="server" Font-Bold="True" Text="Observaciones"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtObservaciones" runat="server" Height="109px" TextMode="MultiLine" Width="237px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
        </table>
        <table class="auto-style1">
            <tr>
                <td class="auto-style3">&nbsp;</td>
                <td>
                    <br />
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
&nbsp;
                    <asp:HyperLink ID="hlVolver" runat="server" NavigateUrl="~/MisTurnos.aspx">Volver a mis turnos</asp:HyperLink>
                    <br />
                    <br />
                    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
