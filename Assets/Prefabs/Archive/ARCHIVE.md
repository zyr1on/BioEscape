# Prefab arşivi (Aşama 1)

Üretim: 2026-12-14, `Assets/Scripts/Editor/ArchiveBuilder.cs` ile. Orijinal modellere dokunulmadı; prefab'lar mesh'lere referans verir.
Boyutlar prefab kökünün yerel ekseninde (X × Y × Z, metre). **Y yukarı**. Pivot aksi yazılmadıkça alt-orta (zemine oturur).
Warehouse `WH` ve Modular prefab'ları paket prefab'ının **varyantıdır** (paket pivotu korunur). Diğerleri modelden kuruldu.
Collider politikası: Lab, Prop, Tool ve Light prefab'larında Box (çok parçalılarda parça başına Box); Structure ve açıklıklı kapı çerçevelerinde MeshCollider; FX'te yok. Kütle ve Rigidbody Aşama 1'de bilerek eklenmedi.
Önizleme: `Assets/Scenes/Sandbox/ArchiveGallery.unity`

## Lab (40)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `Lab_AlarmButton` | Duvara takılan acil durum / alarm butonu kutusu. | sketchfab/props/alarm-button/source/BotaoAlarmeFASE1.fbx | 0.13×0.13×0.11 | 13460 | Box | static | Ölçek ×8; bulmaca tetikleyici adayı |
| `Lab_Bottle_KrononX` | Kronon-X deneysel ilaç şişesi (cam, etiketli, yarı saydam). | sketchfab/props/kronon-x-experimental-drug/source/Bottles_Kronon-X.fbx | 0.11×0.21×0.11 | 3394 | Box | Grab RB 0,4kg | Kimya bulmacası |
| `Lab_Capsule_KrononX` | Tek kapsül ilaç. | sketchfab/props/kronon-x-experimental-drug/source/Bottles_Kronon-X.fbx | 0.03×0.01×0.05 | 208 | Box | Grab RB 0,02kg | Küçük, kaybolmaya müsait |
| `Lab_ChamberCell_Military` | Askeri tip numune / enerji hücresi kabı. | sketchfab/props/kronon-x-experimental-drug/source/Bottles_Kronon-X.fbx | 0.15×0.38×0.17 | 1652 | Box | Grab RB 3kg | Socket yuvası adayı |
| `Lab_ControlPanel_A` | Ayaklı kontrol paneli (2,85 m), ekran emisyonlu. | sketchfab/props/scifi-panel/source/SM_Panel_3_embedded.fbx | 0.67×2.85×1.00 | 1400 | Box | static |  |
| `Lab_Desk_A` | Işıklı sci-fi laboratuvar masası. | sketchfab/props/scifi-desk/source/SM_des_embedded.fbx | 0.64×0.92×1.74 | 476 | Box | static |  |
| `Lab_GlassDome` | Çelik iskeletli cam kubbe (1,9 m). | sketchfab/props/dome-structure/source/Copule.fbx | 1.90×1.03×2.00 | 1356 | Box | static | Numune kafesi / dekor |
| `Lab_HotLiquidsCase` | Sıcak sıvı taşıma silindiri. | sketchfab/props/cylinder_hot_liquids_case/cylinder_hot_liquids_case.glb | 0.23×0.24×0.26 | 35948 | Box | Grab RB 1,5kg | 36k tris; kimya |
| `Lab_InfoTerminal_Wall` | Küçük duvar bilgi terminali (16 cm). | fab/light/SciFiLightPack/…/P_Sci_Fi_Info_Terminal.prefab | 0.10×0.16×0.04 | 300 | Box | static |  |
| `Lab_MedicalTrolley` | Tıbbi servis arabası, 4 LOD'lu. | cgtrader/props/Medical_Trolley/FBX/MedicalTrolley_LODS.fbx | 0.80×0.91×0.53 | 4476 | Box | RB 18kg | Ölçek ×3; itilebilir; LOD |
| `Lab_Phial_Blank_A` | Etiketsiz test tüpü. | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.04×0.21×0.04 | 1080 | Box | Grab RB 0,08kg | Kimya bulmacası |
| `Lab_Phial_Blank_B` | Etiketsiz test tüpü (ikinci form). | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.04×0.21×0.04 | 856 | Box | Grab RB 0,08kg |  |
| `Lab_Phial_Blank_Capped` | Kapaklı etiketsiz test tüpü. | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.04×0.23×0.04 | 1080 | Box | Grab RB 0,07kg |  |
| `Lab_Phial_Marsupial` | Etiketli tüp seti (yatık, 'Marsupial'). | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.20×0.05×0.14 | 1080 | Box | Grab RB 0,08kg |  |
| `Lab_Phial_Telekinesis` | Etiketli serum tüpü 'Telekinesis'. | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.04×0.21×0.04 | 1080 | Box | Grab RB 0,08kg | Kimya bulmacası |
| `Lab_Phial_Telepathy` | Etiketli serum tüpü 'Telepathy'. | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.04×0.21×0.04 | 1080 | Box | Grab RB 0,08kg | Kimya bulmacası |
| `Lab_SciFi_Device` | Ağır sanayi tipi sci-fi cihaz (motor, hareketli parçalar, ekran). | sketchfab/props/sci-fi-device/source/USED SCI FI DEVICE.fbx | 2.10×2.02×0.57 | 698914 | Box | static | **699k tris**: VR için decimate gerekir; proje materyalleri (4K kaynak, 2K paket) |
| `Lab_SciFi_Device_Motor` | Cihazın motor ünitesi tek başına. | sketchfab/props/sci-fi-device/source/USED SCI FI DEVICE.fbx | 0.94×0.94×0.57 | 6072 | Box | static | 6k tris |
| `Lab_SciLab_Cabinet_Tall` | Uzun numune dolabı (4 m, camlı bölmeler). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 2.08×3.99×1.73 | 22044 | Box | static | 22k tris |
| `Lab_SciLab_Cabinet_Wall` | Cam kapaklı dar duvar dolabı. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 0.88×2.58×2.08 | 2016 | Box | static |  |
| `Lab_SciLab_ContainmentTube` | Mavi sıvılı büyük muhafaza tüpü ve taban plakası. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 4.00×3.93×4.00 | 17728 | Box×3 | static | 4 × 4 m taban |
| `Lab_SciLab_ControlStation` | Duvar paneli + yeşil ekranlı kontrol konsolu. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 1.42×2.50×4.22 | 31665 | Box×2 | static | 31k tris; bulmaca terminali adayı |
| `Lab_SciLab_InfoStand` | Ayaklı bilgi panosu. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 0.45×1.23×0.61 | 4306 | Box | static |  |
| `Lab_SciLab_Jar_Large` | Büyük numune kavanozu. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 0.33×0.48×0.33 | 12480 | Box | static | Kavrama eklenmedi |
| `Lab_SciLab_Jar_Small` | Küçük numune kavanozu. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 0.12×0.23×0.12 | 2560 | Box | static | Kavrama eklenmedi |
| `Lab_SciLab_PipeMachine_Back` | Duvara yaslı boru kolonu (arka). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 0.55×2.80×2.62 | 10148 | Box | static |  |
| `Lab_SciLab_PipeMachine_Front` | Boru ve valfli makine ünitesi (ön). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 1.10×1.44×2.83 | 16580 | Box | static |  |
| `Lab_SciLab_Table` | Lab masası, üstünde cam vitrin. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 2.65×1.22×1.49 | 7108 | Box | static |  |
| `Lab_Teleporter_Base` | Işınlanma makinesinin taban platformu ve kelepçeleri. | sketchfab/props/scifi_teleporter_machine/scifi_teleporter_machine.glb | 3.00×0.38×2.59 | 8144 | Box×17 | static | Parçalar ortak orijinde |
| `Lab_Teleporter_PowerCoil` | Üstteki güç bobini (halkalar + kırmızı çekirdek). | sketchfab/props/scifi_teleporter_machine/scifi_teleporter_machine.glb | 1.70×0.32×1.70 | 32496 | Box |  | 32k tris; ayrı döndürülebilir |
| `Lab_Teleporter_Sensors` | Işınlanma makinesinin sensör direkleri. | sketchfab/props/scifi_teleporter_machine/scifi_teleporter_machine.glb | 1.62×1.90×1.62 | 10720 | Box | static |  |
| `Lab_TeleporterMachine` | Işınlanma makinesi, mavi emisyon halkaları. | sketchfab/props/scifi_teleporter_machine/scifi_teleporter_machine.glb | 3.00×2.42×2.59 | 59424 | Box×30 | static | Bölüm sonu çıkışı adayı, 59k tris |
| `Lab_Terminal_Laptop` | Holografik ekranlı katlanır terminal. | sketchfab/props/sci-fi-computers-pack/source/SciFi_Computers.fbx | 0.57×0.35×0.54 | 2060 | Box | static | Ölçek ×0,1; şifre ipucu |
| `Lab_Terminal_Monitor` | Klavyeli masaüstü terminal. | sketchfab/props/sci-fi-computers-pack/source/SciFi_Computers.fbx | 0.66×0.40×0.62 | 5531 | Box | static | Ölçek ×0,1 |
| `Lab_TestTubeRack_Empty` | Boş tüp rafı. | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.36×0.20×0.13 | 2452 | Box | Grab RB 0,6kg | Socket rafı adayı |
| `Lab_TestTubeRack_Full` | Dolu tüp rafı (renkli serumlar). | sketchfab/props/test-tube-mutations/source/Phials_Collection.fbx | 0.36×0.27×0.13 | 14964 | Box | Grab RB 1,2kg | 15k tris |
| `Lab_VaccineBooth` | Aşı kabini / kiosk, tabela, boru ve uyduyla tam hâli (5 × 6,3 × 8,7 m, kapı 2,5 m). | fab/props/futuristic-vaccine-booth/source/Vaccine_Booth.fbx | 5.02×7.20×8.72 | 71359 | Mesh×14 | static | 71k tris; MeshCollider (bina ölçeği) |
| `Lab_VaccineBooth_Body` | Aşı kabininin gövdesi ve tabelası. | fab/props/futuristic-vaccine-booth/source/Vaccine_Booth.fbx | 5.02×6.27×8.69 | 5293 | Mesh×2 | static | 5k tris; MeshCollider; tam prefab'la aynı orijin |
| `Lab_WH_Fusebox01` | Duvar sigorta kutusu + boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Fusebox 01.prefab | 0.18×2.24×0.64 | 440 | Box | static | Güç ve devre bulmacası |
| `Lab_WH_Fusebox02` | Duvar sigorta kutusu, ikinci tip. | SciFi Warehouse Kit/…/Structures/Structure Props/Fusebox 02.prefab | 0.22×2.15×0.49 | 236 | Box | static | Güç ve devre bulmacası |

