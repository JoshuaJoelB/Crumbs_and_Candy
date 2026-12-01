# Graph Report - Crumbs_and_Candy  (2026-12-01)

## Corpus Check
- 56 files · ~19,339 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 509 file(s) not represented in the graph (top: .meta 312, .asset 56, .fbx 29)
- WARNING: 509 of 597 files seen (85%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1050 nodes · 1904 edges · 99 communities (52 shown, 47 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 94 edges (avg confidence: 0.83)
- Token cost: 1,400 input · 1,300 output

## Graph Freshness
- Built from commit: `23883553`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Battle Manager and Combat Flow
- BlacksmithUI
- Card Collection and Upgrades
- Shop Manager and Purchase UI
- Player Stats and Pause Menu
- Player Movement and Door Triggers
- com.unity.render-pipelines.core
- Game Stats Manager
- com.unity.modules.ui@1.0.0
- Unity Package Lock (Render Modules)
- Unity Package Lock (Input Modules)
- Enemy Database and Battle Triggers
- Tutorial Readme Editor
- Unity Package Lock (UI Modules)
- com.unity.modules.accessibility
- Pause Menu and Location Title
- Unity Package Lock (Audio Modules)
- Card Effect Types
- CardInstance
- com.unity.modules.vectorgraphics
- Unity Package Lock (XR Modules)
- Unity Package Lock (Analytics)
- Unity Package Lock (Text Modules)
- Card Data and Database
- Unity Project Packages (Modules)
- Unity Project Packages (Core)
- com.unity.settings-manager@1.0.3
- Project Docs and Font Licenses
- Unity Package Lock (Visual Scripting)
- Shop Database and Catalog
- com.unity.modules.imgui@1.0.0
- Unity Package Lock (Timeline)
- Card Classes
- MonoBehaviour
- UI Sprites and Screen Backdrops
- Shop Items and Stock
- Unity Package Lock (Rider IDE)
- Unity Package Lock (Collab Proxy)
- Unity Package Lock (Asset Bundle)
- Unity Package Lock (Image Conversion)
- Unity Package Lock (WebRequest)
- Unity Package Lock (WebRequest AssetBundle)
- Unity Package Lock (WebRequest Audio)
- Solution and Assembly Definitions
- Unity Package Lock (Screen Capture)
- Unity Package Lock (Unity Analytics)
- Unity Package Lock (WebRequest Texture)
- Unity Package Lock (WebRequest WWW)
- Unity Package Lock (Wind Module)
- Tree Texture Strips
- Graphify Usage Rules
- Wood Material Textures
- Universal Render Pipeline Icon
- Unity Package Lock (Cinemachine)
- Unity Package Lock (Collab Proxy Package)
- Unity Package Lock (Rider Package)
- Unity Package Lock (Visual Studio IDE)
- Unity Package Lock (Input System)
- Unity Package Lock (Accessibility Module)
- Unity Package Lock (Adaptive Performance)
- Unity Package Lock (AI Module)
- Unity Package Lock (Android JNI)
- Unity Package Lock (Asset Bundle Module)
- Unity Package Lock (Audio Module)
- Unity Package Lock (Director Module)
- Unity Package Lock (Image Conversion Module)
- Unity Package Lock (JSON Serialize Module)
- Unity Package Lock (Physics Module)
- Unity Package Lock (Physics2D Module)
- Unity Package Lock (PhysicsCore2D Module)
- Unity Package Lock (Screen Capture Module)
- Unity Package Lock (Terrain Physics Module)
- Unity Package Lock (TetGen Module)
- Unity Package Lock (Tilemap Module)
- Unity Package Lock (UI Elements Module)
- Unity Package Lock (WebRequest AssetBundle Module)
- Unity Package Lock (WebRequest Audio Module)
- Unity Package Lock (WebRequest Texture Module)
- Unity Package Lock (WebRequest WWW Module)
- Unity Package Lock (Vector Graphics Module)
- Unity Package Lock (Vehicles Module)
- Unity Package Lock (Wind Dependencies)
- Unity Package Lock (Multiplayer Center)
- Unity Package Lock (ProBuilder)
- Unity Package Lock (URP Package)
- Unity Package Lock (Timeline Package)
- Unity Package Lock (UGUI Package)
- Unity Package Lock (Visual Scripting Package)
- EmojiOne Sprite Sheet
- Night Sky HDR Photo
- Plane Base Color Texture
- BlacksmithInteraction
- com.unity.searcher
- com.unity.profiling.core
- StartBt
- DefeatUI
- com.unity.modules.tetgen
- com.unity.modules.umbra
- com.unity.modules.video

## God Nodes (most connected - your core abstractions)
1. `BattleManager` - 48 edges
2. `BlacksmithUI` - 43 edges
3. `PlayerCardData` - 33 edges
4. `ShopManager` - 33 edges
5. `PlayerMovement` - 31 edges
6. `PlayerCardEntry` - 28 edges
7. `CardInstance` - 23 edges
8. `GameStatsManager` - 23 edges
9. `BlacksmithInteraction` - 21 edges
10. `PlayerDataViewer` - 21 edges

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

## Communities (99 total, 47 thin omitted)

### Community 0 - "Battle Manager and Combat Flow"
Cohesion: 0.05
Nodes (11): PlayerController, BattleManager, IsBusy, State, Ended, EnemyTurn, Inactive, PlayerTurn (+3 more)

### Community 1 - "BlacksmithUI"
Cohesion: 0.11
Nodes (3): BlacksmithUI, IsOpen, EscapeUI

### Community 2 - "Card Collection and Upgrades"
Cohesion: 0.06
Nodes (20): CardCollection, CardAcquisitionLog, CardAcquisitionSource, EnemyReward, InitialDeck, RandomChest, Shop, PlayerCardCollectionSaveData (+12 more)

### Community 3 - "Shop Manager and Purchase UI"
Cohesion: 0.07
Nodes (8): ShopCardItem, ShopUI, DamagePopup, PlayerProfile, MaxHp, XpToNext, ShopManager, IsOpen

### Community 4 - "Player Stats and Pause Menu"
Cohesion: 0.08
Nodes (7): PlayerStats, atkValue, defValue, hpValue, spdValue, Readme, Section

### Community 5 - "Player Movement and Door Triggers"
Cohesion: 0.07
Nodes (10): DoorExit, PlayerMovement, Controller, CurrentInput, IsMoving, MoveSpeed, ShopInteraction, BattleTransfer (+2 more)

### Community 6 - "com.unity.render-pipelines.core"
Cohesion: 0.13
Nodes (16): depth, source, version, dependencies, depth, source, version, dependencies (+8 more)

### Community 7 - "Game Stats Manager"
Cohesion: 0.11
Nodes (5): GameStatsManager, Instance, StatBlock, StatBar, VolumeSettings

### Community 8 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 9 - "Unity Package Lock (Render Modules)"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 10 - "Unity Package Lock (Input Modules)"
Cohesion: 0.09
Nodes (23): dependencies, depth, source, url, version, dependencies, depth, source (+15 more)

### Community 11 - "Enemy Database and Battle Triggers"
Cohesion: 0.29
Nodes (3): EnemyCardEntry, EnemyData, EnemyDatabase

### Community 12 - "Tutorial Readme Editor"
Cohesion: 0.14
Nodes (7): PlayerDataViewerEditor, ReadmeEditor, BodyStyle, ButtonStyle, HeadingStyle, LinkStyle, TitleStyle

### Community 13 - "Unity Package Lock (UI Modules)"
Cohesion: 0.08
Nodes (25): dependencies, depth, source, version, dependencies, depth, source, version (+17 more)

### Community 14 - "com.unity.modules.accessibility"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.accessibility

### Community 15 - "Pause Menu and Location Title"
Cohesion: 0.11
Nodes (5): PauseMenu, Instance, IsPaused, GameReset, LocationTitle

### Community 16 - "Unity Package Lock (Audio Modules)"
Cohesion: 0.08
Nodes (29): dependencies, depth, source, version, dependencies, depth, source, version (+21 more)

### Community 17 - "Card Effect Types"
Cohesion: 0.12
Nodes (16): CardEffectType, AddJunkCards, Armor, ArmorAndDraw, CounterNextAttack, Damage, DamageAndReduce, DirectHpDamage (+8 more)

### Community 19 - "com.unity.modules.vectorgraphics"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.vectorgraphics

### Community 20 - "Unity Package Lock (XR Modules)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 21 - "Unity Package Lock (Analytics)"
Cohesion: 0.08
Nodes (27): dependencies, depth, source, version, dependencies, depth, source, version (+19 more)

### Community 22 - "Unity Package Lock (Text Modules)"
Cohesion: 0.13
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 23 - "Card Data and Database"
Cohesion: 0.22
Nodes (5): CardData, CardDatabase, Secondary, Tertiary, Value

### Community 24 - "Unity Project Packages (Modules)"
Cohesion: 0.14
Nodes (13): com.unity.modules.animation@1.0.0, com.unity.modules.particlesystem@1.0.0, com.unity.modules.ui@1.0.0, com.unity.modules.video@1.0.0, com.unity.modules.xr@1.0.0, com.unity.test-framework@1.8.0, com.unity.modules.animation, com.unity.modules.particlesystem (+5 more)

### Community 25 - "Unity Project Packages (Core)"
Cohesion: 0.14
Nodes (14): dependencies, com.unity.ai.navigation@2.0.16, com.unity.modules.cloth@1.0.0, com.unity.modules.imgui@1.0.0, com.unity.modules.terrain@1.0.0, com.unity.modules.umbra@1.0.0, com.unity.modules.unityanalytics@1.0.0, com.unity.modules.unitywebrequest@1.0.0 (+6 more)

### Community 26 - "com.unity.settings-manager@1.0.3"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, url, version, dependencies, depth, source (+10 more)

### Community 27 - "Project Docs and Font Licenses"
Cohesion: 0.17
Nodes (13): Liberation Sans Font (Arimo/Tinos/Cousine lineage), SIL Open Font License 1.1, Line-Breaking Following (Closing) Character Set, Line-Breaking Leading (Opening) Character Set, TextMesh Pro Line-Breaking Character Pairing, EmojiOne Emoji Set, Unity Editor Version 6000.6.8f1, Card-Based Combat, Exploration and Resource Management (+5 more)

### Community 28 - "Unity Package Lock (Visual Scripting)"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 30 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.09
Nodes (24): dependencies, depth, source, version, dependencies, depth, source, version (+16 more)

### Community 31 - "Unity Package Lock (Timeline)"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 32 - "Card Classes"
Cohesion: 0.22
Nodes (8): CardClass, Basic, Berserker, Enemy, Mage, Normal, Trickster, Warrior

### Community 33 - "MonoBehaviour"
Cohesion: 0.19
Nodes (4): CardInventoryUI, CardPrefabManager, CardUI, VictoryRewardUI

### Community 34 - "UI Sprites and Screen Backdrops"
Cohesion: 0.33
Nodes (6): Close Button Icon (Red X), Card UI Template, Main Menu Backdrop Scene (Purple Candy Forest), Pause Menu Backdrop (Pastel Low-Poly Gradient), Crumbs and Candy Low-Poly Candy Forest World, Playable Candy-Themed World Setting

### Community 35 - "Shop Items and Stock"
Cohesion: 0.33
Nodes (5): ShopItem, CanPurchase, CardClass, CardInfo, CardName

### Community 36 - "Unity Package Lock (Rider IDE)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 37 - "Unity Package Lock (Collab Proxy)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 38 - "Unity Package Lock (Asset Bundle)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.assetbundle, com.unity.modules.assetbundle

### Community 39 - "Unity Package Lock (Image Conversion)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.imageconversion, com.unity.modules.imageconversion

### Community 40 - "Unity Package Lock (WebRequest)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequest@1.0.0, com.unity.modules.unitywebrequest

### Community 41 - "Unity Package Lock (WebRequest AssetBundle)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestassetbundle, com.unity.modules.unitywebrequestassetbundle

### Community 42 - "Unity Package Lock (WebRequest Audio)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestaudio, com.unity.modules.unitywebrequestaudio

### Community 44 - "Unity Package Lock (Screen Capture)"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.screencapture

### Community 45 - "Unity Package Lock (Unity Analytics)"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unityanalytics

### Community 46 - "Unity Package Lock (WebRequest Texture)"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequesttexture

### Community 47 - "Unity Package Lock (WebRequest WWW)"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequestwww

### Community 48 - "Unity Package Lock (Wind Module)"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.wind

### Community 49 - "Tree Texture Strips"
Cohesion: 0.67
Nodes (4): Tree Diffuse Color Texture Strip (near-uniform 64x1024), Tree Normal/Specular Texture Strip (near-uniform green-tinted 64x1024), Tree Shadow Texture Strip (near-uniform 64x1024), Tree Translucency/Gloss Texture Strip (near-uniform blue 64x1024)

### Community 92 - "com.unity.searcher"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 93 - "com.unity.profiling.core"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.profiling.core, com.unity.profiling.core

### Community 96 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 97 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

### Community 98 - "com.unity.modules.video"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.video

## Knowledge Gaps
- **79 isolated node(s):** `Inactive`, `PlayerTurn`, `EnemyTurn`, `Ended`, `IsBusy` (+74 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 386 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **47 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `Unity Package Lock (Text Modules)` to `com.unity.render-pipelines.core`, `com.unity.modules.ui@1.0.0`, `Unity Package Lock (Render Modules)`, `Unity Package Lock (Input Modules)`, `Unity Package Lock (UI Modules)`, `com.unity.modules.accessibility`, `Unity Package Lock (Audio Modules)`, `com.unity.modules.vectorgraphics`, `Unity Package Lock (XR Modules)`, `Unity Package Lock (Analytics)`, `com.unity.settings-manager@1.0.3`, `Unity Package Lock (Visual Scripting)`, `com.unity.modules.imgui@1.0.0`, `Unity Package Lock (Timeline)`, `Unity Package Lock (Rider IDE)`, `Unity Package Lock (Collab Proxy)`, `Unity Package Lock (Asset Bundle)`, `Unity Package Lock (Image Conversion)`, `Unity Package Lock (WebRequest)`, `Unity Package Lock (WebRequest AssetBundle)`, `Unity Package Lock (WebRequest Audio)`, `Unity Package Lock (Screen Capture)`, `Unity Package Lock (Unity Analytics)`, `Unity Package Lock (WebRequest Texture)`, `Unity Package Lock (WebRequest WWW)`, `Unity Package Lock (Wind Module)`, `com.unity.searcher`, `com.unity.profiling.core`, `com.unity.modules.tetgen`, `com.unity.modules.umbra`, `com.unity.modules.video`?**
  _High betweenness centrality (0.132) - this node is a cross-community bridge._
- **What connects `Inactive`, `PlayerTurn`, `EnemyTurn` to the rest of the system?**
  _79 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Battle Manager and Combat Flow` be split into smaller, more focused modules?**
  _Cohesion score 0.0528169014084507 - nodes in this community are weakly interconnected._
- **Why does `BlacksmithUI` connect `BlacksmithUI` to `MonoBehaviour`, `Card Collection and Upgrades`, `Shop Manager and Purchase UI`, `Player Stats and Pause Menu`, `Player Movement and Door Triggers`, `Game Stats Manager`, `CardInstance`, `BlacksmithInteraction`?**
  _High betweenness centrality (0.046) - this node is a cross-community bridge._
- **Should `BlacksmithUI` be split into smaller, more focused modules?**
  _Cohesion score 0.11290322580645161 - nodes in this community are weakly interconnected._
- **Why does `BattleManager` connect `Battle Manager and Combat Flow` to `BlacksmithUI`, `Card Collection and Upgrades`, `MonoBehaviour`, `Player Stats and Pause Menu`, `Player Movement and Door Triggers`, `Game Stats Manager`, `Pause Menu and Location Title`, `BlacksmithInteraction`?**
  _High betweenness centrality (0.035) - this node is a cross-community bridge._
- **Should `Card Collection and Upgrades` be split into smaller, more focused modules?**
  _Cohesion score 0.06229797237731413 - nodes in this community are weakly interconnected._