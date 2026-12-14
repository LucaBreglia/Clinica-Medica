<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MisTurnos.aspx.cs" Inherits="Vistas.WebForm8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Mis turnos"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblUsuarioActual" runat="server" Text="Usuario: Nombre Apellido"></asp:Label>
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
        <br />
            <asp:LinkButton ID="lbCerrarSesion" runat="server" CausesValidation="False" OnClick="lbCerrarSesion_Click">Cerrar sesion</asp:LinkButton>
        <br />
        <br />
            <br />
            <asp:Label ID="lblBuscar" runat="server" Text="Buscar por DNI, Nombre o Apellido"></asp:Label>
&nbsp;&nbsp;
            <asp:TextBox ID="TextBox1" runat="server" Width="250px"></asp:TextBox>
&nbsp;
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
&nbsp;&nbsp;
            <asp:Button ID="btnTodos" runat="server" Text="Mostrar todos" OnClick="btnTodos_Click" />
            <br />
            <br />
            <asp:Label ID="lblFecha" runat="server" Text="Fecha"></asp:Label>
&nbsp;
            <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" Width="220px"></asp:TextBox>
&nbsp;&nbsp;
            <asp:Label ID="lblEstado" runat="server" Text="Estado"></asp:Label>
&nbsp;
            <asp:DropDownList ID="ddlEstado" runat="server" Width="228px">
                <asp:ListItem>Todos</asp:ListItem>
                <asp:ListItem Value="Pendiente">Pendiente</asp:ListItem>
                <asp:ListItem Value="Presente">Presente</asp:ListItem>
                <asp:ListItem>Ausente</asp:ListItem>
            </asp:DropDownList>
&nbsp;
            <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" OnClick="btnFiltrar_Click" />
&nbsp;&nbsp;
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar filtros" OnClick="btnLimpiar_Click" />
            &nbsp;&nbsp;
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <br />
            <br />
            <asp:GridView ID="gvTurnos" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="8" OnPageIndexChanging="CambiarPagina" Width="150px">
                <Columns>
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Hora" HeaderText="Hora" DataFormatString="{0:hh\:mm}" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:HyperLinkField HeaderText="Accion" NavigateUrl="~/AtenderTurno.aspx" Text="Atender" DataNavigateUrlFields="IdTurno" DataNavigateUrlFormatString="~/AtenderTurno.aspx?id={0}" />
                </Columns>
                <HeaderStyle BackColor="Gray" Font-Bold="True" />
                <PagerStyle HorizontalAlign="Center" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>
