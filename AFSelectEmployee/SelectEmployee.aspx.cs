using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

using System.Configuration;
using Microsoft.Web.UI.WebControls;
using Ares.Common.DB;

namespace AresPortal
{
	public class SelectEmployee : Ares.Workflow.WebControls.AFWorkSheetPage
	{
		protected System.Web.UI.WebControls.Label lblDepartment;
		protected Microsoft.Web.UI.WebControls.TreeView TreeView1;
		protected System.Web.UI.WebControls.Label lblSearch;
		protected System.Web.UI.WebControls.Label lblUserID;
		protected System.Web.UI.WebControls.TextBox txtUserID;
		protected System.Web.UI.WebControls.Label lblFullName;
		protected System.Web.UI.WebControls.TextBox txtFullName;
		protected System.Web.UI.WebControls.Label lblEmail;
		protected System.Web.UI.WebControls.TextBox txtEmail;
		protected System.Web.UI.WebControls.Button btnSearch;
		protected System.Web.UI.WebControls.Label lblSearchResult;
		protected System.Web.UI.WebControls.Label lblAllMembers;
		protected System.Web.UI.WebControls.ListBox lstAllMembers;
		protected System.Web.UI.WebControls.Label lblSelectedMembers;
		protected System.Web.UI.WebControls.ListBox lstSelectedMembers;
		protected System.Web.UI.WebControls.Button btnMoveSelectedItem1;
		protected System.Web.UI.WebControls.Button btnMoveSelectedItem2;
		protected System.Web.UI.WebControls.Button btnMoveAllItem1;
		protected System.Web.UI.WebControls.Button btnMoveAllItem2;
		protected System.Web.UI.WebControls.Button btnOK;
		protected System.Web.UI.WebControls.Button btnCancel;
		
		string strDelimiter = (String)ConfigurationSettings.AppSettings["Delimiter"];

		private void Page_Load(object sender, System.EventArgs e)
		{
			LocalizePage();
			
			string strRef = Page.GetPostBackEventReference(TreeView1);
			string strScript = "";
			strScript = "<script language=\"JavaScript\"> \n";
			strScript = strScript +	"<!-- \n";
			strScript = strScript +	"	function initTree() { \n";
			strScript = strScript +	"		TreeView1.onSelectedIndexChange = function() { \n";
			strScript = strScript +	"			this.queueEvent('onselectedindexchange', event.oldTreeNodeIndex + ',' + event.newTreeNodeIndex); \n";
			strScript = strScript +	"			window.setTimeout('" + strRef.Replace("'", "\\'") + "', 0, 'JavaScript'); \n";
			strScript = strScript +	"		} \n";
			strScript = strScript +	"	} \n";
			strScript = strScript +	"--> \n";
			strScript = strScript +	"</script>";
			Page.RegisterClientScriptBlock("initTree", strScript);
			
			Session["SelectedButton"] = null;

			if(!IsPostBack)
				CreateDepartmentTree();
		}

		private void LocalizePage()
		{
			/*lblDepartment.Text = base.LocalizationRM.GetString("SelectEmployee.lblDepartment.Text");
			TreeView1.Nodes[0].Text = base.LocalizationRM.GetString("SelectEmployee.TreeView1.RootNode.Text");
			lblSearch.Text = base.LocalizationRM.GetString("SelectEmployee.lblSearch.Text");
			lblUserID.Text = base.LocalizationRM.GetString("SelectEmployee.lblUserID.Text");
			lblFullName.Text = base.LocalizationRM.GetString("SelectEmployee.lblFullName.Text");
			lblEmail.Text = base.LocalizationRM.GetString("SelectEmployee.lblEmail.Text");
			btnSearch.Text = base.LocalizationRM.GetString("SelectEmployee.btnSearch.Text");
			lblAllMembers.Text = base.LocalizationRM.GetString("SelectEmployee.lblAllMembers.Text");
			lblSelectedMembers.Text = base.LocalizationRM.GetString("SelectEmployee.lblSelectedMembers.Text");
			btnOK.Text = base.LocalizationRM.GetString("SelectEmployee.btnOK.Text");
			btnCancel.Text = base.LocalizationRM.GetString("SelectEmployee.btnCancel.Text");*/
		}

