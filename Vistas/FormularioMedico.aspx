<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FormularioMedico.aspx.cs" Inherits="Vistas.WebForm5" %>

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
        .auto-style3 {
            width: 409px;
            height: 26px;
        }
        .auto-style4 {
            height: 26px;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
        <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Datos del medico"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblUsuarioActual" runat="server" Text="Usuario: Nombre Apellido"></asp:Label>
        <br />
        <br />
        <asp:HyperLink ID="hlMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">Volver al menu</asp:HyperLink>
        <br />
        <br />
        <br />
        <br />
        <table class="auto-style1">
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblDni" runat="server" Text="DNI"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtDni" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblNombre" runat="server" Text="Nombre"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtNombre" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblApellido" runat="server" Text="Apellido"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtApellido" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblSexo" runat="server" Text="Sexo"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlSexo" runat="server" Width="228px">
                        <asp:ListItem Value="0">--Seleccionar--</asp:ListItem>
                        <asp:ListItem Value="M">Masculino</asp:ListItem>
                        <asp:ListItem Value="F">Femenino</asp:ListItem>
                        <asp:ListItem Value="O">Otro</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblNacionalidad" runat="server" Text="Nacionalidad"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="TextBox4" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblFecha" runat="server" Text="Fecha de nacimiento"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="TextBox5" runat="server" TextMode="Date" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblDireccion" runat="server" Text="Direccion"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="TextBox6" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblProvincia" runat="server" Text="Provincia"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True" Width="228px" OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblLocalidad" runat="server" Text="Localidad"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:DropDownList ID="ddlLocalidad" runat="server" Width="228px">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblCorreo" runat="server" Text="Correo electronico"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="TextBox7" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblTelofono" runat="server" Text="Telefono"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style4">
                    <asp:TextBox ID="TextBox8" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblEspecialidad" runat="server" Text="Especialidad"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style4">
                    <asp:DropDownList ID="ddlEspecialidad" runat="server" Width="228px">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblEstado1" runat="server" Text="Dias"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style4">
                    <asp:CheckBoxList ID="CheckBoxList1" runat="server">
                        <asp:ListItem>Lunes</asp:ListItem>
                        <asp:ListItem>Martes</asp:ListItem>
                        <asp:ListItem>Miercoles</asp:ListItem>
                        <asp:ListItem>Jueves</asp:ListItem>
                        <asp:ListItem>Viernes</asp:ListItem>
                        <asp:ListItem>Sabado</asp:ListItem>
                        <asp:ListItem>Domingo</asp:ListItem>
                    </asp:CheckBoxList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblEntrada" runat="server" Text="Hora Entrada"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style4">
                    <asp:DropDownList ID="ddlEntrada" runat="server" Width="228px">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblSalida" runat="server" Text="Hora Salida"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style4">
                    <asp:DropDownList ID="ddlSalida" runat="server" Width="228px">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblDni0" runat="server" Text="Nombre de Usuario"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtUsu" runat="server" Width="220px"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblDni1" runat="server" Text="Contraseña"></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="lblDni2" runat="server" Text="Repetir Contraseña"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>
                    <asp:TextBox ID="txtContr" runat="server" Width="220px" TextMode="Password"></asp:TextBox>
                    <br />
                    <br />
                    <asp:TextBox ID="txtContr2" runat="server" Width="220px" TextMode="Password"></asp:TextBox>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblEstado" runat="server" Text="Estado"></asp:Label>
                    <br />
                    <br />
                </td>
                <td class="auto-style4">
                    <asp:DropDownList ID="ddlEstado" runat="server" Width="228px">
                        <asp:ListItem Value="1">Activo</asp:ListItem>
                        <asp:ListItem Value="0">Inactivo</asp:ListItem>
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
                    <asp:Button ID="btnGuardar" runat="server" OnClick="btnGuardar_Click" Text="Guardar" />
&nbsp;&nbsp;
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CausesValidation="False" OnClick="btnCancelar_Click" />
                    <br />
                    <br />
                    <br />
                    <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
