# Đồng Xanh (Green Fields) — context cho agent

Game nông trại 3D góc nhìn thứ 3, Unity 6000.7.1f1 + URP, cho PC và Web. Phạm vi MVP: Level 1–5.

## ĐỌC SKILL `farm-game-unity-mvp` TRƯỚC KHI CODE

`.claude/skills/farm-game-unity-mvp/SKILL.md` (project skill `farm-game-unity-mvp`, có lịch sử trong git)
là **nguồn sự thật** của dự án. Nó ghi cả thiết kế gameplay lẫn **hướng code ban đầu**. Tóm tắt các mục:

| Mục SKILL.md | Nội dung | Dùng khi |
| --- | --- | --- |
| 1 | Mục tiêu MVP, những gì phải có và danh sách **"Cắt khỏi bản 1"** (không code, không stub) | Trước khi thêm tính năng |
| 2 | Công nghệ và **quy ước code**: namespace `GreenFields.*`, một class public mỗi file, `[SerializeField] private`, số cân bằng trong ScriptableObject, logic là C# thuần, `IClock` thay `Time.time`, giao tiếp qua event, không `FindObjectOfType` lúc chạy, không đếm giờ trong `Update` của từng ô | Mọi lần viết code |
| 3–4 | Cấu trúc thư mục và kiến trúc dự kiến: `ServiceLocator`, `Inventory`, `Wallet`, `XpSystem`, `UnlockService`, `TimerService`, `GameEvents`, `SaveService`, các thư mục `Farming/Animals/Production/Economy/Progression` | Khi tách hoặc refactor |
| 5 | Nhân vật nam và nữ dùng chung rig, không rẽ nhánh gameplay theo giới tính. Điều khiển, camera, `IInteractable` + `PlayerInteractor`, giữ E để làm nhiều ô | Phần người chơi, camera, tương tác |
| 6–7 | Định nghĩa `ItemDef/CropDef/RecipeDef/LevelDef` và **bảng số cân bằng** (cây, gà, chế biến, bảng level, kinh tế, ô đất) | Sửa số, thêm nội dung |
| 8–9 | Thời gian offline lưu bằng timestamp UTC đích. Định dạng save, autosave, `version` và migrate | Thời gian, lưu và tải |
| 10–11 | Tutorial 9 bước, danh sách UI cần có | UI, hướng dẫn |
| 12 | Lộ trình M0–M7 và quy tắc mỗi mốc: test EditMode cho logic mới, không sửa số trong code, chạy hết test trước khi xong | Lên kế hoạch |
| 13 | **Checklist nghiệm thu MVP** | Kiểm tra trước khi báo xong |

Khi code hiện tại và SKILL.md mâu thuẫn, **hỏi lại người dùng** thay vì tự đoán. Đừng tự ý refactor theo
SKILL.md, cũng đừng tự ý viết lại SKILL.md theo code.

### Code hiện tại lệch khỏi hướng ban đầu ở đâu

Bản chạy được hiện tại được viết gọn để kịp chạy hết vòng lặp Level 1–5, nên khác kiến trúc ở mục 2–4 và 6:

| SKILL.md dự kiến | Code hiện tại |
| --- | --- |
| Nhiều service tách riêng (`Inventory`, `Wallet`, `XpSystem`, `UnlockService`, `TimerService`, `GameEvents`) + `ServiceLocator` | Gộp hết vào một class `Core/Farm.cs`. Event chỉ có `Farm.LevelUp` và `Farm.QuestDone` |
| ScriptableObject cho từng `ItemDef/CropDef/RecipeDef/LevelDef` | Một `Balance` dạng mảng song song theo **chỉ số vật phẩm** (`Data/Balance.json` → `Data/Farm.asset`) |
| uGUI + TextMeshPro | UI Toolkit dựng bằng code (SKILL.md cho phép "UI Toolkit tuỳ chọn, nhưng thống nhất một loại") |
| `IInteractable`, `PlayerInteractor`, `CharacterSpawner` | `FarmView.Spot` (tên + chỉ số) và `GameBootstrap.Use()` rẽ nhánh theo `spot.name` |
| Prefab cho Plot, Coop, Bakery… | Cảnh dựng bằng code lúc chạy (`FarmView`, `FarmDecor`, `Art`) |
| Một class public mỗi file | `GameBootstrap` và `FarmView` là partial class, chia nhiều file |
| Namespace con `GreenFields.Farming`, `GreenFields.Economy`… | Chỉ có `GreenFields`, `GreenFields.Core`, `GreenFields.Editor` |

