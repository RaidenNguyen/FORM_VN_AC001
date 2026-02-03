<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation = "false" CodeFile="VN_Overtime.aspx.cs" Inherits="VN_AC001_VN_Overtime" %>

<%@ Register TagPrefix="uc1" TagName="Header" Src="../AgilePoint/Header.ascx" %>
<%@ Register TagPrefix="uc1" TagName="Footer" Src="../AgilePoint/Footer.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Ascentn.Workflow.WebControls" Namespace="Ascentn.Workflow.WebControls" TagPrefix="ap" %>
<%@ Register Assembly="Ares.Web.UI.WebControls" Namespace="Ares.Web.UI.WebControls" TagPrefix="cc4" %>
<%@ Register Assembly="Ares.Web.UI.UserControls" Namespace="Ares.Web.UI.UserControls" TagPrefix="cc3" %>
<%@ Register Assembly="Ascentn.Workflow.WebControls" Namespace="Ascentn.Workflow.WebControls" TagPrefix="cc2" %>
<%@ Register Assembly="Ares.Workflow.WebControls" Namespace="Ares.Workflow.WebControls" TagPrefix="cc1" %>

<script type="text/javascript" language="javascript">

</script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>越南加班單[Overtime Application Form]</title>
    <meta content="JavaScript" name="vs_defaultClientScript" />
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
    <link href="../AgilePoint/AgilePoint.css" rel="stylesheet" type="text/css" />
    <link href="css/StyleSheet2.css" rel="stylesheet" type="text/css" />
    <link href="css/StyleSheet3.css" rel="stylesheet" type="text/css" />
    <script>
        var control = document.getElementById("btnUpload");
		if(typeof control !== 'undefined' && control !== null){
		     control.addEventListener("change", function(event)
			{
				//control改變時
				var i = 0,
				thefile= control.files;
				if(thefile.size > 1.5 * 1024 * 1024)
				{
					alert('不可上傳超過1.5M的圖片!(not over 1.5M)');
				}
				//files = control.files,
				//len = files.length;
				//for (; i < len; i++)
				//{
					//console.log("Filename: " + files[i].name);
					//console.log("Type: " + files[i].type);
					//console.log("Size: " + files[i].size + " bytes");
				//}
			}, false);
		
		}
      
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="100%" border="0">
            <tr>
                <td align="left">
                    <h2><span class="ptitle">越南加班單[Overtime Application Form]</span></h2>
                </td>
            </tr>
            <tr>
                <td>
                   <asp:Panel ID="PanHead" runat="server" Width="100%">
                        <table width="100%">
                            <tr>
                                <td class="Table_Line">
                                    表單編號(FormNo.)
                                </td>
                                <td>
                                    <ap:WFTextBox ID="txtForm_No" runat="server" BindingName="Form_No"></ap:WFTextBox>
                                </td>
                                <td class="Table_Line">
                                    發單者(Initiator)
                                </td>
                                <td>
                                    <ap:WFTextBox ID="txtInitiator" runat="server" BindingName="Initiator"></ap:WFTextBox>
                                    <ap:WFTextBox ID="txtInitiatorName" runat="server" BindingName="InitiatorName"></ap:WFTextBox>
                                </td>
                                <td class="Table_Line">
                                    申請日期(ApplyDate)
                                </td>
                                <td>
                                    <ap:WFTextBox ID="txtApplyDate" runat="server" BindingName="ApplyDate"></ap:WFTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Line">
                                    申請人部門(ApplicantDept.)<span style="color: #ff0066">*</span>
                                </td>
                                <td>
                                    <ap:WFTextBox ID="txtApplyDept" runat="server" BindingName="MWIApplicantDept" Width="70px"></ap:WFTextBox>
                                    <ap:WFTextBox ID="txtApplyDeptName" runat="server" BindingName="ApplyDeptName" Width="119px"></ap:WFTextBox>
                                </td>
                                <td class="Table_Line">
                                    申請人員(Applicant)<span style="color: #ff0066">*</span>
                                </td>
                                <td>
                                    <ap:WFTextBox ID="txtApply" runat="server" BindingName="MWIApplicant" Width="120px"></ap:WFTextBox>
                                    <ap:WFTextBox ID="txtApplyName" runat="server" BindingName="ApplyName" Width="100px"></ap:WFTextBox>
                                    <cc1:AFSelectEmployeeButton ID="btnSelEmp" runat="server" BindingNameForDepartment="ApplyDept"
                                        BindingNameForUserName="ApplyName" OnClick="btnSelEmp_Click" Text="人員[select]" CausesValidation="false"
                                        SelectionMode="Single" ShowParallelDepartment="True" UpperDepartmentExpandLevel="1"
                                        OnlyShowRegularDepartment="True" WebFormPath="../SelectEmployeeFrame.aspx" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtApply"
                                        ErrorMessage="請選擇人員(choose people plz)" Display="Dynamic" Font-Size="Small"></asp:RequiredFieldValidator>
                                </td>
                                <td class="Table_Line">
                                    廠別(Factory)
                                </td>
                                <td>
                                    <ap:WFTextBox ID="txtOrg" runat="server" BindingName="Org"></ap:WFTextBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td valign="top">
                    <asp:Panel ID="PanelType" runat="server">
            <table class="Table_Line" cellspacing="1" cellpadding="2" width="100%" >
                <tr>
                    <td class="Table_Title">加班類別</td>
                </tr>
                <tr>
                    <td>                       
                        <ap:WFRadioButtonList ID="rdoGetType" runat="server" Width="600px" AutoPostBack="True"   RepeatLayout="Flow"                      
                            RepeatDirection="Horizontal" OnSelectedIndexChanged="rdoGetType_SelectedIndexChanged" BindingName="GetType">
                            <asp:ListItem Value="一般加班">一般加班[Normal Overtime]</asp:ListItem>
                            <asp:ListItem Value="特別加班">特別加班[Special Overtime]</asp:ListItem>
                            <asp:ListItem Value="周末加班">周末加班[Sunday overtime]</asp:ListItem>
                        </ap:WFRadioButtonList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="rdoGetType"
                                        Display="Dynamic" ErrorMessage="必選"></asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table>
            </asp:Panel> 
            <asp:Panel ID="Panel1" runat="server">
            <table class="Table_Line" cellspacing="1" cellpadding="2" width="100%" runat = "server" >
                <tr>
                    <td class="Table_Title">加班人員明細[Details of overtime staff]</td>
                </tr>
                <tr>
                  <td class="none">
    		      <asp:Panel ID="PanAddForm" runat="server" Width="100%">
                        <table width="100%">		
                            <tr>
                                <td colspan="4">
                                    加班人員名單[Overtime staff list]總共(Total)<asp:Label ID="labCount" runat="server" Text="0" ForeColor="Red" Font-Underline="True"></asp:Label>件(piece)
                                    <asp:Button runat="server" ID="btnAdd" Text="新增[Add]" OnClick="btnAdd_Click" CausesValidation="false"/>
									<asp:FileUpload ID="uploadFile" runat="server" />
									<asp:Button runat="server" ID="btnImport" Text="匯入[Import]" OnClick="btnImport_Click" CausesValidation="false"/>
									<a href="加班人員匯入格式.xls" target="_blank">加班人員匯入格式(Import Format Download)</a><br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:GridView ID="gv" runat="server" AllowPaging="False" AllowSorting="False" DataKeyNames="Item" 
                                        CellPadding="4" GridLines="Vertical" Width="100%" Font-Size="Smaller" ForeColor="#333333" 
                                        AutoGenerateColumns="False" OnRowCancelingEdit="gv_RowCancelingEdit" OnRowEditing="gv_RowEditing"  
                                        OnRowUpdating="gv_RowUpdating" OnRowDeleting="gv_RowDeleting" OnRowDataBound="gv_RowDataBound" OnDataBound="gv_DataBound">
                                        <RowStyle BackColor="#E3EAEB" Height="25px" HorizontalAlign="Left"/>
                                        <EditRowStyle BackColor="Pink" HorizontalAlign="Left"/>
                                        <SelectedRowStyle BackColor="#FFC0C0" Font-Bold="True" ForeColor="#333333" />
                                        <PagerStyle BackColor="LightGray" ForeColor="Black" />
                                        <HeaderStyle BackColor="Gainsboro" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" Height="27px"/>
                                        <AlternatingRowStyle BackColor="White" HorizontalAlign="Left"/>
                                        <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="項目(Item)" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">  
                                                <EditItemTemplate>  
                                                    <asp:Label ID="labItem" runat="server" Text='<%# Bind("Item") %>' Width="50px"></asp:Label>
                                                </EditItemTemplate> 
                                                <ItemTemplate>  
                                                    <asp:Label ID="labItem" runat="server" Text='<%# Bind("Item") %>' Width="50px"></asp:Label>
                                                </ItemTemplate> 
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField> 
                                            
                                            
                                             
                                            <asp:TemplateField HeaderText="User_ID">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("UserID") %>' Width="100px" 
                                                        AutoPostBack="true" OnTextChanged="txtUserID_TextChanged"></asp:TextBox>  
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvUserID" ControlToValidate="txtUserID"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>  
                                                </EditItemTemplate> 
                                                <ItemTemplate>  
                                                    <asp:Label ID="labUserID" runat="server" Text='<%# Bind("UserID") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="User_Name">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtIDName" runat="server" Text='<%# Bind("IDName") %>' Width="100px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvIDName" ControlToValidate="txtIDName"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                                 <ItemTemplate>  
                                                    <asp:Label ID="labIDName" runat="server" Text='<%# Bind("IDName") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            
                                          <asp:TemplateField HeaderText = "預期開始加班時間" SortExpression="Ex_StartOvertime">
                                            <EditItemTemplate>  
                                                    <asp:TextBox ID="txtEx_StartOvertime" runat="server" Text='<%# Bind("Ex_StartOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvEx_StartOvertime" ControlToValidate="txtEx_StartOvertime"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                            <ItemTemplate>
                                                <asp:Label  ID="labEx_StartOvertime" runat="server" Text='<%# Bind("Ex_StartOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:Label>
                                            </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:TemplateField HeaderText = "預期結束加班時間" SortExpression="Ex_FinishOvertime">
                                          <EditItemTemplate>  
                                                    <asp:TextBox ID="txtEx_FinishOvertime" runat="server" Text='<%# Bind("Ex_FinishOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvEx_FinishOvertime" ControlToValidate="txtEx_FinishOvertime"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                            <ItemTemplate>
                                                <asp:Label  ID="labEx_FinishOvertime" runat="server" Text='<%# Bind("Ex_FinishOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:Label>
                                            </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:TemplateField HeaderText = "實際開始加班時間" SortExpression="Act_StartOvertime">
                                          <EditItemTemplate>  
                                                    <asp:TextBox ID="txtAct_StartOvertime" runat="server" Text='<%# Bind("Act_StartOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvAct_StartOvertime" ControlToValidate="txtAct_StartOvertime"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                            <ItemTemplate>
                                                <asp:Label  ID="labAct_StartOvertime" runat="server" Text='<%# Bind("Act_StartOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:Label>
                                            </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:TemplateField HeaderText = "實際結束加班時間" SortExpression="Act_FinishOvertime">
                                          <EditItemTemplate>  
                                                    <asp:TextBox ID="txtAct_FinishOvertime" runat="server" Text='<%# Bind("Act_FinishOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvAct_FinishOvertime" ControlToValidate="txtAct_FinishOvertime"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                            <ItemTemplate>
                                                <asp:Label  ID="labAct_FinishOvertime" runat="server" Text='<%# Bind("Act_FinishOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:Label>
                                            </ItemTemplate>
                                          </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Total">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtTotal" runat="server" Text='<%# Bind("Total") %>' Width="50px"></asp:TextBox> 
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvTotal" ControlToValidate="txtTotal"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator> 
                                                </EditItemTemplate>  
                                                <ItemTemplate>  
                                                    <asp:Label ID="labTotal" runat="server" Text='<%# Eval("Total") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="加班原因">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtNote" runat="server" Text='<%# Bind("Note") %>' Width="200px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvNote" ControlToValidate="txtNote"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="gv"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                                 <ItemTemplate>  
                                                    <asp:Label ID="labNote" runat="server" Text='<%# Bind("Note") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                          <asp:CommandField ShowDeleteButton="true" ShowEditButton="true" ValidationGroup="gv" 
                                           EditText="編輯(Edit)" DeleteText="刪除(Del)" CancelText="取消(Cancel)" HeaderText="操作(Operating)" />
                                        </Columns>  
                                        <EmptyDataTemplate>  
                                            没有您查询的数据(EmptyData)  
                                        </EmptyDataTemplate>  
                                        <PagerSettings Visible="false" />  
                                    </asp:GridView>  
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                 </td>
              </tr>
               <tr>
               <td class="Table_Title" colspan="4">
 						<asp:Button runat="server" ID="btnConfirm" Text="[Confirm]" OnClick="btnConfirm_Click" CausesValidation="false"/>									
                </td>
            </tr>
            
              
            </table>
            </asp:Panel> 
            
            
            <asp:Panel ID="Panel5" runat="server" Width="800px">
             <table width="100%" border="0">
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:GMFORM_Report %>"
             SelectCommand="select FORM_NO, UserID, 'A' as A, 'N' as N, SUBSTRING(CONVERT(varchar, act_startovertime, 112) + ' '  + CONVERT(varchar, act_startovertime, 108),1,14) as Act_startovertime, SUBSTRING(CONVERT(varchar, act_finishovertime, 112) + ' '  + CONVERT(varchar, act_finishovertime, 108),1,14) as Act_finishovertime, Total, CONVERT(varchar, act_startovertime, 112) as DateOvertime, Status
            FROM VN_AC001_item WHERE  Form_No LIKE '%' + @Form_No + '%' and Status is NOT NULL and UserID <> 'ID' and IDName <> 'Name' ">
            <SelectParameters>
            <asp:ControlParameter ControlID="txtForm_No" DefaultValue="%" Name="Form_No" PropertyName="Text" Type="String" />
            
        </SelectParameters>
         </asp:SqlDataSource>
         <asp:GridView ID="gvReport" runat="server" CellPadding="4" GridLines="Vertical"
        Width="100%" AutoGenerateColumns="False" Font-Size="Smaller" ForeColor="#333333"
        DataKeyNames="FORM_NO" DataSourceID="SqlDataSource1" AllowPaging="True" PageSize="500">
        <RowStyle BackColor="#E3EAEB" Height="25px" />
        <EditRowStyle BackColor="Pink" />
        <SelectedRowStyle BackColor="#FFC0C0" Font-Bold="True" ForeColor="#333333" />
        <PagerStyle BackColor="LightGray" ForeColor="Black" HorizontalAlign="Center" />
        <HeaderStyle BackColor="Gainsboro" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center"
            Height="27px" />
        <AlternatingRowStyle BackColor="White" />
        <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
        <Columns>
            
            <asp:BoundField DataField="UserID" HeaderText="UserID" SortExpression="UserID" />
            <asp:BoundField DataField="A" HeaderText="A" SortExpression="A" />
            <asp:BoundField DataField="N" HeaderText="N" SortExpression="N" />
            <asp:BoundField DataField="Act_startovertime" HeaderText="Act_startovertime" SortExpression="Act_startovertime" DataFormatString="{0:yyyyMMdd HH:mm}" />
            <asp:BoundField DataField="Act_finishovertime" HeaderText="Act_finishovertime" SortExpression="Act_finishovertime" DataFormatString="{0:yyyyMMdd HH:mm}" />
            <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />
            <asp:BoundField DataField="DateOvertime" HeaderText="DateOvertime" SortExpression="DateOvertime" DataFormatString="{0:yyyyMMdd}" />
            <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
            
        </Columns>
    </asp:GridView>
    	</table>
                </asp:Panel>
                <asp:Panel ID="Panel7" runat="server" Width="800px">
                    <table width="100%" border="0">		
                <tr>
               <td class="Table_Title" colspan="4">
				<asp:Button runat="server" ID="btnExport" Text="[Export File Excel]" OnClick="btnExport_Click" CausesValidation="false"/>
                </td>
            </tr>
            </table>
                </asp:Panel>		
              
             <%-- test--%>

            <asp:Panel ID="Panel2" runat="server">
            <table class="Table_Line" cellspacing="1" cellpadding="2" width="100%" >
                <tr>
                    <td class="Table_Title">特別加班人員明細[Details of special overtime staff]</td>
                </tr>
                <tr>
                  <td class="none">
    		      <asp:Panel ID="Panel3" runat="server" Width="100%">
                        <table width="100%">		
                            <tr>
                                <td colspan="4">
                                    加班人員名單<asp:Label ID="labCal" runat="server" Text="0" ForeColor="Red" Font-Underline="True"></asp:Label>件(piece)
                                    <asp:Button runat="server" ID="SpeAdd" Text="新增" OnClick="btnSpeAdd_Click" CausesValidation="false"/>
									<asp:FileUpload ID="FileUpload2" runat="server" />
									<asp:Button runat="server" ID="SpeImport" Text="匯入[Import]" OnClick="btnSpeImport_Click" CausesValidation="false"/>
									<a href="補加班匯入格式.xls" target="_blank">補加班匯入格式</a><br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:GridView ID="GView" runat="server" AllowPaging="False" AllowSorting="False" DataKeyNames="Item" 
                                        CellPadding="4" GridLines="Vertical" Width="100%" Font-Size="Smaller" ForeColor="#333333" 
                                        AutoGenerateColumns="False" OnRowCancelingEdit="GView_RowCancelingEdit" OnRowEditing="GView_RowEditing"  
                                        OnRowUpdating="GView_RowUpdating" OnRowDeleting="GView_RowDeleting" OnRowDataBound="GView_RowDataBound" OnDataBound="GView_DataBound">
                                        <RowStyle BackColor="#E3EAEB" Height="25px" HorizontalAlign="Left"/>
                                        <EditRowStyle BackColor="Pink" HorizontalAlign="Left"/>
                                        <SelectedRowStyle BackColor="#FFC0C0" Font-Bold="True" ForeColor="#333333" />
                                        <PagerStyle BackColor="LightGray" ForeColor="Black" />
                                        <HeaderStyle BackColor="Gainsboro" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" Height="27px"/>
                                        <AlternatingRowStyle BackColor="White" HorizontalAlign="Left"/>
                                        <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="項目(Item)" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">  
                                                <EditItemTemplate>  
                                                    <asp:Label ID="labExItem" runat="server" Text='<%# Bind("Item") %>' Width="50px"></asp:Label>
                                                </EditItemTemplate>  
                                                <ItemTemplate>  
                                                    <asp:Label ID="labExItem" runat="server" Text='<%# Bind("Item") %>' Width="50px"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField> 
                                            <asp:TemplateField HeaderText="User_ID">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtSpeUserID" runat="server" Text='<%# Bind("UserID") %>' Width="100px" 
                                                        AutoPostBack="true"></asp:TextBox>  
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvSpeUserID" ControlToValidate="txtSpeUserID"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="GView"></asp:RequiredFieldValidator>  
                                                </EditItemTemplate> 
                                                <ItemTemplate>  
                                                    <asp:Label ID="labSpeUserID" runat="server" Text='<%# Bind("UserID") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="User_Name">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtSpeIDName" runat="server" Text='<%# Bind("IDName") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvSpeIDName" ControlToValidate="txtSpeIDName"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="GView"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                                <ItemTemplate>  
                                                    <asp:Label ID="labSpeIDName" runat="server" Text='<%# Bind("IDName") %>'></asp:Label>  
                                                </ItemTemplate> 
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField> 
                                            
                                          <asp:TemplateField HeaderText = "實際開始加班時間" SortExpression="Act_StartOvertime1">
                                          <EditItemTemplate>  
                                                    <asp:TextBox ID="txtSpeAct_StartOvertime" runat="server" Text='<%# Bind("Act_StartOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvSpeAct_StartOvertime" ControlToValidate="txtSpeAct_StartOvertime"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="GView"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                            <ItemTemplate>
                                                <asp:Label  ID="labSpeAct_StartOvertime" runat="server"  Text='<%# Bind("Act_StartOvertime", "{0:yyyy/MM/dd HH:mm}") %>'></asp:Label>
                                            </ItemTemplate>
                                          </asp:TemplateField>
                                          <asp:TemplateField HeaderText = "實際結束加班時間" SortExpression="Act_FinishOvertime1">
                                          <EditItemTemplate>  
                                                    <asp:TextBox ID="txtSpeAct_FinishOvertime" runat="server" Text='<%# Bind("Act_FinishOvertime", "{0:yyyy/MM/dd HH:mm}") %>' Width="150px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvSpeAct_FinishOvertime" ControlToValidate="txtSpeAct_FinishOvertime"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="GView"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                            <ItemTemplate>
                                                <asp:Label  ID="labSpeAct_FinishOvertime" runat="server"  Text='<%# Bind("Act_FinishOvertime", "{0:yyyy/MM/dd HH:mm}") %>'></asp:Label>
                                            </ItemTemplate>
                                          </asp:TemplateField>
                                          
                                             <asp:TemplateField HeaderText="Total">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtTotalQty" runat="server" Text='<%# Bind("Total") %>' Width="150px"></asp:TextBox> 
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvTotalQty" ControlToValidate="txtTotalQty"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="GView"></asp:RequiredFieldValidator>
                                                </EditItemTemplate>  
                                                <ItemTemplate>  
                                                    <asp:Label ID="labTotalQty" runat="server" Text='<%# Eval("Total") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="加班原因">  
                                                <EditItemTemplate>  
                                                    <asp:TextBox ID="txtSpeNote" runat="server" Text='<%# Bind("Note") %>' Width="200px"></asp:TextBox>
                                                    <asp:RequiredFieldValidator runat="server" ID="rfvSpeNote" ControlToValidate="txtSpeNote"  
                                                        Display="Dynamic" ErrorMessage="不能为空(not null)" ValidationGroup="GView"></asp:RequiredFieldValidator>
                                                </EditItemTemplate> 
                                                 <ItemTemplate>  
                                                    <asp:Label ID="labSpeNote" runat="server" Text='<%# Bind("Note") %>'></asp:Label>  
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>
                                          <asp:CommandField ShowDeleteButton="true" ShowEditButton="true" ValidationGroup="GView" 
                                           EditText="編輯(Edit)" DeleteText="刪除(Del)" CancelText="取消(Cancel)" HeaderText="操作(Operating)" />
                                        </Columns>  
                                        <EmptyDataTemplate>  
                                            没有您查询的数据(EmptyData)  
                                        </EmptyDataTemplate>  
                                        <PagerSettings Visible="false" />  
                                    </asp:GridView>  
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                 </td>
              </tr>
               
            </table>
            </asp:Panel> 
            
            
            
            <asp:Panel ID="Panel4" runat="server" Width="800px">
                    <table width="100%" border="0">
            <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:GMFORM_Report %>"
                SelectCommand="select FORM_NO, UserID, 'A' as A, 'N' as N, SUBSTRING(CONVERT(varchar, act_startovertime, 112) + ' '  + CONVERT(varchar, act_startovertime, 108),1,14) as Act_startovertime, SUBSTRING(CONVERT(varchar, act_finishovertime, 112) + ' '  + CONVERT(varchar, act_finishovertime, 108),1,14) as Act_finishovertime, Total, CONVERT(varchar, act_startovertime, 112) as DateOvertime 
                FROM VN_AC001_SpeItem WHERE  Form_No LIKE '%' + @Form_No + '%' and UserID <> 'ID' and IDName <> 'Name' ">
                <SelectParameters>
               <asp:ControlParameter ControlID="txtForm_No" DefaultValue="%" Name="Form_No" PropertyName="Text" Type="String" />
            
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:GridView ID="GridView1" runat="server" CellPadding="4" GridLines="Vertical"
                 Width="100%" AutoGenerateColumns="False" Font-Size="Smaller" ForeColor="#333333"
                 DataKeyNames="FORM_NO" DataSourceID="SqlDataSource2" AllowPaging="True" PageSize="200">
                <RowStyle BackColor="#E3EAEB" Height="25px" />
                <EditRowStyle BackColor="Pink" />
                <SelectedRowStyle BackColor="#FFC0C0" Font-Bold="True" ForeColor="#333333" />
                <PagerStyle BackColor="LightGray" ForeColor="Black" HorizontalAlign="Center" />
                <HeaderStyle BackColor="Gainsboro" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center"
                 Height="27px" />
                <AlternatingRowStyle BackColor="White" />
                <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                <Columns>
            
                   <asp:BoundField DataField="UserID" HeaderText="UserID" SortExpression="UserID" />
                   <asp:BoundField DataField="A" HeaderText="A" SortExpression="A" />
                   <asp:BoundField DataField="N" HeaderText="N" SortExpression="N" />
                   <asp:BoundField DataField="Act_startovertime" HeaderText="Act_startovertime" SortExpression="Act_startovertime" DataFormatString="{0:yyyyMMdd HH:mm}" />
                   <asp:BoundField DataField="Act_finishovertime" HeaderText="Act_finishovertime" SortExpression="Act_finishovertime" DataFormatString="{0:yyyyMMdd HH:mm}" />
                   <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />
                   <asp:BoundField DataField="DateOvertime" HeaderText="DateOvertime" SortExpression="DateOvertime" DataFormatString="{0:yyyyMMdd}" />
            
                </Columns>
              </asp:GridView>
              </table>
                </asp:Panel>
                <asp:Panel ID="Panel6" runat="server" Width="800px">
                    <table width="100%" border="0">	
                <tr>
               <td class="Table_Title" colspan="4">
 						<asp:Button runat="server" ID="btnExportSpe" Text="[Export File Excel]" OnClick="btnExportSpe_Click" CausesValidation="false"/>									
                </td>
            </tr>
            </table>
                </asp:Panel>
          
          		
                    <asp:Panel ID="PanelFile" runat="server" Width="100%">
                        <table width="100%">
                            <tr>
                                <td class="Table_Title">
                                    檔案上傳 總共[File upload]<asp:Label ID="labFile" runat="server" Text="0" ForeColor="Red" Font-Underline="True"></asp:Label>件[pieces]
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <cc1:AFFileField ID="ffUpload" runat="server" WebFolder="/Upload" />
                                    <cc1:AFButton ID="btnUpload" runat="server" CausesValidation="False" AutoCreateProcInst="False"
                                        ProcessTemplateName="VN_AC001" Text="上傳[Upload]" OnClick="btnUpload_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="gvUploadFile" runat="server" AutoGenerateColumns="False" HorizontalAlign="Left" Width="100%" 
                                        OnRowCommand="gvUploadFile_RowCommand" OnRowDataBound="gvUploadFile_RowDataBound" OnDataBound="gvUploadFile_DataBound">
                                        <Columns>
                                            <asp:BoundField DataField="FILE_ORDER" HeaderText="序號(No.)" />
                                            <asp:HyperLinkField DataTextField="FILE_NAME" HeaderText="檔名(File name)" />
                                            <asp:BoundField DataField="FILE_SIZE" HeaderText="檔案大小(File size)" />
                                            <asp:BoundField DataField="PROVIDER" HeaderText="上傳者(Uploaded User)" />
                                            <asp:BoundField DataField="UPLOAD_DATE" HeaderText="日期(Date)" />
                                            <asp:TemplateField ShowHeader="False" HeaderText="刪除資料(Delete data)">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName='<%# (string)DataBinder.Eval(Container.DataItem, "FILE_PATH")%>'
                                                        Text="刪除(Delete)"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="Table_Title" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="PanelControl" runat="server" Width="100%">
                        <table style="width: 100%">
                            <tr>
                                <td class="Table_Title" colspan="2">
                                    簽核流程[Sign Data]
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Line" style="width: 100px">
                                    <asp:LinkButton ID="btnSignRecord" runat="server" OnClick="btnSignRecord_Click">簽核記錄[Sign Records]</asp:LinkButton>
                                </td>
                                <td style="color: #000000">
                                    <asp:GridView ID="gvSignRecord" runat="server" AutoGenerateColumns="False" Width="100%"
                                        HorizontalAlign="Left">
                                        <Columns>
                                            <asp:BoundField DataField="NOTE" HeaderText="Action" />
                                            <asp:BoundField DataField="PROVIDER" HeaderText="User" />
                                            <asp:BoundField DataField="SIGN_DATE" HeaderText="SignDate" />
                                            <asp:BoundField DataField="SIGN_DATA" HeaderText="Content" />
                                            <asp:BoundField DataField="SIGN_TYPE" HeaderText="Status" />
                                        </Columns>
                                        <RowStyle HorizontalAlign="Left" />
                                        <HeaderStyle CssClass="Table_Title" HorizontalAlign="Center" />
                                    </asp:GridView>
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Line" style="width: 100px">
                                    簽核意見[Comment]
                                </td>
                                <td>
                                    <cc1:AFSignTextBox ID="txtSign" runat="server" Height="80px" TextMode="MultiLine" Width="660px"></cc1:AFSignTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Title" colspan="2">
                                    目前簽核關卡[Current Step]: <span><asp:Label ID="labActivity" runat="server" Font-Bold="True" ForeColor="Blue"></asp:Label></span>
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Line" style="width: 100px">
                                    Action
                                </td>
                                <td>
                                    <cc1:AFCreateProcInstButton ID="btnCreate" runat="server" AutoComplete="False" CssClass="Default_Button"
                                        OnClick="btnCreate_Click" ProcessTemplateName="CS_AA011" RedirectInformation="Custom"
                                        ShowConfirmMessage="False" Text="送出[Apply]" AutoCreateProcInst="False" style="margin-right: 5px;"/>
                                    <cc1:AFApproveButton ID="btnApprove" runat="server" CssClass="Default_Button"  OnClick="btnApprove_Click"
                                        ProcessTemplateName="VN_AC001" RedirectInformation="Custom" ShowConfirmMessage="False"
                                        Text="核准[Approve]" AutoCreateProcInst="False" style="margin-right: 5px;"/>
                                    <cc1:AFButton ID="btnReturnCosign" runat="server" CausesValidation="False" CssClass="Default_Button"
                                        OnClick="btnReturnCosign_Click" ProcessTemplateName="VN_AC001" RedirectInformation="Custom"
                                        Text="回覆加簽者[Reply]" style="margin-right: 5px;"/>
                                    <cc1:AFRejectButton ID="btnReject" runat="server" CausesValidation="False" ConfirmMessageText="確定要退回?"
                                        CssClass="Default_Button" OnClick="btnReject_Click" ProcessTemplateName="VN_AC001"
                                        RedirectInformation="Custom" ShowConfirmMessage="False" Text="退回[Reject]" style="margin-right: 5px;"/>
                                    <cc1:AFSaveDataButton ID="btnSave" runat="server" CausesValidation="False" CssClass="Default_Button"
                                        OnClick="btnSave_Click" ProcessTemplateName="VN_AC001" RedirectInformation="Web_config"
                                        ShowConfirmMessage="False" Text="暫存[Save]" AutoCreateProcInst="False" style="margin-right: 5px;"/>
                                    <cc1:AFCancelProcInstButton ID="btnCancel" runat="server" CausesValidation="False"
                                        ConfirmMessageText="確定要取消?" CssClass="Default_Button" OnClick="btnCancel_Click"
                                        ProcessTemplateName="VN_AC001" RedirectInformation="Web_config" Text="取消[Cancel]" style="margin-right: 5px;"/>
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Line" style="width: 100px">
									<asp:LinkButton ID="lbtnFlow" runat="server" CausesValidation="False" OnClick="lbtnFlow_Click">Flow</asp:LinkButton>
                                </td>
                                <td>
                                    <cc2:WFDropDownList ID="ddlStep" runat="server" style="margin-right: 5px;">
                                    </cc2:WFDropDownList>
                                    <cc1:AFButton ID="btnStep" runat="server" CausesValidation="False" CssClass="Default_Button"
                                        OnClick="btnStep_Click" ProcessTemplateName="VN_AC001" RedirectInformation="Custom"
                                        Text="退回關卡[Return Steps]" style="margin-right: 5px;"/>
                                </td>
                            </tr>
                            <tr>
                                <td class="Table_Line" style="width: 100px">
								Cosign
                                </td>
                                <td>
                                    <cc2:WFTextBox ID="txtCosignUser" runat="server" Width="400px" style="margin-right: 5px;"></cc2:WFTextBox>
                                    <cc1:AFSelectEmployeeButton ID="btnSelEmpCosign" runat="server" ControlToBind="txtCosignUser"
                                        CausesValidation="false" CssClass="Default_Button" OnClick="btnSelEmpCosign_Click"
                                        OnlyShowRegularDepartment="True" WebFormPath="../SelectEmployeeFrame.aspx" Text="選擇加簽人員[Sel Users]" style="margin-right: 5px;"/>
                                    <cc1:AFButton ID="btnCosign" runat="server" CssClass="Default_Button" OnClick="btnCosign_Click"
                                        ProcessTemplateName="VN_AC001" RedirectInformation="Custom" ShowConfirmMessage="False"
                                        Text="加簽送出[Cosign]" ValidationGroup="vCosign" style="margin-right: 5px;"/>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txtCosignUser"
                                        Display="Dynamic" ErrorMessage="請選擇加簽人員" ValidationGroup="vCosign"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
       </table>        
    </div>
    </form>
</body>
</html>
