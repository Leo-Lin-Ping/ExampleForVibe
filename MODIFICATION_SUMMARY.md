# MyDashboardApp 修改總結

## 完成的修改項目

### 1. 電子簽到功能修改 ✅
- **修改內容**: 將打卡類型改為僅能選擇「上班」和「下班」
- **修改檔案**:
  - `Models/ClockInWayType.cs` - 更新 enum 為 ClockIn(上班) 和 ClockOut(下班)
  - `Models/ElectronicSignViewModel.cs` - 移除 ClockInReason，簡化為只有 ClockInWay
  - `Views/ElectronicSign/Index.cshtml` - 簡化 UI，僅顯示上班/下班選項
  - `Controllers/ElectronicSignController.cs` - 更新邏輯

### 2. 表單查詢改為假單查詢 ✅
- **修改內容**: 將通用表單查詢改為專門的假單查詢系統
- **新增檔案**:
  - `Models/LeaveQueryViewModel.cs` - 假單查詢視圖模型
  - `Models/LeaveQueryResultItem.cs` - 假單結果項目模型
  - `Services/ILeaveQueryService.cs` - 假單查詢服務介面
  - `Services/LeaveQueryService.cs` - 假單查詢服務實作
  - `Controllers/LeaveQueryController.cs` - 假單查詢控制器
  - `Views/LeaveQuery/Index.cshtml` - 假單查詢主頁面
  - `Views/LeaveQuery/Details.cshtml` - 假單明細頁面
  - `Views/LeaveQuery/Edit.cshtml` - 假單編輯頁面
- **保留檔案**: 原有的 FormQuery 系列檔案保持不變，兩者可共存

### 3. 電子簽到UI顯示員工資訊 ✅
- **修改內容**: 在電子簽到頁面顯示員工編號、部門、員工姓名
- **修改檔案**:
  - `Models/ElectronicSignViewModel.cs` - 新增 EmployeeNo、Department、EmployeeName 屬性
  - `Views/ElectronicSign/Index.cshtml` - 新增員工資訊卡片區塊
  - `Controllers/ElectronicSignController.cs` - 初始化示範員工資料

### 4. 建立SQLite資料庫 ✅
- **修改內容**: 使用 Entity Framework Core 和 SQLite 建立本地資料庫
- **安裝套件**:
  - Microsoft.EntityFrameworkCore.Sqlite (9.0.10)
  - Microsoft.EntityFrameworkCore.Design (9.0.10)
- **新增檔案**:
  - `Data/AppDbContext.cs` - 資料庫上下文
  - `Data/ClockInRecord.cs` - 打卡記錄實體
  - `Data/LeaveRecord.cs` - 假單記錄實體
- **修改檔案**:
  - `Program.cs` - 註冊 DbContext 和初始化資料庫
  - `appsettings.json` - 新增資料庫連線字串

### 5. 整合SQLite到Services ✅
- **修改內容**: 更新服務層使用 SQLite 資料庫存取
- **修改檔案**:
  - `Services/ElectronicSignService.cs` - 使用 AppDbContext 保存打卡記錄
  - `Services/LeaveQueryService.cs` - 使用 AppDbContext 進行假單 CRUD 操作

## 資料庫結構

### ClockInRecords 資料表
- Id (Guid) - 主鍵
- EmployeeNo (string) - 員工編號
- EmployeeName (string) - 員工姓名
- Department (string) - 部門
- ClockInType (int) - 打卡類型 (0=上班, 1=下班)
- ClockInDateTime (DateTime) - 打卡時間
- CreatedAt (DateTime) - 建立時間

### LeaveRecords 資料表
- Id (Guid) - 主鍵
- FormNo (string) - 假單編號 (唯一)
- EmployeeNo (string) - 員工編號
- EmployeeName (string) - 員工姓名
- Department (string) - 部門
- LeaveType (string) - 假別
- StartDate (DateTime) - 開始日期
- EndDate (DateTime) - 結束日期
- LeaveDays (decimal) - 請假天數
- Reason (string) - 請假原因
- Status (string) - 狀態
- ApprovalNote (string?) - 審核備註
- CreatedDate (DateTime) - 申請日期
- UpdatedDate (DateTime?) - 更新日期

## 資料庫檔案位置
- `mydashboard.db` - 位於專案根目錄

## 執行專案
```bash
cd "c:\Users\pinchenglin\Downloads\converted_dotnet8_2025-11-07 (1)"
dotnet run
```

## 注意事項
1. 資料庫會在首次執行時自動建立
2. 已預先載入 3 筆假單示範資料
3. 電子簽到的員工資訊目前使用示範資料，實際應從登入系統取得
4. FormQuery (原表單查詢) 和 LeaveQuery (新假單查詢) 可同時存在，互不影響

## 待辦事項
- [ ] 整合實際的員工認證系統
- [ ] 實作假單的新增功能
- [ ] 新增打卡記錄查詢功能
- [ ] 實作資料庫遷移機制 (Migrations)
- [ ] 新增資料驗證和錯誤處理
