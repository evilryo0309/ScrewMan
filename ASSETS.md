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

## Unity 放進網頁版的東西 What Unity adds to the web build

上面是這個 repo 裡的檔案。用 Unity 6000.7.1f1 做出網頁版時，Unity 還會放進自己的東西。它們不在這個 repo 裡，也不是我做的。名稱是從做好的網頁版讀出來的。

The table above covers the files in this repository. When Unity 6000.7.1f1 makes the web build, it adds parts of its own. They are not in this repository and I did not make them. The names were read from the finished web build.

| 東西 Part | 在網頁版的哪裡 Where in the build | 所有人 Owner | 授權 Licence | 看得到嗎 Shown in the game |
| --- | --- | --- | --- | --- |
| 預設字型 Default font (`LegacyRuntime`) | `unity default resources` | Unity 附的 [Liberation Sans](https://github.com/liberationfonts/liberation-fonts)，Google 和 Red Hat 所有 Bundled by Unity, owned by Google and Red Hat | OFL 1.1 | 沒有。遊戲只用上面四個字型 No. The game uses only the four fonts above |
| 啟動畫面的標誌 Splash logo (`Splash Screen Unity Logo`) | `globalgamemanagers.assets` | Unity Technologies | [Unity 條款 Unity terms](https://unity.com/legal/editor-terms-of-service/software) | 沒有。啟動畫面關掉了 No. The splash screen is off |
| 預設天空 Default sky (`Default-Skybox`, `Default-Skybox-Cubemap`, `Skybox/Procedural`) | `sharedassets0.assets` | Unity Technologies | [Unity 條款 Unity terms](https://unity.com/legal/editor-terms-of-service/software) | 沒有。鏡頭的背景是單一顏色 No. The camera clears to one flat colour |
| 預設材質 Default material (`Sprites-Default`) | `globalgamemanagers.assets` | Unity Technologies | [Unity 條款 Unity terms](https://unity.com/legal/editor-terms-of-service/software) | 沒有。場景裡沒有 sprite No. The scene has no sprites |
| 內建著色器 Built-in shaders (`unity_builtin_extra`) | `unity_builtin_extra`, `unity default resources` | Unity Technologies | [Unity 條款 Unity terms](https://unity.com/legal/editor-terms-of-service/software) | 遊戲不用它們畫圖，全部用 `Paint.shader` 畫 The game does not draw with them. It draws everything with `Paint.shader` |
| 舊版介面的小圖、浮水印、基本模型 Legacy GUI pictures, watermarks and basic meshes (`unity default resources`) | `unity default resources` | Unity Technologies | [Unity 條款 Unity terms](https://unity.com/legal/editor-terms-of-service/software) | 沒有。遊戲沒有用到 No. The game does not use them |
| 引擎程式 Engine code | `.wasm`, `.framework.js`, `.loader.js` | Unity Technologies | [Unity 條款 Unity terms](https://unity.com/legal/editor-terms-of-service/software) | 不是圖，負責執行遊戲 Not a picture. It runs the game |
