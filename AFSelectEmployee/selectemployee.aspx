<%@ Page language="c#" Src="SelectEmployee.aspx.cs" AutoEventWireup="false" Inherits="AresPortal.SelectEmployee" %>
<%@ Register TagPrefix="iewc" Namespace="Microsoft.Web.UI.WebControls" Assembly="Microsoft.Web.UI.WebControls" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Department List</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="Css/Styles.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body onload="initTree()">
		<form id="Form1" method="post" runat="server">
			<TABLE id="Table3" cellSpacing="2" cellPadding="2" border="0">
				<TR>
					<TD vAlign="top">
						<TABLE id="Table2" cellSpacing="1" cellPadding="1" width="300" border="0">
						    <TR>
								<TD>
									<TABLE id="Table1" cellSpacing="1" cellPadding="1" width="300" border="0">
										<TR>
											<TD class="TD1_H_0" align="center" colSpan="4"><FONT class="Font_Title_1" face="新細明體"><asp:label id="lblSearch" runat="server">搜尋</asp:label></FONT></TD>
										</TR>
										<TR>
											<TD class="TD1" style="WIDTH: 44px"><FONT class="Field_Name" face="新細明體"><asp:label id="lblUserID" runat="server">帳號</asp:label></FONT></TD>
											<TD class="TD_Border_BG"><asp:textbox id="txtUserID" runat="server" CssClass="Underline_Field"></asp:textbox></TD>
										</TR>
										<TR>
											<TD class="TD1" style="WIDTH: 44px"><FONT class="Field_Name" face="新細明體"><asp:label id="lblFullName" runat="server">全名</asp:label></FONT></TD>
											<TD class="TD_Border_BG"><FONT face="新細明體"><asp:textbox id="txtFullName" runat="server" CssClass="Underline_Field"></asp:textbox></FONT></TD>
										</TR>
										<TR>
											<TD class="TD1" style="WIDTH: 44px; HEIGHT: 22px"><FONT class="Field_Name" face="新細明體"><asp:label id="lblEmail" runat="server">E-Mail</asp:label></FONT></TD>
											<TD class="TD_Border_BG" style="HEIGHT: 22px"><asp:textbox id="txtEmail" runat="server" CssClass="Underline_Field"></asp:textbox></TD>
										</TR>
										<TR>
											<TD class="TD1_H_1" align="center" colSpan="2"><asp:button id="btnSearch" runat="server" CssClass="default_button" Text="搜尋"></asp:button></TD>
										</TR>
									</TABLE>
									<asp:label id="lblSearchResult" runat="server" CssClass="Font_Title_2"></asp:label><br /></TD>
							</TR>
							<TR>
								<TD align="center"><asp:label id="lblDepartment" runat="server" CssClass="Large_Title">部門選取</asp:label>&nbsp;</TD>
							</TR>
							<TR>
								<TD><FONT face="新細明體"><iewc:treeview id="TreeView1" runat="server" ExpandLevel="3">
											<iewc:TreeNode Text="部門階層" Expanded="True"></iewc:TreeNode>
										</iewc:treeview></FONT></TD>
							</TR>
							
						</TABLE>
					</TD>
					<TD vAlign="top">
						<TABLE id="Table4" cellSpacing="0" cellPadding="3" border="0">
							<TR>
								<TD class="TD1_H_0" align="center"><asp:label id="lblAllMembers" runat="server" CssClass="Large_Title" Width="96px">備選成員</asp:label>
								<TD class="TD1_H_0" align="center"></TD>
								<TD class="TD1_H_0" align="center"><asp:label id="lblSelectedMembers" runat="server" CssClass="Large_Title" Width="104px">選取成員</asp:label></TD>
							</TR>
							<TR>
								<TD class="TD_Border_BG_2"><div id='region1' style="OVERFLOW: auto; WIDTH: 300px; HEIGHT: 300px"><asp:listbox id="lstAllMembers" runat="server" Width="800px" Height="600px" SelectionMode="Multiple"></asp:listbox></div></TD>
								<TD class="TD_Border_BG_2"><FONT face="新細明體"></FONT><FONT style="BACKGROUND-COLOR: #ffffff" face="新細明體"></FONT><BR>
									<asp:button id="btnMoveSelectedItem1" runat="server" CssClass="Default_Button" Text=">" Width="30px"></asp:button><BR>
									<BR>
									<asp:button id="btnMoveSelectedItem2" runat="server" CssClass="Default_Button" Text="<" Width="30px"></asp:button><BR>
									<BR>
									<asp:button id="btnMoveAllItem1" runat="server" CssClass="Default_Button" Text=">>" Width="30px"></asp:button><BR>
									<BR>
									<asp:button id="btnMoveAllItem2" runat="server" CssClass="Default_Button" Text="<<" Width="30px"></asp:button></TD>
								<TD class="TD_Border_BG_2"><div id='region2' style="OVERFLOW: auto; WIDTH: 300px; HEIGHT: 300px"><asp:listbox id="lstSelectedMembers" runat="server" Width="800px" Height="600px" SelectionMode="Multiple"></asp:listbox></div></TD>
							</TR>
							<TR>
								<TD class="TD1_H_1" align="center" colSpan="3"><asp:button id="btnOK" runat="server" CssClass="Default_Button" Text="確定" Enabled="False"></asp:button>&nbsp;<asp:button id="btnCancel" runat="server" CssClass="Default_Button" Text="取消"></asp:button>
								</TD>
							</TR>
						</TABLE>
					</TD>
				</TR>
			</TABLE>
		</form>
	</body>
</HTML>
