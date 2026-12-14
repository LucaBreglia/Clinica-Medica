<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoPacientes.aspx.cs" Inherits="Vistas.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Listado Pacientes"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblUsuarioActual" runat="server" Text="Usuario: Nombre Apellido"></asp:Label>
        <br />
        <br />
        <asp:HyperLink ID="hlMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">Volver al menu</asp:HyperLink>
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
            <asp:Label ID="lblEstado" runat="server" Text="Estado"></asp:Label>
&nbsp;
            <asp:DropDownList ID="ddlEstado" runat="server" Height="21px" Width="184px" AutoPostBack="True" OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged">
                <asp:ListItem>Todos</asp:ListItem>
                <asp:ListItem Value="1">Activo</asp:ListItem>
                <asp:ListItem Value="0">Inactivo</asp:ListItem>
            </asp:DropDownList>
&nbsp;&nbsp;
        <asp:HyperLink ID="hlNuevo" runat="server" NavigateUrl="~/FormularioPaciente.aspx">Nuevo Paciente</asp:HyperLink>
        &nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <br />
            <asp:GridView ID="gvPacientes" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="8" OnPageIndexChanging="CambiarPagina" Width="150px" DataKeyNames="IdPaciente" EmptyDataText="No hay pacientes cargados" OnRowDeleting="gvPacientes_RowDeleting" OnSelectedIndexChanging="gvPacientes_SelectedIndexChanging">
                <Columns>
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                    <asp:BoundField DataField="Telefono" HeaderText="Telefono" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:ButtonField CommandName="Select" HeaderText="Modificar" Text="Modificar" />
                    <asp:ButtonField CommandName="Delete" HeaderText="Dar de baja" Text="Dar de baja">
                    <HeaderStyle Wrap="False" />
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