Những điểm **đã theo đúng** SKILL.md:
- Logic C# thuần, test được.
- `IClock` và timestamp UTC, có offline progress.
- Save ghi file tạm rồi đổi tên, có `version`, autosave 30 s.
- Input System với hai map Player và UI.
- Cinemachine ThirdPersonFollow: vai lệch 0.5, pitch −10…60°, zoom 4–10 m, `AvoidObstacles` để camera không xuyên vật.
- Đi 3.5 m/s, chạy 6 m/s.
- Số cân bằng của mục 7, tutorial mục 10, giữ E để làm nhiều ô.

Tiến độ theo lộ trình mục 12: M0–M6 đã có đủ tính năng. M7 đã có tutorial, popup lên cấp, âm báo, build Web
và Linux, cùng hệ thống nhiệm vụ cấp 1–5 để người mới không bị kẹt.
Checklist mục 13 **chưa được dò lại toàn bộ**. Khi cần báo "xong MVP", đi qua từng dòng của checklist.

Game nguyên bản, chỉ lấy cảm hứng từ thể loại farming. Không dùng tên, nhân vật, hình ảnh, âm thanh hay UI
sao chép từ game thương mại (ví dụ Hay Day). Khi người dùng nói "giống Hay Day", hiểu là "tươi sáng, dễ nhìn"
và tự thiết kế.

Người dùng viết tiếng Việt. Trả lời bằng tiếng Việt. Mọi chữ trong game cũng bằng tiếng Việt.

## Workspace và git

- Các nhánh nằm trong worktree riêng ở `/home/hoanganh/orca/workspaces/game-new-bie-test-astrad-63/<nhánh>`.
  Code mới nhất ở `feat-continue-with-function`. `feat-init` là bản cũ hơn.
- Repo chỉ có `Initial commit` (rỗng). Toàn bộ code đang untracked. Chỉ commit khi người dùng yêu cầu.
- `.gitignore` bỏ qua `Library/ Temp/ Logs/ UserSettings/ Builds/ *.csproj *.sln`.

## Chạy, kiểm thử, build

```bash
./Tools/unity.sh open        # mở Editor
./Tools/unity.sh prepare     # Green Fields → Prepare project (nạp Balance.json, tạo prefab, scene, pipeline)
./Tools/unity.sh EditMode    # test logic → Logs/EditMode.xml
./Tools/unity.sh PlayMode    # test tích hợp → Logs/PlayMode.xml
./Tools/unity.sh web         # build WebGL → Builds/Web
```

- Batch mode **không chạy được khi Editor đang mở cùng thư mục** (project bị khoá). Khi đó:
  - Chỉ kiểm tra biên dịch: dùng Roslyn của Unity với file `.rsp` mà Bee đã sinh. Chạy từ thư mục project
    vì đường dẫn trong `.rsp` là tương đối:
    `Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk/dotnet exec .../DotNetSdk/sdk/10.0.303/Roslyn/bincore/csc.dll /nostdlib /noconfig @<rsp>`
    với `Library/Bee/artifacts/2400b0aE.dag/GreenFields.rsp`, đổi `-out:` sang thư mục tạm.
  - Chạy test hoặc build bản chạy: chép `Assets Packages ProjectSettings Library` sang thư mục tạm,
    xoá `Library/*.lock` rồi chạy Unity batch mode trên bản sao.
- Ưu tiên Unity MCP khi đã kết nối (mục cuối).
- Play trong Editor: từ cảnh Untitled thì `PlayFromBoot` tự chạy Boot. Hoặc mở `Scenes/Boot.unity`.
- Save: `~/.config/unity3d/GreenFields/Đồng Xanh/save_slot0.json`, dùng chung cho Editor và bản build Linux.

