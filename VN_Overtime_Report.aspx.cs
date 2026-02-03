using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Ares.Workflow.WebControls;
using Ares.Workflow.Base;
using Ares.Common.DB;
using System.Text;
using System.IO;
using System.Data.SqlClient;

public partial class VN_AC001_VN_Overtime_Report : AFWorkSheetPage
{
	string SiteID;
    protected void Page_Load(object sender, EventArgs e)
    {
        //無刷新
        Page.MaintainScrollPositionOnPostBack = true;

        if (!IsPostBack)
        {
            SiteID = Server.UrlDecode(Request.Cookies["ARESFLOW_DEPT"].Values["CORP_NAME"]).Trim();
            if (SiteID == "4413")
            {
                labOrg.Text = "正鵬";
            }
            else if (SiteID == "1009")
            {
                labOrg.Text = "越南";
            }
            txtApplyName.Text = Server.UrlDecode(Request.Cookies["ARESFLOW_USER"].Values["FULLNAME"]);
            string dept = this.AFGetDepartmentID();
            if (dept == "V010003030")
            {
                lbtnMTIndex.Visible = true;
            }
            else
            {
                lbtnMTIndex.Visible = false;
            }
            //控件取值
            bsdBeginDate.Text = System.DateTime.Today.ToString("yyyy/MM/01");
            bsdEndDate.Text = System.DateTime.Today.ToString("yyyy/MM/dd");
            ////日期取值   
        }
    }
    //按下搜尋
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        
        Search();
    }

    public void Search()
    {
        string StrSql = "SELECT * FROM [VN_AC001] where ADTYPE is null and convert(varchar(10),APPLYDATE,111) BETWEEN convert(datetime,'" + bsdBeginDate.Text + "') AND convert(datetime,'" + bsdEndDate.Text + "') ";
        
		SiteID = Server.UrlDecode(Request.Cookies["ARESFLOW_DEPT"].Values["CORP_NAME"]).Trim();
		if (SiteID != "A001")
		{
			StrSql += " and ORG='" + labOrg.Text + "'";
		}

        if (txtForm_No.Text != "")
        { StrSql += " AND FORM_NO LIKE '%" + txtForm_No.Text.Trim() + "%'"; }
        //申請者
        if (txtApplyName.Text != "")
        { StrSql += " AND APPLYNAME LIKE '%" + txtApplyName.Text.Trim() + "%'"; }
        if (rdoFAType.SelectedValue != "")
        { StrSql += " AND OVERTIMETYPE='" + rdoFAType.SelectedValue + "'"; }
        //表單狀態
        if (ddlStatus.SelectedValue == "全部")
        { StrSql += " AND [STATUS] in('A','C','E')"; }
        else if (ddlStatus.SelectedValue == "流程中")
        { StrSql += " AND [STATUS] in('A')"; }
        else if (ddlStatus.SelectedValue == "已完成")
        { StrSql += " AND [STATUS] ='E'"; }
        else
        { StrSql += " AND [STATUS] ='C'"; }

        StrSql = StrSql + " ORDER BY [ORG],[FORM_NO]";

		
        SqlDataSource1.SelectCommand = StrSql;
        gvCustReport.DataBind();
    }
    //開窗連結PIID
    protected void gvCustReport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            string script = "";
            script += "<script>";
            script += "window.open('" + System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + e.CommandArgument + "'";
            script += ",'','scrollbars=yes,status=yes,width=1000,height=500','')";
            script += "</script>";
            this.ClientScript.RegisterClientScriptBlock(this.GetType(), "flow", script);
        }
    }
    //避免GridView無資料繫結而發生Exception
    protected void gvCustReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        System.Data.DataRowView drvLINE = (System.Data.DataRowView)e.Row.DataItem;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string Status = Convert.ToString(e.Row.Cells[6].Text);
            if (Status == "A")
            {
                e.Row.Cells[6].Text = "流程中[Running]";
            }
            else if (Status == "E")
            {
                e.Row.Cells[6].Text = "已完成(End)";
            }
            else
            {
                e.Row.Cells[6].Text = "已取消(Cancel)";
            }
        }
    }
    protected void gvCustReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Search();
    }
    protected void gvCustReport_Sorting(object sender, GridViewSortEventArgs e)
    {
        Search();
    }
}