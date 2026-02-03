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
//CustRef
using Ares.Workflow.WebControls;
using Ares.Workflow.Base;
using Ares.Common.DB;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using Ascentn.Workflow.Base;

public partial class VN_AC001_VN_Overtime_Import_GMFORM : AFWorkSheetPage
{
    string MSConnStr = ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString;
    public SqlConnection MSconn;
    public SqlDataReader MSReader;
    public SqlCommand MScommand;
    //ListProcess項目
    public void ListProcessInst(string PID, DataTable MyTable)
    {
        StringBuilder str = new StringBuilder("WF_PROC_INSTS.DEF_NAME='" + PID + "'");
        //str.Append(" and WF_PROC_INSTS.STATUS='" + FlowStatus + "'");
        //if (AssignStartDate != "")
        //{
        //    str.Append(" and WF_PROC_INSTS.STARTED_DATE > CONVERT(datetime)");
        //}
        //if (AssignEndDate != "")
        //{
        //    str.Append(" and WF_PROC_INSTS.STARTED_DATE <  CONVERT(datetime )+1");
        //}
        WFBaseProcessInstance[] pis = this.GetAPI().QueryProcInstsEx(str.ToString());
        if (pis == null) pis = new WFBaseProcessInstance[0];
        foreach (WFBaseProcessInstance pi in pis)
        {
            //取得CustAttrs
            String xml = this.GetAPI().GetCustomAttrs(pi.WorkObjectID);
            WFCustomAttributes attrs = new WFCustomAttributes();
            attrs.AttrXml = xml;

            object[] GVColumn = new object[MyTable.Columns.Count];
            GVColumn[0] = pi.ProcInstID;
            for (int i = 1; i < MyTable.Columns.Count; i++)
            {
                GVColumn[i] = attrs.Attr(MyTable.Columns[i].ColumnName);
            }

            //寫入Data table
            //table.Rows.Add(new object[] { wi.ProcInstID, attrs.Attr("Form_No"), attrs.Attr("ApplyName"), attrs.Attr("StartDate"), attrs.Attr("EndDate"), AssignUser.FullName, ActivityName, Status });
            MyTable.Rows.Add(GVColumn);
            GVColumn = null;
            attrs = null;
        }

    }

