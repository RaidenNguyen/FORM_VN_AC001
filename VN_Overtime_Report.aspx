<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VN_Overtime_Report.aspx.cs" Inherits="VN_AC001_VN_Overtime_Report" %>

<%@ Register Assembly="Ares.Web.UI.UserControls" Namespace="Ares.Web.UI.UserControls" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>越南加班單[Vietnamese overtime Report]</title>
    <link href="../AgilePoint/AgilePoint.css" type="text/css" rel="stylesheet"/>
    <link href="../css/StyleSheet3.css" type="text/css" rel="stylesheet"/>
	<link href="../css/StyleSheet2.css" type="text/css" rel="stylesheet"/>
</head>
<body>
    <form id="form1" runat="server">
           <span class="ptitle">越南加班單[Vietnamese overtime Report]</span>
        <br />
        <table width="100%">
            <tr>
                <td class="Table_Title">
                    查詢[Query]<asp:Label ID="labOrg" runat="server" Text="" Visible="false"></asp:Label>
                </td>
            </tr>
        </table>
        <table width="100%">
             <tr>
                <td class="Table_Line">
                    <span style="font-size: 10pt">申請日期(ApplyDate)</span></td>
                <td>
                    <cc1:BSDateTextBox ID="bsdBeginDate" runat="server" ReadOnly="True" /> ~ <cc1:BSDateTextBox ID="bsdEndDate" runat="server" ReadOnly="True" />
               </td>
               <td class="Table_Line">
                   <span style="font-size: 10pt">申請人(Applicant)</span>
               </td>
               <td>
                    <asp:TextBox ID="txtApplyName" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td  class="Table_Line">
                    <span style="font-size: 10pt">表單編號(FormNo.)</span></td>
                <td>
                    <asp:TextBox ID="txtForm_No" runat="server"/></td>
                <td class="Table_Line">
                    <span style="font-size: 10pt">狀態(Status)</span></td>
                <td>
                    <asp:DropDownList ID="ddlStatus" runat="server">
                        <asp:ListItem Value="全部">全部(ALL)</asp:ListItem>
                        <asp:ListItem Value="流程中">流程中(Assigning)</asp:ListItem>
                        <asp:ListItem Value="已完成">已完成(End)</asp:ListItem>
                        <asp:ListItem Value="已取消">已取消(Cancel)</asp:ListItem>
                    </asp:DropDownList></td>
            </tr>
            
            <tr>
                  <td class="Table_Line">
                    <span style="font-size: 10pt">加班類別(Overtime Type)</span></td>
                <td>
                    <asp:RadioButtonList ID="rdoFAType" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                        <asp:ListItem Value="一般加班">一般加班[Normal Overtime]</asp:ListItem>
                            <asp:ListItem Value="特別加班">特別加班[Special Overtime]</asp:ListItem>
                            <asp:ListItem Value="周末加班">周末加班[Sunday overtime]</asp:ListItem>
                        
                    </asp:RadioButtonList>
                </td>
                <td  class="Table_Line">
                    <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" Text="搜尋[Search]" /></td>
                <td colspan="3">
                    <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="查詢會花一點時間,請等候(wait plz)"></asp:Label></td>
            </tr> 
            <tr>
                <td colspan="4">
                    <asp:HiddenField ID="hidStartDate" runat="server" />
                    <asp:HiddenField ID="hidEndDate" runat="server" />
                    <asp:HiddenField ID="hidStatus" runat="server" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:LinkButton ID="lbtnMTIndex" runat="server" PostBackUrl="~/VN_AC001/VN_Overtime_Import_GMFORM.aspx"
                        Visible="False">維護GMFORM INDEX</asp:LinkButton></td>
            </tr>
        </table>
        
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:GMFORM %>"
            SelectCommand="SELECT * FROM [VN_AC001] WHERE 1 != 1"></asp:SqlDataSource>
      <asp:GridView ID="gvCustReport" runat="server" CellPadding="4" GridLines="Vertical" Width="100%" AutoGenerateColumns="False" Font-Size="Smaller" ForeColor="#333333" 
        DataKeyNames="PIID" DataSourceID="SqlDataSource1" OnPageIndexChanging="gvCustReport_PageIndexChanging" OnRowCommand="gvCustReport_RowCommand" OnRowDataBound="gvCustReport_RowDataBound" OnSorting="gvCustReport_Sorting" AllowPaging="True" AllowSorting="True" PageSize="30">
            <RowStyle BackColor="#E3EAEB" Height="25px" />
            <EditRowStyle BackColor="Pink" />
            <SelectedRowStyle BackColor="#FFC0C0" Font-Bold="True" ForeColor="#333333" />
            <PagerStyle BackColor="LightGray" ForeColor="Black" HorizontalAlign="Center" />
            <HeaderStyle BackColor="Gainsboro" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" Height="27px" />
            <AlternatingRowStyle BackColor="White" />
            <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <Columns>
                <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="Select" CommandArgument='<%#Bind("PIID") %>'
                            Text="選取(select)"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ORG" HeaderText="廠別(Factory)" SortExpression="ORG" />
                <asp:BoundField DataField="FORM_NO" HeaderText="表單編號(FORM_NO)" SortExpression="FORM_NO" />
                <asp:BoundField DataField="ApplyName" HeaderText="申請者(Applicant)" SortExpression="ApplyName" />
                <asp:BoundField DataField="ApplyDeptName" HeaderText="申請單位(ApplyDept.)" SortExpression="ApplyDeptName" />
                <asp:BoundField DataField="ApplyDate" HeaderText="申請日期(ApplyDate)" SortExpression="ApplyDate" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}"/>
                
                
                <asp:BoundField DataField="STATUS" HeaderText="狀態(Status)" SortExpression="STATUS" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>