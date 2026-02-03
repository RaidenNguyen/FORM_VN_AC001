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
using Ascentn.Workflow.Base;
using Ascentn.Workflow.WebControls;
using Ares.Workflow.WebControls;
using Ares.Workflow.Base;
using Ares.Common.DB;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Text;
using System.Data.OleDb;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Reflection;
using Microsoft.VisualBasic;



public partial class VN_AC001_VN_Overtime : AFWorkSheetPage
{
    private AFWebUIControl afWebUIControl1;
    private HttpCookie userCookie;
    private HttpCookie deptCookie;
    private DepartInfo di;
    private UserInfo ui;
    private GEMTEK.GMCommonCode GM = new GEMTEK.GMCommonCode();
    private Hashtable htCustAttrs;
    private NameValue[] NvSetCusttrs = new NameValue[30];
    private int SCount = 0; //有多少簽核關卡未簽核
    Label labAct_StartOvertime;
    Label labAct_FinishOvertime;
    Label labEx_StartOvertime;
    Label labEx_FinishOvertime;
    Label labIDName;
    Label labItem;
    Label txtUserID1;
    Label labTotal;
    Label labNote;

    //20230727
    public override void VerifyRenderingInServerForm(Control control)
    {
        //處理'GridView' 的控制項 'GridView' 必須置於有 runat=server 的表單標記之中
    }