    //異動GMFORM上的Table
    public DataTable ModifyGMFORMTable(string PID, DataTable table)
    {
        DataTable ResultTable = new DataTable();
        // 建立MataData
        // Set the ID column as the primary key column.
        DataColumn idColumn = ResultTable.Columns.Add("PIID", typeof(string));
        ResultTable.PrimaryKey = new DataColumn[] { idColumn };
        ResultTable.Columns.Add("Form_No", typeof(string));
        ResultTable.Columns.Add("ApplyDate", typeof(DateTime));

        //取得資料
        ListProcessInst(PID, table);

        //設定欄位名稱
        string Astr = "";
        for (int i = 0; i < table.Columns.Count; i++)
        {
            Astr = Astr + "[" + table.Columns[i].ColumnName.ToUpper() + "],";
        }
        Astr = "(" + Astr.Substring(0, Astr.Length - 1) + ",[STATUS])";
        //寫入        
        for (int i = 0; i < table.Rows.Count; i++)
        {
            //編輯SQL語法
            string Bstr = "";
            for (int j = 0; j < table.Columns.Count; j++)
            {
                if (table.Columns[j].DataType.ToString() == "System.String")
                {
                    Bstr = Bstr + "'" + table.Rows[i][j].ToString() + "',";
                }
                else if (table.Columns[j].DataType.ToString() == "System.Int32")
                {
                    if (table.Rows[i][j].ToString() == "")
                    {
                        Bstr = Bstr + "null,";
                    }
                    else
                    {
                        Bstr = Bstr + table.Rows[i][j].ToString() + ",";
                    }
                }
                else if (table.Columns[j].DataType.ToString() == "System.DateTime")
                {
                    if (table.Rows[i][j].ToString() == "")
                    {
                        Bstr = Bstr + "null,";
                    }
                    else
                    {
                        DateTime _DateTime = Convert.ToDateTime(table.Rows[i][j].ToString());
                        Bstr = Bstr + "convert(datetime,'" + _DateTime.ToString("yyyy/MM/dd HH:mm:ss") + "'),";
                    }
                }
            }
            //string MySTATUS = "A";
            //if (FlowStatus == "Completed") MySTATUS = "E";
            //if (FlowStatus == "Cancelled") MySTATUS = "C";

            //Bstr = "(" + Bstr.Substring(0, Bstr.Length - 1) + ",'" + MySTATUS + "')";
            string SQLstr = "insert into " + PID + " " + Astr + " values " + Bstr;
            //寫入DB
            MSconn = new SqlConnection(MSConnStr);
            MSconn.Open();
            string SQLgmform = "select * from " + PID + " ";
            MScommand = new SqlCommand(SQLgmform, MSconn);
            MSReader = MScommand.ExecuteReader();
            if (chkDeleteOLD.Checked == true)
            {
                object[] GVColumn = new object[3];
                GVColumn[0] = table.Rows[i]["PIID"].ToString();
                GVColumn[1] = table.Rows[i]["Form_No"].ToString();
                GVColumn[2] = table.Rows[i]["ApplyDate"].ToString();
                ResultTable.Rows.Add(GVColumn);
                
                MSReader.Close();
                MScommand.CommandText = "update " + PID + " set ADTYPE = 'hide' where overtimetype in ('周末加班','特別加班') "; ;
                MScommand.ExecuteNonQuery();

                
            }
            else
            {
               
                object[] GVColumn = new object[3];
                GVColumn[0] = table.Rows[i]["PIID"].ToString();
                GVColumn[1] = table.Rows[i]["Form_No"].ToString();
                GVColumn[2] = table.Rows[i]["ApplyDate"].ToString();
                ResultTable.Rows.Add(GVColumn);

                MSReader.Close();
                MScommand.CommandText = "update " + PID + " set ADTYPE = null where overtimetype in ('周末加班','特別加班') "; ;
                MScommand.ExecuteNonQuery();
            }

            if (MSReader != null)
            {
                MSReader.Close();
            }
            if (MSconn.State == ConnectionState.Open)
            {
                MSconn.Close();
                MSconn = null;
            }
        }
        return ResultTable;
    }