## Cấu trúc code (`Assets/_Project`)

Một assembly runtime `GreenFields` (`Scripts/GreenFields.asmdef`, tham chiếu Cinemachine và InputSystem).
`AssemblyInfo.cs` mở `internal` cho hai assembly test. Hầu hết kiểu là `internal`.

| File | Vai trò |
| --- | --- |
| `Scripts/Core/Farm.cs` | **Toàn bộ logic gameplay thuần C#** (không MonoBehaviour): kho, xu, XP và lên cấp, ô đất, gà, trạm chế biến, khách mua lẻ, đơn xe tải, tutorial (`Lesson`), nhiệm vụ (`Quests`, `Note`). Test được bằng `IClock` giả. |
| `Scripts/Core/SaveData.cs` | Dữ liệu lưu, serialize bằng `JsonUtility`. Mọi thời gian là unix giây UTC (`ready`, `nextVisitor`, `refresh`…). |
| `Scripts/Core/SaveService.cs` | Ghi file tạm rồi `File.Replace`. `Migrate` chỉ nhận `version == 1`. Web gọi `FlushFarm` (IndexedDB). |
| `Scripts/Core/IClock.cs` | `IClock.Now` (unix giây) + `SystemClock`. Không dùng `Time.time` cho tiến trình. |
| `Scripts/Data/Balance.cs` | Lớp số cân bằng, đọc từ `Data/Balance.json`. |
| `Scripts/Data/FarmConfig.cs` | ScriptableObject `Data/Farm.asset`: Balance + input + font + shader + 2 prefab nhân vật. |
| `Scripts/GameBootstrap.cs` | MonoBehaviour duy nhất của mỗi scene (partial class, chia nhiều file). Điều hướng scene, tick 4 lần/giây, autosave 30 s, xử lý tương tác `Use()`. |
| `Scripts/UI/Hud.cs` | HUD: cấp và XP, xu, thanh hạt, prompt, toast, nhãn nổi trên đối tượng, mũi tên mục tiêu (`Goal`), la bàn. |
| `Scripts/UI/QuestCard.cs` | Thẻ hướng dẫn và nhiệm vụ (thu gọn được, nhớ bằng `PlayerPrefs["QuestsFolded"]`). |
| `Scripts/UI/Menus.cs` | Helper UI (`Box`, `Text`, `Btn`, `Fill`, `RoundBox`), menu chính, chọn nhân vật, mọi popup `Panel(name)`. |
| `Scripts/UI/ItemSlots.cs` | Ô vật phẩm và icon vẽ bằng `Painter2D` (`DrawItem`). |
| `Scripts/Player/FarmView.cs` | Dựng cảnh bằng code, danh sách `Spot` tương tác, cập nhật mô hình ô đất và gà, ngắm mục tiêu (`Aim`, `PointedPlot`). |
| `Scripts/Player/FarmDecor.cs` | Trang trí: nhà kho, silo, máy kéo, cối gió, vườn táo, bù nhìn, `Grow()` các giai đoạn cây. |
| `Scripts/Player/Art.cs` | Tạo mesh low-poly (`Facets`), cache material theo mã màu hex (`Paint`), helper `Part/Oval/Round/Cone/Beam/Group`, `Tint(hex)`. |
| `Scripts/Player/PlayerMotor.cs` | `CharacterController` + Cinemachine `ThirdPersonFollow` (pitch −10…60°, zoom 4–10 m, đi 3.5 m/s, chạy 6 m/s). |
| `Scripts/Player/Farmer.cs` | Thân nhân vật dựng bằng hình khối, tạo dáng đi, chạy, tưới. Nữ có `braid`. Hai prefab khác nhau chỉ ở ngoại hình. |
| `Editor/BuildFarm.cs` | Menu **Green Fields → Prepare project / Build Web**. |
| `Editor/BalanceSync.cs` | Khi `Balance.json` được nhập lại thì tự chép sang `Farm.asset`. |
| `Editor/FarmerRig.cs`, `Editor/PlayFromBoot.cs` | Rig nhân vật, tự chạy Boot khi Play từ Untitled. |
| `Tests/EditMode/FarmTests.cs` | Test logic `Farm` (FarmTests tự là `IClock`). |
| `Tests/PlayMode/*.cs` | Boot vào menu. Chuột chọn hạt trên ô đất. |

