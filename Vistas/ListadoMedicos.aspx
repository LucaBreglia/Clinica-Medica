<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoMedicos.aspx.cs" Inherits="Vistas.WebForm4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Listado Medicos"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblUsuarioActual" runat="server" Text="Usuario: Nombre Apellido"></asp:Label>
        <br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
        <asp:HyperLink ID="hlMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">Volver al menu</asp:HyperLink>
        <br />
        <br />
            <br />
            <asp:Label ID="lblBuscar" runat="server" Text="Buscar por Legajo, DNI, Nombre o Apellido"></asp:Label>
&nbsp;&nbsp;
            <asp:TextBox ID="TextBox1" runat="server" Width="250px"></asp:TextBox>
&nbsp;
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
&nbsp;&nbsp;
            <asp:Button ID="btnTodos" runat="server" Text="Mostrar todos" OnClick="btnTodos_Click" />
            <br />
            <br />
            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="13pt" Text="Filtros:"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lblEspecialidad" runat="server" Text="Especialidad"></asp:Label>
&nbsp;
            <asp:DropDownList ID="ddlEspecialidad" runat="server" AutoPostBack="True" Height="21px" Width="184px" OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged">
                <asp:ListItem>Todos</asp:ListItem>
                <asp:ListItem Value="1">Activo</asp:ListItem>
                <asp:ListItem Value="0">Inactivo</asp:ListItem>
            </asp:DropDownList>
            &nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblDia" runat="server" Text="Dia de Atencion"></asp:Label>
&nbsp;
            <asp:DropDownList ID="ddlDia" runat="server" Height="21px" Width="184px" OnSelectedIndexChanged="ddlDia_SelectedIndexChanged" AutoPostBack="True">
                <asp:ListItem Text="-- Todos los días --" Value="" />
                <asp:ListItem>Lunes</asp:ListItem>
                <asp:ListItem>Martes</asp:ListItem>
                <asp:ListItem>Miercoles</asp:ListItem>
                <asp:ListItem>Jueves</asp:ListItem>
                <asp:ListItem>Viernes</asp:ListItem>
                <asp:ListItem>Sabado</asp:ListItem>
                <asp:ListItem>Domingo</asp:ListItem>
            </asp:DropDownList>
            &nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblEstado" runat="server" Text="Estado"></asp:Label>
&nbsp;
            <asp:DropDownList ID="ddlEstado" runat="server" Height="21px" Width="184px" OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged" AutoPostBack="True">
                <asp:ListItem Text="-- Todos --" Value="-1" />
                <asp:ListItem Value="1">Activo</asp:ListItem>
                <asp:ListItem Value="0">Inactivo</asp:ListItem>
            </asp:DropDownList>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar Filtros" OnClick="btnLimpiar_Click" />
            <br />
            <br />
            &nbsp;<asp:HyperLink ID="hlNuevo" runat="server" NavigateUrl="~/FormularioMedico.aspx">Nuevo Medico</asp:HyperLink>
        &nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvMedicos" runat="server" AllowPaging="True" AutoGenerateColumns="False" EmptyDataText="No hay médicos para mostrar" CellPadding="8" OnPageIndexChanging="CambiarPagina" Width="150px" OnRowDeleting="gvMedicos_RowDeleting" OnSelectedIndexChanged="gvMedicos_SelectedIndexChanged" OnRowEditing="gvMedicos_RowEditing" DataKeyNames="IdMedico">
                <Columns>
                    <asp:BoundField DataField="Legajo" HeaderText="Legajo" />
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                    <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                    <asp:BoundField DataField="Dias y horarios" HeaderText="Dias y horarios" />
                    <asp:BoundField DataField="Telefono" HeaderText="Telefono" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:ButtonField CommandName="Edit" HeaderText="Modificar" Text="Modificar" />
                    <asp:ButtonField CommandName="Delete" HeaderText="Dar de baja" Text="Dar de baja">
                    <HeaderStyle Width="120px" Wrap="False" />
                    <ItemStyle Width="120px" Wrap="False" />
                    </asp:ButtonField>
                </Columns>
                <HeaderStyle BackColor="Gray" Font-Bold="True" />
                <PagerStyle HorizontalAlign="Center" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>
