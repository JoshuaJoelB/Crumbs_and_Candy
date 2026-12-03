# Graph Report - Crumbs_and_Candy  (2026-12-04)

## Corpus Check
- 61 files · ~21,750 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 611 file(s) not represented in the graph (top: .meta 380, .asset 61, .fbx 36)
- WARNING: 611 of 725 files seen (84%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1126 nodes · 2058 edges · 111 communities (50 shown, 61 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 91 edges (avg confidence: 0.83)
- Token cost: 1,400 input · 1,300 output

## Graph Freshness
- Built from commit: `cd043579`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BattleManager
- BlacksmithUI
- Card Collection and Upgrades
- Shop Manager and Purchase UI
- system_collections_generic
- PlayerMovement
- FairytalePostProcessingSetup
- Game Stats Manager
- tmpro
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
- dependencies
- Card Data and Database
- com.unity.modules.animation@1.0.0
- dependencies
- GlobalHUD
- Project Docs and Font Licenses
- Unity Package Lock (Visual Scripting)
- Shop Database and Catalog
- PlayerStats
- com.unity.burst
- Card Classes
- CardFlow
- UI Sprites and Screen Backdrops
- com.unity.modules.subsystems@1.0.0
- Unity Package Lock (Rider IDE)
- com.unity.ide.rider
- com.unity.modules.audio@1.0.0
- com.unity.modules.imageconversion
- com.unity.test-framework@1.4.6
- com.unity.modules.assetbundle
- Solution and Assembly Definitions
- com.unity.modules.tetgen
- com.unity.modules.particlesystem@1.0.0
- State
- com.unity.searcher
- com.unity.modules.accessibility
- Tree Texture Strips
- Graphify Usage Rules
- Wood Material Textures
- Universal Render Pipeline Icon
- com.unity.modules.unitywebrequest@1.0.0
- Unity Package Lock (Collab Proxy Package)
- Unity Package Lock (Rider Package)
- Unity Package Lock (Visual Studio IDE)
- Unity Package Lock (Input System)
- Unity Package Lock (Accessibility Module)
- Unity Package Lock (Adaptive Performance)
- manifest.json
- Unity Package Lock (Android JNI)
- com.unity.modules.wind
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
- dependencies
- com.unity.modules.imgui@1.0.0
- com.unity.modules.xr@1.0.0
- com.unity.nuget.mono-cecil@1.11.6
- com.unity.probuilder
- com.unity.postprocessing@3.5.4
- com.unity.test-framework@1.8.0
- com.unity.modules.terrain
- ShopItem
- com.unity.modules.unitywebrequestaudio
- DamagePopup
- DefeatUI
- EscapeUI
- dependencies
- com.unity.modules.umbra
- SceneUIController
- GameReset

## God Nodes (most connected - your core abstractions)
1. `BattleManager` - 53 edges
2. `BlacksmithUI` - 43 edges
3. `PlayerMovement` - 35 edges
4. `PlayerCardData` - 33 edges
5. `ShopManager` - 33 edges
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

## Communities (111 total, 61 thin omitted)

### Community 1 - "BlacksmithUI"
Cohesion: 0.08
Nodes (7): BlacksmithUI, IsOpen, LocationTitle, PersistentUI, CardInventoryUI, CardPrefabManager, CardUI

### Community 2 - "Card Collection and Upgrades"
Cohesion: 0.07
Nodes (19): CardCollection, CardInstance, Level, CardAcquisitionLog, CardAcquisitionSource, EnemyReward, InitialDeck, RandomChest (+11 more)

### Community 3 - "Shop Manager and Purchase UI"
Cohesion: 0.06
Nodes (10): ShopCardItem, ShopUI, CardInspectorItem, PlayerDataViewer, PlayerProfileSnapshot, PlayerProfile, MaxHp, XpToNext (+2 more)

### Community 5 - "PlayerMovement"
Cohesion: 0.05
Nodes (11): BlacksmithInteraction, DoorExit, HUDVisibilityController, PlayerMovement, Controller, CurrentInput, IsMoving, MoveSpeed (+3 more)

### Community 6 - "FairytalePostProcessingSetup"
Cohesion: 0.10
Nodes (7): FairytalePostProcessingSetup, Mood, CrimsonPlum, TealNight, TwilightViolet, MoodValues, SceneEntry

### Community 7 - "Game Stats Manager"
Cohesion: 0.14
Nodes (4): GameStatsManager, Instance, StatBlock, StatBar

### Community 10 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, version (+11 more)

### Community 11 - "Enemy Database and Battle Triggers"
Cohesion: 0.33
Nodes (3): EnemyCardEntry, EnemyData, EnemyDatabase

### Community 12 - "Tutorial Readme Editor"
Cohesion: 0.14
Nodes (7): PlayerDataViewerEditor, ReadmeEditor, BodyStyle, ButtonStyle, HeadingStyle, LinkStyle, TitleStyle

### Community 13 - "com.unity.render-pipelines.core"
Cohesion: 0.13
Nodes (16): depth, source, version, dependencies, depth, source, version, dependencies (+8 more)

### Community 15 - "Pause Menu and Location Title"
Cohesion: 0.24
Nodes (3): PauseMenu, Instance, IsPaused

### Community 16 - "Unity Package Lock (Audio Modules)"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 17 - "Card Effect Types"
Cohesion: 0.12
Nodes (16): CardEffectType, AddJunkCards, Armor, ArmorAndDraw, CounterNextAttack, Damage, DamageAndReduce, DirectHpDamage (+8 more)

### Community 19 - "com.unity.modules.uielements@1.0.0"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, url, version, depth, source, version (+8 more)

### Community 20 - "Unity Package Lock (XR Modules)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 22 - "dependencies"
Cohesion: 0.10
Nodes (23): dependencies, depth, source, version, dependencies, depth, source, version (+15 more)

### Community 23 - "Card Data and Database"
Cohesion: 0.27
Nodes (5): CardData, CardDatabase, Secondary, Tertiary, Value

### Community 25 - "dependencies"
Cohesion: 0.15
Nodes (13): dependencies, com.unity.ai.navigation@2.0.16, com.unity.cinemachine@6.6.0, com.unity.modules.tetgen@1.0.0, com.unity.modules.umbra@1.0.0, com.unity.modules.unitywebrequestaudio@1.0.0, com.unity.modules.video@1.0.0, com.unity.modules.unitywebrequestaudio (+5 more)

### Community 27 - "Project Docs and Font Licenses"
Cohesion: 0.17
Nodes (13): Liberation Sans Font (Arimo/Tinos/Cousine lineage), SIL Open Font License 1.1, Line-Breaking Following (Closing) Character Set, Line-Breaking Leading (Opening) Character Set, TextMesh Pro Line-Breaking Character Pairing, EmojiOne Emoji Set, Unity Editor Version 6000.6.8f1, Card-Based Combat, Exploration and Resource Management (+5 more)

### Community 28 - "Unity Package Lock (Visual Scripting)"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 30 - "PlayerStats"
Cohesion: 0.17
Nodes (7): PlayerStats, atkValue, defValue, hpValue, spdValue, Readme, Section

### Community 31 - "com.unity.burst"
Cohesion: 0.11
Nodes (20): dependencies, depth, source, version, dependencies, depth, source, version (+12 more)

### Community 32 - "Card Classes"
Cohesion: 0.22
Nodes (8): CardClass, Basic, Berserker, Enemy, Mage, Normal, Trickster, Warrior

### Community 34 - "UI Sprites and Screen Backdrops"
Cohesion: 0.33
Nodes (6): Close Button Icon (Red X), Card UI Template, Main Menu Backdrop Scene (Purple Candy Forest), Pause Menu Backdrop (Pastel Low-Poly Gradient), Crumbs and Candy Low-Poly Candy Forest World, Playable Candy-Themed World Setting

### Community 35 - "com.unity.modules.subsystems@1.0.0"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 36 - "Unity Package Lock (Rider IDE)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 37 - "com.unity.ide.rider"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 38 - "com.unity.modules.audio@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 39 - "com.unity.modules.imageconversion"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 40 - "com.unity.test-framework@1.4.6"
Cohesion: 0.08
Nodes (24): dependencies, depth, source, version, dependencies, depth, source, url (+16 more)

### Community 41 - "com.unity.modules.assetbundle"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, version, dependencies, com.unity.modules.assetbundle, com.unity.modules.assetbundle

### Community 44 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 45 - "com.unity.modules.particlesystem@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 46 - "State"
Cohesion: 0.40
Nodes (5): State, Ended, EnemyTurn, Inactive, PlayerTurn

### Community 47 - "com.unity.searcher"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 48 - "com.unity.modules.accessibility"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.accessibility

### Community 49 - "Tree Texture Strips"
Cohesion: 0.67
Nodes (4): Tree Diffuse Color Texture Strip (near-uniform 64x1024), Tree Normal/Specular Texture Strip (near-uniform green-tinted 64x1024), Tree Shadow Texture Strip (near-uniform 64x1024), Tree Translucency/Gloss Texture Strip (near-uniform blue 64x1024)

### Community 53 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 60 - "manifest.json"
Cohesion: 0.15
Nodes (12): com.unity.modules.ai@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.jsonserialize@1.0.0, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.uielements@1.0.0, com.unity.ugui@2.6.0, com.unity.modules.ai, com.unity.modules.assetbundle (+4 more)

### Community 62 - "com.unity.modules.wind"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.wind

### Community 92 - "packages-lock.json"
Cohesion: 0.08
Nodes (25): dependencies, depth, source, version, depth, source, version, dependencies (+17 more)

### Community 94 - "dependencies"
Cohesion: 0.09
Nodes (22): dependencies, depth, source, version, dependencies, depth, source, version (+14 more)

### Community 95 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 97 - "com.unity.nuget.mono-cecil@1.11.6"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.nuget.mono-cecil@1.11.6, com.unity.nuget.mono-cecil

### Community 98 - "com.unity.probuilder"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, depth, source, version (+3 more)

### Community 101 - "com.unity.modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 102 - "ShopItem"
Cohesion: 0.33
Nodes (5): ShopItem, CanPurchase, CardClass, CardInfo, CardName

### Community 103 - "com.unity.modules.unitywebrequestaudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestaudio, com.unity.modules.unitywebrequestaudio

### Community 107 - "dependencies"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequestwww

### Community 108 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

## Knowledge Gaps
- **82 isolated node(s):** `IsBusy`, `IsOpen`, `atkValue`, `defValue`, `hpValue` (+77 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 403 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **61 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.modules.ui@1.0.0`, `com.unity.render-pipelines.core`, `Unity Package Lock (Audio Modules)`, `com.unity.modules.uielements@1.0.0`, `Unity Package Lock (XR Modules)`, `Unity Package Lock (Visual Scripting)`, `com.unity.burst`, `com.unity.modules.subsystems@1.0.0`, `Unity Package Lock (Rider IDE)`, `com.unity.ide.rider`, `com.unity.modules.audio@1.0.0`, `com.unity.modules.imageconversion`, `com.unity.test-framework@1.4.6`, `com.unity.modules.assetbundle`, `com.unity.modules.tetgen`, `com.unity.modules.particlesystem@1.0.0`, `com.unity.searcher`, `com.unity.modules.accessibility`, `com.unity.modules.unitywebrequest@1.0.0`, `com.unity.modules.wind`, `packages-lock.json`, `dependencies`, `com.unity.modules.imgui@1.0.0`, `com.unity.nuget.mono-cecil@1.11.6`, `com.unity.probuilder`, `com.unity.modules.terrain`, `com.unity.modules.unitywebrequestaudio`, `dependencies`, `com.unity.modules.umbra`?**
  _High betweenness centrality (0.098) - this node is a cross-community bridge._
- **What connects `IsBusy`, `IsOpen`, `atkValue` to the rest of the system?**
  _82 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `BattleManager` be split into smaller, more focused modules?**
  _Cohesion score 0.1380952380952381 - nodes in this community are weakly interconnected._
- **Why does `BlacksmithUI` connect `BlacksmithUI` to `tmpro`, `Card Collection and Upgrades`, `Shop Manager and Purchase UI`, `PlayerMovement`?**
  _High betweenness centrality (0.047) - this node is a cross-community bridge._
- **Should `BlacksmithUI` be split into smaller, more focused modules?**
  _Cohesion score 0.07518796992481203 - nodes in this community are weakly interconnected._
- **Why does `FairytalePostProcessingSetup` connect `FairytalePostProcessingSetup` to `system_collections_generic`?**
  _High betweenness centrality (0.043) - this node is a cross-community bridge._
- **Should `Card Collection and Upgrades` be split into smaller, more focused modules?**
  _Cohesion score 0.07319347319347319 - nodes in this community are weakly interconnected._