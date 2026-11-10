<%@ Page Language="C#" AutoEventWireup="true" CodeFile="doipass.aspx.cs" Inherits="Default2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
<center>
<asp:Panel ID="Panel1" runat="server" Height="445px" Width="646px">
    <br />
    <br />
    <center style="width: 213px; position: relative; top: -33px; left: 368px; font-weight: bold; color: #800080;">
        <asp:Image ID="Image3" runat="server" Height="64px" ImageUrl="~/silversea.png" 
            Width="142px" />
        <br />
        Công ty cổ phần Biển Bạc<br /> <a href="http://bienbacsecurity.com.vn" 
            style="position: relative">http://bienbacsecurity.com.vn</a></center>
    <br />
    <br />
    <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="XX-Large" 
        ForeColor="#9900CC" Text="Thay đổi tên đăng nhập và mật khẩu"></asp:Label>
    <br />
    <br />
    <center style="width: 265px; position: relative; top: -4px; left: 44px">
        <asp:Label ID="Label5" runat="server" Text="Tên đăng nhập cũ  "></asp:Label>
        &nbsp;<asp:TextBox ID="LoginOld" runat="server" Width="133px"></asp:TextBox>
    </center>
    <center style="width: 288px; position: relative; top: 8px; left: 46px">
        <asp:Label ID="Label4" runat="server" Text="Mật khẩu cũ"></asp:Label>
        &nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;
        <asp:TextBox ID="PasswordOld" runat="server" TextMode="Password" Width="135px"></asp:TextBox>
    </center>
    <br />
    <center style="width: 287px; position: relative; top: 10px; left: 70px">
        <asp:Label ID="Label6" runat="server" Text="Tên đăng nhập mới        "></asp:Label>
        &nbsp;
        <asp:TextBox ID="LoginNew" runat="server" Width="133px"></asp:TextBox>
    </center>
    <center style="width: 278px; position: relative; top: 23px; left: 72px">
        <asp:Label ID="Label7" runat="server" Text="Mật khẩu mới    "></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="PasswordNew" runat="server" TextMode="Password" Width="135px"></asp:TextBox>
    </center>
    <center style="width: 289px; position: relative; top: 38px; left: 72px">
        <asp:Label ID="Label9" runat="server" Text="Nhập lại mật khẩu    "></asp:Label>
        &nbsp;&nbsp;
        <asp:TextBox ID="Password" runat="server" TextMode="Password" Width="135px"></asp:TextBox>
    </center>
    <br />
    <br />
    <asp:Button ID="btnEdit" runat="server" onclick="btnEdit_Click" 
        style="position: relative; top: 8px; left: 163px" Text="Đồng ý" />
    <br />
    <asp:Image ID="Image1" runat="server" ImageUrl="~/login.gif" 
        
        style="position: relative; top: -202px; left: -184px; width: 164px; height: 199px;" />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
</asp:Panel>

    </center>
    </form>
</body>
</html>
