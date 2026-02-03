# VN_AC001 - Hệ Thống Đơn Xin Tăng Ca Việt Nam

## Vietnam Overtime Application System

---

## 📋 Mục Lục

1. [Tổng Quan Dự Án](#1-tổng-quan-dự-án)
2. [Cấu Trúc Thư Mục](#2-cấu-trúc-thư-mục)
3. [Database & Tables](#3-database--tables)
4. [Các Trang Web](#4-các-trang-web)
5. [Quy Trình Nghiệp Vụ](#5-quy-trình-nghiệp-vụ)
6. [Chi Tiết Từng Module](#6-chi-tiết-từng-module)
7. [Các Function Quan Trọng](#7-các-function-quan-trọng)

---

## 1. Tổng Quan Dự Án

### 1.1 Mô Tả

Hệ thống quản lý đơn xin tăng ca dành cho nhân viên Việt Nam, được xây dựng trên nền tảng **ASP.NET Web Forms** tích hợp với **Ares Workflow** (AgilePoint BPM) để xử lý quy trình phê duyệt.

### 1.2 Công Nghệ Sử Dụng

| Thành Phần      | Công Nghệ                                   |
| --------------- | ------------------------------------------- |
| Backend         | ASP.NET Web Forms (C#)                      |
| Frontend        | HTML, CSS, JavaScript                       |
| Workflow Engine | Ares/AgilePoint Workflow                    |
| Database        | SQL Server (GMFORM, MFBS, HCP)              |
| Authentication  | Cookie-based (ARESFLOW_USER, ARESFLOW_DEPT) |

### 1.3 Các Loại Tăng Ca

| Loại                        | Mô Tả                         | Bảng Lưu Trữ     |
| --------------------------- | ----------------------------- | ---------------- |
| 一般加班 (Normal Overtime)  | Tăng ca ngày thường           | VN_AC001_Item    |
| 周末加班 (Weekend Overtime) | Tăng ca cuối tuần (Thứ 7, CN) | VN_AC001_Item    |
| 特別加班 (Special Overtime) | Tăng ca bổ sung/đặc biệt      | VN_AC001_SpeItem |

### 1.4 Các Nhà Máy Hỗ Trợ

| SiteID | Tên Nhà Máy     | Mã Phòng Ban Gốc |
| ------ | --------------- | ---------------- |
| 1009   | 越南 (Việt Nam) | V010000000       |
| 4413   | 正鵬            | KE00000          |
| 5453   | 安博            | CE00000          |

---

## 2. Cấu Trúc Thư Mục

```
VN_AC001/
├── VN_Overtime.aspx              # Trang chính - Form đơn xin tăng ca
├── VN_Overtime.aspx.cs           # Code-behind của form chính (2729 dòng)
├── VN_Overtime_Report.aspx       # Trang tra cứu/báo cáo
├── VN_Overtime_Report.aspx.cs    # Code-behind báo cáo (135 dòng)
├── VN_Overtime_Import_GMFORM.aspx     # Trang bảo trì database
├── VN_Overtime_Import_GMFORM.aspx.cs  # Code-behind bảo trì (314 dòng)
├── AFSelectEmployee/             # Module chọn nhân viên
├── Date/                         # Module date picker
├── Scripts/                      # JavaScript files
├── Styles/                       # CSS files
├── css/                          # Additional CSS
├── images/                       # Hình ảnh
├── 加班人員匯入格式.xls           # Template import nhân viên tăng ca thường
└── 補加班匯入格式.xls             # Template import tăng ca đặc biệt
```

---

## 3. Database & Tables

### 3.1 Database Connections

```
ConnectionStrings được cấu hình trong Web.config:
- GMFORM      : Database chính lưu form data
- GMFORM_Report: Database cho báo cáo
- MFBS        : Database hệ thống chấm công (mf_dayhours, mfs_recdata)
- HCP         : Database Oracle nhân sự (GM_PERSONNEL_V)
```

### 3.2 Bảng Dữ Liệu Chính

#### 📊 VN_AC001 (Master Table)

Lưu thông tin header của đơn tăng ca.

| Column           | Type     | Mô Tả                                         |
| ---------------- | -------- | --------------------------------------------- |
| PIID             | varchar  | Process Instance ID (Primary Key từ Workflow) |
| FORM_NO          | varchar  | Mã đơn (VD: VNOverTime_20260128_001)          |
| Initiator        | varchar  | Mã người tạo đơn                              |
| InitiatorName    | nvarchar | Tên người tạo đơn                             |
| ApplyDate        | datetime | Ngày tạo đơn                                  |
| MWIApplicantDept | varchar  | Mã phòng ban                                  |
| ApplyDeptName    | nvarchar | Tên phòng ban                                 |
| MWIApplicant     | varchar  | Mã người đăng ký                              |
| ApplyName        | nvarchar | Tên người đăng ký                             |
| ORG              | nvarchar | Nhà máy (越南/正鵬/安博)                      |
| OVERTIMETYPE     | nvarchar | Loại tăng ca                                  |
| STATUS           | char(1)  | Trạng thái: A=Running, E=End, C=Cancel        |
| ADTYPE           | varchar  | Flag ẩn/hiện (hide/null)                      |

#### 📊 VN_AC001_Item (Normal & Weekend OT Details)

Lưu chi tiết nhân viên tăng ca thường và cuối tuần.

| Column             | Type     | Mô Tả                          |
| ------------------ | -------- | ------------------------------ |
| FORM_NO            | varchar  | FK đến VN_AC001                |
| Item               | int      | Số thứ tự dòng                 |
| UserID             | varchar  | Mã nhân viên                   |
| IDName             | nvarchar | Tên nhân viên                  |
| Ex_StartOvertime   | datetime | Thời gian bắt đầu dự kiến      |
| Ex_FinishOvertime  | datetime | Thời gian kết thúc dự kiến     |
| Act_StartOvertime  | datetime | Thời gian bắt đầu thực tế      |
| Act_FinishOvertime | datetime | Thời gian kết thúc thực tế     |
| Total              | float    | Tổng giờ tăng ca (khai báo)    |
| Total1             | float    | Tổng giờ từ hệ thống chấm công |
| Note               | nvarchar | Lý do tăng ca                  |
| Status             | varchar  | OK/NG (so khớp dữ liệu)        |
| Flag               | char(1)  | A=Active, C=Cancelled          |

#### 📊 VN_AC001_SpeItem (Special OT Details)

Lưu chi tiết tăng ca đặc biệt.

| Column             | Type     | Mô Tả                      |
| ------------------ | -------- | -------------------------- |
| FORM_NO            | varchar  | FK đến VN_AC001            |
| Item               | int      | Số thứ tự dòng             |
| UserID             | varchar  | Mã nhân viên               |
| IDName             | nvarchar | Tên nhân viên              |
| Act_StartOvertime  | datetime | Thời gian bắt đầu thực tế  |
| Act_FinishOvertime | datetime | Thời gian kết thúc thực tế |
| Total              | float    | Tổng giờ tăng ca           |
| Note               | nvarchar | Lý do tăng ca              |
| Flag               | char(1)  | A=Active, C=Cancelled      |

#### 📊 mf_dayhours (MFBS - Dữ liệu chấm công)

Lưu dữ liệu chấm công hàng ngày từ hệ thống MFBS.

| Column    | Mô Tả                       |
| --------- | --------------------------- |
| userno    | Mã nhân viên                |
| username  | Tên nhân viên               |
| attdate   | Ngày chấm công              |
| FShiftID  | Ca làm việc (A1, O3, G2...) |
| overtime1 | Giờ tăng ca ca ngày         |
| overtime2 | Giờ tăng ca ca đêm          |
| Worktime  | Giờ làm việc                |

#### 📊 mfs_recdata (MFBS - Face ID Records)

Lưu dữ liệu quét mặt (dùng cho tăng ca cuối tuần).

| Column  | Mô Tả                                       |
| ------- | ------------------------------------------- |
| userno  | Mã nhân viên                                |
| rectime | Thời gian quét                              |
| DevNo   | Mã thiết bị (9001, 9002 = máy quét Vietnam) |
| eventno | Loại sự kiện (0,1,2)                        |

---

## 4. Các Trang Web

### 4.1 VN_Overtime.aspx - Form Đơn Xin Tăng Ca Chính

#### Giao Diện

```
┌─────────────────────────────────────────────────────────────┐
│  越南加班單 [Overtime Application Form]                      │
├─────────────────────────────────────────────────────────────┤
│ PanHead (Panel Header)                                       │
│  ├── txtForm_No        : Mã đơn (tự sinh, readonly)         │
│  ├── txtInitiator      : Người tạo đơn                      │
│  ├── txtApplyDate      : Ngày tạo                           │
│  ├── txtApplyDept      : Phòng ban                          │
│  ├── txtApply          : Người đăng ký                      │
│  ├── btnSelEmp         : Nút chọn nhân viên                 │
│  └── txtOrg            : Nhà máy                            │
├─────────────────────────────────────────────────────────────┤
│ PanelType (Loại Tăng Ca)                                     │
│  └── rdoGetType        : RadioButtonList                    │
│       ├── 一般加班 [Normal Overtime]                         │
│       ├── 特別加班 [Special Overtime]                        │
│       └── 周末加班 [Sunday Overtime]                         │
├─────────────────────────────────────────────────────────────┤
│ Panel1 (Normal/Weekend OT) - Hiển thị khi chọn 一般/周末     │
│  ├── btnAdd            : Thêm dòng mới                      │
│  ├── uploadFile        : Upload file Excel                  │
│  ├── btnImport         : Import từ Excel                    │
│  ├── btnConfirm        : Xác nhận dữ liệu                   │
│  └── gv (GridView)     : Danh sách nhân viên tăng ca        │
│       ├── Item         : Số thứ tự                          │
│       ├── UserID       : Mã NV (editable)                   │
│       ├── IDName       : Tên NV                             │
│       ├── Ex_StartOvertime   : Bắt đầu dự kiến              │
│       ├── Ex_FinishOvertime  : Kết thúc dự kiến             │
│       ├── Act_StartOvertime  : Bắt đầu thực tế              │
│       ├── Act_FinishOvertime : Kết thúc thực tế             │
│       ├── Total        : Tổng giờ                           │
│       ├── Note         : Lý do                              │
│       └── [Edit/Delete]: Các nút thao tác                   │
├─────────────────────────────────────────────────────────────┤
│ Panel2 (Special OT) - Hiển thị khi chọn 特別加班             │
│  ├── SpeAdd            : Thêm dòng                          │
│  ├── FileUpload2       : Upload Excel                       │
│  ├── SpeImport         : Import                             │
│  └── GView (GridView)  : Danh sách tăng ca đặc biệt         │
├─────────────────────────────────────────────────────────────┤
│ Panel5 (gvReport) - Hiển thị báo cáo export                 │
│ Panel7 (btnExport)     : Nút Export Excel                   │
├─────────────────────────────────────────────────────────────┤
│ PanelFile (Upload Đính Kèm)                                  │
│  ├── ffUpload          : AFFileField control                │
│  ├── btnUpload         : Nút upload                         │
│  └── gvUploadFile      : Danh sách file đã upload           │
├─────────────────────────────────────────────────────────────┤
│ PanelControl (Điều Khiển Workflow)                           │
│  ├── gvSignRecord      : Lịch sử ký duyệt                   │
│  ├── txtSign           : Ô nhập ý kiến                      │
│  ├── labActivity       : Bước hiện tại                      │
│  ├── btnCreate         : Gửi đơn (Submit)                   │
│  ├── btnApprove        : Phê duyệt                          │
│  ├── btnReturnCosign   : Trả lại người ký thêm              │
│  ├── btnReject         : Từ chối                            │
│  ├── btnSave           : Lưu tạm                            │
│  ├── btnCancel         : Hủy đơn                            │
│  ├── ddlStep           : Chọn bước trả về                   │
│  ├── btnStep           : Trả về bước đã chọn                │
│  ├── txtCosignUser     : Người ký thêm                      │
│  ├── btnSelEmpCosign   : Chọn người ký thêm                 │
│  └── btnCosign         : Gửi ký thêm                        │
└─────────────────────────────────────────────────────────────┘
```

#### Các Control Quan Trọng

| Control ID   | Type                   | Mô Tả                                     |
| ------------ | ---------------------- | ----------------------------------------- |
| rdoGetType   | WFRadioButtonList      | Chọn loại tăng ca, trigger PostBack       |
| gv           | GridView               | Grid tăng ca thường, cho phép Edit/Delete |
| GView        | GridView               | Grid tăng ca đặc biệt                     |
| gvUploadFile | GridView               | Danh sách file đính kèm                   |
| gvSignRecord | GridView               | Lịch sử phê duyệt                         |
| ffUpload     | AFFileField            | Custom control upload file                |
| btnCreate    | AFCreateProcInstButton | Tạo process workflow                      |
| btnApprove   | AFApproveButton        | Phê duyệt workflow                        |
| btnReject    | AFRejectButton         | Từ chối workflow                          |

---

### 4.2 VN_Overtime_Report.aspx - Trang Tra Cứu

#### Giao Diện

```
┌─────────────────────────────────────────────────────────────┐
│  越南加班單 [Vietnamese overtime Report]                     │
├─────────────────────────────────────────────────────────────┤
│ Bộ lọc tìm kiếm:                                             │
│  ├── bsdBeginDate, bsdEndDate : Khoảng ngày                 │
│  ├── txtApplyName    : Tên người đăng ký                    │
│  ├── txtForm_No      : Mã đơn                               │
│  ├── ddlStatus       : Trạng thái (全部/流程中/已完成/已取消) │
│  ├── rdoFAType       : Loại tăng ca                         │
│  └── btnSearch       : Nút tìm kiếm                         │
├─────────────────────────────────────────────────────────────┤
│ lbtnMTIndex : Link đến trang Import (chỉ hiện cho V010003030)│
├─────────────────────────────────────────────────────────────┤
│ gvCustReport (GridView) - Kết quả tra cứu:                   │
│  ├── [Select]        : Link mở chi tiết đơn                 │
│  ├── ORG             : Nhà máy                              │
│  ├── FORM_NO         : Mã đơn                               │
│  ├── ApplyName       : Người đăng ký                        │
│  ├── ApplyDeptName   : Phòng ban                            │
│  ├── ApplyDate       : Ngày đăng ký                         │
│  └── STATUS          : Trạng thái (được format hiển thị)    │
└─────────────────────────────────────────────────────────────┘
```

---

### 4.3 VN_Overtime_Import_GMFORM.aspx - Bảo Trì Dữ Liệu

#### Mục Đích

- Đồng bộ dữ liệu từ Workflow vào bảng GMFORM
- Ẩn/hiện các đơn tăng ca cuối tuần và đặc biệt

#### Giao Diện

```
┌─────────────────────────────────────────────────────────────┐
│  維護GMFORM上的Index Table                                   │
├─────────────────────────────────────────────────────────────┤
│  ├── btnSearchGMFLOW   : Tìm kiếm dữ liệu từ Workflow       │
│  ├── chkDeleteOLD      : Checkbox "清除舊資料"               │
│  ├── btnUpdateGMFLOW   : Cập nhật vào GMFORM                │
│  └── lbtnBack          : Quay lại trang Report              │
├─────────────────────────────────────────────────────────────┤
│  gvFlow (GridView)     : Hiển thị kết quả                   │
└─────────────────────────────────────────────────────────────┘
```

---

## 5. Quy Trình Nghiệp Vụ

### 5.1 Workflow Phê Duyệt

```
┌──────────┐     ┌───────────────┐     ┌────────────────┐
│  START   │────▶│   Applicant   │────▶│ Dept Manager   │
│          │     │   (AgileWork) │     │ (AgileWork.6)  │
└──────────┘     └───────────────┘     └───────┬────────┘
                                               │
                        ┌──────────────────────┴──────────┐
                        ▼                                 ▼
                  ┌──────────┐                    ┌──────────────┐
                  │ DH=false │                    │   DH=true    │
                  │ (Skip)   │                    │Division Head │
                  └────┬─────┘                    │(AgileWork.162)│
                       │                          └──────┬───────┘
                       │                                 │
                       ▼                                 ▼
                 ┌─────────────────────────────────────────┐
                 │           HR Check (HRCHECK)            │
                 └─────────────────┬───────────────────────┘
                                   │
                                   ▼
                 ┌─────────────────────────────────────────┐
                 │           HR Approval (VNHR)            │
                 └─────────────────┬───────────────────────┘
                                   │
                                   ▼
                 ┌─────────────────────────────────────────┐
                 │            Handle (Handle)              │
                 └─────────────────┬───────────────────────┘
                                   │
                                   ▼
                             ┌──────────┐
                             │   END    │
                             └──────────┘
```

### 5.2 Luồng Xử Lý Form Chính

```
1. User truy cập VN_Overtime.aspx
   │
2. Page_Load: Khởi tạo form, load dữ liệu
   │
3. User chọn loại tăng ca (rdoGetType)
   │
4. User thêm nhân viên (Add/Import)
   │
5. User nhấn [Confirm] để validate với dữ liệu chấm công
   │
6. User upload file đính kèm
   │
7. User nhấn [送出/Apply] để gửi đơn
   │
8. Workflow chuyển đến người phê duyệt tiếp theo
   │
9. Người phê duyệt: [核准/Approve] hoặc [退回/Reject]
   │
10. Lặp lại bước 8-9 cho đến khi hoàn tất
```

---

## 6. Chi Tiết Từng Module

### 6.1 VN_Overtime.aspx.cs - Code Behind Chính

#### Region: CommonCode (Line 55-676)

| Function                  | Mô Tả                                |
| ------------------------- | ------------------------------------ |
| `InitializeComponent()`   | Khởi tạo AFWebUIControl cho workflow |
| `enableControl()`         | Điều khiển hiển thị nút theo quyền   |
| `HandleReadOnlyControl()` | Set readonly cho các textbox         |
| `ValidationLoginUser()`   | Kiểm tra quyền truy cập từ mail link |
| `UploadFile()`            | Upload và hiển thị file đính kèm     |
| `DeleteFile()`            | Xóa file đính kèm                    |
| `SaveSignData()`          | Lưu ý kiến phê duyệt (built-in)      |
| `SaveSignDataGM()`        | Lưu ý kiến phê duyệt (custom)        |
| `setConsignBack()`        | Set flag cho ký thêm                 |
| `getprevActivity()`       | Load danh sách bước trả về           |
| `ConsignLevel()`          | Xác định cấp ký thêm (0/1/2)         |
| `AllNodeRC()`             | Đệ quy tìm các node chưa ký          |
| `GetinitiatorInfo()`      | Load thông tin người tạo đơn         |
| `GetData()`               | Load dữ liệu từ CustomAttrs          |
| `SaveData()`              | Lưu dữ liệu vào CustomAttrs          |
| `CheckGV()`               | Validate dữ liệu grid thường         |
| `CheckSpeGV()`            | Validate dữ liệu grid đặc biệt       |
| `CheckT()`                | Check nhân viên mùa vụ (T%)          |

#### Region: Flow Button Code (Line 678-1088)

| Function                  | Mô Tả                         |
| ------------------------- | ----------------------------- |
| `Page_Load()`             | Khởi tạo form, bind data      |
| `btnSignRecord_Click()`   | Hiển thị lịch sử ký duyệt     |
| `lbtnFlow_Click()`        | Mở popup trạng thái workflow  |
| `btnStep_Click()`         | Trả đơn về bước đã chọn       |
| `btnCosign_Click()`       | Gửi ký thêm                   |
| `btnReturnCosign_Click()` | Trả lại người ký thêm         |
| `btnCreate_Click()`       | **Gửi đơn mới** (quan trọng!) |
| `btnApprove_Click()`      | Phê duyệt đơn                 |
| `btnReject_Click()`       | Từ chối đơn                   |
| `btnSave_Click()`         | Lưu tạm đơn                   |
| `btnCancel_Click()`       | Hủy đơn                       |

#### Region: Flow Code (Line 1090-1200)

| Function      | Mô Tả                               |
| ------------- | ----------------------------------- |
| `getDeptID()` | Đệ quy tìm phòng ban cấp 2/3        |
| `setFlow()`   | **Set biến workflow** (quan trọng!) |

#### Region: Form Code (Line 1205-2728)

| Function                    | Mô Tả                                  |
| --------------------------- | -------------------------------------- |
| `btnSelEmp_Click()`         | Xử lý chọn nhân viên                   |
| `btnUpload_Click()`         | Upload file                            |
| `gvUploadFile_RowCommand()` | Xóa file                               |
| `BindGV()`                  | Load data vào grid thường              |
| `BindGView()`               | Load data vào grid đặc biệt            |
| `gv_RowUpdating()`          | **Cập nhật dòng + validate chấm công** |
| `gv_RowDeleting()`          | Xóa dòng                               |
| `btnAdd_Click()`            | Thêm dòng mới                          |
| `btnImport_Click()`         | Import từ Excel                        |
| `btnExport_Click()`         | Export ra Excel                        |
| `btnConfirm_Click()`        | **Xác nhận tất cả dòng + validate**    |
| `walert()`                  | Hiển thị JavaScript alert              |

---

### 6.2 Logic Validate Dữ Liệu Chấm Công

#### 6.2.1 Tăng Ca Thường (一般加班)

```csharp
// Query dữ liệu chấm công từ mf_dayhours
SELECT USERNO, FShiftID, overtime1, overtime2
FROM mf_dayhours
WHERE userno = 'UserID' AND attdate = 'Date'

// Logic xử lý theo ca:
- A1 (Ca ngày): overtime = overtime1
- O3/G2 (Ca đêm): overtime = overtime2
- Check nhân viên mùa vụ: USERNO.StartsWith("T") → Reject

// So sánh:
- Total (khai báo) <= overtime (chấm công) → Status = OK
- Total > overtime → Status = NG
```

#### 6.2.2 Tăng Ca Cuối Tuần (周末加班)

```csharp
// Ưu tiên check Face ID trước:
SELECT MIN(rectime), MAX(rectime)
FROM mfs_recdata
WHERE DevNo IN ('9001', '9002') AND userno = 'UserID' AND rectime = 'Date'

// Nếu không có Face ID, check mf_dayhours:
SELECT SUM(Worktime + Overtime1 + Overtime2) as overtime
FROM mf_dayhours
WHERE attdate = 'Date' AND userno = 'UserID'

// Trừ 1 giờ nghỉ trưa nếu finish >= 13:00
```

---

## 7. Các Function Quan Trọng

### 7.1 btnCreate_Click() - Gửi Đơn

```csharp
// 1. Validate có dữ liệu tăng ca
if (rdoGetType.SelectedValue == "一般加班" && labCount.Text == "0")
    → Alert: "Please add normal overtime data!"

// 2. Validate đã Confirm
if (CheckGV() == false)
    → Alert: "還沒點 Confirm 確認或者 User 賬號錯誤"

// 3. Validate có file đính kèm
if (labFile.Text == "0")
    → Alert: "請上傳附件!!!"

// 4. Set workflow variables
setFlow();

// 5. Tạo Process Instance hoặc Complete WorkItem
if (this.GetWorkItemID() == null)
    this.AFCreateProcInst("VN_AC001", piname, ...);
else
    this.AFCompleteWorkItem();
```

### 7.2 setFlow() - Set Biến Workflow

```csharp
// Xác định ApplyLevel theo cấp phòng ban
if (GM.chkDeptLevel(txtApplyDept.Text, "3"))
    ApplyLevel1 = "3;2;1;0"  // Skip cấp 5,4
else
    ApplyLevel1 = "5;4;3;2;1;0"

// Set flag DH (Division Head) cho Vietnam factory
if (txtOrg.Text == "越南")
    HR = GM.getPositionUser("VNAC001", "VNHR")
    HRCHECK = GM.getPositionUser("VNAC001", "HRCHECK")
    Handle = GM.getPositionUser("VNAC001", "Handle")
    isCustoms = true
    IsCS = true
```

### 7.3 gv_RowUpdating() - Cập Nhật Dòng

```csharp
// 1. Parse datetime và tính total hours
TimeSpan overtimeDuration = dact_FinishOvertime - dact_StartOvertime;
double totalHours = Math.Round(overtimeDuration.TotalHours * 2) / 2; // Làm tròn 0.5

// 2. Query dữ liệu chấm công
if (rdoGetType.SelectedValue == "一般加班")
    → Query mf_dayhours
else if (rdoGetType.SelectedValue == "周末加班")
    → Query mfs_recdata hoặc mf_dayhours

// 3. So sánh và update status
if (totalHours <= usernoValue)
    Status = "OK"
else
    Status = "NG"
```

### 7.4 btnConfirm_Click() - Xác Nhận Tất Cả

```csharp
// Loop qua tất cả dòng trong GridView
for (int i = 0; i <= gv.Rows.Count - 1; i++)
{
    // Get data từ labels
    string UserID = ((Label)gv.Rows[i].FindControl("labUserID")).Text;

    // Query và validate với hệ thống chấm công
    // Update Status = OK/NG vào database
}
```

---

## 📝 Ghi Chú Quan Trọng

1. **Cookie Authentication**: Hệ thống sử dụng cookie `ARESFLOW_USER` và `ARESFLOW_DEPT` để xác thực người dùng.

2. **Giới hạn thời gian tăng ca**:
   - Normal OT: 5am-8am hoặc 5pm-8pm
   - Weekend OT: Cả ngày, trừ 1h nghỉ trưa nếu vượt 13:00

3. **Nhân viên mùa vụ**: UserID bắt đầu bằng "T" sẽ bị từ chối.

4. **Face ID Device**: Máy quét Vietnam có DevNo = '9001', '9002'.

5. **Workflow Template**: `VN_AC001` được sử dụng cho tất cả các loại tăng ca.

---

_Document generated: 2026-01-28_
