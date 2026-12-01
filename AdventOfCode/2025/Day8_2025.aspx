<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Day8_2025.aspx.cs" Inherits="AdventOfCode.Day8_2025" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>            
            <h1>Day #8</h1>
            Please upload a file:<br /><br />
            <input type="file" id="fileInput" name="fileInput" runat="server"><br /><br />

            <%--<asp:Label Text="" runat="server"></asp:Label>
            <asp:CheckBox runat="server" ID="cbDoSomething" Checked="false" /><br /><br />--%>

            Number of Connections: <asp:TextBox ID="txtConnections" runat="server">1000</asp:TextBox><br /><br />

            <asp:Button Text="Calculate" id="btnCalculate" runat="server" OnClick ="btnUploadClick" />
            <asp:Button Text="Calculate Full Circuit" id="btnCalculateFullCircuit" runat="server" OnClick ="btnUploadFullClick" />

            <asp:Label runat="server" ID="lblResult" Text="" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
