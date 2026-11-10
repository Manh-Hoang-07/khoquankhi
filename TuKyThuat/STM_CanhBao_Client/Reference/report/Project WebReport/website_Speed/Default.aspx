<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>BAO CAO VI PHAM GIAO THONG</title>
</head>

<body>
<center>

    <form id="form1" runat="server">
    <div style="color: #800080; font-size: xx-large; font-weight: bold; height: 26px; width: 911px;">

     &nbsp;BÁO CÁO VI PHẠM GIAO THÔNG ĐƯỜNG BỘ 

               
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<p 
                    
                        
                        
                        
                        
                        
            
            
            style="height: 83px; width: 196px; color: #800080; font-weight: bold; font-size: medium; position: relative; top: -43px; left: -396px; margin-right: 0px; margin-bottom: 10px;">&nbsp;<asp:Image ID="Image2" runat="server" Height="37px" ImageAlign="Middle" 
                    Width="68px" ImageUrl="~/silversea.png" />
                    <br />
                        Công ty cổ phần Biển Bạc<br />
                        <a href="http://bienbacsecurity.com.vn">http://bienbacsecurity.com.vn</a> </p>
                <asp:Panel ID="Panel1" runat="server" Font-Bold="False" 
            ForeColor="Black" style="position: relative; top: -125px; left: -3px" 
            Width="416px">
                    <p style="width: 340px; height: 32px; font-size: medium;">
                        &nbsp;<asp:Label ID="lblDate" runat="server" Text="Chọn ngày "></asp:Label>
                        <asp:DropDownList ID="DDLDate" runat="server">
                            <asp:ListItem>1</asp:ListItem>
                            <asp:ListItem>2</asp:ListItem>
                            <asp:ListItem>3</asp:ListItem>
                            <asp:ListItem>4</asp:ListItem>
                            <asp:ListItem>5</asp:ListItem>
                            <asp:ListItem>6</asp:ListItem>
                            <asp:ListItem>7</asp:ListItem>
                            <asp:ListItem>8</asp:ListItem>
                            <asp:ListItem>9</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>11</asp:ListItem>
                            <asp:ListItem>12</asp:ListItem>
                            <asp:ListItem>13</asp:ListItem>
                            <asp:ListItem>14</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>16</asp:ListItem>
                            <asp:ListItem>17</asp:ListItem>
                            <asp:ListItem>18</asp:ListItem>
                            <asp:ListItem>19</asp:ListItem>
                            <asp:ListItem>20</asp:ListItem>
                            <asp:ListItem>21</asp:ListItem>
                            <asp:ListItem>22</asp:ListItem>
                            <asp:ListItem>23</asp:ListItem>
                            <asp:ListItem>24</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>26</asp:ListItem>
                            <asp:ListItem>27</asp:ListItem>
                            <asp:ListItem>28</asp:ListItem>
                            <asp:ListItem>29</asp:ListItem>
                            <asp:ListItem>30</asp:ListItem>
                            <asp:ListItem>31</asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;<asp:Label ID="lblMonth" runat="server" Text="tháng"></asp:Label>
                        &nbsp;<asp:DropDownList ID="DDLMonth" runat="server">
                            <asp:ListItem>1</asp:ListItem>
                            <asp:ListItem>2</asp:ListItem>
                            <asp:ListItem>3</asp:ListItem>
                            <asp:ListItem>4</asp:ListItem>
                            <asp:ListItem>5</asp:ListItem>
                            <asp:ListItem>6</asp:ListItem>
                            <asp:ListItem>7</asp:ListItem>
                            <asp:ListItem>8</asp:ListItem>
                            <asp:ListItem>9</asp:ListItem>
                            <asp:ListItem>10</asp:ListItem>
                            <asp:ListItem>11</asp:ListItem>
                            <asp:ListItem>12</asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;<asp:Label ID="lblYear" runat="server" Text="năm"></asp:Label>
                        &nbsp;<asp:DropDownList ID="DDLYear" runat="server">
                            <asp:ListItem>2010</asp:ListItem>
                            <asp:ListItem>2011</asp:ListItem>
                            <asp:ListItem>2012</asp:ListItem>
                            <asp:ListItem>2013</asp:ListItem>
                            <asp:ListItem>2014</asp:ListItem>
                            <asp:ListItem>2015</asp:ListItem>
                            <asp:ListItem>2016</asp:ListItem>
                            <asp:ListItem>2017</asp:ListItem>
                            <asp:ListItem>2018</asp:ListItem>
                            <asp:ListItem>2019</asp:ListItem>
                            <asp:ListItem>2020</asp:ListItem>
                        </asp:DropDownList>
                    </p>
        </asp:Panel>
        <asp:Panel ID="Panel2" runat="server" Font-Bold="False" ForeColor="Black" 
            Height="72px" Visible="False" Width="376px" 
            style="position: relative; top: -141px; left: -12px">
            <p style="width: 340px; height: 65px; font-size: medium;">
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="lblDate0" runat="server" Text="Từ ngày "></asp:Label>
                <asp:DropDownList ID="DDLDate0" runat="server">
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                    <asp:ListItem>13</asp:ListItem>
                    <asp:ListItem>14</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>16</asp:ListItem>
                    <asp:ListItem>17</asp:ListItem>
                    <asp:ListItem>18</asp:ListItem>
                    <asp:ListItem>19</asp:ListItem>
                    <asp:ListItem>20</asp:ListItem>
                    <asp:ListItem>21</asp:ListItem>
                    <asp:ListItem>22</asp:ListItem>
                    <asp:ListItem>23</asp:ListItem>
                    <asp:ListItem>24</asp:ListItem>
                    <asp:ListItem>25</asp:ListItem>
                    <asp:ListItem>26</asp:ListItem>
                    <asp:ListItem>27</asp:ListItem>
                    <asp:ListItem>28</asp:ListItem>
                    <asp:ListItem>29</asp:ListItem>
                    <asp:ListItem>30</asp:ListItem>
                    <asp:ListItem>31</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:Label ID="lblMonth0" runat="server" Text="tháng"></asp:Label>
                &nbsp;<asp:DropDownList ID="DDLMonth0" runat="server">
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:Label ID="lblYear0" runat="server" Text="năm"></asp:Label>
                &nbsp;<asp:DropDownList ID="DDLYear0" runat="server">
                    <asp:ListItem>2010</asp:ListItem>
                    <asp:ListItem>2011</asp:ListItem>
                    <asp:ListItem>2012</asp:ListItem>
                    <asp:ListItem>2013</asp:ListItem>
                    <asp:ListItem>2014</asp:ListItem>
                    <asp:ListItem>2015</asp:ListItem>
                    <asp:ListItem>2016</asp:ListItem>
                    <asp:ListItem>2017</asp:ListItem>
                    <asp:ListItem>2018</asp:ListItem>
                    <asp:ListItem>2019</asp:ListItem>
                    <asp:ListItem>2020</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<br />&nbsp;&nbsp;<asp:Label ID="lblDate1" runat="server" Text="đến ngày "></asp:Label>
                <asp:DropDownList ID="DDLDate1" runat="server">
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                    <asp:ListItem>13</asp:ListItem>
                    <asp:ListItem>14</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>16</asp:ListItem>
                    <asp:ListItem>17</asp:ListItem>
                    <asp:ListItem>18</asp:ListItem>
                    <asp:ListItem>19</asp:ListItem>
                    <asp:ListItem>20</asp:ListItem>
                    <asp:ListItem>21</asp:ListItem>
                    <asp:ListItem>22</asp:ListItem>
                    <asp:ListItem>23</asp:ListItem>
                    <asp:ListItem>24</asp:ListItem>
                    <asp:ListItem>25</asp:ListItem>
                    <asp:ListItem>26</asp:ListItem>
                    <asp:ListItem>27</asp:ListItem>
                    <asp:ListItem>28</asp:ListItem>
                    <asp:ListItem>29</asp:ListItem>
                    <asp:ListItem>30</asp:ListItem>
                    <asp:ListItem>31</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:Label ID="lblMonth1" runat="server" Text="tháng"></asp:Label>
                &nbsp;<asp:DropDownList ID="DDLMonth1" runat="server">
                    <asp:ListItem>1</asp:ListItem>
                    <asp:ListItem>2</asp:ListItem>
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem>6</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                </asp:DropDownList>
                &nbsp;<asp:Label ID="lblYear1" runat="server" Text="năm"></asp:Label>
                &nbsp;<asp:DropDownList ID="DDLYear1" runat="server">
                    <asp:ListItem>2010</asp:ListItem>
                    <asp:ListItem>2011</asp:ListItem>
                    <asp:ListItem>2012</asp:ListItem>
                    <asp:ListItem>2013</asp:ListItem>
                    <asp:ListItem>2014</asp:ListItem>
                    <asp:ListItem>2015</asp:ListItem>
                    <asp:ListItem>2016</asp:ListItem>
                    <asp:ListItem>2017</asp:ListItem>
                    <asp:ListItem>2018</asp:ListItem>
                    <asp:ListItem>2019</asp:ListItem>
                    <asp:ListItem>2020</asp:ListItem>
                </asp:DropDownList>
            </p>
        </asp:Panel>
                <br />
                </div>
 
        
    <asp:Panel ID="Panel3" runat="server" Font-Bold="False" 
            ForeColor="Black" style="position: relative; top: 55px; left: 0px" 
            Width="416px">
                    <p style="width: 341px; height: 27px; ">
            Số km/h vi phạm &gt;=&nbsp;
        <asp:TextBox ID="txtSpeedOver" runat="server" Height="16px" Width="66px" 
            AutoCompleteType="Cellular"></asp:TextBox>
        
    </p>
        </asp:Panel>

