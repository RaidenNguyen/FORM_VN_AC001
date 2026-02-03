<%@ Page language="c#" Src="SelectEmployeeFrame.aspx.cs" AutoEventWireup="false" Inherits="AresPortal.SelectEmployeeFrame" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" > 

<html>
  <head>
    <title>SelectEmployeeFrame</title>
    <meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" Content="C#">
    <meta name=vs_defaultClientScript content="JavaScript">
    <meta name=vs_targetSchema content="http://schemas.microsoft.com/intellisense/ie5">
  </head>
  <body MS_POSITIONING="GridLayout">
	
    <form id="Form1" method="post" runat="server">
		<iframe src="SelectEmployee.aspx
			?BindingNameForDepartment=<%=Request["BindingNameForDepartment"]%>
			&BindingNameForUserName=<%=Request["BindingNameForUserName"]%>
			&ControlToBind=<%=Request["ControlToBind"]%>
			&Department=<%=Request["Department"]%>
			&Expand=<%=Request["Expand"]%>
			&ImagesPath=<%=Request["ImagesPath"]%>
			&ReturnType=<%=Request["ReturnType"]%>
			&SelectionMode=<%=Request["SelectionMode"]%>
			&WORK_OBJECT_ID=<%=Request["WORK_OBJECT_ID"]%>
			&UpperDepartmentExpandLevel=<%=Request["UpperDepartmentExpandLevel"]%>
			&LowerDepartmentExpandLevel=<%=Request["LowerDepartmentExpandLevel"]%>
			&ShowParallelDepartment=<%=Request["ShowParallelDepartment"]%>
			&CurrentDepartmentAsRoot=<%=Request["CurrentDepartmentAsRoot"]%>
			&OnlyShowRegularDepartment=<%=Request["OnlyShowRegularDepartment"]%>
			&OnlyShowManager=<%=Request["OnlyShowManager"]%>" 
			height="100%" width="100%">
		</iframe>
     </form>
	
  </body>
</html>
