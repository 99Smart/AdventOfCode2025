<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Day3_2025.aspx.cs" Inherits="AdventOfCode.Day3_2025" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Batteries</h1>
            Please upload a file:<br /><br />
            <input type="file" id="fileInput" name="fileInput" runat="server"><br /><br />
            
            Number of Digits to Turn On: <asp:TextBox ID="txtNumBatteries" runat="server">2</asp:TextBox><br /><br />

            <asp:Button Text="Calculate" id="btnCalculate" runat="server" OnClick ="btnUploadClick" />

            <asp:Label runat="server" ID="lblResult" Text="" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