<p style="width: 407px; height: 27px; left: 8px; top: 63px; position: relative;">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" 
            onclick="btnSearch_Click" 
            style="position: relative; top: 0px; left: 0px; height: 26px;" />
         &nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Extend" runat="server" onclick="Extend_Click" 
            style="height: 26px" Text="Mở rộng" />

        &nbsp;&nbsp;

        <asp:CheckBox ID="cbxAuto" runat="server" Text="Tự động cập nhập" />

            <asp:Image ID="imgWarning" runat="server" ImageAlign="Middle" 
            ImageUrl="~/warning.png" style="position: relative; top: -81px; left: 370px; height: 84px;" 
            Width="103px" Visible="False" />

        <asp:TextBox ID="txtID" runat="server" Width="37px" Visible="False"></asp:TextBox>

        <asp:TextBox ID="txtIDend" runat="server" Width="37px" Visible="False">0</asp:TextBox>

    </p>

    <p style="width: 441px; height: 27px; left: 3px; top: -8px; position: relative;">
        &nbsp;<asp:Label ID="Label1" runat="server" Text="Trạng thái :"></asp:Label>
        <asp:CheckBox ID="cbxNotPunish" runat="server" Checked="True" 
            style="background-color: #FFAAAA" Text="Chưa xử lý" />
        <asp:CheckBox ID="cbxAnnous" runat="server" Checked="True" 
            Text="Đã thông báo" style="background-color: #E0E4E4" />
        <asp:CheckBox ID="cbxAccept" runat="server" Checked="True" 
            Text="Đã chấp hành" style="background-color: #91D59F"  />

    </p>
        <p style="width: 902px; height: 25px; position: relative; top: 11px; left: -13px; text-align: left;">
            &nbsp;&nbsp;
            <asp:Label ID="lblSum" runat="server" Text="Tổng số vi phạm:" Visible="False"></asp:Label>
