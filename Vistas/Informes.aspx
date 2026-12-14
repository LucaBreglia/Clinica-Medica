<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Informes.aspx.cs" Inherits="Vistas.WebForm7" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        <asp:Label ID="lblTitulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Informes"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="lblUsuarioActual" runat="server" Text="Usuario: Nombre Apellido"></asp:Label>
        <br />
        <br />
        <asp:HyperLink ID="hlMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">Volver al menu</asp:HyperLink>
            <br />
            <br />
            <asp:Label ID="Label1" runat="server" Text="Desde:"></asp:Label>
&nbsp;&nbsp;
            <asp:TextBox ID="txtDese" runat="server" TextMode="Date">01-11-2026</asp:TextBox>
&nbsp;&nbsp;
            <asp:Label ID="Label2" runat="server" Text="Hasta:"></asp:Label>
&nbsp;
            <asp:TextBox ID="txtHasta" runat="server" TextMode="Date">30-11-2026</asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <br />
            <br />
        <asp:Label ID="lblTitulo0" runat="server" Font-Bold="True" Font-Size="Large" Text="Asistencia a turnos"></asp:Label>
&nbsp;&nbsp;
            <asp:Button ID="btnGenerar" runat="server" Text="Generar informe" OnClick="GenerarInformes" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <br />
            <asp:Label ID="lblAsistencia" runat="server" Text="Turnos con asistencia registrada: "></asp:Label>
&nbsp;<asp:Label ID="Label6" runat="server" Text="1"></asp:Label>
            <br />
            <br />
            <asp:Label ID="Label4" runat="server" Text="Presentes:"></asp:Label>
&nbsp;<asp:Label ID="Label7" runat="server">1 (100%)</asp:Label>
            <br />
            <br />
            <asp:Label ID="Label5" runat="server" Text="Ausentes: "></asp:Label>
&nbsp;<asp:Label ID="Label8" runat="server">0</asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvTurnos" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="8" OnPageIndexChanging="CambiarPaginaAsistencia" Width="150px" EmptyDataText="No hay turnos con asistencia registrada en este período.">
                <Columns>
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                    <asp:BoundField DataField="Asistencia" HeaderText="Asistencia" />
                </Columns>
                <HeaderStyle BackColor="Gray" Font-Bold="True" />
                <PagerStyle HorizontalAlign="Center" />
            </asp:GridView>
            <br />
            <br />
            <br />
        <asp:Label ID="lblTitulo1" runat="server" Font-Bold="True" Font-Size="Large" Text="Turnos por especialidad"></asp:Label>
&nbsp;&nbsp;
            <asp:Button ID="btnGenerar0" runat="server" Text="Generar informe" OnClick="GenerarInformes" />
            <br />
            <br />
            <br />
            <asp:Label ID="lblAsistencia0" runat="server" Text="Total de turnos: "></asp:Label>
&nbsp;<asp:Label ID="Label9" runat="server">1</asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvEspecialidad" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="8" OnPageIndexChanging="CambiarPaginaEspecialidades" Width="150px" EmptyDataText="No hay turnos en este período.">
                <Columns>
                    <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                    <asp:BoundField DataField="CantidadTurnos" HeaderText="Cantidad de turnos" />
                    <asp:BoundField DataField="Porcentaje" HeaderText="Porcentaje" />
                </Columns>
                <HeaderStyle BackColor="Gray" Font-Bold="True" />
                <PagerStyle HorizontalAlign="Center" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>