		private void CreateDepartmentTree()
		{
			string strDeptID = Request.QueryString["Department"];
			string strImagesPath = Request.QueryString["ImagesPath"];
			int iUpperDepartmentExpandLevel = Int32.Parse(Request.QueryString["UpperDepartmentExpandLevel"]);
			int iLowerDepartmentExpandLevel = Int32.Parse(Request.QueryString["LowerDepartmentExpandLevel"]);
			bool bShowParallelDepartment = Boolean.Parse(Request.QueryString["ShowParallelDepartment"]);
			bool bCurrentDepartmentAsRoot = Boolean.Parse(Request.QueryString["CurrentDepartmentAsRoot"]);
			if(bCurrentDepartmentAsRoot) strDeptID = this.AFGetDepartmentID();
			bool bOnlyShowRegularDepartment = Boolean.Parse(Request.QueryString["OnlyShowRegularDepartment"]);
			string strImageName;
			CommonDAL dal = new CommonDAL();
			string strSQL = "SELECT DEP_ID,DEP_NAME,DEP_TYPE,UPPER_DEP_ID,DEP_CD FROM AF_DEP_INFO WHERE (UPPER_DEP_ID<>DEP_ID or UPPER_DEP_ID is null)";
			//判別是否只顯示正式部門
			//限制條件
			if(bOnlyShowRegularDepartment) strSQL += " AND DEP_TYPE='Regular'";
			else strSQL += " AND (DEP_TYPE='Regular' or DEP_TYPE='Project')";
			//排序
			strSQL += " ORDER BY SEQUENCE_NUM,DEP_ID";

			DataTable dtDept = dal.GetData("AF_DEP_INFO", strSQL, strSQL);
			
			Microsoft.Web.UI.WebControls.TreeNode[] nodeDept = new Microsoft.Web.UI.WebControls.TreeNode[dtDept.Rows.Count];
			Hashtable htDept = new Hashtable();
			Hashtable htParentDept = new Hashtable();

			for(int i = 0; i < nodeDept.Length; i++)
			{
				nodeDept[i] = new Microsoft.Web.UI.WebControls.TreeNode();
				nodeDept[i].ID = dtDept.Rows[i]["DEP_ID"].ToString();
				nodeDept[i].Text = dtDept.Rows[i]["DEP_CD"].ToString() + "-" + dtDept.Rows[i]["DEP_NAME"].ToString();
				nodeDept[i].NodeData = dtDept.Rows[i]["UPPER_DEP_ID"].ToString();
				if(dtDept.Rows[i]["DEP_TYPE"].ToString() == "Regular")
				{
					strImageName = nodeDept[i].NodeData == "" ? "ball_glass_blueS.gif" : "square_blueS.gif";
					nodeDept[i].ImageUrl = strImagesPath + strImageName;
				}
				else
				{
					strImageName = nodeDept[i].NodeData == "" ? "ball_glass_redS.gif" : "square_redS.gif";
					nodeDept[i].ImageUrl = strImagesPath + strImageName;
				}

				htDept[nodeDept[i].ID.ToUpper()] = nodeDept[i];

				//如果有上層部門,加入其上層部門所屬的Hashtable
				if(nodeDept[i].NodeData != "" && nodeDept[i].NodeData != null)
				{
					if(htParentDept[nodeDept[i].NodeData.ToUpper()] == null)
						htParentDept[nodeDept[i].NodeData.ToUpper()] = new ArrayList();
					
					((ArrayList)htParentDept[nodeDept[i].NodeData.ToUpper()]).Add(nodeDept[i]);
				}
				else
				{
					TreeView1.Nodes[0].Nodes.Add(nodeDept[i]);
				}
			}

			for(int i = 0; i < nodeDept.Length; i++)
			{
				if(htParentDept.ContainsKey(nodeDept[i].ID.ToUpper()))
				{
					foreach(Microsoft.Web.UI.WebControls.TreeNode tn in (ArrayList)htParentDept[nodeDept[i].ID.ToUpper()])
						nodeDept[i].Nodes.Add(tn);
				}
			}
			
			//有自行指定根節點且此節點確實存在
			if(strDeptID != "" && strDeptID != null && htDept[strDeptID.ToUpper()] != null)
			{
				Microsoft.Web.UI.WebControls.TreeNode theNode = (Microsoft.Web.UI.WebControls.TreeNode)htDept[strDeptID.ToUpper()];
				//先取得平行部門加入陣列中供後續使用
				Microsoft.Web.UI.WebControls.TreeNodeCollection tnColl = theNode.GetSiblingNodeCollection();
				Microsoft.Web.UI.WebControls.TreeNode tempNode;
				ArrayList arParallelNodes = new ArrayList();
				for(int i = 0; i < tnColl.Count; i++)
				{
					if(tnColl[i] != theNode)
					{
						tempNode = new Microsoft.Web.UI.WebControls.TreeNode();
						tempNode.ID = tnColl[i].ID;
						tempNode.Text = tnColl[i].Text;
						tempNode.NodeData = tnColl[i].NodeData;
						tempNode.ImageUrl = tnColl[i].ImageUrl;
						arParallelNodes.Add(tempNode);
					}
				}
				//從原先集合移除,這樣才能附加到其他集合
				theNode.Remove();
				
				//原來指定的根節點ID
				string rootID = strDeptID;
				string tempID;
				ArrayList arParentNodes = new ArrayList();
				//取得延展後的ID跟Nodes
				for(int i = iUpperDepartmentExpandLevel; i > 0; i--)
				{
					tempID = ((Microsoft.Web.UI.WebControls.TreeNode)htDept[rootID.ToUpper()]).NodeData;
					if(tempID != "" && tempID != null)
					{
						arParentNodes.Insert(0, htDept[tempID.ToUpper()]);
						rootID = tempID;
					}
				}
				
				Microsoft.Web.UI.WebControls.TreeNode parentNode;
				//重新建立節點關係
				//將樹清空
				TreeView1.Nodes[0].Nodes.Clear();
				parentNode = TreeView1.Nodes[0];
				//1.附加往上展延的節點
				foreach(Microsoft.Web.UI.WebControls.TreeNode tn in arParentNodes)
				{
					tempNode = new Microsoft.Web.UI.WebControls.TreeNode();
					tempNode.ID = tn.ID;
					tempNode.Text = tn.Text;
					tempNode.NodeData = tn.NodeData;
					tempNode.ImageUrl = tn.ImageUrl;
					parentNode.Nodes.Add(tempNode);
					parentNode = tempNode;
				}
				
				//2.附加原來指定的節點
				parentNode.Nodes.Add(theNode);
				//處理往下展延的節點
				ExpandLowerDepartment(theNode, iLowerDepartmentExpandLevel);

				//3.附加平行部門節點
				if(bShowParallelDepartment)
				{
					foreach(Microsoft.Web.UI.WebControls.TreeNode tn in arParallelNodes)
					{
						parentNode.Nodes.Add(tn);
					}
				}
			}
		}

