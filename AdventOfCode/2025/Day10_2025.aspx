<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Day10_2025.aspx.cs" Inherits="AdventOfCode.Day10_2025" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>            
            <h1>Factory</h1>
            Please upload a file:<br /><br />
            <input type="file" id="fileInput" name="fileInput" runat="server"><br /><br />
                        
            <asp:Label Text="Check minimum presses for lights" runat="server"></asp:Label>
            <asp:CheckBox runat="server" ID="cbMinPresses" Checked="false" /><br /><br />
             
            <asp:Button Text="Calculate" id="btnCalculate" runat="server" OnClick ="btnUploadClick" />

            <asp:Label runat="server" ID="lblResult" Text="" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