    #region CommonCode
    //portal上按鈕的隱藏控制
    private void InitializeComponent()
    {
        this.afWebUIControl1 = new Ares.Workflow.WebControls.AFWebUIControl();
        // 
        // afWebUIControl1
        // 
        this.afWebUIControl1._Page = this;
        this.afWebUIControl1.Enabled = true;
        this.afWebUIControl1.ProcessTemplateName = "VN_AC001";

        //取得Control資料
        this.PreRender += new EventHandler(this.enableControl);
    }
    //取得Control資料
    protected void enableControl(object sender, EventArgs args)
    {
        //PreView時可以看簽核意見
        lbtnFlow.Enabled = true;
        btnSignRecord.Enabled = true;
        gvSignRecord.Enabled = true;
        //表單無建立不可加簽
        if (this.GetWorkObjectID() == null || this.GetWorkObjectID() == "")
        {
            btnReturnCosign.Visible = false;
            btnStep.Visible = false;
            ddlStep.Visible = false;

            btnCosign.Visible = false;
            btnSelEmpCosign.Visible = false;
            txtCosignUser.Visible = false;
           
        }
        //簽核關卡加簽回傳鎖[回覆原處理者]&[回覆加簽者]
        if ((this.GetWorkObjectID() != null && this.GetWorkObjectID() != "") && btnApprove.Visible == true)
        {
            if (ConsignLevel() == 0)
            {
                btnApprove.Visible = true;//簽核
                btnReturnCosign.Visible = false;
            }
            else if (ConsignLevel() == 1)
            {
                btnApprove.Visible = false;//簽核
                btnReturnCosign.Visible = true;
                btnStep.Visible = false;
                ddlStep.Visible = false;
            }
            else
            {
                btnApprove.Visible = false;//簽核
                btnReturnCosign.Visible = true;
                btnStep.Visible = false;
                ddlStep.Visible = false;
                //加簽
                btnCosign.Visible = false;
                btnSelEmpCosign.Visible = false;
                txtCosignUser.Visible = false;
            }
        }
        //開單關卡加簽回傳鎖[回覆原處理者]&[回覆加簽者]
        else if ((this.GetWorkObjectID() != null && this.GetWorkObjectID() != "") && btnCreate.Visible == true)
        {
            if (ConsignLevel() == 0)
            {
                btnCreate.Visible = true;//開單
                btnReturnCosign.Visible = false;
                btnStep.Visible = false;
                ddlStep.Visible = false;

            }
            else if (ConsignLevel() == 1)
            {
                btnCreate.Visible = false;//開單
                btnReturnCosign.Visible = true;
                btnStep.Visible = false;
                ddlStep.Visible = false;
            }
            else
            {
                btnCreate.Visible = false;//開單
                btnReturnCosign.Visible = true;
                btnStep.Visible = false;
                ddlStep.Visible = false;
                //加簽
                btnCosign.Visible = false;
                btnSelEmpCosign.Visible = false;
                txtCosignUser.Visible = false;
            }
        }
    }
    //設定Readonly的欄位
    private void HandleReadOnlyControl()
    {
        txtCosignUser.Attributes.Add("readonly", "readonly");
        txtForm_No.Attributes.Add("readonly", "readonly");
        txtInitiator.Attributes.Add("readonly", "readonly");
        txtInitiatorName.Attributes.Add("readonly", "readonly");
        txtApplyDate.Attributes.Add("readonly", "readonly");
        txtApplyDept.Attributes.Add("readonly", "readonly");
        txtApplyDeptName.Attributes.Add("readonly", "readonly");
        txtApplyName.Attributes.Add("readonly", "readonly");
        txtApply.Attributes.Add("readonly", "readonly");

        txtOrg.Attributes.Add("readonly", "readonly");
    }
    //檢查登入者權限
    private void ValidationLoginUser()
    {
        //Mail防呆程式
        string viewType = Request["viewType"];
        if (viewType != "Preview")
        {
            if (GM.canSign(this.GetWorkItemID(), this.AFGetCurrentUser()) == 0)
            {
                Response.Redirect("VN_AC001.aspx?WID=" + this.GetWorkItemID() + "&viewType=Preview&ManualID=" + this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).Name + "&UserType=U&Disable=true");
            }
        }
        else
        {

        }
    }
    protected void ApplyRowDataBoundLogic()
    {
        foreach (GridViewRow row in gv.Rows)
        {
            if (this.GetWorkItemID() != null && this.GetWorkItemID() != "")
            {
                string UID = this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).Name;
                if (UID == "AgileWork.6")
                {
                    row.Cells[5].Visible = false;
                    row.Cells[6].Visible = false;
                    row.Cells[7].Visible = false;
                }
            }
        }
    }

    
    protected void rdoGetType_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        string SiteID = Server.UrlDecode(Request.Cookies["ARESFLOW_DEPT"].Values["CORP_NAME"]).Trim(); //kiki 2023/07/31
        if (SiteID == "1009")
        {
            if (rdoGetType.SelectedValue == "周末加班")
            {
                Panel1.Visible = true;
                Panel2.Visible = false;
                btnConfirm.Visible = true;
                btnExport.Visible = false;
                Panel6.Visible = false;
                Panel7.Visible = true;
                ApplyRowDataBoundLogic();
            }
            else if (rdoGetType.SelectedValue == "特別加班")
            {
                Panel1.Visible = false;
                Panel2.Visible = true;
                btnExportSpe.Visible = false;
                Panel7.Visible = false;
                Panel6.Visible = true;
            }
            else if (rdoGetType.SelectedValue == "一般加班")
            {
                Panel1.Visible = true;
                Panel2.Visible = false;
                btnExport.Visible = false;
                btnConfirm.Visible = true;
                Panel6.Visible = false;
                Panel7.Visible = true;
            }
        }
    }
    //檔案上傳&顯示
    private void UploadFile(GridView gvFile, AFFileField File_Control)
    {
        try
        {
            userCookie = this.Request.Cookies["ARESFLOW_USER"];
            string name = Server.UrlDecode(userCookie["FULLNAME"]);
            //檔案已上傳
            File_Control.SaveFile("VNAC001" + txtForm_No.Text, name + "[" + this.AFGetCurrentUser() + "]");

            GEMTEK.ProcessUploadFile puf = new GEMTEK.ProcessUploadFile();
            puf.DisplayUploadFile(gvFile, "VNAC001" + txtForm_No.Text, File_Control.ID);
        }
        catch (Exception ex)
        {
            walert(ex.ToString());
        }
    }
    //刪除檔案&顯示
    private void DeleteFile(GridView gvFile, GridViewCommandEventArgs e, AFFileField File_Control)
    {
        try
        {
            GEMTEK.ProcessUploadFile puf = new GEMTEK.ProcessUploadFile();
            puf.DeleteUploadFile(e.CommandName);
            //重新繫結顯示
            puf.DisplayUploadFile(gvFile, "VNAC001" + txtForm_No.Text, File_Control.ID);
        }
        catch (Exception ex)
        {
            walert(ex.ToString());
        }
    }
    //寫入簽核意見
    private void SaveSignData()
    {
        this.txtSign.SaveData(this.GetWorkObjectID(), Server.UrlDecode(Request.Cookies["ARESFLOW_USER"]["FULLNAME"]), "");
    }
    //自行開發 寫入簽核意見
    private void SaveSignDataGM(string mySignType)
    {
        if (this.GetWorkItemID() != null)
        {
            string ActionName;
            try
            {
                ActionName = this.GetWorkItem().DisplayName.ToString();
            }
            catch
            {
                ActionName = "Start";
            }

            string myProvider = Server.UrlDecode(this.Request.Cookies["ARESFLOW_DEPT"]["DEPT_NAME"]) + "/" + Server.UrlDecode(this.Request.Cookies["ARESFLOW_USER"]["TITLE"]) + "-" + Server.UrlDecode(this.Request.Cookies["ARESFLOW_USER"]["FULLNAME"]);
            //存簽核意見
            GM.saveSignData(this.GetWorkObjectID(), myProvider, mySignType, txtSign.Text, ActionName);
            //this.SetCustomAttr("TempSignText", "");
            NvSetCusttrs[3] = new NameValue("TempSignText", "");
        }
    }
    //Set加簽後傳回 flag : 1.加簽 2.不加簽
    private void setConsignBack(int myflag)
    {
        if (myflag == 1)
        {
            NameValue[] nv = new NameValue[2];
            nv[0] = new NameValue("IsAssign", true);
            nv[1] = new NameValue("CosignBackUserID", txtCosignUser.Text);
            this.SetCustomAttrs(nv);
        }
        else
        {
            NameValue[] nv = new NameValue[1];
            nv[0] = new NameValue("IsAssign", false);
            this.SetCustomAttrs(nv);
        }
    }
    //退回指定關卡list
    private void getprevActivity()
    {
        WorkflowService api = (WorkflowService)GetAPI();
        string piID = "";
        try
        {
            piID = this.GetWorkItem().ProcInstID;
        }
        catch (Exception ex)
        {
            walert(ex.ToString());
        }

        if (piID == null || piID.Length == 0) return;
        string aiName = "";
        WFBaseActivityInstance[] ais = api.GetActivityInstsByPIID(piID);
        ddlStep.Items.Clear();
        if (ais == null) return;
        ais = SortByName(ais);

        foreach (WFBaseActivityInstance ai in ais)
        {
            if (ai.Name.IndexOf("AgileWork") >= 0)//|| ai.DisplayName == "START" && ai.DisplayName == "STOP")
            {
                aiName = ai.DisplayName; //+" "+ ai.Name;            
                if (ai.Session > 0 && ai.TokenPos.Value == WFTokenPosType._NONE)
                {
                    ddlStep.Items.Add(new ListItem(ai.DisplayName, ai.ID));
                }
                else if (ai.TokenPos.Value == WFTokenPosType._EXECUTION)
                {
                    //ddlStep.Items.Add(new ListItem(ai.DisplayName + "[Current]", ai.ID));
                }
                else
                {
                    //ddlStep.Items.Add(new ListItem(ai.DisplayName + "[ForWard]", ai.ID));
                }
            }
        }
    }
    private WFBaseActivityInstance[] SortByName(WFBaseActivityInstance[] ais)
    {
        WFBaseActivityInstance mstart = null;
        WFBaseActivityInstance mstop = null;
        SortedList sl = new SortedList();
        string name = "";
        foreach (WFBaseActivityInstance ai in ais)
        {
            if (ai.DisplayName == "START")
            {
                mstart = ai;
            }
            else if (ai.DisplayName == "STOP")
            {
                mstop = ai;
            }
            else
            {
                if (ai.TokenPos.Value == WFTokenPosType._NONE)
                {
                    name = DateTime.Now.ToString() + ai.DisplayName;
                }
                else
                {
                    name = ai.StartedDate + ai.DisplayName;
                }
                while (sl[name] != null)
                {
                    name = ai.DisplayName + DateTime.Now.Ticks.ToString();
                }
                sl[name] = ai;
            }
        }
        ais[0] = mstart;
        ais[ais.Length - 1] = mstop;
        sl.Values.CopyTo(ais, 1);
        return ais;
    }
    //檢查牽核者所在第幾層
    private int ConsignLevel()
    {
        //取得上一層ID
        string ParentWorkItemID = "";
        if (this.GetWorkItem().UserID != this.GetWorkItem().OriginalUserID)
        {
            WFManualWorkItem PreWorkItem2 = this.GetAPI().GetWorkItem(this.GetWorkItem().SourceWorkItemID);
            //代理人    
            if (PreWorkItem2 == null)
            {
                ParentWorkItemID = this.GetWorkItem().SourceWorkItemID;
            }
            //轉派          
            else if (this.GetWorkItem().OriginalUserID == PreWorkItem2.OriginalUserID)
            {
                ParentWorkItemID = PreWorkItem2.SourceWorkItemID;
                //Response.Write("轉派");
            }
            //代理人
            else
            {
                ParentWorkItemID = this.GetWorkItem().SourceWorkItemID;
                //Response.Write("代理人");
            }
        }
        //正常
        else
        {
            ParentWorkItemID = this.GetWorkItem().SourceWorkItemID;
            //Response.Write("正常");
        }
        //上一層WorkItem
        WFManualWorkItem PreWorkItem = this.GetAPI().GetWorkItem(ParentWorkItemID);

        if (PreWorkItem == null) //第層
        {
            return 0;
        }
        else if (PreWorkItem.SourceWorkItemID == "") //第層
        {
            return 1;
        }
        else
        {
            return 2;
        }
    }
    //遞回方式取得同源有多少簽核關卡未簽核
    private void AllNodeRC(string WID)
    {
        if (WID != "")
        {
            string CurrentWID = this.GetWorkItemID();
            //依上一層的WorkItemID取得與簽核關卡同層的關卡WID
            string HWID = "'" + WID + "'";
            System.Collections.Hashtable arr = GM.GetWIDData(HWID, CurrentWID);
            string allWIDData = "";
            string allWIDData1 = "";
            for (int i = 0; i < arr.Count; i++)
            {
                string[] MyWFManualWorkItem = (string[])arr[i];
                //組簽核關卡同層的關卡WID字串
                if (i == 0)
                {
                    allWIDData = allWIDData + "'" + MyWFManualWorkItem[0] + "'";
                }
                else
                {
                    allWIDData = allWIDData + ",'" + MyWFManualWorkItem[0] + "'";
                }
                string COMPLETED_DATE = MyWFManualWorkItem[2];
                string CANCELLED_DATE = MyWFManualWorkItem[1];
                //string UnSignIN = "0";
                if (COMPLETED_DATE == "" && CANCELLED_DATE == "")
                {
                    //UnSignIN = "1";
                    SCount++;
                }
            }
            //依簽核關卡同層的關卡判斷有沒有下一層關卡
            System.Collections.Hashtable arr1 = GM.GetWIDData(allWIDData, CurrentWID);
            for (int j = 0; j < arr1.Count; j++)
            {
                string[] MyWFManualWorkItem1 = (string[])arr1[j];
                //組簽核關卡同層的關卡WID字串
                if (j == 0)
                {
                    allWIDData1 = allWIDData1 + "'" + MyWFManualWorkItem1[0] + "'";
                }
                else
                {
                    allWIDData1 = allWIDData1 + ",'" + MyWFManualWorkItem1[0] + "'";

                }
                string COMPLETED_DATE1 = MyWFManualWorkItem1[2];
                string CANCELLED_DATE1 = MyWFManualWorkItem1[1];
                if (COMPLETED_DATE1 == "" && CANCELLED_DATE1 == "")
                {
                    //UnSignIN = "1";
                    SCount++;
                }
            }
            arr.Clear();
            arr1.Clear();
            arr = null;
            arr1 = null;
        }
    }
    //發單前取得申請者的資料
    private void GetinitiatorInfo()
    {
        //設定Readonly的欄位
        HandleReadOnlyControl();
        //首次開啟表單,尚未開始跑流程,從Cookie中取得發單者資訊
        if ((this.GetWorkObjectID() == null || this.GetWorkObjectID() == "") && !IsPostBack)
        {
            string SiteID = Server.UrlDecode(Request.Cookies["ARESFLOW_DEPT"].Values["CORP_NAME"]).Trim();
            if (SiteID == "5453")
            {
                txtOrg.Text = "安博";
                btnSelEmp.Department = "CE00000";
                //rdoFAType.Items.Remove(new ListItem("有價廢棄物(Valuable waste)", "Valuablewaste"));
            }
            else if (SiteID == "4413")
            {
                txtOrg.Text = "正鵬";
                btnSelEmp.Department = "KE00000";
                //rdoFAType.Items.Remove(new ListItem("有價廢棄物(Valuable waste)", "Valuablewaste"));
            }
            else if (SiteID == "1009")
            {
                txtOrg.Text = "越南";
                btnSelEmp.Department = "V010000000";
            }
            else
            {
                txtOrg.Text = "正文";
                //rdoFAType.Items.Remove(new ListItem("有價廢棄物(Valuable waste)", "Valuablewaste"));
                Response.Write("對不起，正文員工不能申請");
                Response.End();
            }
            txtApplyDate.Text = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            userCookie = this.Request.Cookies["ARESFLOW_USER"];
            deptCookie = this.Request.Cookies["ARESFLOW_DEPT"];
            txtApply.Text = Server.UrlDecode(userCookie["USERNAME"]);
            txtInitiator.Text = Server.UrlDecode(userCookie["USERNAME"]);
            txtApplyName.Text = Server.UrlDecode(userCookie["FULLNAME"]);
            txtInitiatorName.Text = Server.UrlDecode(userCookie["FULLNAME"]);
            txtApplyDept.Text = Server.UrlDecode(deptCookie["DEPT_ID"]);
            txtApplyDeptName.Text = Server.UrlDecode(deptCookie["DEPT_NAME"]);
            //bsdBackDate1.Enabled = false;
        }
        //非首次開啟表單,發單者資訊已經紀錄在流程變數中
        else
        {
            string UID = this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).Name;
            
           
            this.GetCustomAttrs();
            //重置加簽後傳回
            setConsignBack(2);
            //檢查登入者權限
            ValidationLoginUser();
            labActivity.Text = this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).DisplayName;
        }

        //rdoFAType.SelectedValue = (string)htCustAttrs["FAType"];
        //取得暫存意見資料
        if (this.GetCustomAttr("TempSignText") != null)
        {
            txtSign.Text = Convert.ToString(this.GetCustomAttr("TempSignText"));
        }
        //防止button 按兩次
        SetAFButtonClickScript(btnSave);
        SetAFButtonClickScript(btnCreate);
        SetAFButtonClickScript(btnApprove);
        SetAFButtonClickScript(btnReturnCosign);
        SetAFButtonClickScript(btnReject);
        SetAFButtonClickScript(btnSave);
        SetAFButtonClickScript(btnCancel);
        SetAFButtonClickScript(btnStep);
        SetAFButtonClickScript(btnCosign);
    }
    //防止button 按兩次
    private void SetAFButtonClickScript(Control control)
    {
        AFButton btnControl = (AFButton)control;
        PostBackOptions options = new PostBackOptions(btnControl, string.Empty);
        if (btnControl.CausesValidation && (this.GetValidators(btnControl.ValidationGroup).Count > 0))
        {
            options.PerformValidation = true;
            options.ValidationGroup = btnControl.ValidationGroup;
        }
        if (!string.IsNullOrEmpty(btnControl.PostBackUrl))
        {
            options.ActionUrl = HttpUtility.UrlPathEncode(base.ResolveClientUrl(btnControl.PostBackUrl));
        }
        String strScript = btnControl.CustomOnClickScript;
        btnControl.CustomOnClickScript = strScript + this.Page.ClientScript.GetPostBackEventReference(options, false) + ";if (Page_IsValid){ this.disabled = true; PanelControl.disabled = true;} return;";
    }
    //取得欄位資料
    private void GetData()
    {
        //申請日期
        if (htCustAttrs["ApplyDate"] == null || (string)htCustAttrs["ApplyDate"] == "")
        {
            txtApplyDate.Text = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        }
        else
        {
            txtApplyDate.Text = (string)htCustAttrs["ApplyDate"];
        }
        if (htCustAttrs["TakeDate"] != null && (string)htCustAttrs["TakeDate"] != "")
        {
            //bsdTakeDate.Text = (string)htCustAttrs["TakeDate"];
        }
        if (htCustAttrs["BackDate1"] != null && (string)htCustAttrs["BackDate1"] != "")
        {
            //bsdBackDate1.Text = (string)htCustAttrs["BackDate1"];
        }
    }
    //寫入欄位資料
    private void SaveData()
    {
        //申請日期
        if (txtApplyDate.Text != "")
        {
            NvSetCusttrs[6] = new NameValue("ApplyDate", txtApplyDate.Text);
        }
        
    }
    private void FormConfig()
    {
        
        string SiteID = Server.UrlDecode(Request.Cookies["ARESFLOW_DEPT"].Values["CORP_NAME"]).Trim();
        

        if (this.GetWorkObjectID() != null && this.GetWorkObjectID() != "")
        {
           
        }
        
    }
    private bool CheckGV()
    {
        bool GV_Edit = true;
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Flag<>'C' and (UserID='ID' or IDName='Name' or Status is NULL )";
        SqlCommand cmd = new SqlCommand(selStr, conn);
        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.HasRows)
        {
            GV_Edit = false;
        }
        conn.Close();
        return GV_Edit;
    }
    private bool CheckT()
    {
        bool GV_CheckT = true;
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Flag<>'C' and (UserID='ID' or UserID like '%T%' or IDName='Name' or Status is NULL )";
        SqlCommand cmd = new SqlCommand(selStr, conn);
        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.HasRows)
        {
            GV_CheckT = false;
        }
        conn.Close();
        return GV_CheckT;
    }
    private bool CheckSpeGV()
    {
        bool SpeGV_Edit = true;
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string selSpe = "select * from VN_AC001_SpeItem where FORM_NO='" + txtForm_No.Text + "' and Flag<>'C' and (UserID='ID' or IDName='Name')";
        SqlCommand cmd = new SqlCommand(selSpe, conn);
        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.HasRows)
        {
            SpeGV_Edit = false;
        }
        conn.Close();
        return SpeGV_Edit;
    }
    #endregion

    #region Flow Button Code
    protected void Page_Load(object sender, EventArgs e)
    {
        //取得CustAttributes
        NameValue[] nvCustAttrs = this.GetCustomAttrs();
        htCustAttrs = ShUtil.ToHashtable(nvCustAttrs);
        //無刷新
        Page.MaintainScrollPositionOnPostBack = true;

        if (!IsPostBack)
        {
            //表單權限控管
            string QueryUser = Server.UrlDecode(Request.Cookies["ARESFLOW_USER"].Values["USERNAME"]).ToUpper();
            txtApplyName.Text = Server.UrlDecode(Request.Cookies["ARESFLOW_USER"].Values["FULLNAME"]);
            string Site = Server.UrlDecode(Request.Cookies["ARESFLOW_DEPT"].Values["CORP_NAME"]).Trim();
            GEMTEK.GMCommonCode GM = new GEMTEK.GMCommonCode();
            InitializeComponent();
            //退回指定關卡list
            getprevActivity();
            //表單編號
            if (htCustAttrs["Form_No"] != null || Convert.ToString(htCustAttrs["Form_No"]) != "")
            {
                txtForm_No.Text = (string)htCustAttrs["Form_No"];
            }
            if (txtForm_No.Text == "")
            {
                txtForm_No.Text = GM.getFormID("VNOverTime");
            }
            //取得CustomAttrs資料
            GetData();
            //取得表單資料
            GetinitiatorInfo();
            //頁面設定
            FormConfig();
           
            //gvCommUploadFile檔案已上傳顯示
            UploadFile(gvUploadFile, ffUpload);
            //秀出簽何意見
            GM.getSignData(ref gvSignRecord, Convert.ToString(this.GetWorkObjectID()));
            if (rdoGetType.SelectedValue == "一般加班"  || rdoGetType.SelectedValue == "周末加班" )
            {
                Panel6.Visible = false;
            }
            if (rdoGetType.SelectedValue == "特別加班")
            {
                Panel7.Visible = false;
            }


            //form();
            BindGV();
            BindGView();
            
        }
    }
    
   
    //觀看意見欄位
    protected void btnSignRecord_Click(object sender, EventArgs e)
    {
        GetData();
        GM.getSignData(ref gvSignRecord, Convert.ToString(this.GetWorkObjectID()));
    }
    //View Flow Status
    protected void lbtnFlow_Click(object sender, EventArgs e)
    {
        GetData();
        if (this.GetWorkObjectID() != null && this.GetWorkObjectID() != "")
        {
            //script
            string script = "";
            script += "<script>";
            script += "window.open('" + System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + this.GetProcInstID() + "'";
            script += ",'','scrollbars=yes,status=yes,width=1000,height=500','')";
            script += "</script>";
            this.ClientScript.RegisterClientScriptBlock(this.GetType(), "flow", script);
            //Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + this.GetProcInstID(), true);
        }
    }
    //指定關卡
    protected void btnStep_Click(object sender, EventArgs e)
    {
        SaveSignDataGM("Reject");
        //this.SetCustomAttr("MWI_CA_RESET", true);
        NvSetCusttrs[1] = new NameValue("MWI_CA_RESET", true);
        //Mail專用
        NvSetCusttrs[2] = new NameValue("MailFlowAction", "退回");
        this.SetCustomAttrs(NvSetCusttrs);
        this.GetAPI().RollbackProcInst(ddlStep.SelectedValue);
        //批次簽核設定
        btnStep.SupportQuickSign = true;
        //導向工作清單畫面
        btnStep.RedirectUrl = System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + GetProcInstID();
    }
    //加簽送出
    protected void btnCosign_Click(object sender, EventArgs e)
    {
        if (txtCosignUser.Text.Trim() == "")
        {
            walert("請選擇加簽人員");
            btnCosign.ExecuteTaskToDo = false;
        }
        else
        {
            string[] CosignUsers = txtCosignUser.Text.Trim().Split(';');
            //Mail專用
            NvSetCusttrs[2] = new NameValue("MailFlowAction", "加簽");
            for (int i = 0; i < CosignUsers.Length; i++)
            {
                this.GetAPI().CreateLinkedWorkItem(this.GetWorkItemID(), null, CosignUsers[i], null, null);
            }
            this.SetCustomAttrs(NvSetCusttrs);
            this.AFCompleteWorkItem();
            //批次簽核設定
            btnCosign.SupportQuickSign = true;
            //意見欄位
            SaveSignDataGM("Cosign");
            //導向工作清單畫面
            btnCosign.RedirectUrl = System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + GetProcInstID();
        }
    }
    //回覆加簽者
    protected void btnReturnCosign_Click(object sender, EventArgs e)
    {
        PanelControl.Enabled = false;
        SaveData();
        //WFManualWorkItem OriginalWorkItem = this.GetAPI().GetWorkItem(OriginWorkItem(this.GetWorkItemID()));
        SaveSignDataGM("CosignReturn");
        //Mail專用
        NvSetCusttrs[2] = new NameValue("MailFlowAction", "加簽後回覆");

        //防止同時開兩個視窗
        if (this.GetAPI().GetWorkItem(this.GetWorkItem().WorkItemID).Status == "Assigned" || this.GetAPI().GetWorkItem(this.GetWorkItem().WorkItemID).Status == "Overdue")
        {
            //取得上一層的WID
            string ParentWorkItemID = "";
            if (this.GetWorkItem().UserID != this.GetWorkItem().OriginalUserID)
            {
                WFManualWorkItem PreWorkItem2 = this.GetAPI().GetWorkItem(this.GetWorkItem().SourceWorkItemID);
                //代理人            
                if (PreWorkItem2 == null)
                {
                    ParentWorkItemID = this.GetWorkItem().SourceWorkItemID;
                }
                //轉派      
                else if (this.GetWorkItem().OriginalUserID == PreWorkItem2.OriginalUserID)
                {
                    ParentWorkItemID = PreWorkItem2.SourceWorkItemID;
                    //Response.Write("轉派");
                }
                //代理人
                else
                {
                    ParentWorkItemID = this.GetWorkItem().SourceWorkItemID;
                    //Response.Write("代理人");
                }
            }
            //正常
            else
            {
                ParentWorkItemID = this.GetWorkItem().SourceWorkItemID;
                //Response.Write("正常");
            }

            //多少還源人數未簽
            SCount = 0;
            AllNodeRC(ParentWorkItemID);
            int SampleParentNode = SCount;

            if (SampleParentNode <= 1)
            {
                //上一層WorkItem
                WFManualWorkItem PreWorkItem = this.GetAPI().GetWorkItem(ParentWorkItemID);
                string clientData = PreWorkItem.ClientData;
                if (PreWorkItem == null)
                {
                    //回覆加簽者flag加一(錯誤補償)
                    //addConsignFlag();
                    //Response.Write("直接送件");
                }
                else if (PreWorkItem.SourceWorkItemID != "")
                {
                    //如果上一層為不為原當關者,則取上一層的上一層做CreateLinkedWorkItem
                    this.GetAPI().CreateLinkedWorkItem(PreWorkItem.SourceWorkItemID, null, PreWorkItem.OriginalUserID, null, clientData);
                    //Response.Write("CreateLinkedWorkItem");
                }
                else
                {
                    //如果上一層為原當關者,則CreateWorkItem
                    this.GetAPI().CreateWorkItem(PreWorkItem.ActivityInstID, null, PreWorkItem.OriginalUserID, null, clientData);
                    //Response.Write("CreateWorkItem");              
                }
            }
            ////回覆加簽者flag減一
            //delConsignFlag();
        }

        this.SetCustomAttrs(NvSetCusttrs);
        this.AFCompleteWorkItem();
        //批次簽核設定
        btnReturnCosign.SupportQuickSign = true;
        base.CompleteWorkItem();
        //導向工作清單畫面
        btnReturnCosign.RedirectUrl = System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + GetProcInstID();
    }
    //加簽人員選擇
    protected void btnSelEmpCosign_Click(object sender, EventArgs e)
    {
        GetData();
    }
    //發單
    protected void btnCreate_Click(object sender, EventArgs e)
    {
        
        //DateTime TakeDate = Convert.ToDateTime(bsdTakeDate.Text);
        DateTime NowDay = Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd"));

        if ((rdoGetType.SelectedValue == "一般加班" && (labCount.Text == "0" || labCount.Text == "")) || (rdoGetType.SelectedValue == "周末加班" && (labCount.Text == "0" || labCount.Text == "")) )
        {
            walert("Please add normal overtime data!");
            btnCreate.ExecuteTaskToDo = false;
            return;
        }
        else if (rdoGetType.SelectedValue == "特別加班" && (labCal.Text == "0" || labCal.Text == ""))
        {
            walert("Please add special overtime data!");
            btnCreate.ExecuteTaskToDo = false;
            return;
        }
        SqlConnection connect = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        connect.Open();
        bool GV_Edit = CheckGV();
        bool SpeGV_Edit = CheckSpeGV();
        bool GV_CheckT = CheckT();
        if (rdoGetType.SelectedValue == "周末加班" && GV_Edit == false )
        {

            walert("還沒點 Confirm 確認或者 User 賬號錯誤");
            btnCreate.ExecuteTaskToDo = false;
            return;
        }
        if (rdoGetType.SelectedValue == "一般加班" && GV_CheckT == false)
        {

            walert("還沒點 Confirm 確認或者 User 賬號錯誤");
            btnCreate.ExecuteTaskToDo = false;
            return;
        }

        if ((rdoGetType.SelectedValue == "周末加班" || rdoGetType.SelectedValue == "一般加班") && (GV_Edit == true || GV_CheckT == true))
        {
            
            string query = "SELECT COUNT(*) FROM VN_AC001_SpeItem  where form_no = '" + txtForm_No.Text + "'";
            SqlCommand comd = new SqlCommand(query, connect);
            int count = Convert.ToInt32(comd.ExecuteScalar());
            if (count > 0)
            {
                walert("Please delete table Details of special overtime staff");
                btnCreate.ExecuteTaskToDo = false;
                return;
            }
        }
        if (rdoGetType.SelectedValue == "特別加班" && SpeGV_Edit == false)
        {

            walert("還沒點 Confirm 確認或者 User 賬號錯誤");
            btnCreate.ExecuteTaskToDo = false;
            return;

        }
        if (rdoGetType.SelectedValue == "特別加班" && SpeGV_Edit == true)
        {
            
            string query = "SELECT COUNT(*) FROM VN_AC001_Item  where form_no = '" + txtForm_No.Text + "'";
            SqlCommand comd = new SqlCommand(query,connect);
            int count = Convert.ToInt32(comd.ExecuteScalar());
            if(count > 0)
            {
                walert("Please delete table Details of overtime staff ");
                btnCreate.ExecuteTaskToDo = false;
                return;
            }
        }
        connect.Close();
        if (labFile.Text == "0" || labFile.Text == "")
        {
            walert("請上傳附件!!!(please upload the attachfile)");
            btnCreate.ExecuteTaskToDo = false;
            return;
        }
      
        PanelControl.Enabled = false;
        SaveData();
        setFlow();

        //SaveSignDataGM("Apply");
        //Mail專用
        //this.SetCustomAttr("MailFlowAction", "請求");
        NvSetCusttrs[2] = new NameValue("MailFlowAction", "請求");
        //Trig後,還可以選部門
        deptCookie = this.Request.Cookies["ARESFLOW_DEPT"];
        NvSetCusttrs[4] = new NameValue("MWIApplicantDept", Server.UrlDecode(deptCookie["DEPT_id"]));
        //Show工作表單
        NvSetCusttrs[5] = new NameValue("FORM_ID", "越南加班單");

        //因為要先設定CustAttrs後再Complete,所以AutoComplete=false
        //this.CompleteWorkItem();
        //流程未啟動
        if (this.GetWorkItemID() == null || this.GetWorkItemID() == "")
        {
            NvSetCusttrs[0] = new NameValue("Form_No", txtForm_No.Text);
            string initiator = Server.UrlDecode(Request.Cookies["ARESFLOW_USER"].Values["USERNAME"]);
            string piname = "[越南加班單]-" + txtForm_No.Text + " - " + rdoGetType.Text;
            this.AFCreateProcInst("VN_AC001", piname, this.GetWorkObjectID(), NvSetCusttrs, 500, 20, initiator);
            this.AFCompleteWorkItem();
            SaveSignDataGM("Apply");
            this.SetClientDataDeptID(Server.UrlDecode(deptCookie["DEPT_id"]));
        }
        //流程已啟動
        else
        {
            SaveSignDataGM("Apply");
            this.SetCustomAttrs(NvSetCusttrs);
            this.SetClientDataDeptID(Server.UrlDecode(deptCookie["DEPT_id"]));
            this.AFCompleteWorkItem();
        }
        //導向工作清單畫面
        btnCreate.RedirectUrl = System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + GetProcInstID();
        
    }
    //簽核
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        
        //if (this.GetWorkObjectID() != null && this.GetWorkObjectID() != "") // 202308 xac nhan an confirm
        //{
            string UID = this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).Name;
            //if (UID == "AgileWork.6")
            //{
            //    if (isConfirmed)
            //    {
            //        walert("test");
            //        btnApprove.ExecuteTaskToDo = true;
                    
            //    }
            //    else
            //    {
            //        walert("Please click confirm before applying");
            //        btnApprove.ExecuteTaskToDo = false;
            //        return;
            //    }
            //}
        //}
            PanelControl.Enabled = false;
            SaveData();

        setFlow();
        SaveSignDataGM("Approve");
        //Mail專用
        NvSetCusttrs[2] = new NameValue("MailFlowAction", "請求");
        this.SetCustomAttrs(NvSetCusttrs);
        //導向工作清單畫面        
        btnApprove.RedirectUrl = System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + GetProcInstID();
    }
    //退簽
    protected void btnReject_Click(object sender, EventArgs e)
    {
        //SaveData();
        SaveSignDataGM("Reject");
        NvSetCusttrs[1] = new NameValue("MWI_CA_RESET", true);
        //Mail專用
        NvSetCusttrs[2] = new NameValue("MailFlowAction", "退回");
        this.SetCustomAttrs(NvSetCusttrs);
        //導向工作清單畫面
        btnReject.RedirectUrl = System.Configuration.ConfigurationManager.AppSettings["GMUrl"] + GetProcInstID();
    }
    //暫存
    protected void btnSave_Click(object sender, EventArgs e)
    {
        PanelControl.Enabled = false;
        SaveData();
        //若有寫簽核意見則暫存於TempSignText
        if (txtSign.Text != "")
        {
            NvSetCusttrs[3] = new NameValue("TempSignText", txtSign.Text);
        }
        //流程未啟動
        if (this.GetWorkItemID() == null || this.GetWorkItemID() == "")
        {
            NvSetCusttrs[0] = new NameValue("Form_No", txtForm_No.Text);
            //Show工作表單       
            NvSetCusttrs[5] = new NameValue("FORM_ID", "越南加班單");
            string initiator = Server.UrlDecode(Request.Cookies["ARESFLOW_USER"].Values["USERNAME"]);
            string piname = "[越南加班單]-" + txtForm_No.Text + " - " + rdoGetType.Text;
            this.AFCreateProcInst("VN_AC001", piname, this.GetWorkObjectID(), NvSetCusttrs, 500, 20, initiator);
        }
        this.SetCustomAttrs(NvSetCusttrs);
        btnSave.SupportQuickSign = true;
    }
    //取消
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (this.GetWorkObjectID() != null && this.GetWorkObjectID() != "")
        {
            CommonDAL DAL = new CommonDAL();
            string strSql = "update GMFORM..VN_AC001 set status='C' where PIID='" + this.GetProcInstID() + "'";
            DAL.ExecuteNonQuery(strSql, strSql);
            DAL = null;
        }
    }
    #endregion

    #region Flow Code
    //設定流程變數
    private string getDeptID(string theDeptID)
    {
        string DeptID = "";
        di = new DepartInfo(theDeptID);
        string ManagerLevel = di.ManagerLevel;
        if (ManagerLevel == "3" || ManagerLevel == "2")
        {
            DeptID = theDeptID;
        }
        else
        {
            return getDeptID(di.UpperDepartmentID);
        }
        return DeptID;
    }
    private void setFlow()
    {

        bool flag = GM.chkDeptLevel(txtApplyDept.Text, "3");
        if (flag)
        {
            NvSetCusttrs[11] = new NameValue("ApplyLevel1", "3;2;1;0");
            //if (UID == "AgileWork.162" || UID == "AgileWork.13")
            //{
            //    NvSetCusttrs[11] = new NameValue("ApplyLevel", "3;2;1;0");
            //}
            //else
            //{
            //    NvSetCusttrs[11] = new NameValue("ApplyLevel", "5;4;3;2;1;0");
            //}

        }
        else
        {
            NvSetCusttrs[11] = new NameValue("ApplyLevel1", "5;4;3;2;1;0");
        }
        //NvSetCusttrs[11] = new NameValue("ApplyLevel1", "3;2;1;0");
        NvSetCusttrs[7] = new NameValue("ApplyLevel", "5;4;3;2;1;0");
        //NvSetCusttrs[11] = new NameValue("ApplyLevel", "5;4;3;2;1;0");
        //申請部門部級主管關卡(AgileWork.6)判定其上級的處級主管是否是TW的
        if (this.GetWorkObjectID() != null && this.GetWorkObjectID() != "")
        {
            string UID = this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).Name;
            if (txtOrg.Text != "越南")
            {
                if (UID == "AgileWork.6")
                {
                    bool DH = false;
                    di = new DepartInfo(this.AFGetDepartmentID());

                    if ((di.ManagerLevel == "7" || di.ManagerLevel == "6" || di.ManagerLevel == "5")) //&& rdoFAType.SelectedValue == "固定資產"
                    {
                        string DeptID = getDeptID(di.UpperDepartmentID);
                        DepartInfo di2 = new DepartInfo(DeptID);
                        string upperManager = di2.ManagerName.Substring(di2.ManagerName.IndexOf("\\") + 1);
                        if (upperManager == this.AFGetCurrentUser().ToUpper())
                        {
                            DepartInfo di3 = new DepartInfo(di2.UpperDepartmentID);
                            upperManager = di3.ManagerName.Substring(di3.ManagerName.IndexOf("\\") + 1);
                        }
                        if (upperManager != "")
                        {
                            OracleConnection conn = new OracleConnection(System.Configuration.ConfigurationManager.ConnectionStrings["HCP"].ConnectionString);
                            conn.Open();
                            string sql = "select * from HCP. GM_PERSONNEL_V where EMP_NO='" + upperManager + "' and COMPANY_ID in('1009') and JOB_NAME<>'總公司主管' and TITLENAME<>'總公司主管'";
                            OracleCommand cmd = new OracleCommand(sql, conn);
                            OracleDataReader sa = cmd.ExecuteReader();
                            if (sa.HasRows)
                            {
                                DH = true;
                            }
                            conn.Close();
                        }
                    }
                    NvSetCusttrs[12] = new NameValue("DH", DH);
                }
            }
            //else if (txtOrg.Text == "越南") //&& rdoFAType.SelectedValue == "固定資產"
           // {
              //  bool DH = true;
              //  NvSetCusttrs[12] = new NameValue("DH", DH);
           // }
            else
            {
                bool DH = false;
                NvSetCusttrs[12] = new NameValue("DH", DH);
            }
            

            
        }

        
        if (txtOrg.Text == "越南")
        {
            //NvSetCusttrs[13] = new NameValue("Customs", GM.getPositionUser("VNOverTime", "VNCustoms"));
            NvSetCusttrs[14] = new NameValue("HR", GM.getPositionUser("VNAC001", "VNHR"));
            NvSetCusttrs[15] = new NameValue("HRCHECK", GM.getPositionUser("VNAC001", "HRCHECK"));
            NvSetCusttrs[19] = new NameValue("isCustoms", true);
            NvSetCusttrs[24] = new NameValue("IsCS", true);


            NvSetCusttrs[27] = new NameValue("Handle", GM.getPositionUser("VNAC001", "Handle"));

        }

        
    }
    #endregion

    #region GridView Code
    #endregion

    #region Form Code
    //申請人選擇
    protected void btnSelEmp_Click(object sender, EventArgs e)
    {
        if (Session["ApplyName"] != null && Session["ApplyDept"] != null)
        {
            ui = new UserInfo((string)Session["ApplyName"]);
            txtApply.Text = (string)Session["ApplyName"];
            txtApplyName.Text = ui.FullName;
            di = new DepartInfo((string)Session["ApplyDept"]);
            txtApplyDeptName.Text = di.DepartmentName;
            txtApplyDept.Text = di.DepartmentID;
        }
    }



    //按下上傳檔案的按鈕
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        //HttpPostedFile UpFile = ffUpload.PostedFile;
        //int FileLength = UpFile.ContentLength;
        //檔案上傳&顯示
        UploadFile(gvUploadFile, ffUpload);
    }
    //按下檔案刪除的按鈕
    protected void gvUploadFile_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //檔案刪除&顯示
        DeleteFile(gvUploadFile, e, ffUpload);
    }
    //刪除樣式及權限
    protected void gvUploadFile_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "c=this.style.backgroundColor;this.style.backgroundColor='#1e90ff'");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=c");
            ((LinkButton)(e.Row.Cells[5].Controls[1])).Attributes.Add("onclick", "return confirm('確認刪除?')");
        }
        //Delete檔案權限設定
        string name = Server.UrlDecode(this.Request.Cookies["ARESFLOW_USER"]["FULLNAME"]);
        string UserID = Server.UrlDecode(this.Request.Cookies["ARESFLOW_USER"]["USERNAME"]);
        UserID = name + "[" + UserID + "]";
        //避免GridView無資料繫結而發生Exception
        System.Data.DataRowView drvPOLINE = (System.Data.DataRowView)e.Row.DataItem;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (drvPOLINE != null)
            {
                string UploadName = e.Row.Cells[3].Text;
                if (UserID.ToUpper().Trim() == UploadName.ToUpper().Trim())
                {
                    //刪除按鈕
                    ((LinkButton)e.Row.FindControl("LinkButton1")).Enabled = true;
                }
                else
                {
                    //刪除按鈕
                    ((LinkButton)e.Row.FindControl("LinkButton1")).Enabled = false;
                }
            }
        }
    }
    protected void gvUploadFile_DataBound(object sender, EventArgs e)
    {
        if (gvUploadFile != null)
        {
            labFile.Text = Convert.ToString(gvUploadFile.Rows.Count);
        }
    }
    
    //放行物品操作
    private void BindGV()
    {
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Flag<>'C' order by Item";
        SqlDataAdapter da = new SqlDataAdapter(selStr, conn);
        DataSet ds = new DataSet();
        da.Fill(ds);
        gv.DataSource = ds;
        gv.DataBind();
        conn.Close();
    }


    private void BindGView()
    {
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string selStr = "select * from VN_AC001_SpeItem where FORM_NO='" + txtForm_No.Text + "' and Flag<>'C' order by Item";
        SqlDataAdapter da = new SqlDataAdapter(selStr, conn);
        DataSet ds = new DataSet();
        da.Fill(ds);
        GView.DataSource = ds;
        GView.DataBind();
        conn.Close();
    }
    protected void gv_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gv.EditIndex = e.NewEditIndex;
        BindGV();
    }
    protected void gv_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gv.EditIndex = -1;
        BindGV();
    }
    

    //更新  
    protected void gv_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        
        
        int Item = Convert.ToInt32(gv.DataKeys[e.RowIndex].Values[0].ToString());
        string UserID = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtUserID")).Text.Trim();
        string IDName = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtIDName")).Text.Trim();
        
        
        string Note = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtNote")).Text.Trim();

        
        string ex_StartOvertime = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtEx_StartOvertime")).Text;
        string ex_FinishOvertime = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtEx_FinishOvertime")).Text;
        string act_StartOvertime = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtAct_StartOvertime")).Text;
        string act_FinishOvertime = ((TextBox)gv.Rows[e.RowIndex].FindControl("txtAct_FinishOvertime")).Text;
        DateTime dact_StartOvertime = DateTime.ParseExact(act_StartOvertime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
        DateTime dact_FinishOvertime = DateTime.ParseExact(act_FinishOvertime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);     
        string F_StartOvertime = act_StartOvertime.Substring(0,10);
        string F_FinishOvertime = act_FinishOvertime.Substring(0, 10);

        
        
        
        TimeSpan overtimeDuration = dact_FinishOvertime - dact_StartOvertime;
        
        double totalHours = overtimeDuration.TotalHours;
        double roundedNumber = Math.Round(totalHours);
        double total = totalHours - roundedNumber;

        if (0 <= total && total < 0.5)
        {
            totalHours = roundedNumber;
        }
        else if (0 > total)
        {
            totalHours = roundedNumber - 0.5;
        }

        SqlConnection connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MFBS"].ConnectionString);
        connection.Open();
        DateTime e_startOvertime;
        DateTime e_finishOvertime;
        DateTime startOvertime;
        DateTime finishOvertime;
        DateTime.TryParse(ex_StartOvertime, out e_startOvertime);
        DateTime.TryParse(ex_FinishOvertime, out e_finishOvertime);
        DateTime.TryParse(act_StartOvertime, out startOvertime);
        DateTime.TryParse(act_FinishOvertime, out finishOvertime);
        
        if (rdoGetType.SelectedValue == "一般加班")
        {
            string query = "SELECT COUNT(*) FROM mf_dayhours WHERE userno = '" + UserID + "' and CONVERT(VARCHAR(20), attdate, 111) = '" + F_StartOvertime + "'";
            SqlCommand command = new SqlCommand(query, connection);
            int count = Convert.ToInt32(command.ExecuteScalar());
            if (count > 0)
            {
                string sql = "select USERNO, FShiftID,  overtime1, overtime2 from mf_dayhours where userno = '" + UserID + "'and  username is not NULL and attdate =  '" + F_StartOvertime + "'  group by FShiftID, USERNO,  overtime1, overtime2 ";

                SqlCommand cmd1 = new SqlCommand(sql, connection);
                SqlDataReader reader1 = cmd1.ExecuteReader();


                while (reader1.Read())
                {

                    //if (!reader1.IsDBNull(0))
                    //{
                    double dShift = Convert.ToDouble(reader1["overtime1"]);
                    double nShift = Convert.ToDouble(reader1["overtime2"]);
                    double TShift = nShift - 1;
                    double usernoValue;
                    string FShiftID = Convert.ToString(reader1["FShiftID"]);
                    string USERNO = Convert.ToString(reader1["USERNO"]);
                    if (FShiftID == "A1")
                    {
                        if (USERNO.StartsWith("T"))
                        {
                            usernoValue = dShift;
                            walert("Please remove seasonal workers from overtime list!!");
                            return;

                        }
                        else
                        {
                            usernoValue = dShift;
                        }
                    }
                    else if (FShiftID == "O3" || FShiftID == "G2")
                    {
                        if (USERNO.StartsWith("T"))
                        {
                            if (nShift > 0)
                            {
                                usernoValue = dShift + TShift;
                            }
                            else
                            {
                                usernoValue = dShift;
                            }
                            walert("Please remove seasonal workers from overtime list!!");
                            return;

                        }
                        else
                        {
                            usernoValue = nShift;
                        }
                    }
                    else
                    {
                        usernoValue = dShift;
                    }
                    if (usernoValue == 0)
                    {


                        if (((e_startOvertime.Hour >= 5 && e_startOvertime.Hour <= 8) || (e_startOvertime.Hour >= 17 && e_startOvertime.Hour <= 20)) && ((e_finishOvertime.Hour >= 5 && e_finishOvertime.Hour <= 8) || (e_finishOvertime.Hour >= 17 && e_finishOvertime.Hour <= 20)))
                        {

                            string editSQL = "";
                            SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                            conn.Open();
                            string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            SqlCommand cmd = new SqlCommand(selStr, conn);
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.Read())
                            {
                                editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Note='" + Note + "', Status = 'NG'";
                                editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            }
                            else
                            {
                                editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
                                editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + usernoValue + "','" + Note + "','A')";
                            }
                            if (dr != null)
                            {
                                dr.Close();
                            }
                            SqlCommand comm = new SqlCommand(editSQL, conn);
                            comm.ExecuteNonQuery();
                            conn.Close();
                            gv.EditIndex = -1;
                            BindGV();
                        }
                        else
                        {
                            walert("Please choose 預期開始加班時間 and 預期結束加班時間 the time again (5am-8am | 5pm-8pm) ");
                            return;
                        }
                        if ((startOvertime.Hour > 0) && (finishOvertime.Hour > 0))
                        {
                            walert("No Face ID data!!!");

                        }
                    }
                    if (usernoValue > 0)
                    {

                        if (DateTime.TryParse(act_StartOvertime, out startOvertime) && DateTime.TryParse(act_FinishOvertime, out finishOvertime))
                        {
                            if (((startOvertime.Hour >= 5 && startOvertime.Hour <= 8) || (startOvertime.Hour >= 17 && startOvertime.Hour <= 20)) && ((finishOvertime.Hour >= 5 && finishOvertime.Hour <= 8) || (finishOvertime.Hour >= 17 && finishOvertime.Hour <= 20)))
                            {

                                string editSQL = "";
                                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                                conn.Open();
                                string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                                SqlCommand cmd = new SqlCommand(selStr, conn);
                                SqlDataReader dr = cmd.ExecuteReader();
                                if (dr.Read())
                                {
                                    editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + usernoValue + "', Status = 'OK', Note='" + Note + "'";
                                    editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                                }
                                else
                                {
                                    editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
                                    editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "', '" + usernoValue + "', '" + Note + "','A')";
                                }
                                if (dr != null)
                                {
                                    dr.Close();
                                }
                                SqlCommand comm = new SqlCommand(editSQL, conn);
                                comm.ExecuteNonQuery();
                                conn.Close();
                                gv.EditIndex = -1;
                                BindGV();

                                if (usernoValue < totalHours)
                                {

                                    string editSQL1 = "";
                                    SqlConnection conn1 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                                    conn1.Open();
                                    string selStr1 = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                                    SqlCommand cmd2 = new SqlCommand(selStr1, conn1);
                                    SqlDataReader dr1 = cmd2.ExecuteReader();
                                    if (dr1.Read())
                                    {
                                        editSQL1 = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + usernoValue + "', Status = 'NG', Note='" + Note + "'";
                                        editSQL1 = editSQL1 + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                                    }
                                    else
                                    {
                                        editSQL1 = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
                                        editSQL1 = editSQL1 + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + usernoValue + "','" + Note + "','A')";
                                    }
                                    if (dr1 != null)
                                    {
                                        dr1.Close();
                                    }
                                    SqlCommand comm1 = new SqlCommand(editSQL1, conn1);
                                    comm1.ExecuteNonQuery();
                                    conn1.Close();
                                    gv.EditIndex = -1;
                                    BindGV();
                                    walert("Actual time data mismatch. Please choose again!!!");

                                }
                            }
                            else
                            {
                                walert("Please choose 實際開始加班時間 and 實際結束加班時間 the time again (5am-8am | 5pm-8pm) ");
                                return;
                            }
                        }

                    }
                   

                }
                reader1.Close();
            }
            else
            {
                walert("Return value is null! Please choose User_ID or time again!!! ");
                return;
            }
       
        }
        if (rdoGetType.SelectedValue == "周末加班")
        {
            if (0 <= total && total < 0.5)
            {
                totalHours = roundedNumber ;
            }
            else if (0 > total)
            {
                totalHours = roundedNumber - 0.5 ;
            }
            if (finishOvertime.Hour < 12)
            {
                totalHours = totalHours;
            }
            else if (finishOvertime.Hour >= 13)
            {
                //2023/11
                if (startOvertime.Hour >= 13)
                {
                    totalHours = totalHours;
                }
                else
                {
                    if (startOvertime.Hour == 12 && startOvertime.Minute > 0 && startOvertime.Minute <= 30)
                    {
                        totalHours = totalHours - 0.5;
                    }
                    else if(startOvertime.Hour == 12 && startOvertime.Minute > 30)
                    {
                        totalHours = totalHours;
                    }
                    else
                    {
                        totalHours = totalHours -1;
                    }
                }
                //totalHours = totalHours - 1; 
            }
            else if( finishOvertime.Hour == 12)
            {
                
                if (finishOvertime.Minute < 30)
                {
                   
                    totalHours = totalHours ;
                }
                else if (finishOvertime.Minute >= 30)
                {
                   
                    totalHours = totalHours - 0.5;
                }
            }

            string query = "SELECT COUNT(*) FROM mfs_recdata WHERE DevNo IN ('9001', '9002') and userno = '" + UserID + "' and CONVERT(VARCHAR(20), rectime, 111) = '" + F_StartOvertime + "'";
            SqlCommand command = new SqlCommand(query, connection);
            int count = Convert.ToInt32(command.ExecuteScalar());
            if (count > 0)
            {
                //check ot sunday
                string sqlSpe = "SELECT  min_time, max_time FROM (SELECT userno AS 員工工號, CONVERT(VARCHAR(20) , min(rectime) , 121) AS min_time, CONVERT(VARCHAR(20) , max(rectime) , 121) AS max_time FROM  mfs_recdata WHERE CONVERT(VARCHAR(20), rectime, 111) = '" + F_StartOvertime + "' AND eventno IN ('0', '1', '2') AND DevNo IN ('9001', '9002') AND userno = '" + UserID + "' GROUP BY userno, CONVERT(VARCHAR(20), rectime, 111)) AS a ";
                SqlCommand cmd1_Spe = new SqlCommand(sqlSpe, connection);
                SqlDataReader reader_Spe = cmd1_Spe.ExecuteReader();
                while (reader_Spe.Read())
                {
                   
                    DateTime minTimeValue = Convert.ToDateTime(reader_Spe["min_time"]); //mintime
                    DateTime maxTimeValue = Convert.ToDateTime(reader_Spe["max_time"]);
                    TimeSpan overtimeSpe = maxTimeValue - minTimeValue;
                    double totalHours_Spe = overtimeSpe.TotalHours;
                    double roundedNumber_Spe = Math.Round(totalHours_Spe);
                    double total_Spe = totalHours_Spe - roundedNumber_Spe;

                    if (0 <= total_Spe && total_Spe < 0.5)
                    {
                        totalHours_Spe = roundedNumber_Spe  ;
                    }
                    else if (0 > total_Spe)
                    {
                        totalHours_Spe = roundedNumber_Spe - 0.5 ;
                    }
                    if (finishOvertime.Hour < 12)
                    {
                        totalHours_Spe = totalHours_Spe;
                    }
                    else if (finishOvertime.Hour >= 13)
                    {
                        totalHours_Spe = totalHours_Spe - 1;
                    }
                    else if (finishOvertime.Hour == 12)
                    {
                        if (finishOvertime.Minute < 30)
                        {
                            totalHours_Spe = totalHours_Spe;
                        }
                        else
                        {
                            totalHours_Spe = totalHours_Spe - 0.5;
                           
                        }
                    }

                    string editSQL = "";
                    SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                    conn.Open();
                    string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                    SqlCommand cmd = new SqlCommand(selStr, conn);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + totalHours_Spe + "', Status = 'OK', Note='" + Note + "'";
                        editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                    }
                    else
                    {
                        editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                        editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + totalHours_Spe + "','" + Note + "','A','OK')";
                    }
                    if (dr != null)
                    {
                        dr.Close();
                    }
                    SqlCommand comm = new SqlCommand(editSQL, conn);
                    comm.ExecuteNonQuery();
                    conn.Close();
                    gv.EditIndex = -1;
                    BindGV();
                    if (totalHours_Spe < totalHours)
                    {
                        
                        string editSQL1 = "";
                        SqlConnection conn1 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                        conn1.Open();
                        string selStr1 = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        SqlCommand cmd1 = new SqlCommand(selStr1, conn1);
                        SqlDataReader dr1 = cmd1.ExecuteReader();
                        if (dr1.Read())
                        {
                            editSQL1 = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + totalHours_Spe + "', Status = 'NG', Note='" + Note + "'";
                            editSQL1 = editSQL1 + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        }
                        else
                        {
                            editSQL1 = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                            editSQL1 = editSQL1 + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + totalHours_Spe + "','" + Note + "','A','NG')";
                        }
                        if (dr1 != null)
                        {
                            dr1.Close();
                        }
                        SqlCommand comm1 = new SqlCommand(editSQL1, conn1);
                        comm1.ExecuteNonQuery();
                        conn1.Close();
                        gv.EditIndex = -1;
                        BindGV();
                        walert("Actual time data mismatch. Please choose again!!!");
                        
                    }
                    


                }
                reader_Spe.Close();
            }
            else 
            {
                
                //check ot saturday
                string sqlSpe1 = "select sum(Worktime+ Overtime1 + Overtime2 ) as overtime from mf_dayhours where username is not NULL and attdate ='" + F_StartOvertime + "' and userno = '" + UserID + "'";
                SqlCommand cmd1_Spe1 = new SqlCommand(sqlSpe1, connection);
                SqlDataReader reader_Spe1 = cmd1_Spe1.ExecuteReader();
                while (reader_Spe1.Read())
                {
                                       
                    if (!reader_Spe1.IsDBNull(0))
                    {
                        double otValue = Convert.ToDouble(reader_Spe1["overtime"]);
                        if (finishOvertime.Hour < 12)
                        {
                            otValue = otValue;
                        }
                        else if (finishOvertime.Hour >= 13)
                        {
                            otValue = otValue - 1;
                        }
                        else if (finishOvertime.Hour == 12)
                        {
                            if (finishOvertime.Minute < 30)
                            {
                                otValue = otValue;
                            }
                            else
                            {
                                otValue = otValue - 0.5;
                            }
                        }


                        string editSQL = "";
                        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                        conn.Open();
                        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        SqlCommand cmd = new SqlCommand(selStr, conn);
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + otValue + "', Status = 'OK', Note='" + Note + "'";
                            editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        }
                        else
                        {
                            editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                            editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + otValue + "','" + Note + "','A','OK')";
                        }
                        if (dr != null)
                        {
                            dr.Close();
                        }
                        SqlCommand comm = new SqlCommand(editSQL, conn);
                        comm.ExecuteNonQuery();
                        conn.Close();
                        gv.EditIndex = -1;
                        BindGV();
                        if (otValue < totalHours)
                        {
                            
                            string editSQL1 = "";
                            SqlConnection conn1 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                            conn1.Open();
                            string selStr1 = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            SqlCommand cmd1 = new SqlCommand(selStr1, conn1);
                            SqlDataReader dr1 = cmd1.ExecuteReader();
                            if (dr1.Read())
                            {
                                editSQL1 = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + otValue + "', Status = 'NG', Note='" + Note + "'";
                                editSQL1 = editSQL1 + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            }
                            else
                            {
                                editSQL1 = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                                editSQL1 = editSQL1 + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + otValue + "','" + Note + "','A','NG')";
                            }
                            if (dr1 != null)
                            {
                                dr1.Close();
                            }
                            SqlCommand comm1 = new SqlCommand(editSQL1, conn1);
                            comm1.ExecuteNonQuery();
                            conn1.Close();
                            gv.EditIndex = -1;
                            BindGV();
                            walert("Actual time data mismatch. Please choose again!!!");
                        }

                    }
                    else
                    {
                        string editSQL = "";
                        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                        conn.Open();
                        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        SqlCommand cmd = new SqlCommand(selStr, conn);
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Status = 'NG', Note='" + Note + "'";
                            editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        }
                        else
                        {
                            editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                            editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + Note + "','A','NG')";
                        }
                        if (dr != null)
                        {
                            dr.Close();
                        }
                        SqlCommand comm = new SqlCommand(editSQL, conn);
                        comm.ExecuteNonQuery();
                        conn.Close();
                        gv.EditIndex = -1;
                        BindGV();
                        if(startOvertime.Hour > 0 || finishOvertime.Hour > 0 )
                        {
                            walert("No Data!!!");
                            return;
                        }
                    }
                }
                reader_Spe1.Close();
            }
            
        }
        connection.Close();
    }
    protected void GView_RowUpdating(object sender, GridViewUpdateEventArgs e) 
    {
        //int Total = Convert.ToInt32(((TextBox)GView.Rows[e.RowIndex].FindControl("txtTotalQty")).Text.Trim());
        //int UserID = Convert.ToInt32(gv.DataKeys[e.RowIndex].Values[0].ToString());
        int Item = Convert.ToInt32(GView.DataKeys[e.RowIndex].Values[0].ToString());
        string UserID = ((TextBox)GView.Rows[e.RowIndex].FindControl("txtSpeUserID")).Text.Trim();
        string IDName = ((TextBox)GView.Rows[e.RowIndex].FindControl("txtSpeIDName")).Text.Trim();
        string Note = ((TextBox)GView.Rows[e.RowIndex].FindControl("txtSpeNote")).Text.Trim();
        
        string act_StartOvertime = ((TextBox)GView.Rows[e.RowIndex].FindControl("txtSpeAct_StartOvertime")).Text;
        string act_FinishOvertime = ((TextBox)GView.Rows[e.RowIndex].FindControl("txtSpeAct_FinishOvertime")).Text;
        DateTime dact_StartOvertime = DateTime.ParseExact(act_StartOvertime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
        DateTime dact_FinishOvertime = DateTime.ParseExact(act_FinishOvertime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);

        TimeSpan overtimeDuration = dact_FinishOvertime - dact_StartOvertime;

        double totalHours = overtimeDuration.TotalHours;
        double roundedNumber = Math.Round(totalHours);
        double total = totalHours - roundedNumber;

        if (0 <= total && total < 0.5)
        {
            totalHours = roundedNumber;
        }
        else if (0 > total)
        {
            totalHours = roundedNumber - 0.5;
        }
        string editSQL = "";
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string selStr = "select * from VN_AC001_SpeItem where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
        SqlCommand cmd = new SqlCommand(selStr, conn);
        SqlDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            editSQL = "update VN_AC001_SpeItem set UserID='" + UserID + "',IDName='" + IDName + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total=" + totalHours + ", Note='" + Note + "'";
            editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
        }
        else
        {
            editSQL = "insert into VN_AC001_SpeItem(FORM_NO,Item,UserID,IDName,Total,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
            editSQL = editSQL + "'" + UserID + "','" + IDName + "'," + totalHours + ",'A')";
        }
        if (dr != null)
        {
            dr.Close();
        }
        SqlCommand comm = new SqlCommand(editSQL, conn);
        comm.ExecuteNonQuery();
        conn.Close();
        GView.EditIndex = -1;
        BindGView();
    }
    //刪除
    protected void gv_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int Item = Convert.ToInt32(gv.DataKeys[e.RowIndex].Values[0].ToString());
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string editSQL = "delete VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
        SqlCommand comm = new SqlCommand(editSQL, conn);
        comm.ExecuteNonQuery();
        conn.Close();
        this.BindGV();
    }
    protected void GView_RowDeleting(object sender, GridViewDeleteEventArgs e) //23030608
    {
        int Item = Convert.ToInt32(GView.DataKeys[e.RowIndex].Values[0].ToString());
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string editSQL = "delete VN_AC001_SpeItem where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
        SqlCommand comm = new SqlCommand(editSQL, conn);
        comm.ExecuteNonQuery();
        conn.Close();
        this.BindGView();
    }
    protected void GView_RowEditing(object sender, GridViewEditEventArgs e) 
    {
        GView.EditIndex = e.NewEditIndex;
        BindGView();
    }
    protected void GView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e) 
    {
        GView.EditIndex = -1;
        BindGView();
    }
    //新增一行
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        

        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        
        string SQLSTR = "select Item from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "'";
        SqlCommand cmd = new SqlCommand(SQLSTR, conn);
        SqlDataReader myReader = cmd.ExecuteReader();
        int SEQ = 1;
        if (myReader.HasRows)
        {
            while (myReader.Read())
            {
                SEQ = Convert.ToInt32(myReader.GetValue(0));
            }
            SEQ++;
        }
        conn.Close();

        SqlConnection conn2 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn2.Open();
        string editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Ex_StartOvertime,Ex_FinishOvertime,Act_StartOvertime,Act_FinishOvertime,Total,Note,Flag) values('" + txtForm_No.Text + "'," + SEQ + ",";
        editSQL = editSQL + "'ID','Name','2023/05/01 00:00','2023/05/01 00:00','2023/05/01 00:00','2023/05/01 00:00',0,'','A')";
        walert(editSQL);
        SqlCommand comm = new SqlCommand(editSQL, conn2);
        comm.ExecuteNonQuery();
        conn2.Close();
        BindGV();
        
    }
    protected void btnSpeAdd_Click(object sender, EventArgs e) 
    {
        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn.Open();
        string SQLSTR = "select Item from VN_AC001_SpeItem where FORM_NO='" + txtForm_No.Text + "'";
        SqlCommand cmd = new SqlCommand(SQLSTR, conn);
        SqlDataReader myReader = cmd.ExecuteReader();
        int SEQ = 1;
        if (myReader.HasRows)
        {
            while (myReader.Read())
            {
                SEQ = Convert.ToInt32(myReader.GetValue(0));
            }
            SEQ++;
        }
        conn.Close();

        SqlConnection conn2 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
        conn2.Open();
        string editSQL = "insert into VN_AC001_SpeItem(FORM_NO,Item,UserID,IDName,Act_StartOvertime,Act_FinishOvertime,Total,Note,Flag) values('" + txtForm_No.Text + "'," + SEQ + ",";
        editSQL = editSQL + "'ID','Name','','',0,'','A')";
        walert(editSQL);
        SqlCommand comm = new SqlCommand(editSQL, conn2);
        comm.ExecuteNonQuery();
        conn2.Close();
        BindGView();

    }
    //資料匯入
    protected void btnImport_Click(object sender, EventArgs e)
    {
        DataTable dsUpload = new DataTable();
        string filename = "D:\\AresWebRoot\\CS\\VN_AC001\\temp.xls";
        try
        {
            if (!uploadFile.HasFile)
            {
                walert("錯誤:no file");
            }
            try
            {
                uploadFile.SaveAs(filename);
                //Response.Write("byte");
            }
            catch (Exception fe) { Response.Write(fe); walert("111"); File.Delete(filename); }
            string filetype = "xls";
            if (filetype != "xls")
            {
                walert("錯誤:只能提交xls或xlsx文件");
            }
            else
            {
                string connstr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filename + ";Extended Properties='Excel 8.0; HDR=YES; IMEX=1'";
                OleDbConnection connUpload = new OleDbConnection(connstr);
                try
                {
                    connUpload.Open();
                    string strSQL = "SELECT * FROM [Sheet1$]";
                    OleDbDataAdapter oda = new OleDbDataAdapter(strSQL, connUpload);
                    oda.Fill(dsUpload);
                    connUpload.Close();
                    File.Delete(filename);
                }
                catch (Exception ce) { Response.Write(ce); File.Delete(filename); }

                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                conn.Open();
                string SQLSTR = "select Item from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "'";
                SqlCommand cmd = new SqlCommand(SQLSTR, conn);
                SqlDataReader myReader = cmd.ExecuteReader();
                int SEQ = 1;
                while (myReader.Read())
                {
                    SEQ = Convert.ToInt32(myReader.GetValue(0));
                }
                conn.Close();

                for (int i = 0; i < dsUpload.Rows.Count; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        if (dsUpload.Rows[i][j].ToString() == "")
                        {
                            walert("有欄位有空值，不允許匯入！！！");
                            return;
                        }
                    }
                }

                SqlConnection conn2 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                conn2.Open();
                SqlTransaction Tran = conn2.BeginTransaction();

                try
                {
                    for (int i = 0; i < dsUpload.Rows.Count; i++)
                    {
                        string editSQL = "insert into VN_AC001_Item (FORM_NO,Item,UserID,IDName,Ex_StartOvertime,Ex_FinishOvertime,Act_StartOvertime,Act_FinishOvertime,Total,Note,Flag) values('" + txtForm_No.Text + "'," + SEQ++ + ",";
                        editSQL = editSQL + "'" + dsUpload.Rows[i][0].ToString() + "','" + dsUpload.Rows[i][1].ToString() + "','" + dsUpload.Rows[i][2].ToString() + "','" + dsUpload.Rows[i][3].ToString() + "','" + dsUpload.Rows[i][4].ToString() + "','" + dsUpload.Rows[i][5].ToString() + "','" + dsUpload.Rows[i][6].ToString() + "','" + dsUpload.Rows[i][7].ToString() + "','A')";
                        SqlCommand comm = new SqlCommand(editSQL, conn2);
                        //walert(editSQL);
                        //walert("123");
                        comm.Transaction = Tran;
                        comm.ExecuteNonQuery();
                    }
                    Tran.Commit();
                }
                catch (Exception ex)
                {
                    Tran.Rollback();
                    walert(ex.ToString());
                }

                finally
                {
                    conn2.Close();
                }
                BindGV();
                
            }
        }
        catch (Exception ex)
        {
            walert(ex.ToString());
        }
    }

    
    protected void btnExport_Click(object sender, EventArgs e)
    {
        
        gvReport.DataBind();

        Response.ClearContent();
        string excelFileName = "VN_AC001_" + DateTime.Now.ToString("yyyy-MM-dd") + ".xls";
        Response.AddHeader("content-disposition", "attachment;filename=" + Server.UrlEncode(excelFileName));
        Response.ContentType = "application/excel";

        System.IO.StringWriter stringWrite = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
        this.EnableViewState = false;
        gvReport.RenderControl(htmlWrite);
        Response.Write(stringWrite.ToString());
        Response.End();

        
        

    }
    //protected bool isConfirmed = true; //202308 kiem tra xem da confirm hay chua
    protected void btnConfirm_Click(object sender, EventArgs e)
    {

        //isConfirmed = false; // 202308
        for (int i = 0; i <= gv.Rows.Count - 1; i++)
        {
            string Item = gv.DataKeys[i].Value.ToString();
            string UserID = ((Label)gv.Rows[i].FindControl("labUserID")).Text;
            string IDName = ((Label)gv.Rows[i].FindControl("labIDName")).Text;
            string Note = ((Label)gv.Rows[i].FindControl("labNote")).Text;
            string ex_StartOvertime = ((Label)gv.Rows[i].FindControl("labEx_StartOvertime")).Text;
            string ex_FinishOvertime = ((Label)gv.Rows[i].FindControl("labEx_FinishOvertime")).Text;
            string act_StartOvertime = ((Label)gv.Rows[i].FindControl("labAct_StartOvertime")).Text;
            string act_FinishOvertime = ((Label)gv.Rows[i].FindControl("labAct_FinishOvertime")).Text;
            string Total = ((Label)gv.Rows[i].FindControl("labTotal")).Text;
            DateTime dact_StartOvertime = DateTime.ParseExact(act_StartOvertime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
            DateTime dact_FinishOvertime = DateTime.ParseExact(act_FinishOvertime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
            
            string F_StartOvertime = act_StartOvertime.Substring(0, 10);
            string F_FinishOvertime = act_FinishOvertime.Substring(0, 10);
            TimeSpan overtimeDuration = dact_FinishOvertime - dact_StartOvertime;
            DateTime e_startOvertime;
            DateTime e_finishOvertime;
            DateTime startOvertime;
            DateTime finishOvertime;
            DateTime.TryParse(ex_StartOvertime, out e_startOvertime);
            DateTime.TryParse(ex_FinishOvertime, out e_finishOvertime);
            DateTime.TryParse(act_StartOvertime, out startOvertime);
            DateTime.TryParse(act_FinishOvertime, out finishOvertime);
            double totalHours = overtimeDuration.TotalHours;
            double roundedNumber = Math.Round(totalHours);
            double total = totalHours - roundedNumber;

            if (0 <= total && total < 0.5)
            {
                totalHours = roundedNumber;
            }
            else if (0 > total)
            {
                totalHours = roundedNumber - 0.5;
            }
            SqlConnection connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MFBS"].ConnectionString);
            connection.Open();
            
            if (rdoGetType.SelectedValue == "一般加班")
            {
                string query = "SELECT COUNT(*) FROM mf_dayhours WHERE userno = '" + UserID + "' and CONVERT(VARCHAR(20), attdate, 111) = '" + F_StartOvertime + "'";
            SqlCommand command = new SqlCommand(query, connection);
            int count = Convert.ToInt32(command.ExecuteScalar());
            if (count > 0)
            {
                string sql = "select  USERNO, FShiftID,  overtime1, overtime2 from mf_dayhours where userno = '" + UserID + "'and  username is not NULL and attdate =  '" + F_StartOvertime + "' group by FShiftID,USERNO, overtime1, overtime2 ";

                SqlCommand cmd1 = new SqlCommand(sql, connection);
                SqlDataReader reader1 = cmd1.ExecuteReader();

                while (reader1.Read())
                {
                    
                    //if (!reader1.IsDBNull(0))
                    //{

                        double dShift = Convert.ToDouble(reader1["overtime1"]);
                        double nShift = Convert.ToDouble(reader1["overtime2"]);
                        double TShift = nShift - 1;
                        double timeValue;
                        string FShiftID = Convert.ToString(reader1["FShiftID"]);
                        string USERNO = Convert.ToString(reader1["USERNO"]);
                        if (FShiftID == "A1")
                        {
                            if (USERNO.StartsWith("T"))
                            {
                                timeValue = dShift;
                                walert("Please remove seasonal workers from overtime list!!");
                                

                            }
                            else
                            {
                                timeValue = dShift;
                            }
                        }
                        else if (FShiftID == "O3" || FShiftID == "G2")
                        {
                            if (USERNO.StartsWith("T"))
                            {
                                if (nShift > 0)
                                {
                                    timeValue = dShift + TShift;
                                }
                                else
                                {
                                    timeValue = dShift;
                                }
                                walert("Please remove seasonal workers from overtime list!!");
                                
                            }
                            else
                            {
                                timeValue = nShift;
                            }
                        }
                        else
                        {
                            timeValue = dShift;
                        }
                        if (timeValue == 0)
                        {
                            string editSQL = "";
                            SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                            conn.Open();
                            string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            SqlCommand cmd = new SqlCommand(selStr, conn);
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.Read())
                            {
                                editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "',Total1 = '" + timeValue + "' , Note='" + Note + "', Status = 'NG'";
                                editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            }
                            else
                            {
                                editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
                                editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + timeValue + "','" + Note + "','A')";
                            }
                            if (dr != null)
                            {
                                dr.Close();
                            }
                            SqlCommand comm = new SqlCommand(editSQL, conn);
                            comm.ExecuteNonQuery();
                            conn.Close();
                            gv.EditIndex = -1;
                            BindGV();

                        }
                        else if (timeValue > 0)
                        {
                            string editSQL = "";
                            SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                            conn.Open();
                            string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            SqlCommand cmd = new SqlCommand(selStr, conn);
                            SqlDataReader dr = cmd.ExecuteReader();
                            if (dr.Read())
                            {
                                editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + timeValue + "', Status = 'OK', Note='" + Note + "'";
                                editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            }
                            else
                            {
                                editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
                                editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + timeValue + "','" + Note + "','A')";
                            }
                            if (dr != null)
                            {
                                dr.Close();
                            }
                            SqlCommand comm = new SqlCommand(editSQL, conn);
                            comm.ExecuteNonQuery();
                            conn.Close();
                            gv.EditIndex = -1;
                            BindGV();
                            if (timeValue < totalHours)
                            {
                                string editSQL1 = "";
                                SqlConnection conn1 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                                conn1.Open();
                                string selStr1 = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                                SqlCommand cmd3 = new SqlCommand(selStr1, conn1);
                                SqlDataReader dr1 = cmd3.ExecuteReader();
                                if (dr1.Read())
                                {
                                    editSQL1 = "update VN_AC001_Item set  Status = 'NG'";
                                    editSQL1 = editSQL1 + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                                }
                                else
                                {
                                    editSQL1 = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                                    editSQL1 = editSQL1 + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + timeValue + "','" + Note + "','A','NG')";
                                }
                                if (dr1 != null)
                                {
                                    dr1.Close();
                                }
                                SqlCommand comm1 = new SqlCommand(editSQL1, conn1);
                                comm1.ExecuteNonQuery();
                                conn1.Close();
                                gv.EditIndex = -1;
                                BindGV();
                                walert("Actual time data mismatch. Please choose again!!!");
                            }

                        }

                    //}
                    
                }

                reader1.Close();
            }
            else
            {

                string editSQL = "";
                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                conn.Open();
                string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                SqlCommand cmd = new SqlCommand(selStr, conn);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Note='" + Note + "', Status = 'NG'";
                    editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                }
                else
                {
                    editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                    editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + Note + "','A','NG')";
                }
                if (dr != null)
                {
                    dr.Close();
                }
                SqlCommand comm = new SqlCommand(editSQL, conn);
                comm.ExecuteNonQuery();
                conn.Close();
                gv.EditIndex = -1;
                BindGV();
                walert("This ID does not data!!");
                  
            }

            }
            else if (rdoGetType.SelectedValue == "周末加班")
            {
                if (0 <= total && total < 0.5)
                {
                    totalHours = roundedNumber;
                }
                else if (0 > total)
                {
                    totalHours = roundedNumber - 0.5;
                }
                if (finishOvertime.Hour < 12)
                {
                    totalHours = totalHours;
                }
                else if (finishOvertime.Hour >= 13)
                {
                    //2023/11/21
                    if (startOvertime.Hour >= 13)
                    {
                        totalHours = totalHours;
                    }
                    else
                    {
                        if (startOvertime.Hour == 12 && startOvertime.Minute > 0 && startOvertime.Minute <= 30)
                        {
                            totalHours = totalHours - 0.5;
                        }
                        else if (startOvertime.Hour == 12 && startOvertime.Minute > 30)
                        {
                            totalHours = totalHours;
                        }
                        else
                        {
                            totalHours = totalHours - 1;
                        }
                    }
                   // totalHours = totalHours - 1; 
                }
                else if (finishOvertime.Hour == 12)
                {
                    if (finishOvertime.Minute < 30)
                    {
                        totalHours = totalHours;
                    }
                    else if (finishOvertime.Minute >= 30)
                    {
                        totalHours = totalHours - 0.5;
                    }
                }

                string sqlSpe = "select sum(Worktime+ Overtime1 + Overtime2 ) as overtime from mf_dayhours where username is not NULL and attdate ='" + F_StartOvertime + "' and userno = '" + UserID + "'";
                SqlCommand cmd1_Spe = new SqlCommand(sqlSpe, connection);
                SqlDataReader reader_Spe = cmd1_Spe.ExecuteReader();
                while (reader_Spe.Read())
                {


                    if (!reader_Spe.IsDBNull(0))
                    {
                        double otValue = Convert.ToDouble(reader_Spe["overtime"]);
                        if (finishOvertime.Hour < 12)
                        {
                            otValue = otValue;
                        }
                        else if (finishOvertime.Hour >= 13)
                        {
                            otValue = otValue - 1;
                        }
                        else if (finishOvertime.Hour == 12)
                        {
                            if (finishOvertime.Minute < 30)
                            {
                                otValue = otValue;
                            }
                            else
                            {
                                otValue = otValue - 0.5;
                            }
                        }

                        string editSQL = "";
                        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                        conn.Open();
                        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        SqlCommand cmd = new SqlCommand(selStr, conn);
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + otValue + "', Status = 'OK', Note='" + Note + "'";
                            editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        }
                        else
                        {
                            editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag) values('" + txtForm_No.Text + "','" + Item + "',";
                            editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + otValue + "','" + Note + "','A')";
                        }
                        if (dr != null)
                        {
                            dr.Close();
                        }
                        SqlCommand comm = new SqlCommand(editSQL, conn);
                        comm.ExecuteNonQuery();
                        conn.Close();
                        gv.EditIndex = -1;
                        BindGV();
                        if(otValue < totalHours)
                        {
                            string editSQL1 = "";
                            SqlConnection conn1 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                            conn1.Open();
                            string selStr1 = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            SqlCommand cmd1 = new SqlCommand(selStr1, conn1);
                            SqlDataReader dr1 = cmd1.ExecuteReader();
                            if (dr1.Read())
                            {
                                editSQL1 = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Total1 = '" + otValue + "', Status = 'NG', Note='" + Note + "'";
                                editSQL1 = editSQL1 + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                            }
                            else
                            {
                                editSQL1 = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Total1,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                                editSQL1 = editSQL1 + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + Note + "','A','NG')";
                            }
                            if (dr1 != null)
                            {
                                dr1.Close();
                            }
                            SqlCommand comm1 = new SqlCommand(editSQL1, conn1);
                            comm1.ExecuteNonQuery();
                            conn1.Close();
                            gv.EditIndex = -1;
                            BindGV();
                            walert("Actual time data 周末加班 mismatch. Please choose again!!!");
                        }

                    }
                    else
                    {
                        string editSQL = "";
                        SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                        conn.Open();
                        string selStr = "select * from VN_AC001_Item where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        SqlCommand cmd = new SqlCommand(selStr, conn);
                        SqlDataReader dr = cmd.ExecuteReader();
                        
                        if (dr.Read())
                        {
                            editSQL = "update VN_AC001_Item set UserID='" + UserID + "',IDName='" + IDName + "', Ex_StartOvertime='" + ex_StartOvertime + "', Ex_FinishOvertime='" + ex_FinishOvertime + "', Act_StartOvertime='" + act_StartOvertime + "',Act_FinishOvertime='" + act_FinishOvertime + "',Total= '" + totalHours + "', Note='" + Note + "', Status = 'NG'";
                            editSQL = editSQL + "where FORM_NO='" + txtForm_No.Text + "' and Item=" + Item;
                        }
                        else
                        {
                            editSQL = "insert into VN_AC001_Item(FORM_NO,Item,UserID,IDName,Total,Note,Flag,Status) values('" + txtForm_No.Text + "','" + Item + "',";
                            editSQL = editSQL + "'" + UserID + "','" + IDName + "','" + totalHours + "','" + Note + "','A','NG')";
                        }
                        if (dr != null)
                        {
                            dr.Close();
                        }
                        SqlCommand comm = new SqlCommand(editSQL, conn);
                        comm.ExecuteNonQuery();
                        conn.Close();
                        gv.EditIndex = -1;
                        BindGV();
                        walert("No Data 周末加班");
                    }

                }

                reader_Spe.Close();


            }
            connection.Close();
            
        }
       
        
    }
    
    protected void btnExportSpe_Click(object sender, EventArgs e)
    {


        GridView1.DataBind();
        Response.ClearContent();
        string excelFileName = "VN_AC001_" + DateTime.Now.ToString("yyyy-MM-dd") + ".xls";
        Response.AddHeader("content-disposition", "attachment;filename=" + Server.UrlEncode(excelFileName));
        Response.ContentType = "application/excel";

        System.IO.StringWriter stringWrite = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
        this.EnableViewState = false;
        GridView1.RenderControl(htmlWrite);
        Response.Write(stringWrite.ToString());
        Response.End();
        





    }
    protected void btnSpeImport_Click(object sender, EventArgs e) 
    {
        DataTable dsUpload = new DataTable();
        string filename = "D:\\AresWebRoot\\CS\\VN_AC001\\temp.xls";
        try
        {
            if (!FileUpload2.HasFile)
            {
                walert("錯誤:no file");
            }
            try
            {
                FileUpload2.SaveAs(filename);
                //Response.Write("byte");
            }
            catch (Exception fe) { Response.Write(fe); walert("111"); File.Delete(filename); }
            string filetype = "xls";
            if (filetype != "xls")
            {
                walert("錯誤:只能提交xls或xlsx文件");
            }
            else
            {
                string connstr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filename + ";Extended Properties='Excel 8.0; HDR=YES; IMEX=1'";
                OleDbConnection connUpload = new OleDbConnection(connstr);
                try
                {
                    connUpload.Open();
                    string strSQL = "SELECT * FROM [Sheet1$]";
                    OleDbDataAdapter oda = new OleDbDataAdapter(strSQL, connUpload);
                    oda.Fill(dsUpload);
                    connUpload.Close();
                    File.Delete(filename);
                }
                catch (Exception ce) { Response.Write(ce); File.Delete(filename); }

                SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                conn.Open();
                string SQLSTR = "select Item from VN_AC001_SpeItem where FORM_NO='" + txtForm_No.Text + "'";
                SqlCommand cmd = new SqlCommand(SQLSTR, conn);
                SqlDataReader myReader = cmd.ExecuteReader();
                int SEQ = 1;
                while (myReader.Read())
                {
                    SEQ = Convert.ToInt32(myReader.GetValue(0));
                }
                conn.Close();

                for (int i = 0; i < dsUpload.Rows.Count; i++)
                {
                    for (int j = 0; j < 6; j++)
                    {
                        if (dsUpload.Rows[i][j].ToString() == "")
                        {
                            walert("有欄位有空值，不允許匯入！！！");
                            return;
                        }
                    }
                }

                SqlConnection conn2 = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
                conn2.Open();
                SqlTransaction Tran = conn2.BeginTransaction();

                try
                {
                    for (int i = 0; i < dsUpload.Rows.Count; i++)
                    {
                        string editSQL = "insert into VN_AC001_SpeItem (FORM_NO,Item,UserID,IDName,Act_StartOvertime,Act_FinishOvertime,Total,Note,Flag) values('" + txtForm_No.Text + "'," + SEQ++ + ",";
                        editSQL = editSQL + "'" + dsUpload.Rows[i][0].ToString() + "','" + dsUpload.Rows[i][1].ToString() + "','" + dsUpload.Rows[i][2].ToString() + "','" + dsUpload.Rows[i][3].ToString() + "','" + dsUpload.Rows[i][4].ToString() + "','" + dsUpload.Rows[i][5].ToString() + "','A')";
                        SqlCommand comm = new SqlCommand(editSQL, conn2);
                        //walert(editSQL);
                        //walert("123");
                        comm.Transaction = Tran;
                        comm.ExecuteNonQuery();
                    }
                    Tran.Commit();
                }
                catch (Exception ex)
                {
                    Tran.Rollback();
                    walert(ex.ToString());
                }

                finally
                {
                    conn2.Close();
                }
                BindGView();
            }
        }
        catch (Exception ex)
        {
            walert(ex.ToString());
        }

    }
    protected void txtUserID_TextChanged(object sender, EventArgs e)
    {
    }
    protected void GView_RowDataBound(object sender, GridViewRowEventArgs e) 
    {
    }
    protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (this.GetWorkItemID() != null && this.GetWorkItemID() != "")
        {
			//20230816 by Alan_查詢加班單種類;
			string overtimetype = "";
			string UID = this.GetAPI().GetActivityInst(this.GetWorkItem().ActivityInstID).Name;
			SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["GMFORM"].ConnectionString);
			conn.Open();
			string selStr = "select overtimetype from VN_AC001 where FORM_NO='" + txtForm_No.Text + "'";
			SqlCommand cmd = new SqlCommand(selStr, conn);
			SqlDataReader dr = cmd.ExecuteReader();
			
			if (dr.Read())
			{
				overtimetype = dr.GetString(dr.GetOrdinal("overtimetype"));
			}
			conn.Close();
			
			//20230816 by Alan_依加班單種類做隱藏;
			if (overtimetype == "周末加班")
            {
				if (UID == "AgileWork.6" || UID == "AgileWork.162") 
				{
                  e.Row.Cells[5].Visible = false;
                  e.Row.Cells[6].Visible = false;
                  e.Row.Cells[7].Visible = false;
				}
			}
        }
     }
    //FA檢查
    protected void txtItemName_TextChanged(object sender, EventArgs e)
    {
        
    }
    protected void gv_DataBound(object sender, EventArgs e)
    {
        if (gv != null)
        {
            labCount.Text = Convert.ToString(gv.Rows.Count);
        }
    }
    protected void GView_DataBound(object sender, EventArgs e)
    {
        if (GView != null)
        {
            labCal.Text = Convert.ToString(GView.Rows.Count);
        }
    }
    public void walert(string strmsg)
    {
        StringBuilder scriptstring = new StringBuilder();
        scriptstring.Append("<script language=javascript>");
        scriptstring.Append("window.alert('" + strmsg + "');");
        scriptstring.Append("</script>");
        string js = scriptstring.ToString();
        Page.RegisterStartupScript("Setfirstfocus", js);
    }
    
    #endregion

   

}