&nbsp;<asp:TextBox ID="txtSum" runat="server" Visible="False" Width="90px"></asp:TextBox>
        &nbsp;
            <asp:Label ID="lblNotPunish" runat="server" Text="Số vi phạm chưa xử lý: " 
                Visible="False"></asp:Label>
            <asp:TextBox ID="txtNotPunish" runat="server" Width="60px" Visible="False" 
                style="background-color: #FFAAAA"></asp:TextBox>
            <asp:Label ID="lblAnnous" runat="server" Text="Số vi phạm đã thông báo: " 
                Visible="False"></asp:Label>
            <asp:TextBox ID="txtAnnous" runat="server" Width="60px" 
                style="background-color: #E0E4E4" Visible="False"></asp:TextBox>
            <asp:Label ID="lblAccept" runat="server" Text="Số vi phạm đã chấp hành: " 
                Visible="False"></asp:Label>
            <asp:TextBox ID="txtAccept" runat="server" Width="60px" 
                style="background-color: #91D59F" Visible="False"></asp:TextBox>
        </p>
                <p style="height: 45px; width: 268px; color: #800080; font-weight: bold; font-size: medium; position: relative; top: -161px; left: 370px; ">
                    <asp:Label ID="lblError" runat="server" Text=" Lỗi: vượt tốc độ"></asp:Label>
                    <br />
                    <asp:Label ID="lblLocate" runat="server" 
                        Text="Địa điểm: đường Nguyễn Trung Trực"></asp:Label>
        </p>

    <br />
    <br />
        
        <asp:GridView ID="GridView1" runat="server" 
        AutoGenerateColumns="False" onrowcommand="GridView1_RowCommand" RowHeaderColumn="fields"
        BackColor="White" BorderColor="#CCCCCC" BorderStyle="Groove" BorderWidth="1px" 
        CellPadding="3" EnableModelValidation="True" 
            
        
        
        
        
        style="height: 40px; width: 908px; position: relative; top: -102px; left: -3px;" 
        onrowdatabound="GridView1_RowDataBound">
            <RowStyle ForeColor="#000066" />
        <Columns>
            <asp:BoundField DataField="STT" HeaderText="STT" SortExpression="STT" 
                ApplyFormatInEditMode="True" />
            <asp:BoundField DataField="DateTime" HeaderText="Ngày" 
                SortExpression="DateTime" />
            <asp:BoundField DataField="Time" HeaderText="Giờ" SortExpression="Time" 
                InsertVisible="False" />
            <asp:BoundField DataField="Status" HeaderText="Trạng thái" 
                SortExpression="Status" />
            <asp:BoundField DataField="PlateNumber" HeaderText="Biển số" 
                SortExpression="PlateNumber" />
            <asp:BoundField DataField="Speed" HeaderText="Tốc độ (km/h)" 
                SortExpression="Speed" />
            <asp:BoundField DataField="SpeedLimit" HeaderText="Giới hạn (km/h)" 
                SortExpression="SpeedLimit" />
            <asp:BoundField DataField="SpeedOver" HeaderText="Vượt quá (km/h)" 
                SortExpression="SpeedOver" />
            <asp:ButtonField CommandName="Report" HeaderText="Báo cáo" ShowHeader="True" 
                Text="Chi tiết                " />
            <asp:BoundField DataField="Code" HeaderText="Mã số" SortExpression="Code" />
        </Columns>
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
    </asp:GridView>
    <asp:Timer 
            ID="Timer1" runat="server" Interval="50000" ontick="Timer1_Tick" 
        Enabled="False">
        </asp:Timer>
    </form>
    </center>

            </body>


</html>
