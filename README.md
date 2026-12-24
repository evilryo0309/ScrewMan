# ScrewMan

> A 2D endless runner from 2015, remade in 2026. The rules follow the original build, and all art is redrawn.

2015 年，我做了一款 2D 橫軸跑酷。主角是一支海盜螺絲，一直往右跑，吃金葉子，閃蝸牛、食人花和吊在半空的木板。他長得像螺絲，所以叫 ScrewMan。

2026 年我找到當年的一份舊版，照它的規則重做成瀏覽器遊戲。跳多高、跑多快、地圖怎麼排，都是從舊版量出來的。畫面全部重畫，聲音由程式合成，沒有用到舊版的任何圖片、聲音、音樂或字型。

![海盜螺絲跳過蝸牛、二段跳過食人花、滑壘鑽過木板，沿路吃葉子，速度變成兩倍，最後用完三顆心](docs/play.gif)

**[在瀏覽器裡玩](https://evilryo0309.github.io/demos/screwman/)**，手機和電腦都可以。[作品頁](https://evilryo0309.github.io/work/screwman/)在我的網站上。

## 玩法

- 手機：點螢幕左半邊跳，在空中再點一次是二段跳。按住右半邊滑壘。
- 電腦：空白鍵、↑、W 或滑鼠左鍵跳。按住 ↓、S 或滑鼠右鍵滑壘。M 是靜音。
- 暫停：按右上角的暫停鈕，鍵盤是 Esc 或 P。可以繼續、重新開始，或回到標題。離開網頁再回來也會停在這裡。
- 手機直拿、橫拿都能玩，跑到一半轉手機也能接著跑。
- 蝸牛用跳的。食人花要二段跳。吊著的木板要滑壘，從底下過去。
- 有三顆心。撞到一次少一顆，用完就結束。
- 一片葉子 100 分，跑多遠不算分。葉子排的線就是提示：平的照跑，低的拱形要跳，高的拱形要二段跳。
- 速度每 5 到 10 秒在正常和兩倍之間切換。變快的前一秒，畫面上會出現「加速」。
- 系統設定「減少動態」時，沒有震動、停格和碎片。

### 操作為什麼這樣選

原作用滑鼠玩：左鍵跳，按住右鍵滑壘。它還準備了兩顆觸控按鈕，左下角的跳，右下角的滑壘。重做版把同樣的左右分配搬到每一種裝置上。

| 裝置 | 跳 | 滑壘 | 說明 |
| --- | --- | --- | --- |
| 滑鼠 | 左鍵 | 按住右鍵 | 和原作一樣。遊戲畫面上關掉了瀏覽器的右鍵選單 |
| 觸控 | 點左半邊 | 按住右半邊 | 左右和原作的兩顆按鈕同邊。整個半邊都能按，兩隻拇指各管一件事 |
| 鍵盤 | 空白鍵、↑、W | 按住 ↓、S | 原作不能用鍵盤跳和滑壘，這是新加的 |

## 哪些照原作，哪些改了

| 照 2015 年的版本 | 重做時改的 |
| --- | --- |
| 三顆心，撞到一次少一顆 | 撞到之後有 0.6 秒不會再受傷。原作裡疊在一起的障礙會各扣一顆心 |
| 跳和二段跳的高度和時間 | 太早按的跳只記 0.25 秒。原作會一直記著 |
| 按住滑壘，放開就站起來 | 滑壘時的身體範圍從地面算起，和畫出來的姿勢一致 |
| 蝸牛、食人花、木板和葉子的大小和位置 | 變快之前先提示一秒 |
| 六段手排的地圖，隨機接起來，沒有終點 | 變速固定花 0.7 秒，不受畫面更新率影響。第一次變速從開跑算起 |
| 速度在正常和兩倍之間切換，跳也跟著變快 | 最高分一被超過就更新 |
| 一片葉子 100 分，只有葉子算分 | 沒有選項畫面、音樂清單和離開按鈕 |
| 最高分會留著 | 加了鍵盤、觸控和瀏覽器版 |
| 主角是海盜螺絲：六角頭、螺紋身體、三角帽、眼罩、鉤子和木腿 | 畫面全部重畫，顏色也換了：主角是琥珀色，障礙是紫色，葉子是米白色 |

## 程式怎麼分

| 資料夾 | 內容 | 用到 Unity 嗎 |
| --- | --- | --- |
| `Assets/Kit/Core` | 可以重用的規則：曲線、流程、暫停、分數、圖形、聲音合成 | 沒有 |
| `Assets/Kit/Unity`、`Assets/Kit/Web` | 可以重用的外層：畫圖、觸控、播放、網頁建置 | 有 |
| `Assets/ScrewMan/Rules` | 這個遊戲的規則：主角、障礙、六段地圖、變速、一場遊戲 | 沒有 |
| `Assets/ScrewMan/View` | 把規則畫到螢幕上 | 有 |
| `tools` | 測試、建置、自動試玩 | |

沒有用到 Unity 的資料夾在 `.asmdef` 設了 `noEngineReferences`，不小心用到就編譯不過。

原作有幾個地方很難，重做版沒有把地圖改簡單，改用測試證明過得去。測試裡有一個只看前方障礙的自動玩家，他用正常和兩倍速度各跑過每一段地圖，再在 40 張隨機接出來的地圖上各跑 5 分鐘的路程，一顆心都不能少。

`Assets/Kit` 和畫面風格來自 [Laser Defender](https://github.com/evilryo0309/laser-defender) 的重製版。

### 換一種樣子

畫面全部在一個 `Look` 裡。寫一個新的 `Look`，做成 asset，再到 `ScrewMan.unity` 把它指定給 `Game`。規則、聲音和操作都不用改。現在這個是 `Assets/ScrewMan/View/Dial/DialLook.cs`。

## 自己跑

需要 Unity 6000.7.1f1 加 Web Build Support、Unity CLI (`winget install Unity.CLI`)、Node.js 22 以上和 Chrome。全部在背景執行，不會跳出視窗，也不會動到你的滑鼠。

```sh
node tools/unity-web.mjs check .            # 需要的東西都裝好了嗎
node tools/unity-web.mjs test .             # 規則和畫面的測試
node --test "tools/test/*.test.mjs"         # 工具和素材清單的測試
node tools/unity-web.mjs build . ../web     # 做出網頁版
node tools/play.mjs ../web                  # 在 390 px 的手機畫面用觸控跑 100 公尺，再什麼都不做直到結束
node tools/play.mjs ../web --keys           # 在 1440 px 的畫面換成鍵盤
node tools/play.mjs ../web --mouse          # 換成滑鼠，順便確認右鍵選單沒有跳出來
node tools/pause.mjs ../web                 # 暫停、離開網頁、轉手機，每個按鈕都按過
```

`../web` 是靜態檔案，放到任何網站的任何子路徑都能玩。網址加 `?lang=en` 會換成英文。

改了 `Assets/ScrewMan/Rules/Words.cs` 的字之後，要重跑 `uv run --with fonttools python tools/fonts.py`，字型才會有新的字。

## In English

In 2015 I made a 2D side-scrolling runner. The hero is a pirate screw. He runs right without end, takes golden leaves, and gets past snails, biting plants and planks that hang in the air. He looks like a screw, so the game is called ScrewMan.

In 2026 I found an old build of it and remade it as a browser game that follows its rules. The jump heights, the speeds and the layout of the map were measured from the old build. All art is redrawn and the sound is made by code. No picture, sound, music or font of the old build is used.

**[Play it in the browser](https://evilryo0309.github.io/demos/screwman/?lang=en)**, on a phone or a computer. The [work page](https://evilryo0309.github.io/work/screwman/) is on my site.

**How to play.** On a phone, tap the left half of the screen to jump, tap again in the air for a double jump, and hold the right half to slide. On a computer, jump with space, the up arrow, W or the left mouse button, and slide by holding the down arrow, S or the right mouse button. M mutes. The button in the corner, Esc or P pauses, and so does leaving the page. A phone works upright or sideways, and you can turn it during a run. Jump over a snail, double-jump over a plant, and slide under a plank. There are three hearts, and a hit takes one. A leaf is worth 100 points and nothing else scores. Every 5 to 10 seconds the speed changes between normal and double, with one second of warning before it goes up. Add `?lang=en` to the address to play in English.

**Why these controls.** The original was played with a mouse: the left button jumped and the right button, held, slid. It also had two touch buttons, one at the bottom left to jump and one at the bottom right to slide. The remake keeps the same sides everywhere. A touch anywhere on the left half jumps and a touch held anywhere on the right half slides. The mouse works as it did, with the browser's menu turned off on the game. Jumping and sliding by keys is new.

**Kept from 2015.** Three hearts. The heights and times of the jump and the double jump. Holding to slide. The sizes and places of the snails, plants, planks and leaves. Six hand-built pieces of map joined at random, with no end. The change between normal and double speed. 100 points a leaf. The saved best score. The pirate screw, with his six-sided head, threaded body, three-cornered hat, eyepatch, hook and peg leg.

**Changed in the remake.** After a hit he cannot be hurt for 0.6 seconds, where the original took a heart for each of several obstacles that stood together. A jump pressed too early is remembered for 0.25 seconds and not for ever. His body while sliding is measured from the ground up, as it is drawn. The change of speed is announced, takes 0.7 seconds at any frame rate, and the first one is timed from the start of the run. The best score follows the score as soon as it is beaten. There is no options screen, list of music or quit button. Everything on screen is redrawn in new colours: the hero is amber, the obstacles are purple and the leaves are off-white.

The rules live in assemblies that cannot reference Unity, and the look is one asset that can be swapped. Some places of the original are hard. The map was not made easier. A test proves that it can be passed: an automatic player that only looks at what stands ahead passes each piece at both speeds, then runs the distance of five minutes over 40 random maps at each speed, and may not lose a heart.

## 素材 Assets

每個素材的來源和授權，還有 Unity 放進網頁版的東西，都在 [ASSETS.md](ASSETS.md)。The source and licence of every asset is in [ASSETS.md](ASSETS.md), with the parts Unity adds to the web build.
程式和自製素材用 [MIT 授權](LICENSE)。`Assets/ScrewMan/Fonts` 裡的字型不是我的，用 OFL 1.1，Unity 放進網頁版的東西照 Unity 的條款。The code and my own assets are under the [MIT licence](LICENSE). The fonts in `Assets/ScrewMan/Fonts` are not mine and stay under OFL 1.1, and the parts Unity adds to the web build stay under their own terms.
