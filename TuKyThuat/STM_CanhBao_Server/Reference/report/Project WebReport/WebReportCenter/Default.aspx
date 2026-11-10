<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
<center>
    <form id="form1" runat="server">
<asp:Panel ID="Panel1" runat="server" Height="490px" Width="752px">
<center style="height: 477px; width: 720px">
    <br />
    <br />
    <center style="width: 213px; position: relative; top: -33px; left: 368px; font-weight: bold; color: #800080;">
        <asp:Image ID="Image3" runat="server" Height="64px" ImageUrl="~/silversea.png" 
            Width="142px" />
        <br />
        Công ty cổ phần Biển Bạc<br /> <a href="http://bienbacsecurity.com.vn" 
            style="position: relative">http://bienbacsecurity.com.vn</a></center>
    <br />
    <asp:Label ID="Label1" runat="server" 
        Text="Bản đồ " Font-Bold="True" 
        ForeColor="#9900CC" Font-Size="XX-Large"></asp:Label>
    <br />
    <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Large" 
        ForeColor="#9900CC" Text="Vị trí camera giám sát vi phạm giao thông"></asp:Label>
    <br />
    <center style="width: 287px; position: relative; top: 34px; left: 91px">
    <asp:Label ID="Label3" runat="server" Text="Tên đăng nhập "></asp:Label>
    <asp:TextBox ID="Login" runat="server" Width="133px" TabIndex="1"></asp:TextBox>
    </center>
    <br />
    <br />
    <center style="width: 289px; position: relative; top: 13px; left: 93px">
    <asp:Label ID="Label4" runat="server" Text="Mật khẩu       "></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;
    <asp:TextBox ID="Password" runat="server" Width="135px" TextMode="Password" 
            TabIndex="2"></asp:TextBox>
    </center>
    <br />
    <center style="width: 289px; position: relative; top: 10px; left: 95px">
        <asp:CheckBox ID="cbxRemember" runat="server" 
            Text="Nhớ tên truy cập và mật khẩu" TabIndex="3" />
    </center>
    <br />
    <center style="width: 289px; position: relative; top: 7px; left: 95px">
        <asp:Label ID="lblCheck" runat="server" Font-Bold="True" ForeColor="#CC0000" 
            Text="Tên đăng nhập hoặc mật khẩu không đúng !" Visible="False"></asp:Label>
    </center>
    <br />
    <asp:Image ID="Image1" runat="server" ImageUrl="~/login.gif" 
        style="position: relative; top: -150px; left: -130px; height: 202px" 
        Width="153px" />
    <br />
    <asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
        style="position: relative; top: -204px; left: 181px" Text="Đồng ý" 
        TabIndex="4" />
    <br />
    <br />
    <br />
    <br />
    <br />
</center>

</center>
</asp:Panel>


    <asp:Panel ID="Panel2" runat="server" Visible="False">
        <div style="background-image: url('KienGiangMap.png'); background-repeat: no-repeat; background-attachment: scroll; background-position: center top; height: 902px;">
            <br />
            <br />
            <br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <br />
            <br />
            <br />
            <center style="width: 216px; position: relative; top: -109px; left: -66px">
                <asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" 
                ForeColor="#0000CC" NavigateUrl="http://192.168.1.201" 
                ToolTip="104 Nguyễn Bỉnh Khiêm">Giám sát tốc độ 1</asp:HyperLink>
                <asp:ImageButton ID="ImageButton1" runat="server" Height="33px" 
                ImageUrl="~/3D_blue_star.gif" PostBackUrl="http://192.168.1.201" 
                ToolTip="104 Nguyễn Bỉnh Khiêm" Width="45px" ImageAlign="Top" />
            </center>
            <br />
            <br />
            <center style="width: 213px; position: relative; top: 570px; left: 308px">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:ImageButton ID="ImageButton2" runat="server" Height="33px" 
                ImageAlign="Middle" ImageUrl="~/3D_blue_star.gif" PostBackUrl="http://192.168.1.203" 
                ToolTip="926 Nguyễn Trung Trực" Width="45px" />
                <br />
                <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" 
                    ForeColor="#0000CC" NavigateUrl="http://192.168.1.203" 
                    ToolTip="926 Nguyễn Trung Trực">Giám sát tốc độ 2</asp:HyperLink>
            </center>
            <br />
            <center style="width: 213px; position: relative; top: 190px; left: 45px;">
                <asp:HyperLink ID="HyperLink3" runat="server" Font-Bold="True" 
                ForeColor="#CC0000" NavigateUrl="http://192.168.1.209" 
                ToolTip="Ngã tư Lạc Hồng">Giám sát đèn đỏ 3</asp:HyperLink>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <br />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:ImageButton ID="ImageButton3" runat="server" Height="33px" 
                ImageUrl="~/3D_red_star.gif" PostBackUrl="http://192.168.1.209" 
                ToolTip="Ngã tư Lạc Hồng" Width="45px" />
            </center>
            <center style="width: 213px; position: relative; top: -298px; left: 396px; font-weight: bold; color: #800080;">
                <asp:Image ID="Image4" runat="server" Height="64px" ImageUrl="~/silversea.png" 
                Width="142px" />
                <br />
                Công ty cổ phần Biển Bạc<br /> <a href="http://bienbacsecurity.com.vn" 
                    style="position: relative">http://bienbacsecurity.com.vn</a></center>
            <center style="width: 213px; position: relative; top: -333px; left: -278px;">
                &nbsp;<asp:HyperLink ID="HyperLink5" runat="server" Font-Bold="True" 
                    ForeColor="#CC0000" NavigateUrl="http://192.168.1.207" 
                    ToolTip="Ngã tư Trần Phú">Giám sát đèn đỏ 2</asp:HyperLink>
                &nbsp;&nbsp;<asp:ImageButton ID="ImageButton4" runat="server" Height="33px" 
                    ImageAlign="Middle" ImageUrl="~/3D_red_star.gif" 
                    PostBackUrl="http://192.168.1.207" ToolTip="Ngã tư Trần Phú" 
                    Width="45px" />
                &nbsp;</center>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <center style="width: 213px; position: relative; top: 282px; left: 364px;">
                <asp:HyperLink ID="HyperLink6" runat="server" Font-Bold="True" 
                    ForeColor="#CC0000" NavigateUrl="http://192.168.1.205" 
                    ToolTip="Ngã ba Nhật Tảo">Giám sát đèn đỏ 1</asp:HyperLink>
                <asp:ImageButton ID="ImageButton5" runat="server" Height="33px" 
                    ImageAlign="Middle" ImageUrl="~/3D_red_star.gif" PostBackUrl="http://192.168.1.205" 
                    ToolTip="Ngã ba Nhật Tảo" Width="45px" />
            </center>
            <br />
            <p>
                &nbsp;</p>
            <br />
            <br />
            <br />
            <br />
        </div>
    </asp:Panel>


    </form>
    </center>
    </body>
</html>