## Prop (68)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `Prop_ACUnit_SciFi` | Paslı sci-fi klima / jeneratör ünitesi. | sketchfab/props/sci-fi_ac_unit_gameready/sci-fi_ac_unit_gameready.glb | 1.24×1.55×0.89 | 251094 | Box | static | **251k tris** |
| `Prop_Barrel_SciFi_A` | Turuncu ışıklı kimyasal varil. | sketchfab/props/sci-fi-barrels-pack/source/barrel_3_4_export_2.fbx | 0.69×0.98×0.76 | 4528 | Box | RB 40kg | Ölçek ×0,3 |
| `Prop_Barrel_SciFi_B` | Basit kahverengi varil. | sketchfab/props/sci-fi-barrels-pack/source/barrel_3_4_export_2.fbx | 0.48×0.90×0.48 | 256 | Box | RB 30kg | 256 tris |
| `Prop_Barrel_SciFi_C` | Mavi pencereli basınçlı varil. | sketchfab/props/sci-fi-barrels-pack/source/barrel_3_4_export_2.fbx | 0.77×0.93×0.77 | 4698 | Box | RB 40kg | Mavi cam + emisyon |
| `Prop_Barrel_SciFi_D` | Mavi basınçlı varil, sade form. | sketchfab/props/sci-fi-barrels-pack/source/barrel_3_4_export_2.fbx | 0.77×0.93×0.77 | 2252 | Box | RB 40kg |  |
| `Prop_BatteryUnit_SciFi` | Işıklı sci-fi batarya ünitesi (0,6 m). | fab/light/SciFiLightPack/…/P_Sci_Fi_Battery_Unit.prefab | 0.61×0.41×0.32 | 1914 | Box |  | Bulmaca parçası adayı |
| `Prop_Book_BurningChrome` | 'Burning Chrome' kitabı. | sketchfab/props/william_gibson_book_burning_chrome/william_gibson_book_burning_chrome.glb | 0.15×0.23×0.04 | 100000 | Box | Grab RB 0,3kg | 100k tris (decimate adayı); şifre ipucu |
| `Prop_Cables_FloorLoop` | Zeminde kıvrılan ışıklı kablo demeti (6 m). | sketchfab/props/sci-fi_cablespipes/sci-fi_cablespipes.glb | 5.91×0.59×6.08 | 394196 |  | static | **394k tris**; collider yok |
| `Prop_CorridorB_Block_Large` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 1.19×0.50×1.16 | 228 | Box | static | Texture'sız, Shared materyal |
| `Prop_CorridorB_Block_Medium` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.62×0.39×0.75 | 228 | Box | static | Texture'sız, Shared materyal |
| `Prop_CorridorB_Block_Small` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.52×0.26×0.43 | 228 | Box | static | Texture'sız, Shared materyal |
| `Prop_CorridorB_Tank_Large` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.62×1.04×0.62 | 924 | Box | static | Texture'sız, Shared materyal |
| `Prop_CorridorB_Tank_Medium` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.37×0.62×0.37 | 924 | Box | static | Texture'sız, Shared materyal |
| `Prop_CorridorB_Tank_Small` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.26×0.44×0.26 | 924 | Box | static | Texture'sız, Shared materyal |
| `Prop_CorridorB_Tank_Tall` | Corridor B zemin altı makine primitifi (tank / blok). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.50×0.84×0.50 | 924 | Box | static | Texture'sız, Shared materyal |
| `Prop_Crate_Engineering` | 1 m mühendislik kasası (kapaklı). | sketchfab/props/small-crate-aaa-engineering/source/crate_small.fbx | 1.01×1.00×1.00 | 1060 | Box | RB 25kg | 25 kg yük bulmacası |
| `Prop_Crate_Military` | 1 m askeri kasa. | sketchfab/props/small-crate-aaa-engineering/source/crate_small.fbx | 1.01×1.00×1.00 | 1060 | Box | RB 25kg | 25 kg yük bulmacası |
| `Prop_Crate_SciFi_Small` | Küçük cihaz kasası (0,5 m). | sketchfab/props/sci-fi-crate/source/Crate2_Lp.fbx | 0.51×0.43×0.29 | 2565 | Box | Grab RB 12kg | 12 kg, iki elle |
| `Prop_Dice_SciFi` | Işıklı sci-fi zar (10 cm). | sketchfab/props/sci-fi-dice/source/Dice.fbx | 0.10×0.10×0.10 | 3116 | Box | Grab RB 0,15kg | Küçük bulmaca objesi |
| `Prop_FloorHatch_RibbedRust` | Paslı koridorun zemin kapağı. | fab/environments/sci_fi_corridor_texturing_challenge/sci_fi_corridor_texturing_challenge.glb | 1.25×0.07×1.04 | 156 | Box | static |  |
| `Prop_Loft_Armchair_A` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 1.41×0.95×1.55 | 764 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Armchair_B` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 1.60×0.95×1.64 | 938 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Bookshelf` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 2.85×2.81×0.70 | 242 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Chair_A` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 1.21×0.81×1.26 | 4358 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Chair_B` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 1.10×0.90×1.14 | 4012 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_CoffeeTable_Round` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 1.47×0.32×1.47 | 440 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Sideboard` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 2.25×0.90×0.55 | 182 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_SideTable_Round` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 0.89×0.29×0.89 | 284 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Sofa_Sectional_A` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 4.84×0.74×3.03 | 5112 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Sofa_Sectional_B` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 5.62×0.86×3.21 | 6840 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Vase_Short` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 0.60×0.78×0.60 | 304 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_Loft_Vase_Tall` | Loft sahnesinden mobilya (tema dışı, dinlenme / ofis alanı için). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 0.59×1.20×0.59 | 304 | Box | static | Texture'sız, koyu gri; statik |
| `Prop_ManholeCover_Concrete_A` | Beton rögar kapağı. | sketchfab/props/lowpoly-realistic-manhole-vent-set/source/manhole.glb | 0.28×0.02×0.28 | 1062 | Box | static | Zemin detayı |
| `Prop_ManholeCover_Concrete_B` | Beton rögar kapağı, ikinci desen. | sketchfab/props/lowpoly-realistic-manhole-vent-set/source/manhole.glb | 0.24×0.01×0.24 | 2164 | Box | static |  |
| `Prop_ManholeCover_Round` | Yuvarlak döküm rögar kapağı. | sketchfab/props/lowpoly-realistic-manhole-vent-set/source/manhole.glb | 0.26×0.01×0.26 | 1012 | Box | static |  |
| `Prop_ManholeCover_Square` | Kare ızgara kapak. | sketchfab/props/lowpoly-realistic-manhole-vent-set/source/manhole.glb | 0.35×0.03×0.35 | 5510 | Box | static |  |
| `Prop_Modular_Crate_A` | Modular Pack uzun kasa. | Sci Fi Modular Pack/Models/Box1.fbx | 1.49×0.75×1.29 | 184 | Box |  | Paket pivotu (merkez) |
| `Prop_Modular_Crate_B` | Modular Pack detaylı kasa. | Sci Fi Modular Pack/Models/Box3.fbx | 0.83×0.65×0.67 | 11510 | Box |  | 11k tris, paket pivotu |
| `Prop_Scientist_Body` | Bilim insanı karakteri (T-pose, rig'li). | sketchfab/props/scientist/scientist.glb | 1.22×1.80×0.41 | 5790 | Box |  | Ölçek ×0,285; NPC / ceset, animasyon yok |
| `Prop_Statue_Giant` | Dev taş heykel (6,1 m), tema dışı. | sketchfab/props/giant_scifi_statue/giant_scifi_statue.glb | 3.64×6.11×2.71 | 399778 | Box | static | **400k tris**; glTF materyal |
| `Prop_Tram_SciFi` | Sci-fi tram vagonu, detay katmanıyla (21 m). | sketchfab/props/science_fiction_tram__train/science_fiction_tram__train.glb | 21.41×10.76×1.18 | 642675 | Box | static | **643k tris**; genişlik 1,2 m çıkıyor, ölçek **belirsiz** |
| `Prop_Tram_SciFi_Body` | Tram vagonu gövdesi, detay katmanı olmadan. | sketchfab/props/science_fiction_tram__train/science_fiction_tram__train.glb | 20.78×3.02×1.17 | 71762 | Box | static | 72k tris; uzak plan için |
| `Prop_UtilityCube` | Kırmızı halkalı enerji küpü (0,47 m). | sketchfab/props/sci-fi_utility_cube/sci-fi_utility_cube.glb | 0.47×0.47×0.47 | 19989 | Box | Grab RB 8kg | 8 kg; güç hücresi / socket |
| `Prop_VaccineBooth_Satellite` | Kabinin çatısındaki uydu anteni ve kablo kutusu. | fab/props/futuristic-vaccine-booth/source/Vaccine_Booth.fbx | 0.29×1.74×0.85 | 25862 | Box | static | Ortak orijin (çatı yüksekliğinde) |
| `Prop_VentGrate_Floor` | Zemin havalandırma ızgarası. | sketchfab/props/lowpoly-realistic-manhole-vent-set/source/manhole.glb | 0.36×0.01×0.16 | 956 | Box | static |  |
| `Prop_WH_Barrel` | Warehouse metal varil. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Barrel.prefab | 0.88×1.23×0.88 | 496 | Box | RB 35kg |  |
| `Prop_WH_Cart` | Tekerlekli yük arabası. | SciFi Warehouse Kit/…/Props/Misc Props/Cart.prefab | 1.40×1.00×0.97 | 610 | Box | RB 30kg |  |
| `Prop_WH_Crate_Long` | Uzun ahşap/metal kasa. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Crate Long.prefab | 0.64×0.60×1.27 | 300 | Box | RB 20kg |  |
| `Prop_WH_Crate_Short` | Kısa kasa. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Crate Short.prefab | 0.67×0.60×0.67 | 188 | Box | RB 10kg |  |
| `Prop_WH_GarbageBin` | Çöp kutusu. | SciFi Warehouse Kit/…/Props/Misc Props/Garbage Bin.prefab | 0.55×1.06×0.55 | 196 | Box | RB 8kg |  |
| `Prop_WH_Pallet` | Boş palet. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet.prefab | 1.56×0.20×1.52 | 392 | Box | RB 20kg |  |
| `Prop_WH_PalletStack01` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 01.prefab | 1.56×1.40×1.58 | 1076 | Box×3 | static | Statik dekor |
| `Prop_WH_PalletStack02` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 02.prefab | 1.62×1.38×1.52 | 1376 | Box×4 | static | Statik dekor |
| `Prop_WH_PalletStack03` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 03.prefab | 1.56×0.86×1.52 | 800 | Box×4 | static | Statik dekor |
| `Prop_WH_PalletStack04` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 04.prefab | 1.58×1.41×1.52 | 1272 | Box×4 | static | Statik dekor |
| `Prop_WH_PalletStack05` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 05.prefab | 1.64×1.41×1.53 | 1684 | Box×4 | static | Statik dekor |
| `Prop_WH_PalletStack06` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 06.prefab | 1.56×1.41×1.52 | 1592 | Box×5 | static | Statik dekor |
| `Prop_WH_PalletStack07` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 07.prefab | 1.56×1.40×1.52 | 1068 | Box×4 | static | Statik dekor |
| `Prop_WH_PalletStack08` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 08.prefab | 1.72×0.78×1.52 | 1568 | Box×4 | static | Statik dekor |
| `Prop_WH_PalletStack09` | Yüklü palet istifi. | SciFi Warehouse Kit/…/Props/Crates Barrels Pallets/Pallet Variations/Pallet Variation 09.prefab | 1.63×0.80×1.60 | 1568 | Box×4 | static | Statik dekor |
| `Prop_WH_SecurityCam` | Duvar güvenlik kamerası. | SciFi Warehouse Kit/…/Props/Misc Props/Security Cam.prefab | 0.39×0.26×0.32 | 410 | Box | static | Collider yok |
| `Prop_WH_ShelfStocked01` | Yüklü endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelf Variation 01.prefab | 6.27×5.03×1.95 | 12156 | Box×6 | static | Statik, 11-14k tris |
| `Prop_WH_ShelfStocked02` | Yüklü endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelf Variation 02.prefab | 6.27×5.01×1.75 | 11580 | Box×42 | static | Statik, 11-14k tris |
| `Prop_WH_ShelfStocked03` | Yüklü endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelf Variation 03.prefab | 6.27×4.93×1.74 | 14384 | Box×52 | static | Statik, 11-14k tris |
| `Prop_WH_ShelfStocked04` | Yüklü endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelf Variation 04.prefab | 6.27×4.93×2.16 | 11144 | Box×35 | static | Statik, 11-14k tris |
| `Prop_WH_ShelfStocked05` | Yüklü endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelf Variation 05.prefab | 6.27×4.93×1.74 | 11704 | Box×36 | static | Statik, 11-14k tris |
| `Prop_WH_ShelfStocked06` | Yüklü endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelf Variation 06.prefab | 6.27×4.93×2.09 | 12264 | Box×43 | static | Statik, 11-14k tris |
| `Prop_WH_ShelvesEmpty` | Boş endüstriyel raf (6,3 m). | SciFi Warehouse Kit/…/Props/Shelves/Shelves Empty.prefab | 6.27×4.93×1.74 | 920 | Box×4 | static |  |

## Tool (3)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `Tool_FireExtinguisher` | Yangın söndürücü (tutulabilir). | SciFi Warehouse Kit/…/Props/Misc Props/Fire Extinguisher.prefab | 0.24×1.14×0.37 | 544 | Box | Grab RB 4,5kg | Yangın bulmacası |
| `Tool_Handgun_Pestilence` | Retro sci-fi tabanca (30 parça). | sketchfab/props/pestilence-retro-sci-fi-handgun/source/LowPoly_Explode.fbx | 0.38×0.25×0.12 | 12184 | Box | Grab RB 1,2kg | Gravity gun gövdesi adayı |
| `Tool_Pistol_Retro` | Retro uzay tabancası. | sketchfab/props/low-poly-retro-style-sci-fil-space-pistol/source/pistol.fbx | 0.06×0.13×0.22 | 22523 | Box | Grab RB 0,9kg | Gravity gun gövdesi adayı |

## Light (22)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `Light_Baseboard` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Linear_Baseboard_Light.prefab | 0.46×0.10×0.12 | 468 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Beacon_Linear_Hanging` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Heavy_Duty_Linear_Beacon.prefab | 1.03×0.37×0.07 | 342 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Bollard` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Bollard_Light.prefab | 0.08×0.42×0.08 | 1558 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_CeilingBeam_Segmented` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Segmented_Ceiling_Beam.prefab | 1.36×0.40×0.11 | 336 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_CeilingStrip_Corridor` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Corridor_Ceiling_Strip.prefab | 0.92×0.20×0.38 | 1000 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Chevron_Hanging` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Chevron_Luminaire.prefab | 1.13×0.39×0.06 | 396 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_CorridorB_CeilingStrip` | Corridor B tavan ışık şeritleri (emisyon). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 2.57×0.82×13.85 | 2880 |  | static | Light bileşeni yok, emissive |
| `Light_CorridorB_WallPanels` | Corridor B duvar ışık panelleri (emisyon). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 1.56×1.69×14.27 | 24288 |  | static | 24k tris, Light bileşeni yok |
| `Light_Dome` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Dome_Light.prefab | 0.31×0.09×0.31 | 648 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Hub_Hanging` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Hub_Luminaire.prefab | 1.22×0.88×1.11 | 1400 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Louver_Wall` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Louver_Light.prefab | 0.42×0.92×0.04 | 1206 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Modular_Panel` | Tavan panel armatürü + Spot ışık. | Sci Fi Modular Pack/…/Light1.prefab | 0.64×0.07×0.26 | 4396 | Box | static | Light |
| `Light_Modular_Small` | Küçük armatür + Point ışık. | Sci Fi Modular Pack/…/Light2.prefab | 0.18×0.04×0.30 | 600 | Box | static | Light |
| `Light_Monolith_Floor` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Monolith_Light.prefab | 0.09×0.40×0.09 | 356 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_NeonSign_XFrame` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_X_Frame_Neon_Sign.prefab | 0.61×0.61×0.04 | 132 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_NeonTube_Suspended` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Suspended_Neon_Tube.prefab | 1.42×0.37×0.04 | 776 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_PatternedWall` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Patterned_Wall_Light.prefab | 0.61×0.33×0.06 | 2284 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_Step` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Step_Light.prefab | 0.92×0.11×0.13 | 756 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_TriDiamond_Wall` | Sci-fi light pack armatürü (URP/Lit, emisyonlu) + sıcak beyaz Point Light. | fab/light/SciFiLightPack/…/P_Sci_Fi_Tri_Diamond_Wall_Light.prefab | 0.61×0.45×0.01 | 164 | Box | static | Paket varyantı; ışık şiddeti / menzili Aşama 2'de ayarlanacak; Light |
| `Light_WH_ExitSign` | Acil çıkış tabelası + yeşil Point ışık. | SciFi Warehouse Kit/…/Structures/Structure Props/Exit Sign.prefab | 0.16×0.25×0.60 | 174 | Box | static | Süreli engel / yön gösterme; Light |
| `Light_WH_Hanging` | Asma endüstriyel lamba + Spot ışık. | SciFi Warehouse Kit/…/Props/Misc Props/Hanging Light.prefab | 0.55×0.95×0.60 | 700 | Box | static | Pivot tavanda; Light |
| `Light_WH_Wall` | Duvar aplik + Spot ışık. | SciFi Warehouse Kit/…/Props/Misc Props/Wall Light.prefab | 0.17×0.73×0.75 | 106 | Box | static | Light |

## Door (19)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `Door_BlastGate_Frame` | Patlama kapısının sabit çerçevesi (LED'li). | cgtrader/props/SciFi_DoorKit_Vol01/Sci-Fi Door Kit Vol 01 Free.fbx | 9.84×5.11×1.80 | 7140 | Mesh | static | Kanatlar bu orijine hizalı |
| `Door_BlastGate_Full` | 5 m yüksekliğinde ağır patlama kapısı, tüm parçalar birlikte. Hangar / bölüm geçişi. | cgtrader/props/SciFi_DoorKit_Vol01/Sci-Fi Door Kit Vol 01 Free.fbx | 9.84×5.11×1.80 | 61572 | Mesh×5 | static | Parçalar ortak orijinde, ayrı sürümlerle değiştirilebilir |
| `Door_BlastGate_LeafBottom` | Patlama kapısının alt kanadı; aşağı kayar. | cgtrader/props/SciFi_DoorKit_Vol01/Sci-Fi Door Kit Vol 01 Free.fbx | 6.91×2.16×0.58 | 8368 | Box |  | Animasyon için ayrı |
| `Door_BlastGate_LeafTop` | Patlama kapısının üst kanadı; yukarı kayarak açılır. | cgtrader/props/SciFi_DoorKit_Vol01/Sci-Fi Door Kit Vol 01 Free.fbx | 6.91×2.35×0.58 | 8368 | Box |  | Animasyon için ayrı, statik değil |
| `Door_BlastGate_SideLeft` | Patlama kapısının sol yan kilit bloğu; yana açılır. | cgtrader/props/SciFi_DoorKit_Vol01/Sci-Fi Door Kit Vol 01 Free.fbx | 2.37×4.52×0.45 | 18848 | Box |  | Animasyon için ayrı |
| `Door_BlastGate_SideRight` | Patlama kapısının sağ yan kilit bloğu. | cgtrader/props/SciFi_DoorKit_Vol01/Sci-Fi Door Kit Vol 01 Free.fbx | 2.37×4.52×0.45 | 18848 | Box |  | Animasyon için ayrı |
| `Door_Building_SciFi_Panel` | Binanın turuncu kapı paneli (tek yüz). | sketchfab/environments/sci-fi_building/sci-fi_building.glb | 1.03×1.94×0.00 | 28 | Box |  |  |
| `Door_CorridorB` | Corridor B'nin kayar cam kapısı (4,4 × 2,7 m). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.41×2.66×0.13 | 162 | Box |  | Texture'sız, Shared materyal |
| `Door_Modular_Frame` | Modular Pack kapı çerçevesi. | Sci Fi Modular Pack/…/DoorFrame.prefab | 1.23×1.85×0.10 | 8640 | Mesh | static | Paket pivotu (merkez) |
| `Door_Modular_Leaf` | Modular Pack kapı kanadı (1,1 × 1,7 m). | Sci Fi Modular Pack/…/Door.prefab | 1.11×1.67×0.05 | 332 | Box |  | Boyu insan için kısa (**belirsiz**), paket pivotu |
| `Door_Modular_ProfileDoor` | 3 m'lik koridor profiline oturan kapılı geçiş modülü. | Sci Fi Modular Pack/…/Starter/ProfileDoor.prefab | 3.00×3.00×1.05 | 30660 | Mesh×6 | static | 30k tris; Light |
| `Door_Modular_WallDoor` | Kapı boşluklu duvar modülü (2,8 m). | Sci Fi Modular Pack/…/WallDoor.prefab | 2.80×2.80×1.00 | 9440 | Mesh | static | 9k tris |
| `Door_SciFi_Panel_Static` | Işıklı panel kapı (2,5 × 2,6 m), çerçeveli tek parça. | sketchfab/props/sci-fi-wall/source/sci-fi door.fbx | 2.54×2.59×0.05 | 5984 | Box | static | Kanat ayrı değil; kaynak adı 'sci-fi door', ölçek ×0,3 |
| `Door_SciLab_Main` | Lab odasının büyük ana kapısı (4,7 × 3 m, 07 yazılı). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 4.72×3.04×0.50 | 19964 | Box |  | Kanat tek parça; animasyon için pivot ayarı gerekir; ortak orijin |
| `Door_VRLevel_Gate` | VR level kitinden kapı çerçevesi. | fab/environments/sci-fi-level-design/source/VR test.fbx | 5.31×3.14×1.64 | 2004 | Box | static | Kanat yok |
| `Door_WH_WallBayDoor` | Warehouse büyük yük (bay) kapılı duvar. | SciFi Warehouse Kit/…/Structures/Walls/Wall BayDoor.prefab | 1.25×10.00×6.00 | 598 | Box×3 | static | Kanat ayrı değil |
| `Door_WH_WallDoor` | Warehouse kapı boşluklu duvar (açık geçiş). | SciFi Warehouse Kit/…/Structures/Walls/Wall Door.prefab | 0.40×10.00×6.00 | 288 | Mesh,Box×4 | static |  |
| `Door_WH_WallDoor02` | Warehouse kapı boşluklu duvar, ikinci çerçeve tipi. | SciFi Warehouse Kit/…/Structures/Walls/Wall Door 02.prefab | 0.40×10.00×6.00 | 302 | Box | static |  |
| `Door_WH_WallDoorClosed` | Warehouse kapalı kapılı duvar. | SciFi Warehouse Kit/…/Structures/Walls/Wall DoorClosed.prefab | 0.40×10.00×6.00 | 284 | Box | static | Kilitli kapı görüntüsü |

## FX (23)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `FX_Embers` | Havada uçuşan korlar / kül. |  | 0.00×0.00×0.00 | 0 |  |  |  |
| `FX_Fire_Big` | Vefects ateş efekti: Big. | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Big.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Big_Simple` | Vefects ateş efekti: Big_Simple (hafif sürüm, VR için ucuz). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Big_Simple.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Big_Smoke` | Vefects ateş efekti: Big_Smoke (duman kolonlu). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Big_Smoke.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Floor_01` | Vefects ateş efekti: Floor_01. | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_Floor_01.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Floor_01_Simple` | Vefects ateş efekti: Floor_01_Simple (hafif sürüm, VR için ucuz). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_Floor_01_Simple.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Floor_01_Smoke` | Vefects ateş efekti: Floor_01_Smoke (duman kolonlu). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_Floor_01_Smoke.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Floor_02` | Vefects ateş efekti: Floor_02. | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_Floor_02.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Floor_02_Simple` | Vefects ateş efekti: Floor_02_Simple (hafif sürüm, VR için ucuz). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_Floor_02_Simple.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Floor_02_Smoke` | Vefects ateş efekti: Floor_02_Smoke (duman kolonlu). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_Floor_02_Smoke.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Medium` | Vefects ateş efekti: Medium. | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Medium.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Medium_Simple` | Vefects ateş efekti: Medium_Simple (hafif sürüm, VR için ucuz). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Medium_Simple.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Medium_Smoke` | Vefects ateş efekti: Medium_Smoke (duman kolonlu). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Medium_Smoke.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Small` | Vefects ateş efekti: Small. | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Small.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Small_Simple` | Vefects ateş efekti: Small_Simple (hafif sürüm, VR için ucuz). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Small_Simple.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_Fire_Small_Smoke` | Vefects ateş efekti: Small_Smoke (duman kolonlu). | Assets/ImportedAssets/vfx/Free Fire VFX URP/Particles/VFX_Fire_01_Small_Smoke.prefab | 0.00×0.00×0.00 | 0 |  |  | Paket varyantı, ateş loop sesi içerir |
| `FX_FireLight_Point` | Ateş için titreşen nokta ışık. | Assets/ImportedAssets/vfx/Free Fire VFX URP/Lights/VFX_Point_Light.prefab | 0.00×0.00×0.00 | 0 |  |  | Light |
| `FX_HeatHaze` | Isı dalgalanması (distortion). |  | 0.00×0.00×0.00 | 0 |  |  | Opaque Texture gerektirir |
| `FX_Smoke_Column` | Yükselen duman kolonu (ateşten ayrılmış). |  | 0.00×0.00×0.00 | 0 |  |  | Gaz/duman sızıntısı adayı |
| `FX_Smoke_Dark` | Koyu, yoğun duman. |  | 0.00×0.00×0.00 | 0 |  |  |  |
| `FX_Smoke_Medium` | Orta boy duman. |  | 0.00×0.00×0.00 | 0 |  |  |  |
| `FX_Sparks` | Kıvılcım patlamaları. |  | 0.00×0.00×0.00 | 0 |  |  | Sub-emitter; önizlemede görünmedi, **Play Mode'da doğrulanmalı** |
| `FX_Teleporter_Beam` | Işınlanma huzmesi (mavi emisyon halkaları), mesh tabanlı efekt. | sketchfab/props/scifi_teleporter_machine/scifi_teleporter_machine.glb | 1.25×1.85×1.25 | 8064 |  |  | Açma/kapama için ayrı |

## Structure (131)

| Prefab | Açıklama | Kaynak | Boyut (m) | Tris | Collider | Etkileşim | Not |
|---|---|---|---|---|---|---|---|
| `Structure_Building_SciFi_Shell` | Küçük beton binanın gövdesi. | sketchfab/environments/sci-fi_building/sci-fi_building.glb | 4.51×4.61×7.64 | 11800 | Mesh×3 | static |  |
| `Structure_Building_SciFi_Small` | Küçük beton sci-fi bina / blok. | sketchfab/environments/sci-fi_building/sci-fi_building.glb | 4.51×4.61×7.64 | 13588 | Mesh×6 | static | Dış mekân dekoru |
| `Structure_Building_SciFi_Windows` | Binanın pencere / cam parçaları. | sketchfab/environments/sci-fi_building/sci-fi_building.glb | 3.94×1.51×7.63 | 1760 |  | static |  |
| `Structure_CitySkyline_Backdrop` | Şehir silüeti blokları (pencere dışı arka plan). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 37.19×19.26×32.44 | 1820 |  | static | Collider yok |
| `Structure_Corridor_RibbedRust` | Turuncu kaburgalı paslı koridor (15 m, tek parça). | fab/environments/sci_fi_corridor_texturing_challenge/sci_fi_corridor_texturing_challenge.glb | 15.01×3.27×3.16 | 125571 | Mesh×3 | static | 125k tris, ölçek ×0,025 (**belirsiz**) |
| `Structure_Corridor_RibbedRust_PartA` | Paslı koridorun birinci gövde parçası. | fab/environments/sci_fi_corridor_texturing_challenge/sci_fi_corridor_texturing_challenge.glb | 15.01×3.27×3.16 | 68886 | Mesh | static | 69k tris; parçaların ayrımı **belirsiz** (iki gövde aynı hacmi kaplıyor) |
| `Structure_Corridor_RibbedRust_PartB` | Paslı koridorun ikinci gövde parçası. | fab/environments/sci_fi_corridor_texturing_challenge/sci_fi_corridor_texturing_challenge.glb | 14.76×3.26×3.14 | 56529 | Mesh | static | 57k tris |
| `Structure_CorridorA_CeilingPipes` | Corridor A tavan boruları ve silindirleri. | cgtrader/environments/SciFi_Corridor_A/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.59×0.15×3.49 | 17264 |  | static | Ortak orijin; collider yok |
| `Structure_CorridorA_Floor` | Corridor A zemin plakası. | cgtrader/environments/SciFi_Corridor_A/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 3.90×0.01×3.50 | 3364 | Mesh | static | Ortak orijin |
| `Structure_CorridorA_Segment` | Corridor A modülü (4,6 × 3 × 3,84 m), uç uca dizilir. | cgtrader/environments/SciFi_Corridor_A/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.61×2.97×3.84 | 76550 | Mesh×10 | static | 77k tris; texture'sız gövde Shared materyal |
| `Structure_CorridorA_Shell` | Corridor A modül iskeleti (çerçeve, ışık şeritleri, sarı şerit). | cgtrader/environments/SciFi_Corridor_A/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.61×2.97×3.84 | 8362 | Mesh | static | Segment'le aynı orijin |
| `Structure_CorridorA_WallPanels` | Corridor A yan duvar panelleri (alt + üst). | cgtrader/environments/SciFi_Corridor_A/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.59×2.14×3.44 | 47560 | Mesh×6 | static | Ortak orijin |
| `Structure_CorridorB_Ceiling` | Corridor B tavanı (fanlı). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 3.67×0.62×15.04 | 466 | Mesh | static |  |
| `Structure_CorridorB_Floor` | Corridor B ızgara zemini (15 m). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.41×0.06×15.04 | 26883 | Mesh | static | 27k tris |
| `Structure_CorridorB_Full` | Cam duvarlı makine koridoru, tüm parçalar (15 m). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.82×2.87×15.04 | 72809 | Mesh×24 | static | Texture'sız, Shared materyaller; ölçek ×0,06 (**belirsiz**) |
| `Structure_CorridorB_Machinery` | Corridor B zemin altı makine / boru grubu. | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 3.61×1.07×11.61 | 10608 | Mesh×16 | static |  |
| `Structure_CorridorB_Room` | Corridor B ana gövdesi (duvar, zemin, tavan). | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.57×2.74×15.04 | 54071 | Mesh×5 | static | 54k tris |
| `Structure_CorridorB_WallGlass` | Corridor B cam duvar tarafı. | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.37×2.66×15.04 | 164 | Mesh | static |  |
| `Structure_CorridorB_WallMachine` | Corridor B makine duvarı tarafı. | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 0.88×2.06×15.04 | 2270 | Mesh | static |  |
| `Structure_CorridorB_Wires` | Corridor B kablo demetleri. | cgtrader/environments/SciFi_Corridor_B/Sci Fi Corridor_Fbx/Sci Fi Corridor.fbx | 4.82×0.23×13.75 | 5088 |  | static | Collider yok |
| `Structure_Floor_SciFi_5m` | 5 × 5 m metal zemin karosu (yalnız normal map). | sketchfab/props/sci-fi-floor/source/SM_ModularFloor.fbx | 5.00×0.01×5.00 | 194 | Box | static |  |
| `Structure_Loft_CurvedStairs` | Kavisli geniş merdiven (3,3 m). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 6.30×3.34×4.40 | 354 | Mesh | static |  |
| `Structure_Loft_SpiralStairs` | Döner metal merdiven (4,8 m). | sketchfab/environments/free-loft-17-interior-floors-view-of-the-city/source/Loft17_Sketch.fbx | 2.54×4.77×2.52 | 2157 | Mesh | static | Tema dışı kaynak ama lab'da kullanılabilir |
| `Structure_Modular_CorridorSegment` | Modular Pack hazır koridor segmenti (ışıklı). | Sci Fi Modular Pack/…/Starter/Profile1.prefab | 3.00×3.00×3.02 | 109152 | Mesh×22 | static | 109k tris, ağır; Light |
| `Structure_Modular_Floor1` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/Floor1.prefab | 1.92×0.12×1.50 | 10194 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_Floor2` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/Floor2.prefab | 1.92×0.12×1.50 | 26204 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_Floor4` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/Floor4.prefab | 0.96×0.12×0.75 | 20588 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_Floor5` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/Floor5.prefab | 1.92×0.12×0.75 | 20588 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_IntersectionSideFloor` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/IntersectionSideFloor.prefab | 0.07×0.11×3.00 | 160 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_ProfileDoorShell` | Kapılı koridor modülünün kabuğu. | Sci Fi Modular Pack/Models/ProfileDoor.fbx | 3.00×3.00×1.00 | 3456 | Mesh | static |  |
| `Structure_Modular_ProfileEnd` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/ProfileEnd.prefab | 3.00×3.00×1.00 | 3308 | Mesh | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_ProfileIntersection` | Modular koridor kavşak kabuğu. | Sci Fi Modular Pack/Models/ProfileIntersection.fbx | 3.00×3.00×3.00 | 168 | Mesh | static | 168 tris |
| `Structure_Modular_ProfileShell` | Modular 3 m koridor dış kabuğu (boş). | Sci Fi Modular Pack/Models/Profile1.fbx | 3.00×3.00×3.00 | 3744 | Mesh | static | İçine zemin/duvar parçaları eklenir |
| `Structure_Modular_ProfileWindow` | Pencereli koridor profili. | Sci Fi Modular Pack/…/ProfileWindow.prefab | 1.00×3.00×3.00 | 3116 | Mesh×4 | static | Materyalleri düzeltildi (bkz. ASSET_REPORT) |
| `Structure_Modular_SideFloor1` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/SideFloor1.prefab | 0.22×0.09×1.50 | 1564 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_SideFloor2` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/SideFloor2.prefab | 0.12×0.52×1.50 | 4028 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_SideWall1_1` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/SideWall1.1.prefab | 0.49×0.39×3.00 | 40 | Mesh | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_TopWall4` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/TopWall4.prefab | 2.03×0.12×1.50 | 188 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_Wall1` | Modular duvar şeridi, sade. | Sci Fi Modular Pack/Models/Wall1.fbx | 0.26×0.67×3.00 | 364 | Mesh | static | FBX'ten, paket materyali |
| `Structure_Modular_Wall12` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/Wall12.prefab | 3.00×2.00×0.12 | 188 | Box | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_Wall2` | Modular duvar şeridi, ışıklı/detaylı. | Sci Fi Modular Pack/Models/Wall2.fbx | 0.27×0.67×3.00 | 3600 | Mesh | static | FBX'ten, paket materyali |
| `Structure_Modular_Wall3` | Modular duvar şeridi, üçüncü tip. | Sci Fi Modular Pack/Models/Wall3.fbx | 0.31×0.67×3.00 | 968 | Mesh | static | FBX'ten, paket materyali |
| `Structure_Modular_WallIntersection` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/WallIntersection.prefab | 0.47×3.00×3.00 | 702 | Mesh | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_WallIntersection1` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/WallIntersection1.prefab | 0.30×0.67×0.32 | 284 | Mesh | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_WallIntersection2` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/WallIntersection2.prefab | 0.30×0.68×0.30 | 1452 | Mesh | static | Paket pivotu (merkez) korunur |
| `Structure_Modular_WallIntersection3` | Sci Fi Modular Pack 3 m koridor parçası. | Sci Fi Modular Pack/…/WallIntersection3.prefab | 0.30×0.68×0.43 | 1456 | Mesh | static | Paket pivotu (merkez) korunur |
| `Structure_SciLab_Alcove` | Lab odasının boru makinesi nişi (sağ arka). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 2.10×4.00×4.00 | 2632 | Mesh×2 | static | Ortak orijin |
| `Structure_SciLab_Ceiling` | Lab odası tavan paneli ve cam ışıklık. | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 14.00×0.65×8.00 | 358 | Mesh×2 | static | Ortak orijin |
| `Structure_SciLab_Floor` | Lab odası zemini (paneller + karolar). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 14.00×0.09×8.00 | 12632 | Mesh×2 | static | Oda prefab'ıyla aynı orijin |
| `Structure_SciLab_GlassPartition` | Cam bölme paneli (2,8 m). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 0.12×2.78×3.79 | 268 | Box | static | Ortak orijin |
| `Structure_SciLab_Room` | Sci-fi lab odasının tamamı (14 × 8 m, 4 m tavan, iki yanı açık set). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 14.16×4.05×8.06 | 179429 | Mesh×29 | static | Gerçek ölçek; glTF materyalleri; 179k tris; Level 1 / 3 için ana oda adayı |
| `Structure_SciLab_Walls` | Lab odası arka ve sol duvarları (pencere şeritli üst bant). | sketchfab/environments/sci-fi_lab/sci-fi_lab.glb | 14.06×4.00×8.04 | 16940 | Mesh×3 | static | Ortak orijin |
| `Structure_Train_SciFi` | 19 m sci-fi tren vagonu, dış görünüş. | sketchfab/props/sci-fi_train/sci-fi_train.glb | 19.00×2.95×3.84 | 4056 | Mesh×7 | static | Final kaçış / dekor |
| `Structure_TramBridge` | Tram köprüsü (91 m), uzak plan dekoru. | sketchfab/props/science_fiction_tramtrain_bridge/science_fiction_tramtrain_bridge.glb | 91.17×32.90×12.88 | 401513 |  | static | **402k tris**; collider yok |
| `Structure_Tunnel_Curved45` | Bakım tüneli 45° dönüş. | Survo_Assets/Worn Sci-Fi Horror Tunnel/Models/tunnel_curved_45.fbx | 15.49×3.24×9.18 | 10016 | Mesh | static | Survo, FBX'ten (R3) |
| `Structure_Tunnel_Curved90` | Bakım tüneli 90° dönüş. | Survo_Assets/Worn Sci-Fi Horror Tunnel/Models/tunnel_curved_90.fbx | 11.96×3.24×11.93 | 10016 | Mesh | static |  |
| `Structure_Tunnel_End` | Bakım tüneli kapama ucu. | Survo_Assets/Worn Sci-Fi Horror Tunnel/Models/tunnel_end.fbx | 0.45×3.40×4.00 | 636 | Mesh | static |  |
| `Structure_Tunnel_Straight` | 8 m düz bakım tüneli (içeriden görülür). | Survo_Assets/Worn Sci-Fi Horror Tunnel/Models/tunnel_straight.fbx | 8.00×3.24×3.95 | 5008 | Mesh | static | Tek yüzlü mesh |
| `Structure_VaccineBooth_Pipes` | Kabinin dış boruları. | fab/props/futuristic-vaccine-booth/source/Vaccine_Booth.fbx | 0.97×4.62×5.70 | 40204 |  | static | Ortak orijin; collider yok |
| `Structure_VRLevel_Corridor_Corner` | VR level kitinden L köşe. | fab/environments/sci-fi-level-design/source/VR test.fbx | 6.13×3.00×6.12 | 36332 | Mesh×9 | static | Shared materyal |
| `Structure_VRLevel_Corridor_Straight` | VR level kitinden düz koridor (4,6 × 3 × 6,1 m). | fab/environments/sci-fi-level-design/source/VR test.fbx | 4.61×3.00×6.09 | 28552 | Mesh×8 | static | Texture eşlemesi **belirsiz**, Shared materyal |
| `Structure_VRLevel_Corridor_Tee` | VR level kitinden T kavşak. | fab/environments/sci-fi-level-design/source/VR test.fbx | 7.63×3.00×6.12 | 41666 | Mesh×8 | static | Shared materyal |
| `Structure_VRLevel_EndWall` | VR level kitinden koridor kapama duvarı ve konsol. | fab/environments/sci-fi-level-design/source/VR test.fbx | 4.64×3.02×1.14 | 1857 | Mesh×2 | static |  |
| `Structure_VRLevel_Hall` | VR level kitinden büyük tünel salonu (18,9 m). | fab/environments/sci-fi-level-design/source/VR test.fbx | 7.63×5.49×18.86 | 144452 | Mesh×8 | static | 144k tris |
| `Structure_WallPanel_001` | 2 × 2 m sarı ışıklı duvar paneli (CC0). | sketchfab/props/free-scifi-panel-001-public-domain-cc0/source/SciFi_Panel_001.fbx | 2.00×2.00×0.27 | 3180 | Box | static | Texture'sız, Shared materyal |
| `Structure_WallPanel_006` | 2 × 2 m camlı duvar modülü (CC0). | sketchfab/props/free-sci-fi-panel-006-public-domain-cc0/source/SciFi_panel_006.fbx | 0.70×2.00×2.00 | 7000 | Box | static | Texture'sız, Shared materyal |
| `Structure_WH_CatwalkCorner` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Corner.prefab | 6.00×5.46×6.00 | 1271 | Mesh | static |  |
| `Structure_WH_CatwalkLong` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Long.prefab | 2.00×0.48×6.00 | 548 | Box | static |  |
| `Structure_WH_CatwalkLongRails` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Long Rails.prefab | 2.11×5.46×6.00 | 742 | Box×3 | static |  |
| `Structure_WH_CatwalkPillar01` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Pillar 01.prefab | 0.62×5.38×0.20 | 122 | Box | static |  |
| `Structure_WH_CatwalkPillar02` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Pillar 02.prefab | 0.46×5.38×0.20 | 120 | Box | static |  |
| `Structure_WH_CatwalkPillar03` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Pillar 03.prefab | 0.45×5.38×0.20 | 120 | Box | static |  |
| `Structure_WH_CatwalkPillarRails` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Pillar Rails.prefab | 2.00×5.46×0.20 | 162 | Mesh | static |  |
| `Structure_WH_CatwalkRailsLong` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Rails Long.prefab | 4.00×0.62×0.12 | 56 | Box | static |  |
| `Structure_WH_CatwalkRailsShort` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Rails Short.prefab | 2.00×0.62×0.12 | 24 | Box | static |  |
| `Structure_WH_CatwalkShort` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Short.prefab | 2.00×0.48×2.00 | 132 | Box | static |  |
| `Structure_WH_CatwalkStairs` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Catwalk Stairs.prefab | 8.66×5.46×6.00 | 1840 | Mesh×3 | static |  |
| `Structure_WH_CatwalkStairsWide` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/CatWalk Stairs Wide.prefab | 8.66×5.46×6.00 | 1840 | Mesh×3 | static |  |
| `Structure_WH_CeilingClosed` | Warehouse tavan modülü (Closed). | SciFi Warehouse Kit/…/Structures/Ceiling/Ceiling Closed.prefab | 6.00×0.17×6.00 | 12 | Box | static |  |
| `Structure_WH_CeilingSkylight` | Warehouse tavan modülü (Skylight). | SciFi Warehouse Kit/…/Structures/Ceiling/Ceiling Skylight.prefab | 6.00×0.51×6.00 | 124 | Box | static |  |
| `Structure_WH_CeilingSupport` | Warehouse taşıyıcı kolon / kiriş. | SciFi Warehouse Kit/…/Structures/Pillars and Beams/Ceiling Support.prefab | 6.00×0.60×0.15 | 180 | Box | static |  |
| `Structure_WH_Corridor_4Way` | Warehouse koridor modülü: 4Way. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor 4-Way.prefab | 18.00×5.80×18.00 | 1632 | Mesh×2,Box | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_4WayLights` | Warehouse koridor modülü: 4WayLights (tavan armatürlü). | SciFi Warehouse Kit/…/Structures/Corridors/Corridor 4-Way Lights.prefab | 18.00×5.80×18.00 | 1664 | Mesh×3 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Corner` | Warehouse koridor modülü: Corner. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Corner.prefab | 12.15×5.80×12.15 | 1150 | Mesh,Box×6 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_CornerLights` | Warehouse koridor modülü: CornerLights (tavan armatürlü). | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Corner Lights.prefab | 12.15×5.80×12.15 | 1174 | Box | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Deadend` | Warehouse koridor modülü: Deadend. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Deadend.prefab | 0.30×5.80×6.00 | 28 | Box | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_DeadendWindow` | Warehouse koridor modülü: DeadendWindow. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Deadend Window.prefab | 0.58×5.80×6.00 | 148 | Box | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Doors` | Warehouse koridor modülü: Doors. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Doors.prefab | 6.38×5.80×6.00 | 1092 | Mesh,Box×2 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_DoorsLights` | Warehouse koridor modülü: DoorsLights (tavan armatürlü). | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Doors Lights.prefab | 6.38×5.80×6.00 | 1100 | Box×2,Mesh | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Funnel` | Warehouse koridor modülü: Funnel. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Funnel.prefab | 14.50×5.80×14.05 | 580 | Mesh×3 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_InclineFull` | Warehouse koridor modülü: InclineFull. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Incline Full.prefab | 6.30×11.80×12.00 | 1966 | Mesh×4 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_InclineHalf` | Warehouse koridor modülü: InclineHalf. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Incline Half.prefab | 6.30×8.80×6.00 | 1394 | Mesh×3,Box | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Passthrough` | Warehouse koridor modülü: Passthrough. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Passthrough.prefab | 6.30×5.80×6.00 | 420 | Box×4 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_PassthroughLights` | Warehouse koridor modülü: PassthroughLights (tavan armatürlü). | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Passthrough Lights.prefab | 6.30×5.80×6.00 | 420 | Box×4 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_PassthroughWindows` | Warehouse koridor modülü: PassthroughWindows. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Passthrough Windows.prefab | 6.79×5.80×6.00 | 652 | Box×4 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Tee` | Warehouse koridor modülü: Tee. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Tee.prefab | 18.00×5.80×12.15 | 1394 | Mesh,Box×7 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_TeeLights` | Warehouse koridor modülü: TeeLights (tavan armatürlü). | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Tee Lights.prefab | 18.00×5.80×12.15 | 1422 | Mesh×3 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_Wide` | Warehouse koridor modülü: Wide. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Wide.prefab | 12.30×5.80×6.00 | 444 | Box×4 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_WideCorner` | Warehouse koridor modülü: WideCorner. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Wide Corner.prefab | 21.15×5.80×21.22 | 2380 | Mesh×3 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_WideCornerWindows` | Warehouse koridor modülü: WideCornerWindows. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Wide Corner Windows.prefab | 21.15×5.80×21.22 | 3112 | Mesh×3 | static | 6 m grid, köşe pivot |
| `Structure_WH_Corridor_WideWindows` | Warehouse koridor modülü: WideWindows. | SciFi Warehouse Kit/…/Structures/Corridors/Corridor Wide Windows.prefab | 18.30×5.80×18.30 | 932 | Box×2,Mesh | static | 6 m grid, köşe pivot |
| `Structure_WH_DuctElbow01` | Havalandırma kanalı parçası. | SciFi Warehouse Kit/…/Props/Ducts/Duct Elbow 01.prefab | 0.65×1.53×1.34 | 72 | Mesh | static |  |
| `Structure_WH_DuctElbow02` | Havalandırma kanalı parçası. | SciFi Warehouse Kit/…/Props/Ducts/Duct Elbow 02.prefab | 1.32×0.65×1.33 | 72 | Mesh | static |  |
| `Structure_WH_DuctStraight` | Havalandırma kanalı parçası. | SciFi Warehouse Kit/…/Props/Ducts/Duct Straight.prefab | 0.67×1.54×6.00 | 184 | Mesh | static |  |
| `Structure_WH_DuctTee` | Havalandırma kanalı parçası. | SciFi Warehouse Kit/…/Props/Ducts/Duct Tee.prefab | 1.99×0.65×1.33 | 118 | Mesh | static |  |
| `Structure_WH_DuctVent` | Havalandırma kanalı parçası. | SciFi Warehouse Kit/…/Props/Ducts/Duct Vent.prefab | 0.65×0.65×1.00 | 32 | Mesh | static |  |
| `Structure_WH_FloorTile01` | Warehouse 6 × 6 m zemin karosu. | SciFi Warehouse Kit/…/Structures/Floor/Floor Tile 01.prefab | 6.00×0.25×6.00 | 12 | Box | static |  |
| `Structure_WH_FloorTile02` | Warehouse 6 × 6 m zemin karosu. | SciFi Warehouse Kit/…/Structures/Floor/Floor Tile 02.prefab | 6.00×0.25×6.00 | 12 | Box | static |  |
| `Structure_WH_FloorTile03` | Warehouse 6 × 6 m zemin karosu. | SciFi Warehouse Kit/…/Structures/Floor/Floor Tile 03.prefab | 6.00×0.25×6.00 | 12 | Box | static |  |
| `Structure_WH_FloorTile04` | Warehouse 6 × 6 m zemin karosu. | SciFi Warehouse Kit/…/Structures/Floor/Floor Tile 04.prefab | 6.00×0.25×6.00 | 12 | Box | static |  |
| `Structure_WH_Pillar` | Warehouse taşıyıcı kolon / kiriş. | SciFi Warehouse Kit/…/Structures/Pillars and Beams/Pillar.prefab | 0.43×9.00×0.44 | 46 | Box | static |  |
| `Structure_WH_Pipes01` | Duvar boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Pipes 01.prefab | 0.14×9.20×0.35 | 126 | Box | static | Collider yok sayılabilir |
| `Structure_WH_Pipes02` | Duvar boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Pipes 02.prefab | 0.11×7.12×3.13 | 192 | Box | static | Collider yok sayılabilir |
| `Structure_WH_Pipes03` | Duvar boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Pipes 03.prefab | 0.16×1.95×4.16 | 174 | Box | static | Collider yok sayılabilir |
| `Structure_WH_Pipes04` | Duvar boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Pipes 04.prefab | 0.24×6.33×2.72 | 242 | Box | static | Collider yok sayılabilir |
| `Structure_WH_Pipes05` | Duvar boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Pipes 05.prefab | 0.16×5.18×5.98 | 155 | Box | static | Collider yok sayılabilir |
| `Structure_WH_Pipes06` | Duvar boru hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Pipes 06.prefab | 0.24×6.34×3.20 | 564 | Box | static | Collider yok sayılabilir |
| `Structure_WH_ShortStairs` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Short Stairs.prefab | 1.79×1.28×2.39 | 270 | Mesh | static |  |
| `Structure_WH_ShortStairsWide` | Warehouse yürüme yolu / merdiven parçası. | SciFi Warehouse Kit/…/Structures/Catwalk/Short Stairs Wide.prefab | 1.79×1.28×3.91 | 270 | Mesh | static |  |
| `Structure_WH_Sprinkler01` | Tavan yangın sprinkler hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Sprinkler 01.prefab | 0.20×0.94×6.05 | 658 | Box | static | Yangın bulmacası dekoru |
| `Structure_WH_Sprinkler02` | Tavan yangın sprinkler hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Sprinkler 02.prefab | 0.54×0.94×6.09 | 706 | Box | static | Yangın bulmacası dekoru |
| `Structure_WH_Sprinkler03` | Tavan yangın sprinkler hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Sprinkler 03.prefab | 0.54×0.94×6.09 | 706 | Box | static | Yangın bulmacası dekoru |
| `Structure_WH_Sprinkler04` | Tavan yangın sprinkler hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Sprinkler 04.prefab | 0.20×1.20×6.09 | 670 | Box | static | Yangın bulmacası dekoru |
| `Structure_WH_Sprinkler05` | Tavan yangın sprinkler hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Sprinkler 05.prefab | 0.20×0.94×6.10 | 706 | Box | static | Yangın bulmacası dekoru |
| `Structure_WH_Sprinkler06` | Tavan yangın sprinkler hattı. | SciFi Warehouse Kit/…/Structures/Structure Props/Sprinkler 06.prefab | 0.10×0.76×3.05 | 102 | Box | static | Yangın bulmacası dekoru |
| `Structure_WH_WallCorner` | Warehouse duvar modülü. | SciFi Warehouse Kit/…/Structures/Walls/Wall Corner.prefab | 6.15×10.00×6.15 | 56 | Box×2 | static | 6 m grid |
| `Structure_WH_WallCorridor` | Warehouse duvar modülü. | SciFi Warehouse Kit/…/Structures/Walls/Wall Corridor.prefab | 0.30×9.00×6.00 | 160 | Box×3 | static | 6 m grid |
| `Structure_WH_WallFan` | Warehouse duvar modülü. | SciFi Warehouse Kit/…/Structures/Walls/Wall Fan.prefab | 2.19×10.00×6.00 | 994 | Mesh×3 |  | 6 m grid |
| `Structure_WH_WallPlain` | Warehouse duvar modülü. | SciFi Warehouse Kit/…/Structures/Walls/Wall Plain.prefab | 0.30×10.00×6.00 | 44 | Box | static | 6 m grid |
| `Structure_WH_WallSupport` | Warehouse duvar modülü. | SciFi Warehouse Kit/…/Structures/Pillars and Beams/Wall Support.prefab | 0.40×9.00×0.20 | 56 | Box | static | 6 m grid |
| `Structure_WH_WallWindow` | Warehouse duvar modülü. | SciFi Warehouse Kit/…/Structures/Walls/Wall Window.prefab | 0.30×10.00×6.00 | 232 | Box | static | 6 m grid |

