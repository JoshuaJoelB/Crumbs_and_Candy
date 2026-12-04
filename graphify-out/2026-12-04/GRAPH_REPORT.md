# Graph Report - Crumbs_and_Candy  (2026-12-04)

## Corpus Check
- 63 files · ~21,993 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 613 file(s) not represented in the graph (top: .meta 382, .asset 61, .fbx 36)
- WARNING: 613 of 729 files seen (84%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1144 nodes · 2075 edges · 107 communities (44 shown, 63 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 88 edges (avg confidence: 0.83)
- Token cost: 1,400 input · 1,300 output

## Graph Freshness
- Built from commit: `4686198c`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BattleManager
- BlacksmithUI
- Card Collection and Upgrades
- Shop Manager and Purchase UI
- unityengine
- PlayerMovement
- FairytalePostProcessingSetup
- Game Stats Manager
- BlacksmithInteraction
- BattleManager.ApplyEffect
- com.unity.modules.ui@1.0.0
- Enemy Database and Battle Triggers
- Tutorial Readme Editor
- com.unity.render-pipelines.core
- VictoryRewardUI
- Pause Menu and Location Title
- Unity Package Lock (Audio Modules)
- Card Effect Types
- Animator
- com.unity.modules.uielements@1.0.0
- Unity Package Lock (XR Modules)
- CharacterController
- com.unity.modules.jsonserialize@1.0.0
- Card Data and Database
- com.unity.modules.animation@1.0.0
- dependencies
- com.unity.ugui
- Project Docs and Font Licenses
- Unity Package Lock (Visual Scripting)
- Shop Database and Catalog
- TMP_Text
- com.unity.burst
- Card Classes
- CardFlow
- UI Sprites and Screen Backdrops
- NPCBattleTrigger
- dependencies
- com.unity.ide.rider
- com.unity.modules.audio@1.0.0
- com.unity.modules.imageconversion
- com.unity.test-framework@1.4.6
- com.unity.modules.physics@1.0.0
- CardInstance
- Solution and Assembly Definitions
- com.unity.modules.imgui@1.0.0
- com.unity.inputsystem
- State
- com.unity.searcher
- Tree Texture Strips
- Graphify Usage Rules
- Wood Material Textures
- Universal Render Pipeline Icon
- DefeatUI
- Unity Package Lock (Collab Proxy Package)
- Unity Package Lock (Rider Package)
- Unity Package Lock (Visual Studio IDE)
- Unity Package Lock (Input System)
- Unity Package Lock (Accessibility Module)
- Unity Package Lock (Adaptive Performance)
- manifest.json
- Unity Package Lock (Android JNI)
- com.unity.modules.terrain
- Unity Package Lock (Audio Module)
- Unity Package Lock (Director Module)
- Unity Package Lock (Image Conversion Module)
- StartBt
- Unity Package Lock (Physics Module)
- Unity Package Lock (Physics2D Module)
- com.unity.modules.cloth@1.0.0
- Unity Package Lock (Screen Capture Module)
- Unity Package Lock (Terrain Physics Module)
- com.unity.modules.imgui@1.0.0
- Unity Package Lock (Tilemap Module)
- com.unity.modules.particlesystem@1.0.0
- Unity Package Lock (WebRequest AssetBundle Module)
- com.unity.modules.terrain@1.0.0
- Unity Package Lock (WebRequest Texture Module)
- Unity Package Lock (WebRequest WWW Module)
- Unity Package Lock (Vector Graphics Module)
- Unity Package Lock (Vehicles Module)
- Unity Package Lock (Wind Dependencies)
- Unity Package Lock (Multiplayer Center)
- Unity Package Lock (ProBuilder)
- Unity Package Lock (URP Package)
- Unity Package Lock (Timeline Package)
- com.unity.modules.ui@1.0.0
- Unity Package Lock (Visual Scripting Package)
- EmojiOne Sprite Sheet
- Night Sky HDR Photo
- Plane Base Color Texture
- com.unity.modules.unityanalytics@1.0.0
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.shadergraph@17.0.3
- MonoBehaviour
- com.unity.modules.xr@1.0.0
- ShopDatabase
- CardInventoryUI
- com.unity.postprocessing@3.5.4
- com.unity.test-framework@1.8.0
- RandomChest
- com.unity.ide.visualstudio
- DamagePopup
- HUDVisibilityController
- com.unity.modules.umbra

## God Nodes (most connected - your core abstractions)
1. `BattleManager` - 53 edges
2. `BlacksmithUI` - 43 edges
3. `PlayerMovement` - 34 edges
4. `PlayerCardData` - 33 edges
5. `ShopManager` - 32 edges
6. `PlayerCardEntry` - 28 edges
7. `GameStatsManager` - 23 edges
8. `CardInstance` - 22 edges
9. `PlayerDataViewer` - 21 edges
10. `BlacksmithInteraction` - 21 edges

## Surprising Connections (you probably didn't know these)
- `Main Menu Backdrop Scene (Purple Candy Forest)` --semantically_similar_to--> `Crumbs and Candy Low-Poly Candy Forest World`  [INFERRED] [semantically similar]
  Assets/Assets/Scenes/UI/MainMenu.png → Banner.png
- `Crumbs and Candy (Game)` --conceptually_related_to--> `Unity Editor Version 6000.6.8f1`  [INFERRED]
  README.md → ProjectSettings/ProjectVersion.txt
- `Crumbs and Candy (Game)` --conceptually_related_to--> `Liberation Sans Font (Arimo/Tinos/Cousine lineage)`  [INFERRED]
  README.md → Assets/Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt
- `Main Menu Backdrop Scene (Purple Candy Forest)` --semantically_similar_to--> `Pause Menu Backdrop (Pastel Low-Poly Gradient)`  [INFERRED] [semantically similar]
  Assets/Assets/Scenes/UI/MainMenu.png → Assets/Assets/Scenes/UI/Pause.png
- `Horizontal Wood Plank Wall Cladding Texture` --semantically_similar_to--> `Vertical Wood Strip Flooring Texture`  [INFERRED] [semantically similar]
  Assets/Assets/Scenes/oneskin/Materials/wale.jpg → Assets/Assets/Scenes/oneskin/Materials/woodf.jpg

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Tree 1 Texture Set (diffuse, normal/specular, shadow, translucency/gloss)** — assets_assets_tree_1_textures_diffuse_tree_diffuse_color_texture, assets_assets_tree_1_textures_normal_specular_tree_normal_specular_texture, assets_assets_tree_1_textures_shadow_tree_shadow_texture, assets_assets_tree_1_textures_translucency_gloss_tree_translucency_gloss_texture [INFERRED 0.85]
- **TextMesh Pro Third-Party Asset Bundle (font, line-breaking tables, emoji sprites)** — assets_assets_textmesh_pro_fonts_liberationsans_ofl_liberation_font, assets_assets_textmesh_pro_resources_linebreaking_following_characters_character_set, assets_assets_textmesh_pro_resources_linebreaking_leading_characters_character_set, assets_assets_textmesh_pro_sprites_emojione_attribution_emojione [INFERRED 0.85]

## Communities (107 total, 63 thin omitted)

### Community 2 - "Card Collection and Upgrades"
Cohesion: 0.05
Nodes (21): BuildDataReset, CardCollection, CardAcquisitionLog, CardAcquisitionSource, EnemyReward, InitialDeck, RandomChest, Shop (+13 more)

### Community 3 - "Shop Manager and Purchase UI"
Cohesion: 0.08
Nodes (8): ShopCardItem, ShopUI, PlayerProfile, HandSize, MaxHp, XpToNext, ShopManager, IsOpen

### Community 4 - "unityengine"
Cohesion: 0.07
Nodes (4): GameReset, PersistentUI, ResetDataOnBuild, callbackOrder

### Community 5 - "PlayerMovement"
Cohesion: 0.14
Nodes (6): PlayerMovement, Controller, CurrentInput, IsMoving, MoveSpeed, BattleTransfer

### Community 6 - "FairytalePostProcessingSetup"
Cohesion: 0.10
Nodes (7): FairytalePostProcessingSetup, Mood, CrimsonPlum, TealNight, TwilightViolet, MoodValues, SceneEntry

### Community 7 - "Game Stats Manager"
Cohesion: 0.16
Nodes (3): GameStatsManager, Instance, StatBlock

### Community 10 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 11 - "Enemy Database and Battle Triggers"
Cohesion: 0.23
Nodes (3): EnemyCardEntry, EnemyData, EnemyDatabase

### Community 12 - "Tutorial Readme Editor"
Cohesion: 0.08
Nodes (14): PlayerStats, atkValue, defValue, hpValue, spdValue, PlayerDataViewerEditor, ReadmeEditor, BodyStyle (+6 more)

### Community 13 - "com.unity.render-pipelines.core"
Cohesion: 0.13
Nodes (16): depth, source, version, dependencies, depth, source, version, dependencies (+8 more)

### Community 15 - "Pause Menu and Location Title"
Cohesion: 0.16
Nodes (4): PauseMenu, Instance, IsPaused, LocationTitle

### Community 16 - "Unity Package Lock (Audio Modules)"
Cohesion: 0.09
Nodes (23): dependencies, depth, source, version, dependencies, depth, source, version (+15 more)

### Community 17 - "Card Effect Types"
Cohesion: 0.12
Nodes (16): CardEffectType, AddJunkCards, Armor, ArmorAndDraw, CounterNextAttack, Damage, DamageAndReduce, DirectHpDamage (+8 more)

### Community 19 - "com.unity.modules.uielements@1.0.0"
Cohesion: 0.13
Nodes (15): depth, source, version, dependencies, depth, source, version, dependencies (+7 more)

### Community 20 - "Unity Package Lock (XR Modules)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 22 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.06
Nodes (32): dependencies, depth, source, version, dependencies, depth, source, version (+24 more)

### Community 23 - "Card Data and Database"
Cohesion: 0.22
Nodes (5): CardData, CardDatabase, Secondary, Tertiary, Value

### Community 25 - "dependencies"
Cohesion: 0.15
Nodes (13): dependencies, com.unity.ai.navigation@2.0.16, com.unity.cinemachine@6.6.0, com.unity.modules.tetgen@1.0.0, com.unity.modules.umbra@1.0.0, com.unity.modules.unitywebrequestaudio@1.0.0, com.unity.modules.video@1.0.0, com.unity.modules.unitywebrequestaudio (+5 more)

### Community 26 - "com.unity.ugui"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, url (+4 more)

### Community 27 - "Project Docs and Font Licenses"
Cohesion: 0.17
Nodes (13): Liberation Sans Font (Arimo/Tinos/Cousine lineage), SIL Open Font License 1.1, Line-Breaking Following (Closing) Character Set, Line-Breaking Leading (Opening) Character Set, TextMesh Pro Line-Breaking Character Pairing, EmojiOne Emoji Set, Unity Editor Version 6000.6.8f1, Card-Based Combat, Exploration and Resource Management (+5 more)

### Community 28 - "Unity Package Lock (Visual Scripting)"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 29 - "Shop Database and Catalog"
Cohesion: 0.25
Nodes (5): ShopItem, CanPurchase, CardClass, CardInfo, CardName

### Community 30 - "TMP_Text"
Cohesion: 0.20
Nodes (3): GlobalHUD, StatBar, VolumeSettings

### Community 31 - "com.unity.burst"
Cohesion: 0.08
Nodes (27): dependencies, depth, source, version, dependencies, depth, source, version (+19 more)

### Community 32 - "Card Classes"
Cohesion: 0.22
Nodes (8): CardClass, Basic, Berserker, Enemy, Mage, Normal, Trickster, Warrior

### Community 34 - "UI Sprites and Screen Backdrops"
Cohesion: 0.33
Nodes (6): Close Button Icon (Red X), Card UI Template, Main Menu Backdrop Scene (Purple Candy Forest), Pause Menu Backdrop (Pastel Low-Poly Gradient), Crumbs and Candy Low-Poly Candy Forest World, Playable Candy-Themed World Setting

### Community 36 - "dependencies"
Cohesion: 0.09
Nodes (22): dependencies, depth, source, url, version, dependencies, depth, source (+14 more)

### Community 37 - "com.unity.ide.rider"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 38 - "com.unity.modules.audio@1.0.0"
Cohesion: 0.06
Nodes (40): dependencies, depth, source, version, dependencies, depth, source, version (+32 more)

### Community 39 - "com.unity.modules.imageconversion"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 40 - "com.unity.test-framework@1.4.6"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, dependencies, depth (+10 more)

### Community 41 - "com.unity.modules.physics@1.0.0"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 44 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, url (+4 more)

### Community 45 - "com.unity.inputsystem"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.inputsystem

### Community 46 - "State"
Cohesion: 0.40
Nodes (5): State, Ended, EnemyTurn, Inactive, PlayerTurn

### Community 47 - "com.unity.searcher"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 49 - "Tree Texture Strips"
Cohesion: 0.67
Nodes (4): Tree Diffuse Color Texture Strip (near-uniform 64x1024), Tree Normal/Specular Texture Strip (near-uniform green-tinted 64x1024), Tree Shadow Texture Strip (near-uniform 64x1024), Tree Translucency/Gloss Texture Strip (near-uniform blue 64x1024)

### Community 60 - "manifest.json"
Cohesion: 0.15
Nodes (12): com.unity.modules.ai@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.jsonserialize@1.0.0, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.uielements@1.0.0, com.unity.ugui@2.6.0, com.unity.modules.ai, com.unity.modules.assetbundle (+4 more)

### Community 62 - "com.unity.modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 92 - "packages-lock.json"
Cohesion: 0.08
Nodes (25): dependencies, depth, source, version, dependencies, depth, source, version (+17 more)

### Community 94 - "com.unity.shadergraph@17.0.3"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, depth, source, version (+3 more)

### Community 95 - "MonoBehaviour"
Cohesion: 0.29
Nodes (3): SceneUIController, CardPrefabManager, CardUI

### Community 103 - "com.unity.ide.visualstudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.visualstudio

### Community 108 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

## Knowledge Gaps
- **84 isolated node(s):** `Inactive`, `PlayerTurn`, `EnemyTurn`, `Ended`, `IsBusy` (+79 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 413 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **63 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.modules.ui@1.0.0`, `com.unity.render-pipelines.core`, `Unity Package Lock (Audio Modules)`, `com.unity.modules.uielements@1.0.0`, `Unity Package Lock (XR Modules)`, `com.unity.modules.jsonserialize@1.0.0`, `com.unity.ugui`, `Unity Package Lock (Visual Scripting)`, `com.unity.burst`, `com.unity.ide.rider`, `com.unity.modules.audio@1.0.0`, `com.unity.modules.imageconversion`, `com.unity.test-framework@1.4.6`, `com.unity.modules.physics@1.0.0`, `com.unity.modules.imgui@1.0.0`, `com.unity.inputsystem`, `com.unity.searcher`, `com.unity.modules.terrain`, `packages-lock.json`, `com.unity.shadergraph@17.0.3`, `com.unity.ide.visualstudio`, `com.unity.modules.umbra`?**
  _High betweenness centrality (0.098) - this node is a cross-community bridge._
- **What connects `Inactive`, `PlayerTurn`, `EnemyTurn` to the rest of the system?**
  _84 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Card Collection and Upgrades` be split into smaller, more focused modules?**
  _Cohesion score 0.05106382978723404 - nodes in this community are weakly interconnected._
- **Why does `BlacksmithUI` connect `BlacksmithUI` to `Card Collection and Upgrades`, `Shop Manager and Purchase UI`, `unityengine`, `PlayerMovement`, `BlacksmithInteraction`, `CardInstance`, `DefeatUI`, `TMP_Text`, `MonoBehaviour`?**
  _High betweenness centrality (0.051) - this node is a cross-community bridge._
- **Should `Shop Manager and Purchase UI` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `BattleManager` connect `BattleManager` to `CardFlow`, `Card Collection and Upgrades`, `unityengine`, `CardDatabase.Get`, `PlayerMovement`, `Game Stats Manager`, `BlacksmithInteraction`, `BattleManager.ApplyEffect`, `Enemy Database and Battle Triggers`, `VictoryRewardUI`, `State`, `BattleManager.EndBattle`, `Animator`, `DefeatUI`, `TMP_Text`, `MonoBehaviour`?**
  _High betweenness centrality (0.045) - this node is a cross-community bridge._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.06557377049180328 - nodes in this community are weakly interconnected._