Scene: `Boot → MainMenu → CharacterSelect → Farm`. Mọi scene chỉ chứa một GameObject có `UIDocument` +
`GameBootstrap`. Cảnh 3D được dựng lúc chạy, không có model hay prefab trong scene.

## Dữ liệu và chỉ số vật phẩm

Số cân bằng nằm trong `Data/Balance.json`. **Runtime đọc `Data/Farm.asset`, không đọc JSON.** Sau khi sửa JSON,
`BalanceSync` tự đồng bộ khi Editor nhập lại file, hoặc chạy Prepare project. Nếu sửa khi Editor đóng, kiểm tra
`Farm.asset` đã có dữ liệu mới. Không viết số cân bằng vào code.

Vật phẩm là chỉ số trong các mảng `names/sell/cost/unlock` (và `start`, `stock`):

| 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Lúa mì | Ngô | Đậu nành | Trứng | Bánh mì | Cám gà | Bánh ngô | Rìu | Xẻng | Hạt lúa mì | Hạt ngô | Hạt đậu nành |

- 0–2 là nông sản (kho Nông sản). 3–6 là sản phẩm (kho Sản phẩm). Hạt (9–11) và dụng cụ (7–8) không chiếm chỗ.
- `seconds/amount/xp` có 7 phần tử, theo chỉ số 0–6: thời gian lớn hoặc làm, sản lượng, XP.
- `recipes[i-4]` là công thức của sản phẩm 4, 5, 6. `inputs[k]` là số vật phẩm k cần dùng.
- `levels` là tổng XP cần cho cấp 1..5. `plots`, `capacity`, `hens` theo cấp. `features` là chữ trong bảng mở khoá.
- `quests`: `{level, kind, item, count, coins, text}`. `kind`: 0 = thu được `item` (thu hoạch, trứng, nhận thành
  phẩm; `count` tính theo đơn vị), 1 = bán cho khách mua lẻ, 2 = giao đơn xe tải, 3 = dọn ô bằng rìu hoặc xẻng,
  4 = cho gà ăn. `item: -1` là món bất kỳ. Thưởng chỉ là xu, không cộng XP, để giữ đúng nhịp lên cấp.
- Ô đất: `obstacle` = −1 (cỏ, dọn miễn phí), 0 (đất trống), 7 (gốc cây, cần Rìu), 8 (đá, cần Xẻng).
  `crop` = −1 nếu trống. `ready` = 0 nghĩa là đã gieo nhưng chưa tưới.
- Gà: `hens[i]` = 0 nghĩa là đói, ngược lại là thời điểm đẻ trứng.

## Tiến trình và nhiệm vụ

- Tutorial cấp 1 có 9 bước (`S.step` 0..8, `S.count`). Xong thì `step = 9` và người chơi được cộng đủ XP để lên cấp 2.
  Nút "Bỏ qua hướng dẫn" chỉ đặt `step = 9`.
- Khi `step >= 9`, thẻ nhiệm vụ hiện các nhiệm vụ của cấp hiện tại (`Farm.Quests`). Chỉ nhiệm vụ đúng cấp mới
  được tính. `Farm.Quest` là nhiệm vụ đầu tiên chưa xong. `Hud.Goal()` và `QuestStation()` dùng nó để đặt mũi tên
  vàng và la bàn.
  (Lỗi cũ: sau tutorial khung nhiệm vụ biến mất từ cấp 2. Đã sửa bằng hệ thống này.)
- Cấp 2: Ngô, Lò bánh mì, khách mua lẻ. Cấp 3: Máy xay, 9 ô, 3 gà. Cấp 4: xe tải 3 đơn, kho 75.
  Cấp 5: đậu nành, bánh ngô, 6 ô mở rộng có gốc cây và đá. Lên cấp được `level × 10` xu.