    //搜尋GMFORM上的Table
    public DataTable SearchGMFORMTable(string PID, DataTable table)
    {
        DataTable ResultTable = new DataTable();
        // 建立MataData
        // Set the ID column as the primary key column.
        DataColumn idColumn = ResultTable.Columns.Add("PIID", typeof(string));
        ResultTable.PrimaryKey = new DataColumn[] { idColumn };
        ResultTable.Columns.Add("Form_No", typeof(string));
        ResultTable.Columns.Add("ApplyDate", typeof(DateTime));

        //取得資料
        ListProcessInst(PID, table);

        //設定欄位名稱
        string Astr = "";
        for (int i = 0; i < table.Columns.Count; i++)
        {
            Astr = Astr + "[" + table.Columns[i].ColumnName.ToUpper() + "],";
        }
        Astr = "(" + Astr.Substring(0, Astr.Length - 1) + ",[STATUS])";
        //寫入        
        for (int i = 0; i < table.Rows.Count; i++)
        {
            //編輯SQL語法
            string Bstr = "";
            for (int j = 0; j < table.Columns.Count; j++)
            {
                if (table.Columns[j].DataType.ToString() == "System.String")
                {
                    Bstr = Bstr + "'" + table.Rows[i][j].ToString() + "',";
                }
                else if (table.Columns[j].DataType.ToString() == "System.Int32")
                {
                    if (table.Rows[i][j].ToString() == "")
                    {
                        Bstr = Bstr + "null,";
                    }
                    else
                    {
                        Bstr = Bstr + table.Rows[i][j].ToString() + ",";
                    }
                }
                else if (table.Columns[j].DataType.ToString() == "System.DateTime")
                {
                    if (table.Rows[i][j].ToString() == "")
                    {
                        Bstr = Bstr + "null,";
                    }
                    else
                    {
                        DateTime _DateTime = Convert.ToDateTime(table.Rows[i][j].ToString());
                        Bstr = Bstr + "convert(datetime,'" + _DateTime.ToString("yyyy/MM/dd HH:mm:ss") + "'),";
                    }
                }
            }
            //string MySTATUS = "A";
            //if (FlowStatus == "Completed") MySTATUS = "E";
            //if (FlowStatus == "Cancelled") MySTATUS = "C";

            //Bstr = "(" + Bstr.Substring(0, Bstr.Length - 1) + ",'" + MySTATUS + "')";
            string SQLstr = "insert into " + PID + " " + Astr + " values " + Bstr;

            object[] GVColumn = new object[3];
            GVColumn[0] = table.Rows[i]["PIID"].ToString();
            GVColumn[1] = table.Rows[i]["Form_No"].ToString();
            GVColumn[2] = table.Rows[i]["ApplyDate"].ToString();
            ResultTable.Rows.Add(GVColumn);
        }
        return ResultTable;
    }


    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnSearchGMFLOW_Click(object sender, EventArgs e)
    {
        //DateTime _StartDate = Convert.ToDateTime(bsdBeginDate.Text);
        //DateTime _EndDate = Convert.ToDateTime(bsdEndDate.Text);
        DataSet ResultDataSet = new DataSet();
        DataTable table = new DataTable();
        // 建立MataData
        // Set the ID column as the primary key column.
        DataColumn idColumn = table.Columns.Add("PIID", typeof(string));
        table.PrimaryKey = new DataColumn[] { idColumn };
        //CustAttribs
        table.Columns.Add("Form_No", typeof(string));
        table.Columns.Add("Initiator", typeof(string));
        table.Columns.Add("InitiatorName", typeof(string));
        table.Columns.Add("ApplyDate", typeof(DateTime));
        table.Columns.Add("MWIApplicantDept", typeof(string));
        table.Columns.Add("ApplyDeptName", typeof(string));
        table.Columns.Add("ApplyName", typeof(string));
        table.Columns.Add("MWIApplicant", typeof(string));

        table.Columns.Add("Org", typeof(string));
        table.Columns.Add("OVERTIMETYPE", typeof(string));
        
       

        DataTable Result = SearchGMFORMTable("VN_AC001", table);

        //DataBind
        ResultDataSet.Tables.Add(Result);
        gvFlow.DataSource = ResultDataSet;
        gvFlow.DataBind();
    }
    protected void btnUpdateGMFLOW_Click(object sender, EventArgs e)
    {
        //DateTime _StartDate = Convert.ToDateTime(bsdBeginDate.Text);
        //DateTime _EndDate = Convert.ToDateTime(bsdEndDate.Text);
        DataSet ResultDataSet = new DataSet();
        DataTable table = new DataTable();
        // 建立MataData
        // Set the ID column as the primary key column.
        DataColumn idColumn = table.Columns.Add("PIID", typeof(string));
        table.PrimaryKey = new DataColumn[] { idColumn };
        //CustAttribs
        table.Columns.Add("Form_No", typeof(string));
        table.Columns.Add("Initiator", typeof(string));
        table.Columns.Add("InitiatorName", typeof(string));
        table.Columns.Add("ApplyDate", typeof(DateTime));
        table.Columns.Add("MWIApplicantDept", typeof(string));
        table.Columns.Add("ApplyDeptName", typeof(string));
        table.Columns.Add("ApplyName", typeof(string));
        table.Columns.Add("MWIApplicant", typeof(string));

        table.Columns.Add("Org", typeof(string));
        table.Columns.Add("OVERTIMETYPE", typeof(string));
        
       

        DataTable Result = ModifyGMFORMTable("VN_AC001", table);

        //DataBind
        ResultDataSet.Tables.Add(Result);
        gvFlow.DataSource = ResultDataSet;
        gvFlow.DataBind();
    }
}