<%@ Page Language="C#" AutoEventWireup="true" CodeFile="chitiet.aspx.cs" Inherits="chitiet" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            color: #993399;
            font-weight: bold;
            font-size: xx-large;
        }
        .style2
        {
            font-size: medium;
        }
    </style>
</head>
<body>
<center>
    <form id="form1" runat="server">
    <div>
    
        <span class="style1">Báo cáo chi tiết vi phạm giao thông<br />
        </span>
        <br />
        <asp:TextBox ID="txtTransactionPath" runat="server" Visible="False"></asp:TextBox>
    </div>
    <asp:Panel ID="Panel3" runat="server" 
        style="position: relative; top: 0px; left: -223px; text-align: left" 
        Width="333px">
        <asp:Label ID="Label1" runat="server" 
    style="font-size: large" Text="Chủ phương tiện"></asp:Label>
        &nbsp;
        <asp:TextBox ID="txtNameOwner" runat="server" style="font-size: medium;" 
            Width="175px"></asp:TextBox>
    </asp:Panel>
    <asp:Panel ID="Panel4" runat="server" 
        style="position: relative; top: 10px; left: -223px; text-align: left" 
        Width="333px">
        <asp:Label ID="Label2" runat="server" 
    style="font-size: large" Text="Người vi phạm"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="txtNameViolation" runat="server" style="font-size: medium" 
            Width="175px"></asp:TextBox>
    </asp:Panel>
    <asp:Panel ID="Panel5" runat="server" 
        style="position: relative; top: -47px; left: 221px; text-align: left" 
        Width="333px">
        <asp:Label ID="Label5" runat="server" 
    style="font-size: large" Text="Trạng thái xử lý"></asp:Label>
        &nbsp;&nbsp;&nbsp;<asp:DropDownList ID="DDLStatus" runat="server" style="font-size: medium">
            <asp:ListItem>Chưa xử lý</asp:ListItem>
            <asp:ListItem>Đã thông báo</asp:ListItem>
            <asp:ListItem>Đã chấp hành</asp:ListItem>
        </asp:DropDownList>
    </asp:Panel>
    <asp:Panel ID="Panel6" runat="server" 
        style="position: relative; top: -34px; left: 220px; text-align: left" 
        Width="333px">
        <asp:Label ID="Label8" runat="server" 
    style="font-size: large" Text="Số lần thông báo"></asp:Label>
        &nbsp;
        <asp:DropDownList ID="DDLTimeAnnous" runat="server" style="font-size: medium">
            <asp:ListItem>0</asp:ListItem>
            <asp:ListItem>1</asp:ListItem>
            <asp:ListItem>2</asp:ListItem>
            <asp:ListItem>3</asp:ListItem>
            <asp:ListItem>4</asp:ListItem>
            <asp:ListItem>5</asp:ListItem>
        </asp:DropDownList>
    </asp:Panel>
    <asp:Panel ID="Panel7" runat="server" 
        
        style="position: relative; top: 108px; left: -124px; text-align: left; width: 531px;">
        <asp:Label ID="Label6" runat="server" 
    style="font-size: large; text-align: left;" Text="Thời gian ra quyết định xử lý"></asp:Label>
        :
        <span class="style2">&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtTimeBegin" runat="server" 
            style="font-size: medium;" Width="175px"></asp:TextBox>
        </span>
    </asp:Panel>
    <asp:Panel ID="Panel8" runat="server" 
        
        
        style="position: relative; top: 123px; left: -141px; text-align: left; width: 496px;">
        <asp:Label ID="Label7" runat="server" 
    style="font-size: large" Text="Thời gian phải chấp hành"></asp:Label>
        :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;<span class="style2">&nbsp;<asp:TextBox ID="txtTimeAccept" 
            runat="server" style="font-size: medium;" Width="175px"></asp:TextBox>
        </span>
    </asp:Panel>
    <asp:Panel ID="Panel11" runat="server" 
        
        style="position: relative; top: 135px; left: 30px; text-align: left; width: 839px; height: 147px;">
        <asp:Label ID="Label11" runat="server" 
    style="font-size: large" Text="Ghi chú"></asp:Label>
        &nbsp;
        <br />
        <asp:TextBox ID="txtDescription" runat="server" Height="129px" 
            style="font-size: medium; " TextMode="MultiLine" Width="832px"></asp:TextBox>
    </asp:Panel>
    <asp:Panel ID="Panel12" runat="server" 
        
        style="position: relative; top: -213px; left: -184px; text-align: left; width: 414px;">
        &nbsp;<asp:Label ID="Label3" runat="server" style="font-size: large" 
            Text="Tóm tắt hành vi vi phạm"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<br />&nbsp;&nbsp;<asp:TextBox ID="txtSumViolation" 
            runat="server" Height="91px" style="font-size: medium; margin-right: 0px;" TextMode="MultiLine" 
            Width="390px"></asp:TextBox>
    </asp:Panel>
    <asp:Panel ID="Panel13" runat="server" 
        
        
        style="position: relative; top: -327px; left: 249px; text-align: left; height: 111px; width: 398px">
        <asp:Label ID="Label4" runat="server" 
    style="font-size: large" Text="Tóm tắt quyết định xử phạt"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;
        <br />
        <asp:TextBox ID="txtSumPunishment" runat="server" Height="91px" 
            style="font-size: medium; " 
            TextMode="MultiLine" Width="390px"></asp:TextBox>
    </asp:Panel>

        <asp:Button ID="btnOpen" runat="server" onclick="btnOpen_Click" 
        style="font-size: medium; position: relative; top: -68px; left: 220px; width: 133px;" 
        Text="Xem file vi phạm" />
    <asp:Button ID="btnSave" runat="server" onclick="btnSave_Click" 
        style="font-size: medium; position: relative; top: -68px; left: 231px; width: 116px;" 
        Text="Lưu thông tin" />

    <asp:Button ID="btnBack" runat="server" onclick="btnBack_Click" 
        style="font-size: medium; position: relative; top: -68px; left: 242px; width: 151px;" 
        Text="Quay lại trang chính" />

    </form>
</center>

</body>
</html>