## UI và đồ hoạ

- UI là **UI Toolkit dựng hoàn toàn bằng code** (không UXML hay USS ngoài theme `Art/Farm.tss`). Font DejaVu Sans
  (có ký tự tiếng Việt, ✓ ★ ▸ ▾ mũi tên). Không dùng emoji vì font không có.
- Ảnh tham chiếu tầm 1280×720 (`Data/Panel.asset`, ScaleWithScreenSize).
- Bảng màu trong code (mã hex, chuyển bằng `Art.Tint`):
  - Popup và nút cũ: `Ink 153D35` (nền tối), `Milk FFF5DA` (chữ), `Gold FFD065`, `Mint 297960` (nút).
  - HUD và thẻ nhiệm vụ tươi sáng (`QuestCard.cs`): `Paper FFF8E3` (nền kem), `Bark 5B3A1E` (chữ nâu),
    `Orange F7931E` (dải tiêu đề, việc đang làm), `Leafy 5DBB46` (đã xong), `Sky 38A9E8` (XP), `Straw EBD9A8`,
    vàng xu `FFD84D`. Kiểu chung là `Sunny()`: bo góc, viền và viền dưới dày hơn để tạo khối.
- Đồ hoạ 3D low-poly flat-shaded, **tất cả dựng bằng C# lúc chạy**, không có model ngoài. Màu là chuỗi hex
  truyền vào `Art.Part/Oval/Round/Cone`. `solid: true` bật collider (layer 8) cho vật cản.
  Phong cách tham khảo Low Poly Farm Pack (reodesuxz), nhưng tự dựng.
  Ảnh xem nhanh: `Farm.png` (toàn cảnh), `Field.png` (từ ruộng).
- Bố cục sân: ruộng 3×N ô quanh gốc toạ độ (ô cách nhau 2 m), Hạt giống (−5, −3), Thùng bán (5, −3),
  Lò bánh mì (−6, 3), Máy xay (−6, 7), Xe tải (6, 7), Khách (0, −10), chuồng gà (8.6, 3) và gà ở x = 6.
  Người chơi xuất phát ở (−0.9, −4).
- Âm thanh: một tiếng chuông tổng hợp lúc chạy (`chime`).

## Quy ước khi sửa code

- Style hiện tại **rất gọn**: tên ngắn, nhiều câu lệnh trên một dòng, ít khoảng trắng trong file UI. Giữ đúng
  style của file đang sửa.
- Logic mới cho vào `Farm` (thuần, test được) kèm test EditMode. MonoBehaviour và UI chỉ là lớp mỏng.
- Không thêm tính năng nằm trong danh sách "Cắt khỏi bản 1" của SKILL.md (thời tiết, NPC AI, multiplayer, IAP…).
- Khi thêm trường vào `SaveData`, save cũ phải vẫn đọc được: `JsonUtility` bỏ qua trường thiếu, nên chuẩn hoá
  trong constructor `Farm` (xem cách xử lý `S.quests`).
- Input qua `Data/Controls.inputactions`: map `Player` (Move, Run, Orbit, Look, Zoom, ClickTarget, Use)
  và `UI` (Bag, Pause). Không dùng `Input.GetKey`.

## Unity MCP

- Gói `com.unity.ai.assistant` 2.23.0-pre.2. Bridge bật trong **Project Settings → AI → Unity MCP Server**.
  Kết nối lần đầu cần chọn **Allow** trong Pending Connections.
- Claude Code: server `UnityMCP` là stdio `~/.unity/relay/relay_linux --mcp` (scope local của repo chính).
  Đừng trỏ tới `http://127.0.0.1:8080/mcp`: cổng 8080 thường là `python3 -m http.server` phục vụ bản Web build,
  và sẽ trả lỗi 501.
- Codex: `codex mcp add unity_mcp -- "$HOME/.unity/relay/relay_linux" --mcp`.
- Log relay: `Logs/relay.txt`. Bridge đang chạy có file trong `~/.unity/mcp/connections/`.
