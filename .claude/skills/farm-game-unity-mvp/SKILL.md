---
name: farm-game-unity-mvp
description: Hướng dẫn agent code game nông trại 3D góc nhìn thứ 3 bằng Unity (C#), chọn nhân vật nam/nữ, phạm vi MVP level 1–5.
---

# Skill: Game nông trại Unity – MVP Level 1–5

Tài liệu này là "nguồn sự thật" cho mọi agent viết code cho dự án. Đọc hết trước khi code. Khi có mâu thuẫn giữa code hiện có và tài liệu này, **hỏi lại** thay vì tự đoán.

Tên làm việc của game: **"Đồng Xanh"** (Green Fields). Đây là game **nguyên bản**, chỉ lấy cảm hứng từ thể loại farming (vòng lặp trồng → chế biến → bán/giao đơn). **Không** dùng tên, nhân vật, hình ảnh, âm thanh, logo hay UI sao chép từ bất kỳ game thương mại nào (ví dụ Hay Day). Mọi asset phải tự làm hoặc có license rõ ràng (CC0, Unity Asset Store có quyền dùng).

---

## 1. Mục tiêu MVP

Kiểm chứng vòng lặp cốt lõi trong ~20–30 phút chơi đầu:

> Di chuyển nhân vật → dọn đất → gieo hạt → tưới → chờ → thu hoạch → cho gà ăn / chế biến → bán hoặc giao đơn → nhận tiền + XP → lên level → mở khoá nội dung mới.

**Bản 1 phải có**
- Chọn nhân vật **Nam** hoặc **Nữ** khi tạo game mới (lưu vào save).
- Điều khiển nhân vật 3D **góc nhìn thứ 3** (camera sau lưng, xoay được).
- Lưới ô đất: dọn chướng ngại, gieo hạt, tưới nước, thu hoạch.
- 3 cây trồng với thời gian chín chênh lệch rõ: 30 giây / 2 phút / 5 phút.
- 1 loại vật nuôi (gà) + 2 trạm chế biến (Lò bánh mì, Máy xay thức ăn).
- Thanh XP, bảng mở khoá theo level, cửa hàng hạt giống, thùng bán, khách mua lẻ, bảng đơn xe tải.
- Lưu/tải: tiền, XP, level, kho, trạng thái từng ô đất/chuồng/máy, nhân vật đã chọn.

**Cắt khỏi bản 1** (không code, không tạo stub): thời tiết/mùa vụ, NPC có lịch trình AI, hệ thống trang trí, chợ người chơi/mạng xã hội, multiplayer, IAP, quảng cáo, thú cưng, tàu/mỏ/câu cá.

---

## 2. Công nghệ & quy ước

| Hạng mục | Lựa chọn |
|---|---|
| Engine | Unity 6 LTS (hoặc 2022.3 LTS nếu máy yếu), 3D, **URP** |
| Ngôn ngữ | C# (.NET Standard 2.1) |
| Input | **Input System** package (không dùng `Input.GetKey` cũ) |
| Camera | **Cinemachine 3** (`CinemachineCamera` + `CinemachineOrbitalFollow` / Third Person Follow) |
| Nhân vật | `CharacterController` + Animator (Humanoid) |
| UI | uGUI + TextMeshPro (UI Toolkit tuỳ chọn, nhưng thống nhất một loại) |
| Lưu game | JSON (`JsonUtility` hoặc Newtonsoft Json) vào `Application.persistentDataPath` |
| Test | Unity Test Framework: EditMode cho logic thuần, PlayMode cho tích hợp |
| Nền tảng đích | PC (bàn phím + chuột). Mobile là bước sau, nhưng không viết code khoá cứng vào bàn phím |

**Quy ước code**
- Namespace gốc: `GreenFields.*` (ví dụ `GreenFields.Farming`, `GreenFields.Economy`).
- Một class public / một file, tên file = tên class.
- Field serialize: `[SerializeField] private` + property đọc. Không để field public.
- **Dữ liệu cân bằng game nằm trong ScriptableObject**, không hard-code số trong MonoBehaviour.
- Logic (tính thời gian, XP, kho, đơn hàng) viết thành **class C# thuần** để test được; MonoBehaviour chỉ là lớp mỏng nối với scene.
- Thời gian dùng interface `IClock` (UTC, `DateTime`/unix seconds), **không** dùng `Time.time` cho tiến trình cây/máy, để hỗ trợ offline progress và test.
- Giao tiếp giữa hệ thống qua event C# (`GameEvents`) hoặc ScriptableObject event channel; tránh `FindObjectOfType` trong runtime.
- Không dùng `Update()` để đếm giờ từng ô đất. Một `TimerService` tick ~4 lần/giây hoặc so sánh timestamp khi cần hiển thị.

---

## 3. Cấu trúc thư mục

```
Assets/_Project/
  Art/            (Models, Materials, Textures, Animations, UI sprites)
  Audio/
  Data/           (ScriptableObject asset: Crops, Products, Recipes, Buildings, Levels, Characters)
  Prefabs/        (Player_Male, Player_Female, Plot, Chicken, Coop, Bakery, FeedMill, Shop, SellBin, TruckBoard...)
  Scenes/         (Boot, MainMenu, CharacterSelect, Farm)
  Scripts/
    Core/         (GameBootstrap, ServiceLocator, IClock, GameEvents, SaveService)
    Data/         (định nghĩa ScriptableObject)
    Player/       (PlayerMotor, PlayerInteractor, PlayerAnimator, CharacterSpawner)
    CameraRig/
    Farming/      (Plot, PlotLogic, ObstacleLogic)
    Animals/      (Coop, AnimalLogic)
    Production/   (ProductionBuilding, ProductionQueue)
    Economy/      (Inventory, Wallet, Shop, SellBin, WalkInBuyer, TruckOrders)
    Progression/  (XpSystem, UnlockService, Tutorial)
    UI/
  Tests/
    EditMode/
    PlayMode/
```

---

## 4. Kiến trúc tổng quát

```
GameBootstrap (scene Boot)
 ├─ SaveService        load/save JSON, autosave
 ├─ IClock             SystemClock (runtime) / FakeClock (test)
 ├─ Inventory          kho (silo cho nông sản, barn cho sản phẩm) – có sức chứa
 ├─ Wallet             tiền xu
 ├─ XpSystem           cộng XP, phát event LevelUp
 ├─ UnlockService      đọc LevelDef, trả lời "đã mở khoá X chưa?"
 ├─ TimerService       tick tiến trình cây / gà / máy
 └─ GameEvents         OnItemChanged, OnCoinsChanged, OnXpGained, OnLevelUp, OnOrderCompleted...
Farm scene
 ├─ Player (prefab Nam/Nữ do CharacterSpawner tạo)
 ├─ CinemachineCamera (third person)
 ├─ PlotGrid → nhiều Plot
 ├─ Coop → Chicken
 ├─ Bakery, FeedMill (ProductionBuilding)
 ├─ SeedShop, SellBin, WalkInBuyer, TruckOrderBoard
 └─ HUD
```

Các service đăng ký vào một `ServiceLocator` đơn giản (hoặc VContainer nếu team đã quen). Không dùng singleton tĩnh rải rác.

---

## 5. Nhân vật & góc nhìn thứ 3

### 5.1 Chọn nhân vật Nam / Nữ
- `CharacterDef` (ScriptableObject): `id` ("male"/"female"), `displayName`, `prefab`, `portrait`.
- Hai prefab **dùng chung**: cùng Humanoid Avatar rig, cùng `AnimatorController`, cùng script `PlayerMotor` + `PlayerInteractor`. Chỉ khác mesh/material/chiều cao. Mọi logic gameplay **không được** rẽ nhánh theo giới tính.
- Màn `CharacterSelect`: hiển thị 2 nhân vật xoay trên bục, nút chọn, ô nhập tên trang trại, nút "Bắt đầu". Lưu `characterId` + `farmName` vào save.
- `CharacterSpawner` ở scene Farm đọc `characterId` từ save và instantiate prefab tương ứng tại `PlayerSpawnPoint`, rồi gán `Follow`/`LookAt` cho Cinemachine.
- Có nút "Đổi nhân vật" trong menu Cài đặt (không mất tiến trình).

### 5.2 Điều khiển
| Hành động | Bàn phím/chuột | Ghi chú |
|---|---|---|
| Di chuyển | WASD | Hướng theo camera (forward của camera chiếu lên mặt phẳng XZ) |
| Chạy | Shift giữ | tốc độ đi 3.5 m/s, chạy 6 m/s |
| Xoay camera | Giữ chuột phải + kéo | hoặc tự xoay khi di chuyển chuột nếu khoá con trỏ |
| Zoom | Cuộn chuột | khoảng cách 4–10 m |
| Tương tác | E hoặc chuột trái vào đối tượng đang highlight | |
| Mở kho | Tab / I | |
| Menu | Esc | |

Định nghĩa trong một file `.inputactions` với action map `Player` và `UI`, để sau này thêm gamepad/touch không phải sửa logic.

### 5.3 Camera
- Cinemachine third-person: offset vai (0.5, 1.6, -5), damping nhẹ, giới hạn pitch -10°…60°.
- Bật **camera collision** (Cinemachine Deoccluder) để không xuyên tường/nhà.
- Nhân vật quay mặt theo hướng di chuyển (slerp ~10/s), không quay theo camera khi đứng yên.

### 5.4 Tương tác
- `PlayerInteractor` tìm đối tượng `IInteractable` gần nhất trong bán kính 2 m phía trước (OverlapSphere + ưu tiên góc nhìn).
- Đối tượng gần nhất được **highlight** (outline/emission) và hiện prompt nổi: "E – Thu hoạch Lúa mì".
- `IInteractable`:
  ```csharp
  public interface IInteractable {
      string GetPrompt(PlayerContext ctx);   // "" = không tương tác được
      bool CanInteract(PlayerContext ctx);
      void Interact(PlayerContext ctx);
      Transform InteractPoint { get; }
  }
  ```
- Mỗi tương tác kích hoạt animation phù hợp (`Plant`, `Water`, `Harvest`, `Feed`, `Interact`) và khoá di chuyển ngắn (0.4–0.8 s).
- Gieo/thu hoạch nhiều ô: giữ E và đi qua các ô liền kề sẽ áp dụng liên tục (tiện cho người chơi, nên có từ bản 1).

---

## 6. Dữ liệu (ScriptableObject)

```csharp
public enum ItemCategory { Crop, AnimalProduct, Processed, Tool }

[CreateAssetMenu(menuName = "GreenFields/Item")]
public class ItemDef : ScriptableObject {
    public string id; public string displayName; public Sprite icon;
    public ItemCategory category;
    public int sellPrice;      // giá bán ở thùng bán
    public int unlockLevel;
}

[CreateAssetMenu(menuName = "GreenFields/Crop")]
public class CropDef : ScriptableObject {
    public ItemDef produce; public int seedCost; public int growSeconds;
    public int yield; public int harvestXp; public int unlockLevel;
    public GameObject[] stagePrefabs; // mầm / lớn / chín
}

[CreateAssetMenu(menuName = "GreenFields/Recipe")]
public class RecipeDef : ScriptableObject {
    public ItemAmount[] inputs; public ItemAmount output;
    public int craftSeconds; public int xp; public int unlockLevel;
}

[CreateAssetMenu(menuName = "GreenFields/Level")]
public class LevelDef : ScriptableObject {
    public int level; public int xpToReach;       // tổng XP tích luỹ cần để đạt level này
    public UnlockEntry[] unlocks;                 // id công trình/cây/tính năng
    public int extraPlots;                        // ô đất thêm khi đạt level
    public ItemAmount[] rewards; public int rewardCoins;
}
```

Tất cả bảng số ở mục 7 phải được nhập thành asset trong `Data/`, **không** viết vào code.

---

## 7. Nội dung & cân bằng (giá trị khởi điểm, chỉnh được)

### 7.1 Cây trồng
| Cây | Mở khoá | Giá hạt | Thời gian | Sản lượng | XP thu hoạch | Giá bán/đơn vị |
|---|---|---|---|---|---|---|
| Lúa mì | L1 | 1 | 30 s | 2 | 1 | 2 |
| Ngô | L2 | 3 | 2 phút | 2 | 2 | 5 |
| Đậu nành | L5 | 5 | 5 phút | 2 | 3 | 8 |

### 7.2 Vật nuôi
| Vật nuôi | Mở khoá | Thức ăn | Thời gian | Sản phẩm | XP | Giá bán |
|---|---|---|---|---|---|---|
| Gà | L1 (1 chuồng, 1 gà; L3 thêm 2 gà) | 1 Cám gà | 1 phút | 1 Trứng | 2 | 8 |

Cám gà: L1–L2 chỉ mua ở cửa hàng (4 xu/cái). Từ L3 tự làm ở Máy xay.

### 7.3 Chế biến
| Trạm | Mở khoá | Công thức | Thời gian | XP | Giá bán |
|---|---|---|---|---|---|
| Lò bánh mì | L2 | 3 Lúa mì → 1 Bánh mì | 1 phút | 4 | 14 |
| Máy xay thức ăn | L3 | 2 Lúa mì + 1 Ngô → 3 Cám gà | 1 phút | 2 | 3 (cám) |
| Lò bánh mì (công thức 2) | L5 | 2 Ngô + 1 Trứng → 1 Bánh ngô | 3 phút | 7 | 26 |

Mỗi trạm có hàng chờ **3 slot** (MVP), chạy tuần tự. Thành phẩm nằm ở trạm cho tới khi người chơi lại lấy (thu về kho).

### 7.4 Bảng level
| Level | Tổng XP cần | Cách lên level (thiết kế) | Mở khoá | Vòng lặp chính |
|---|---|---|---|---|
| 1 | 0 | Hoàn thành hướng dẫn (~15 XP) | 6 ô đất, Lúa mì, Chuồng gà + 1 gà, Kho (silo 50) | Gieo → tưới → thu lúa mì; cho gà ăn → lấy trứng |
| 2 | 15 | XP từ thu hoạch, bán lẻ cho khách | Ngô, Lò bánh mì (Bánh mì), Khách mua lẻ | Trồng ngô; dùng lúa mì làm bánh mì |
| 3 | 50 | Đạt mốc XP | Máy xay thức ăn, +3 ô đất (9), +2 gà | Tự làm cám thay vì mua → tối ưu chuỗi sản xuất |
| 4 | 110 | Hoàn thành đơn xe tải | Bảng đơn xe tải (3 đơn cùng lúc), Kho nâng lên 75 | Cân bằng bán lẻ lấy tiền vs giao đơn lấy XP |
| 5 | 200 | Đạt mốc XP mở rộng | Đậu nành, Bánh ngô, Rìu + Xẻng (dọn đất), Vùng mở rộng 6 ô | Dọn vùng đất mới → mở rộng trang trại, chốt MVP |

Phần thưởng lên level: `level * 10` xu + 1 vật phẩm (L5: 2 Rìu + 2 Xẻng). Hiện popup "Lên cấp!" liệt kê mở khoá.

### 7.5 Kinh tế khởi đầu
- Tiền khởi đầu: 50 xu. Kho khởi đầu: 4 Lúa mì, 2 Cám gà.
- Thùng bán (SellBin): bán ngay theo `sellPrice`, không XP.
- Khách mua lẻ (L2+): 1 khách đến mỗi 90 s (tối đa 2 đứng chờ), muốn 1–3 món đã mở khoá, trả `sellPrice * 1.3`, +1 XP mỗi món. Có thể từ chối.
- Đơn xe tải (L4+): 3 đơn hiển thị trên bảng; mỗi đơn 2–3 loại hàng, số lượng lớn hơn. Thưởng = tổng `sellPrice * 1.1` xu + XP = tổng `sellPrice * 0.5` (làm tròn lên). Huỷ đơn → đơn mới sau 60 s. Đơn chỉ sinh ra từ vật phẩm đã mở khoá.

### 7.6 Ô đất & chướng ngại
- Trạng thái ô: `Locked → Obstacle → Empty → Planted (chưa tưới) → Growing → Ready`.
- Ô ban đầu L1 có 2 bụi cỏ: dọn **miễn phí** bằng tương tác (dạy thao tác dọn).
- Vùng mở rộng L5: đá (cần 1 Xẻng) và gốc cây (cần 1 Rìu). Dọn xong +1 XP và ô thành `Empty`.
- **Tưới nước**: sau khi gieo, cây chỉ bắt đầu lớn khi được tưới (nhân vật cầm bình tưới, vô hạn nước trong MVP). Đồng hồ chín tính từ lúc tưới.
- Thu hoạch: thêm `yield` vào kho; nếu kho đầy thì **không** thu và báo "Kho đầy".

---

## 8. Logic thời gian & offline

```csharp
public class PlotLogic {
    public PlotState State; public string CropId; public long ReadyAtUnix;
    public void Water(CropDef crop, IClock clock) {
        if (State != PlotState.Planted) return;
        ReadyAtUnix = clock.UnixNow + crop.growSeconds; State = PlotState.Growing;
    }
    public void Refresh(IClock clock) {
        if (State == PlotState.Growing && clock.UnixNow >= ReadyAtUnix) State = PlotState.Ready;
    }
    public float Progress01(CropDef crop, IClock clock) { /* cho thanh tiến trình */ }
}
```

- Mọi thứ có thời gian (ô đất, gà, trạm chế biến, khách, đơn xe) lưu **timestamp UTC đích**, không lưu "còn bao nhiêu giây".
- Khi load game: gọi `Refresh` cho tất cả → cây/máy chạy tiếp như khi offline.
- Không cho chỉnh giờ hệ thống gian lận ở MVP (chấp nhận rủi ro), nhưng tách `IClock` để sau thay bằng giờ server.

---

## 9. Lưu / tải

```csharp
[Serializable] public class SaveData {
    public int version = 1;
    public string characterId; public string farmName;
    public int coins; public int xp; public int level;
    public List<ItemStack> inventory;
    public List<PlotSave> plots;          // id, state, cropId, readyAtUnix
    public List<AnimalSave> animals;      // id, fed, readyAtUnix
    public List<BuildingSave> buildings;  // id, queue, outputs
    public List<OrderSave> truckOrders; public List<BuyerSave> buyers;
    public int tutorialStep; public long savedAtUnix;
}
```
- File: `persistentDataPath/save_slot0.json`. Ghi ra file tạm rồi đổi tên (tránh hỏng file khi crash).
- Autosave: mỗi 30 s, khi lên level, khi `OnApplicationPause(true)` / `OnApplicationQuit`.
- Có trường `version` + hàm migrate cho các bản sau.
- Menu chính: "Tiếp tục" (nếu có save), "Game mới" (cảnh báo ghi đè), "Thoát".

---

## 10. Hướng dẫn (Tutorial) Level 1

Dạng chuỗi bước, mỗi bước có mũi tên chỉ đối tượng 3D + câu hướng dẫn ngắn; hoàn thành mới qua bước sau:
1. Di chuyển tới cánh đồng (WASD). 2. Dọn 2 bụi cỏ. 3. Gieo lúa mì vào 2 ô. 4. Tưới 2 ô. 5. Chờ & thu hoạch (lần này rút ngắn còn 10 s). 6. Cho gà ăn. 7. Lấy trứng. 8. Bán 1 trứng ở thùng bán. 9. Mua hạt ở cửa hàng.

Tổng XP hướng dẫn đủ đạt L2 (15 XP, cộng thưởng bước nếu thiếu). Có nút "Bỏ qua hướng dẫn".

---

## 11. UI cần có
- **HUD**: tiền, level + thanh XP (x/y), nút kho, prompt tương tác, toast thông báo.
- **Thanh tiến trình nổi** trên ô đất/gà/máy (world-space, chỉ hiện khi ở gần ≤ 8 m).
- **Cửa hàng hạt giống**: danh sách hạt + cám, mục chưa mở khoá hiện ổ khoá "Mở ở Lv X".
- **Kho**: tab Nông sản / Sản phẩm, sức chứa.
- **Trạm chế biến**: công thức, nguyên liệu thiếu tô đỏ, 3 slot hàng chờ.
- **Khách mua lẻ**: bong bóng yêu cầu, nút Bán / Từ chối.
- **Bảng đơn xe tải**: 3 thẻ đơn, nút Giao (sáng khi đủ hàng), nút Huỷ.
- **Popup lên cấp**, **màn chọn nhân vật**, **menu tạm dừng/cài đặt** (âm lượng, độ nhạy chuột, đổi nhân vật).

---

## 12. Lộ trình cho agent (mỗi mốc = 1 nhánh/PR nhỏ)

| Mốc | Nội dung | Xong khi |
|---|---|---|
| M0 | Tạo project URP, packages (Input System, Cinemachine, TMP, Test Framework), cấu trúc thư mục, scene Boot/MainMenu/CharacterSelect/Farm | Mở Boot → vào MainMenu không lỗi |
| M1 | Nhân vật Nam/Nữ + chọn nhân vật + PlayerMotor + camera third-person + animation đi/chạy/đứng | Chọn nam hoặc nữ, đi lại quanh map, camera không xuyên tường |
| M2 | Core services: IClock, Inventory, Wallet, XpSystem, UnlockService, GameEvents, SaveService (+ EditMode test) | Test xanh; tiền/XP/kho lưu và tải lại đúng |
| M3 | Tương tác + ô đất (dọn, gieo, tưới, thu hoạch), CropDef lúa mì/ngô/đậu | Trồng & thu lúa mì, offline progress đúng sau khi tắt/mở lại |
| M4 | Chuồng gà, cửa hàng hạt, thùng bán, HUD, kho UI | Hoàn thành vòng lặp Level 1 |
| M5 | ProductionBuilding (Lò bánh mì, Máy xay), hàng chờ, khách mua lẻ | Level 2–3 chơi được |
| M6 | Bảng đơn xe tải, vùng mở rộng + Rìu/Xẻng, đậu nành, Bánh ngô | Level 4–5 chơi được |
| M7 | Tutorial, popup lên cấp, âm thanh cơ bản, cân bằng số, build PC | Người mới chơi từ đầu tới Lv5 không bị kẹt |

Quy tắc khi làm mỗi mốc:
- Đọc lại mục liên quan trong tài liệu này trước khi code.
- Viết test EditMode cho mọi logic thuần mới (XP, kho, thời gian, đơn hàng, công thức).
- Không sửa số cân bằng trong code; sửa asset trong `Data/` và ghi lý do trong mô tả PR.
- Không thêm tính năng nằm trong danh sách "Cắt khỏi bản 1".
- Kết thúc mốc: chạy toàn bộ test, mở scene Farm chơi thử vòng lặp liên quan, ghi lại kết quả.

---

## 13. Tiêu chí nghiệm thu MVP (checklist)
- [ ] Game mới → chọn Nam hoặc Nữ → nhân vật đúng xuất hiện ở trang trại; đổi được trong Cài đặt.
- [ ] Camera góc nhìn thứ 3 xoay/zoom mượt, không xuyên vật thể.
- [ ] Level 1: dọn cỏ, gieo, tưới, thu lúa mì; cho gà ăn, lấy trứng; bán ở thùng bán.
- [ ] Level 2: mở Ngô, Lò bánh mì, khách mua lẻ; làm & bán được bánh mì.
- [ ] Level 3: Máy xay làm cám; có 9 ô đất và 3 gà.
- [ ] Level 4: giao được đơn xe tải, nhận xu + XP; kho lên 75.
- [ ] Level 5: trồng đậu nành, làm bánh ngô, dùng Rìu/Xẻng dọn vùng mở rộng thêm 6 ô.
- [ ] Kho đầy chặn thu hoạch/lấy hàng và báo rõ ràng.
- [ ] Thoát game giữa chừng, mở lại: tiền, XP, level, kho, ô đất, máy, đơn hàng, nhân vật đều đúng; cây vẫn chín theo thời gian thực.
- [ ] Không có lỗi đỏ trong Console trong một lượt chơi từ đầu đến Lv5.
- [ ] Toàn bộ test EditMode/PlayMode xanh.

---

## 14. Tham khảo thiết kế (chỉ để hiểu thể loại, không sao chép nội dung)
- devtodev – Farming games best practices: https://docs.devtodev.com/scenarios-and-best-practices/farming-games
- Bảng kinh nghiệm theo level của một game farming phổ biến (tham khảo nhịp lên cấp): https://hayday.fandom.com/wiki/Experience_Levels
- Công cụ lập kế hoạch level (tham khảo cách tính XP/đơn): https://haydaycalculator.shootingspeed.com/levelPlanner/
- Mẫu tài liệu MVP game: https://sites.google.com/view/indiana-game-design-template/mvp-systems-and-features
