🔥 完整工程 Prompt

請產生一個 Windows Forms App (.NET Framework 4.7.2) 專案完整程式碼，專案名稱為：

TenrenDeploymentInstaller

🎯 功能需求

此專案是一個「安裝主程式」，執行時需完成以下動作：

【主程式功能】
1️⃣ 下載檔案

從以下網址下載：

http://pos.tenren.com.tw:999/upload/tenrendp.zip

下載位置：

%APPDATA%\tenrendp.zip

請使用：

WebClient 或 HttpClient

顯示下載進度條（ProgressBar）

錯誤處理完整

2️⃣ 解壓縮

將下載完成的 tenrendp.zip 解壓縮到：

%APPDATA%\tenrendp\

若資料夾存在需覆蓋。

3️⃣ 建立 script.bat

在：

%APPDATA%\tenrendp\

產生一個 script.bat

【script.bat 內容需求】

請產生完整 BAT 內容，包含：

功能 1：檢查更新版本

讀取以下網址的 version.json：

http://pos.tenren.com.tw:999/upload/version.json

version.json 格式為：

{
  "version": "1.0.5",
  "url": "http://pos.tenren.com.tw:999/upload/tenrendp.zip"
}

將目前本機版本儲存在：

%APPDATA%\tenrendp\local.version

若遠端版本 > 本機版本：

下載新的 zip

覆蓋解壓

更新 local.version

功能 2：複製捷徑到桌面

將以下檔案：

%APPDATA%\tenrendp\bi.lnk
%APPDATA%\tenrendp\nidin.lnk
%APPDATA%\tenrendp\pos.lnk

複製到：

%USERPROFILE%\Desktop\

若存在則覆蓋。

功能 3：加入排程

將 script.bat 加入 Windows 工作排程：

每日早上 10:00 執行

排程名稱：TenrenDPUpdater

若已存在則覆蓋

請使用 schtasks 指令完成。

功能 4：extend.bat

若存在：

%APPDATA%\tenrendp\extend.bat

則執行：

call extend.bat

若不存在則跳過。

【WinForms UI需求】

畫面需包含：

Label（顯示狀態）

ProgressBar

安裝按鈕

流程：

按下安裝 → 自動執行上述所有步驟 → 顯示完成訊息