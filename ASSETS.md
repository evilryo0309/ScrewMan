# 素材清單 Assets

遊戲裡每一個不是程式碼的檔案都在這裡。`tools/test/assets.test.mjs` 會檢查這張表，少列或多列，測試就不會過。

Every file in the game that is not code. `tools/test/assets.test.mjs` fails when a file is missing here, or listed but gone.

| 檔案 File | 用途 Use | 來源 Source | 授權 Licence |
| --- | --- | --- | --- |
| `Assets/ScrewMan/Fonts/Anybody-ExtraBold.ttf` | 葉子的 +100、刻度上的公尺數 | [Anybody](https://github.com/google/fonts/tree/main/ofl/anybody)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/ScrewMan/Fonts/OFL-anybody.txt) |
| `Assets/ScrewMan/Fonts/AnybodyWide-ExtraBold.ttf` | 分數、遊戲名稱和英文標題 | [Anybody](https://github.com/google/fonts/tree/main/ofl/anybody)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/ScrewMan/Fonts/OFL-anybody.txt) |
| `Assets/ScrewMan/Fonts/NotoSerifTC-Black.ttf` | 中文標題 | [Noto Serif TC](https://github.com/google/fonts/tree/main/ofl/notoseriftc)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/ScrewMan/Fonts/OFL-notoseriftc.txt) |
| `Assets/ScrewMan/Fonts/NotoSansTC-Regular.ttf` | 小字 | [Noto Sans TC](https://github.com/google/fonts/tree/main/ofl/notosanstc)，用 `tools/fonts.py` 切出來 | [OFL 1.1](Assets/ScrewMan/Fonts/OFL-notosanstc.txt) |
| `Assets/ScrewMan/Fonts/OFL-anybody.txt` | Anybody 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/ScrewMan/Fonts/OFL-notoseriftc.txt` | Noto Serif TC 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/ScrewMan/Fonts/OFL-notosanstc.txt` | Noto Sans TC 的授權全文 | 同字型 | OFL 1.1 |
| `Assets/ScrewMan/ScrewMan.unity` | 遊戲場景 | Ian Ho 自製 | Ian Ho |
| `Assets/ScrewMan/View/Dial/DialLook.asset` | 轉盤樣式的字型設定 | Ian Ho 自製 | Ian Ho |
| `Assets/Kit/Unity/Paint.shader` | 畫圖形和字 | Ian Ho 自製 | Ian Ho |
| `Assets/WebGLTemplates/FullPage/index.html` | 網頁外框、載入圓環、分頁圖示 | Ian Ho 自製 | Ian Ho |
| `docs/play.gif` | README 的遊戲畫面 | 用 `tools/play.mjs` 從網頁版錄下 | Ian Ho |

主角、葉子、蝸牛、食人花、木板、愛心和轉盤都是程式畫的圖形，在 `Assets/ScrewMan/View/Dial/DialLook.cs` 和 `Assets/Kit/Unity/Dial.cs`。音效和音樂在開始時由程式合成，音符寫在 `Assets/ScrewMan/Rules/Sounds.cs`。這兩類沒有素材檔。

這個遊戲照 2015 年舊版的規則重做。舊版的圖片、聲音、音樂和字型都沒有放進來，也沒有拿來描。

The hero, the leaves, the snails, the plants, the planks, the hearts and the dial are drawn by code. The sounds and the music are synthesised by code when the game starts. Neither has a file.

The game follows the rules of the 2015 build. No picture, sound, music or font of that build is in this repository, and none was traced.
