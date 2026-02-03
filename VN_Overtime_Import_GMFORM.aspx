<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VN_Overtime_Import_GMFORM.aspx.cs" Inherits="VN_AC001_VN_Overtime_Import_GMFORM" %>

<%@ Register Assembly="Ares.Web.UI.UserControls" Namespace="Ares.Web.UI.UserControls" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>維護GMFORM上的Index Table</title>
    <link href="../AgilePoint/AgilePoint.css" type="text/css" rel="stylesheet" />
    <link href="css/StyleSheet3.css" type="text/css" rel="stylesheet" />
    <link href="css/StyleSheet2.css" type="text/css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <span class="ptitle">維護GMFORM上的Index Table<br />
        </span>
        <br />
        <table width="100%">
            <tr>
                <td colspan="4" class="Table_Title">
                    維護 GMFORM上的REPORT&nbsp;
                </td>
            </tr>
            <tr>
                <td class="Table_Line">
                    流程啟動日
                </td>
               <%-- <td colspan="3">
                    <cc1:BSDateTextBox ID="bsdBeginDate" runat="server" Width="70px" />
                    ~<cc1:BSDateTextBox ID="bsdEndDate" runat="server" Width="70px" />
                </td>--%>
            </tr>
            <tr>
                <td class="Table_Line">
                    流程狀態
                </td>
               <%-- <td>
                    <asp:DropDownList ID="ddlFlowStatus" runat="server">
                        <asp:ListItem>Completed</asp:ListItem>
                        <asp:ListItem>Running</asp:ListItem>
                        <asp:ListItem>Cancelled</asp:ListItem>
                    </asp:DropDownList>
                </td>--%>
                <td>
                    <asp:Button ID="btnSearchGMFLOW" runat="server" OnClick="btnSearchGMFLOW_Click" Text="Search" />
                </td>
                <td>
                    <asp:CheckBox ID="chkDeleteOLD" runat="server" Text="清除舊資料" /><asp:Button ID="btnUpdateGMFLOW"
                        runat="server" OnClick="btnUpdateGMFLOW_Click" Text="Update" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:LinkButton ID="lbtnBack" runat="server" PostBackUrl="~/VN_AC001/VN_Overtime_Report.aspx">返回</asp:LinkButton>
                </td>
            </tr>
        </table>
        <br />
        <asp:GridView ID="gvFlow" runat="server" CellPadding="4" Font-Size="Smaller" GridLines="None"
            Width="100%" ForeColor="#333333">
            <FooterStyle BackColor="#5D7B9D" ForeColor="White" Font-Bold="True" />
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <EmptyDataTemplate>
                沒資料被搜尋或變更
            </EmptyDataTemplate>
            <EditRowStyle BackColor="#999999" />
        </asp:GridView>
    </div>
    </form>
</body>
</html>