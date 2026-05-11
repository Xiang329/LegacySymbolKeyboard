# Legacy Symbol Keyboard

這是一個以 C# 開發的小工具，用於重現舊版 Windows 系統中微軟注音輸入法所提供的「標點符號鍵盤」，整體介面、功能大致上都一致。

## 截圖

![Screenshot](./Screenshot/kbd_screenshot.png)

![Demo1](./Screenshot/kbd_demo1.gif)

![Demo2](./Screenshot/kbd_demo2.gif)

## 下載

[Release Page](https://github.com/Xiang329/LegacySymbolKeyboard/releases/download/1.0/LegacySymbolKeyboard.zip)

## 系統需求

[.NET Framework 4.8]

## 使用方式

### 快捷鍵

- `Ctrl + Alt + ，`：針對目前前景視窗切換顯示/關閉標點符號鍵盤
  （僅在「中文（繁體）鍵盤」且為中文模式時會處發。）

### 系統匣操作

1. 執行程式後，會出現在右下角系統匣。
2. 右鍵系統匣圖示可看到：
   - `標點符號(&Y)`：顯示常駐的標點符號鍵盤
   - `快捷鍵(&H)`：啟用/停用快捷鍵來切換標點符號鍵盤
   - `開機啟動(&S)`：
     - `一般使用者權限`：以一般使用者權限開機啟動
     - `系統管理員權限`：以系統管理員權限開機啟動（需要以系統管理員權限執行程式）
     - `停用`：關閉開機自動啟動
   - `重新啟動(&R)`：重新啟動程式（如果程式出現異常）
   - `退出(&E)`：結束程式

## 問題排除

#### 程式無法啟動或閃退

- 請確認已安裝 [.NET Framework 4.8] 以上版本。

#### 快捷鍵沒有反應

- 請確認目前輸入法為「中文（繁體）」且處於中文輸入模式。
- 請確認快捷鍵功能已在系統匣選單中啟用。
- 某些應用程式（如已提高權限的程式）可能會使快捷鍵沒有反應，建議以系統管理員權限執行本程式後再重試。
  - 詳情：[受保護的模式 - Win32 apps | Microsoft Learn](https://learn.microsoft.com/zh-tw/windows/win32/win7appqual/protected-mode)

#### 無法顯示標點符號鍵盤

- 請確認程式仍在執行（檢查系統匣是否有圖示）。
- 透過系統匣右鍵選單中的 `重新啟動(&R)` 重新啟動程式。

#### 開機啟動無效

- 透過系統匣右鍵選單中的 `開機啟動(&S)` 重新設定。

## License

MIT License

[.NET Framework 4.8]: https://dotnet.microsoft.com/zh-tw/download/dotnet-framework
