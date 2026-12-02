<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Day2_2026.aspx.cs" Inherits="AdventOfCode.Day2_2026" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Dusty Shed</h1>
            Please upload a file:<br /><br />
            <input type="file" id="fileInput" name="fileInput" runat="server"><br /><br />

            <asp:CheckBox ID="cbRearrange" Text="Re-Arrange to the Largest Movement" Checked="false" runat="server" /><br /><br />

            <asp:Button Text="Calculate" id="btnCalculate" runat="server" OnClick ="btnUploadClick" />

            <asp:Label runat="server" ID="lblResult" Text="" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