		private void ExpandLowerDepartment(Microsoft.Web.UI.WebControls.TreeNode baseNode, int level)
		{
			if(level == 0)
			{
				baseNode.Nodes.Clear();
				return;
			}
			
			foreach(Microsoft.Web.UI.WebControls.TreeNode child in baseNode.Nodes)
			{
				ExpandLowerDepartment(child, level - 1);
			}
		}

		#region Web Form 設計工具產生的程式碼
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: 此為 ASP.NET Web Form 設計工具所需的呼叫。
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// 此為設計工具支援所必須的方法 - 請勿使用程式碼編輯器修改
		/// 這個方法的內容。
		/// </summary>
		private void InitializeComponent()
		{    
			this.TreeView1.SelectedIndexChange += new Microsoft.Web.UI.WebControls.SelectEventHandler(this.TreeView1_SelectedIndexChange);
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			this.btnMoveSelectedItem1.Click += new System.EventHandler(this.btnMoveSelectedItem1_Click);
			this.btnMoveSelectedItem2.Click += new System.EventHandler(this.btnMoveSelectedItem2_Click);
			this.btnMoveAllItem1.Click += new System.EventHandler(this.btnMoveAllItem1_Click);
			this.btnMoveAllItem2.Click += new System.EventHandler(this.btnMoveAllItem2_Click);
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			this.Load += new System.EventHandler(this.Page_Load);

		}
		#endregion

