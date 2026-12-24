# LWM's Deep Storage

**適用於 RimWorld 1.7 的多重堆疊儲存模組。** 相容的儲存建築可以在每個格子中存放多個物品堆疊，並可選擇為個別儲存單位設定規則。

## 需求

- RimWorld 1.7
- Harmony 3.0（Steam Workshop ID：2009463077）
- 模組 Package ID：`LWM.DeepStorage`

HugsLib 並非遊戲執行時的必要依賴；僅在使用 Debug 組態編譯原始碼時使用。

## 功能

- 提供多重堆疊儲存建築，例如置物架、藥品櫃、餐盤架、籃子、衣架、武器儲物櫃及棧板。
- 可選擇將相容的原版與其他模組儲存建築視為 Deep Storage。
- 可為個別儲存單位設定名稱、最大堆疊數、總重量上限、單件重量上限、內容物顯示、圖示覆蓋模式、預設優先級及允許物品篩選器。
- 全域設定包含存放延遲、延遲倍率、堆疊數倍率、重量限制、動物或機器人使用所需的最低智力，以及內容物顯示和相關介面選項。
- 個別儲存設定會存入模組設定。如果已儲存的篩選器包含目前模組清單中不存在的 ThingDef，載入時只會略過該項目，其他有效篩選項目仍會保留。

## 安裝

1. 從 Steam Workshop 安裝模組，或下載此儲存庫。
2. 將模組資料夾放入 RimWorld 的 `Mods` 資料夾。
3. 啟用 Harmony，並將 Deep Storage 排在 Harmony 之後載入。

## 建置

在 Windows 上從模組根目錄執行 `Build.bat`。

- 需要 .NET SDK 10 或更新版本。
- 專案會使用 RimWorld 1.7 遊戲根目錄中的 `Assembly-CSharp.dll` 和 `UnityStubs.dll`。
- Harmony 3.0 參考路徑為 Workshop 的 `2009463077/1.7/Assemblies/0Harmony.dll`。
- 輸出檔案為 `Assemblies/LWM.DeepStorage.dll`。
- 路徑以專案位置計算，不會寫死特定磁碟代號。

GitHub Actions 會建置相同專案，並在成功後將編譯好的組件提交至儲存庫。

## 遊戲內翻譯

目前包含英文、繁體中文、法文、德文及俄文翻譯。

## 授權與致謝

- 原始模組與主要程式碼：Little White Mouse
- 部分儲存建築圖像經 Skullywag 授權使用
- 武器櫃與武器儲物櫃圖像：sumghai
- Harmony：Pardeike 與 Harmony 專案
- 著作權與授權詳情請參閱 [LICENSE](LICENSE) 及各素材的授權檔案。

## 已知限制

此儲存庫的遷移工作將原始碼結構和建置目標調整為 RimWorld 1.7，並修正個別儲存篩選器的設定載入。仍需在實際遊戲中進行執行期測試。