		private void TreeView1_SelectedIndexChange(object sender, Microsoft.Web.UI.WebControls.TreeViewSelectEventArgs e)
		{
			lstAllMembers.Items.Clear();
			ListItem item;
			string strText;
			string strValue;
			
			string strDeptID = TreeView1.GetNodeFromIndex(e.NewNode).ID;
			string strDeptText = TreeView1.GetNodeFromIndex(e.NewNode).Text;
			string strSql = "SELECT DEPU.USER_NAME, REGU.FULL_NAME, DINFO.DEP_MANAGER_NAME";
			strSql += " FROM AF_DEP_USER DEPU INNER JOIN";
            strSql += " WF_REG_USERS REGU ON"; 
            strSql += " DEPU.USER_NAME = REGU.USER_NAME LEFT OUTER JOIN";
            strSql += " AF_USER_INFO UINFO ON DEPU.USER_NAME = UINFO.USER_NAME LEFT OUTER JOIN";
			strSql += " AF_DEP_INFO DINFO ON DEPU.DEP_ID = DINFO.DEP_ID";
			strSql += " WHERE (DEPU.DEP_ID = '" + strDeptID + "')";
			strSql += " AND (UINFO.END_DATE IS NULL OR";
            strSql += " UINFO.END_DATE = '1900/1/1' OR";
			strSql += " UINFO.END_DATE > GETDATE())";
			
			string strOra = "SELECT DEPU.USER_NAME, REGU.FULL_NAME, DINFO.DEP_MANAGER_NAME";
			strOra += " FROM AF_DEP_USER DEPU, WF_REG_USERS REGU, AF_USER_INFO UINFO, AF_DEP_INFO DINFO";
			strOra += " WHERE DEPU.USER_NAME = REGU.USER_NAME";
			strOra += " AND DEPU.USER_NAME = UINFO.USER_NAME(+)";
			strOra += " AND DEPU.DEP_ID = DINFO.DEP_ID(+)";
			strOra += " AND DEPU.DEP_ID = '" + strDeptID + "'";
			strOra += " AND (UINFO.END_DATE IS NULL OR";
			strOra += " UINFO.END_DATE = to_date('1900/1/1','yyyy/mm/dd') OR";
			strOra += " UINFO.END_DATE > sysdate)";
			CommonDAL dal = new CommonDAL();
			DataTable dtUsers = dal.GetData("USERS", strSql, strOra);
			//將部門加在第一項
			item = new ListItem(strDeptText, strDeptID);
			lstAllMembers.Items.Add(item);
			bool bOnlyShowManager = Boolean.Parse(Request.QueryString["OnlyShowManager"]);
			//加使用者
			for(int i = 0; i < dtUsers.Rows.Count; i++)
			{
				if((!bOnlyShowManager) || (bOnlyShowManager && dtUsers.Rows[i]["USER_NAME"].ToString().ToUpper() == dtUsers.Rows[i]["DEP_MANAGER_NAME"].ToString().ToUpper()))
				{
					//strText = strDeptText + strDelimiter + dtUsers.Rows[i]["USER_NAME"].ToString() + "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")";
                    strText = strDeptText + strDelimiter  + "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")";
					strValue = strDeptID + strDelimiter + dtUsers.Rows[i]["USER_NAME"].ToString() + "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")";
					item = new ListItem(strText, strValue);
					lstAllMembers.Items.Add(item);
				}
			}
		}

		private void btnMoveSelectedItem1_Click(object sender, System.EventArgs e)
		{
			if(IsAllowedMoveItem("btnMoveSelectedItem1"))
			{
				ListBox_Move(lstAllMembers, lstSelectedMembers);
			}
			else
			{
				string strScript = "<script language=\"JavaScript\"> \n";
				strScript += "<!-- \n";
				strScript += "alert('SelectionMode is Single'); \n";
				strScript += "--> \n";
				strScript += "</script>";
				Page.RegisterStartupScript("selectionMode", strScript);
			}
		}

		private void btnMoveSelectedItem2_Click(object sender, System.EventArgs e)
		{
			ListBox_Move(lstSelectedMembers, lstAllMembers);
		}

		private void btnMoveAllItem1_Click(object sender, System.EventArgs e)
		{
			if(IsAllowedMoveItem("btnMoveAllItem1"))
			{
				ListBox_MoveAll(lstAllMembers, lstSelectedMembers);
			}
			else
			{
				string strScript = "<script language=\"JavaScript\"> \n";
				strScript += "<!-- \n";
				strScript += "alert('SelectionMode is Single'); \n";
				strScript += "--> \n";
				strScript += "</script>";
				Page.RegisterStartupScript("selectionMode", strScript);
			}
		}

		private void btnMoveAllItem2_Click(object sender, System.EventArgs e)
		{
			ListBox_MoveAll(lstSelectedMembers, lstAllMembers);
		}

		private bool IsAllowedMoveItem(string eventTarget)
		{
			bool result = true;
			string strSelectionMode = Request.QueryString["SelectionMode"];
			int iSelectedCount = 0;

			if(strSelectionMode == "Single")
			{
				if(lstSelectedMembers.Items.Count > 0)
				{
					result = false;
				}
				else
				{
					if(eventTarget == "btnMoveAllItem1")
					{
						iSelectedCount = lstAllMembers.Items.Count;
					}
					else
					{
						for(int i = 0; i < lstAllMembers.Items.Count; i++)
						{
							if(lstAllMembers.Items[i].Selected)
								iSelectedCount++;
						}
					}
					if(iSelectedCount > 1)
						result = false;
					else
						result = true;
				}
			}
			return result;
		}
	
		private void ListBox_Move(ListBox source, ListBox target)
		{
			for(int i = 0; i < source.Items.Count; i++)
			{
				if(source.Items[i].Selected)
				{   
					ListItem item = new ListItem(source.Items[i].Text, source.Items[i].Value);
					if(target.Items.FindByValue(item.Value) == null)
					{
						target.Items.Add(item);
					}
				}
			}
			
			for(int i = source.Items.Count - 1; i >= 0; i--)
			{
				if(source.Items[i].Selected)
				{
					source.Items.Remove(source.Items[i]);
				}
			}
			btnOK.Enabled = (lstSelectedMembers.Items.Count != 0 ? true : false);
		}

		private void ListBox_MoveAll(ListBox source, ListBox target)
		{
			for(int i = 0; i < source.Items.Count; i++)
			{
				ListItem item = new ListItem(source.Items[i].Text, source.Items[i].Value);
				if(target.Items.FindByValue(item.Value) == null)
				{
					target.Items.Add(item);
				}
			}
			source.Items.Clear();
			btnOK.Enabled = (lstSelectedMembers.Items.Count != 0 ? true : false);
		}
		
		private void btnOK_Click(object sender, System.EventArgs e)
		{	
			string strReturnType = Request.QueryString["ReturnType"];
			string strBindingNameForDepartment = Request.QueryString["BindingNameForDepartment"];
			string strBindingNameForUserName = Request.QueryString["BindingNameForUserName"];
			string strWorkObjectID = Request.QueryString["WORK_OBJECT_ID"];
			string strControlToBind = Request.QueryString["ControlToBind"];
			
			string strSelectedValue;
			string strDepartmentList = "";
			string strUserNameList = "";
			string strReturnList = "";


			for(int i = 0; i < lstSelectedMembers.Items.Count; i++)
			{
				strSelectedValue = lstSelectedMembers.Items[i].Value;
				strDepartmentList += GetInfo(strSelectedValue, "Department") + ";";
				strUserNameList += GetInfo(strSelectedValue, "UserName") + ";";
				switch(strReturnType)
				{
					case "DEPARTMENT_USERNAME":
						strReturnList += GetInfo(strSelectedValue, "Department") + "_" + GetInfo(strSelectedValue, "UserName") + ";";
						break;
					case "DEPARTMENT":
						strReturnList += GetInfo(strSelectedValue, "Department") + ";";
						break;
					case "FULLNAME":
						strReturnList += GetInfo(strSelectedValue, "FullName") + ";";
						break;
					case "FULLNAME_USERNAME":
						strReturnList += GetInfo(strSelectedValue, "FullName") + "_" + GetInfo(strSelectedValue, "UserName") + ";";
						break;
					case "USERNAME":
						strReturnList += GetInfo(strSelectedValue, "UserName") + ";";
						break;
				}
			}
			
			if(strDepartmentList != "") strDepartmentList = strDepartmentList.Substring(0, strDepartmentList.Length - 1);
			if(strUserNameList != "") strUserNameList = strUserNameList.Substring(0, strUserNameList.Length - 1);
			if(strReturnList != "") strReturnList = strReturnList.Substring(0, strReturnList.Length - 1);

			if(strBindingNameForDepartment != "") 
			{
				Session[strBindingNameForDepartment] = strDepartmentList;
				if(strWorkObjectID != "")
					this.GetAPI().SetCustomAttr(strWorkObjectID, strBindingNameForDepartment, strDepartmentList);
			}
			
			if(strBindingNameForUserName != "")
			{
				Session[strBindingNameForUserName] = strUserNameList;
				if(strWorkObjectID != "")
					this.GetAPI().SetCustomAttr(strWorkObjectID, strBindingNameForUserName, strUserNameList);
			}
			
			Session["SelectedButton"] = "OK";
			
			string strScript = "<script language=\"JavaScript\"> \n";
			strScript += "<!-- \n";

			if(strControlToBind != "" && strReturnList != "")
			{
				strScript += "if(typeof(dialogArguments)==\"object\") \n";
				strScript += "	dialogArguments.window.document.getElementById('" + strControlToBind + "').value='" + strReturnList.Replace("\\", "\\\\") + "'; \n";
				strScript += "else \n";
				strScript += "	window.opener.window.document.getElementById('" + strControlToBind + "').value='" + strReturnList.Replace("\\", "\\\\") + "'; \n";
			}

			strScript += "window.close(); \n";
			strScript += "--> \n";
			strScript += "</script>";
			Page.RegisterStartupScript("return", strScript);
		}

		private void btnCancel_Click(object sender, System.EventArgs e)
		{
			string BindingNameForDepartment = Request.QueryString["BindingNameForDepartment"];
			string BindingNameForUserName = Request.QueryString["BindingNameForUserName"];
			string strWorkObjectID = Request.QueryString["WORK_OBJECT_ID"];

			if(BindingNameForDepartment != "" && Session[BindingNameForDepartment] == null) 
			{
				Session[BindingNameForDepartment] = "";
				if(strWorkObjectID != "")
				{
					this.GetAPI().SetCustomAttr(strWorkObjectID, BindingNameForDepartment, "");
				}
			}
			
			if(BindingNameForUserName != "" && Session[BindingNameForUserName] == null)
			{
				Session[BindingNameForUserName] = "";
				if(strWorkObjectID != "")
					this.GetAPI().SetCustomAttr(strWorkObjectID, BindingNameForUserName, "");
			}
			
			Session["SelectedButton"] = "Cancel";
			
			string strScript = "<script language=\"JavaScript\"> \n";
			strScript += "<!-- \n";
			strScript += "window.close(); \n";
			strScript += "--> \n";
			strScript += "</script>";
			Page.RegisterStartupScript("return", strScript);
		}

		private string GetInfo(string infoString, string infoType)
		{
			string strDepartment;
			string strUserName;
			string strFullName;
			string result;
			int iDelimiterStart = infoString.IndexOf(strDelimiter);
			int iDelimiterEnd = iDelimiterStart + strDelimiter.Length - 1;
			int iFullNameStart = infoString.LastIndexOf("(");
			int iFullNameEnd = infoString.LastIndexOf(")");
			
			if(iDelimiterStart == -1)
			{
				strDepartment = infoString;
				strUserName = "";
				strFullName = "";
			}
			else
			{
				strDepartment = infoString.Substring(0, iDelimiterStart);
				strUserName = infoString.Substring(iDelimiterEnd + 1, iFullNameStart - iDelimiterEnd - 1);
				strFullName = infoString.Substring(iFullNameStart + 1, iFullNameEnd - iFullNameStart - 1);
			}
	
			switch(infoType)
			{
				case "Department":
					result = strDepartment;
					break;
				case "UserName":
					result = strUserName;
					break;
				case "FullName":
					result = strFullName;
					break;
				default:
					result = "";
					break;
			}

			return result;
		}
		
		private void btnSearch_Click(object sender, System.EventArgs e)
		{
            ListItem item;
            string strText;
            string strValue;

            lstAllMembers.Items.Clear();
			
			string strWhere = "";
            string strWhere2 = "";
			
			if(txtUserID.Text != "")
				strWhere += " AND REGU.USER_NAME LIKE '%" + txtUserID.Text + "%'";
			
			if(txtFullName.Text != "")
				strWhere += " AND REGU.FULL_NAME LIKE '%" + txtFullName.Text + "%'";

			if(txtEmail.Text != "")
				strWhere += " AND REGU.EMAIL_ADDRESS LIKE '%" + txtEmail.Text + "%'";
            //是否要專案部門
            bool bOnlyShowRegularDepartment = Boolean.Parse(Request.QueryString["OnlyShowRegularDepartment"]);
            if (bOnlyShowRegularDepartment)
                strWhere2 = " AND DEPINFO.DEP_TYPE='Regular'";

			string strSql = "SELECT DEPU.DEP_ID, DEPU.USER_NAME, REGU.FULL_NAME";
            strSql += " FROM AF_DEP_USER DEPU INNER JOIN AF_DEP_INFO DEPINFO ON DEPU.DEP_ID = DEPINFO.DEP_ID INNER JOIN";
			strSql += " WF_REG_USERS REGU ON"; 
			strSql += " DEPU.USER_NAME = REGU.USER_NAME LEFT OUTER JOIN";
			strSql += " AF_USER_INFO UINFO ON DEPU.USER_NAME = UINFO.USER_NAME";
			strSql += " WHERE (UINFO.END_DATE IS NULL OR";
			strSql += " UINFO.END_DATE = '1900/1/1' OR";
            strSql += " UINFO.END_DATE > GETDATE())" + strWhere + strWhere2;
			
			string strOra = "SELECT DEPU.DEP_ID, DEPU.USER_NAME, REGU.FULL_NAME";
			strOra += " FROM AF_DEP_USER DEPU, WF_REG_USERS REGU, AF_USER_INFO UINFO";
			strOra += " WHERE DEPU.USER_NAME = REGU.USER_NAME";
			strOra += " AND DEPU.USER_NAME = UINFO.USER_NAME(+)";
			strOra += " AND (UINFO.END_DATE IS NULL OR";
			strOra += " UINFO.END_DATE = to_date('1900/1/1','yyyy/mm/dd') OR";
            strOra += " UINFO.END_DATE > sysdate)" + strWhere ;

			CommonDAL dal = new CommonDAL();
			DataTable dtUsers = dal.GetData("USERS", strSql, strOra);
			for(int i = 0; i < dtUsers.Rows.Count; i++)
			{
				//lstAllMembers.Items.Add(dtUsers.Rows[i]["DEP_ID"].ToString() + strDelimiter + dtUsers.Rows[i]["USER_NAME"].ToString() + "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")");
                //lstAllMembers.Items.Add(dtUsers.Rows[i]["DEP_ID"].ToString() + strDelimiter + "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")");

                strText = dtUsers.Rows[i]["DEP_ID"].ToString() + strDelimiter +  "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")";
                strValue = dtUsers.Rows[i]["DEP_ID"].ToString() + strDelimiter + dtUsers.Rows[i]["USER_NAME"].ToString() + "(" + dtUsers.Rows[i]["FULL_NAME"].ToString() + ")";
                item = new ListItem(strText, strValue);
                lstAllMembers.Items.Add(item);
            }
			lblSearchResult.Text = dtUsers.Rows.Count.ToString();
		}
	}
}
