# Graph Report - Crumbs_and_Candy  (2026-12-02)

## Corpus Check
- 57 files · ~20,814 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 544 file(s) not represented in the graph (top: .meta 331, .asset 61, .fbx 32)
- WARNING: 544 of 633 files seen (86%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1099 nodes · 1991 edges · 102 communities (51 shown, 51 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 94 edges (avg confidence: 0.83)
- Token cost: 1,400 input · 1,300 output

## Graph Freshness
- Built from commit: `082983bc`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BattleManager
- BlacksmithUI
- Card Collection and Upgrades
- Shop Manager and Purchase UI
- Player Stats and Pause Menu
- PlayerMovement
- FairytalePostProcessingSetup
- Game Stats Manager
- com.unity.nuget.mono-cecil@1.11.6
- BattleManager.ApplyEffect
- com.unity.modules.animation@1.0.0
- Enemy Database and Battle Triggers
- Tutorial Readme Editor
- com.unity.burst
- com.unity.modules.accessibility
- Pause Menu and Location Title
- Unity Package Lock (Audio Modules)
- Card Effect Types
- Animator
- com.unity.modules.uielements@1.0.0
- Unity Package Lock (XR Modules)
- com.unity.modules.jsonserialize@1.0.0
- com.unity.modules.physics@1.0.0
- Card Data and Database
- com.unity.modules.animation@1.0.0
- dependencies
- com.unity.settings-manager@1.0.3
- Project Docs and Font Licenses
- Unity Package Lock (Visual Scripting)
- Shop Database and Catalog
- com.unity.splines@2.8.4
- com.unity.profiling.core
- Card Classes
- CardFlow
- UI Sprites and Screen Backdrops
- com.unity.modules.subsystems@1.0.0
- Unity Package Lock (Rider IDE)
- com.unity.ide.rider
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.modules.imgui@1.0.0
- com.unity.test-framework@1.4.6
- com.unity.visualscripting
- BattleManager.EndBattle
- Solution and Assembly Definitions
- DamagePopup
- State
- com.unity.searcher
- dependencies
- Tree Texture Strips
- Graphify Usage Rules
- Wood Material Textures
- Universal Render Pipeline Icon
- com.unity.modules.adaptiveperformance
- Unity Package Lock (Collab Proxy Package)
- Unity Package Lock (Rider Package)
- Unity Package Lock (Visual Studio IDE)
- Unity Package Lock (Input System)
- Unity Package Lock (Accessibility Module)
- Unity Package Lock (Adaptive Performance)
- manifest.json
- Unity Package Lock (Android JNI)
- com.unity.modules.androidjni
- Unity Package Lock (Audio Module)
- Unity Package Lock (Director Module)
- Unity Package Lock (Image Conversion Module)
- com.unity.modules.xr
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
- com.unity.render-pipelines.core
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.modules.imgui@1.0.0
- com.unity.shadergraph@17.0.3
- com.unity.modules.xr@1.0.0
- com.unity.ide.visualstudio
- com.unity.modules.ui@1.0.0
- com.unity.postprocessing@3.5.4
- com.unity.test-framework@1.8.0
- com.unity.modules.unityanalytics

## God Nodes (most connected - your core abstractions)
1. `BattleManager` - 48 edges
2. `BlacksmithUI` - 43 edges
3. `PlayerCardData` - 33 edges
4. `ShopManager` - 33 edges
5. `PlayerMovement` - 31 edges
6. `PlayerCardEntry` - 28 edges
7. `CardInstance` - 23 edges
8. `GameStatsManager` - 23 edges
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

## Communities (102 total, 51 thin omitted)

### Community 1 - "BlacksmithUI"
Cohesion: 0.06
Nodes (12): BlacksmithUI, IsOpen, CardInstance, Level, CardInventoryUI, CardPrefabManager, CardUI, DefeatUI (+4 more)

### Community 2 - "Card Collection and Upgrades"
Cohesion: 0.06
Nodes (20): CardCollection, CardAcquisitionLog, CardAcquisitionSource, EnemyReward, InitialDeck, RandomChest, Shop, PlayerCardCollectionSaveData (+12 more)

### Community 3 - "Shop Manager and Purchase UI"
Cohesion: 0.07
Nodes (7): ShopCardItem, ShopUI, PlayerProfile, MaxHp, XpToNext, ShopManager, IsOpen

### Community 4 - "Player Stats and Pause Menu"
Cohesion: 0.07
Nodes (7): PlayerStats, atkValue, defValue, hpValue, spdValue, Readme, Section

### Community 5 - "PlayerMovement"
Cohesion: 0.05
Nodes (12): BlacksmithInteraction, DoorExit, PlayerMovement, Controller, CurrentInput, IsMoving, MoveSpeed, ShopInteraction (+4 more)

### Community 6 - "FairytalePostProcessingSetup"
Cohesion: 0.09
Nodes (7): FairytalePostProcessingSetup, Mood, CrimsonPlum, TealNight, TwilightViolet, MoodValues, SceneEntry

### Community 7 - "Game Stats Manager"
Cohesion: 0.15
Nodes (3): GameStatsManager, Instance, StatBlock

### Community 8 - "com.unity.nuget.mono-cecil@1.11.6"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.nuget.mono-cecil@1.11.6, com.unity.nuget.mono-cecil

### Community 10 - "com.unity.modules.animation@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 11 - "Enemy Database and Battle Triggers"
Cohesion: 0.29
Nodes (3): EnemyCardEntry, EnemyData, EnemyDatabase

### Community 12 - "Tutorial Readme Editor"
Cohesion: 0.14
Nodes (7): PlayerDataViewerEditor, ReadmeEditor, BodyStyle, ButtonStyle, HeadingStyle, LinkStyle, TitleStyle

### Community 13 - "com.unity.burst"
Cohesion: 0.12
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 14 - "com.unity.modules.accessibility"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.accessibility

### Community 15 - "Pause Menu and Location Title"
Cohesion: 0.15
Nodes (4): PauseMenu, Instance, IsPaused, LocationTitle

### Community 16 - "Unity Package Lock (Audio Modules)"
Cohesion: 0.09
Nodes (23): dependencies, depth, source, version, dependencies, depth, source, version (+15 more)

### Community 17 - "Card Effect Types"
Cohesion: 0.12
Nodes (16): CardEffectType, AddJunkCards, Armor, ArmorAndDraw, CounterNextAttack, Damage, DamageAndReduce, DirectHpDamage (+8 more)

### Community 19 - "com.unity.modules.uielements@1.0.0"
Cohesion: 0.05
Nodes (37): dependencies, depth, source, url, version, dependencies, depth, source (+29 more)

### Community 20 - "Unity Package Lock (XR Modules)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 21 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.jsonserialize@1.0.0, com.unity.modules.jsonserialize

### Community 22 - "com.unity.modules.physics@1.0.0"
Cohesion: 0.06
Nodes (33): dependencies, depth, source, version, dependencies, depth, source, version (+25 more)

### Community 23 - "Card Data and Database"
Cohesion: 0.22
Nodes (5): CardData, CardDatabase, Secondary, Tertiary, Value

### Community 25 - "dependencies"
Cohesion: 0.15
Nodes (13): dependencies, com.unity.ai.navigation@2.0.16, com.unity.cinemachine@6.6.0, com.unity.modules.tetgen@1.0.0, com.unity.modules.umbra@1.0.0, com.unity.modules.unitywebrequestaudio@1.0.0, com.unity.modules.video@1.0.0, com.unity.modules.unitywebrequestaudio (+5 more)

### Community 26 - "com.unity.settings-manager@1.0.3"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 27 - "Project Docs and Font Licenses"
Cohesion: 0.17
Nodes (13): Liberation Sans Font (Arimo/Tinos/Cousine lineage), SIL Open Font License 1.1, Line-Breaking Following (Closing) Character Set, Line-Breaking Leading (Opening) Character Set, TextMesh Pro Line-Breaking Character Pairing, EmojiOne Emoji Set, Unity Editor Version 6000.6.8f1, Card-Based Combat, Exploration and Resource Management (+5 more)

### Community 28 - "Unity Package Lock (Visual Scripting)"
Cohesion: 0.15
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 29 - "Shop Database and Catalog"
Cohesion: 0.16
Nodes (6): ShopDatabase, ShopItem, CanPurchase, CardClass, CardInfo, CardName

### Community 30 - "com.unity.splines@2.8.4"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, depth, source, url, version (+3 more)

### Community 31 - "com.unity.profiling.core"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.profiling.core, com.unity.profiling.core

### Community 32 - "Card Classes"
Cohesion: 0.22
Nodes (8): CardClass, Basic, Berserker, Enemy, Mage, Normal, Trickster, Warrior

### Community 34 - "UI Sprites and Screen Backdrops"
Cohesion: 0.33
Nodes (6): Close Button Icon (Red X), Card UI Template, Main Menu Backdrop Scene (Purple Candy Forest), Pause Menu Backdrop (Pastel Low-Poly Gradient), Crumbs and Candy Low-Poly Candy Forest World, Playable Candy-Themed World Setting

### Community 35 - "com.unity.modules.subsystems@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.subsystems@1.0.0, com.unity.modules.subsystems

### Community 36 - "Unity Package Lock (Rider IDE)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 37 - "com.unity.ide.rider"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 38 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.08
Nodes (29): dependencies, depth, source, version, dependencies, depth, source, version (+21 more)

### Community 39 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 40 - "com.unity.test-framework@1.4.6"
Cohesion: 0.33
Nodes (6): depth, dependencies, source, version, com.unity.test-framework@1.4.6, com.unity.test-framework

### Community 41 - "com.unity.visualscripting"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.visualscripting

### Community 46 - "State"
Cohesion: 0.40
Nodes (5): State, Ended, EnemyTurn, Inactive, PlayerTurn

### Community 47 - "com.unity.searcher"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 48 - "dependencies"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 49 - "Tree Texture Strips"
Cohesion: 0.67
Nodes (4): Tree Diffuse Color Texture Strip (near-uniform 64x1024), Tree Normal/Specular Texture Strip (near-uniform green-tinted 64x1024), Tree Shadow Texture Strip (near-uniform 64x1024), Tree Translucency/Gloss Texture Strip (near-uniform blue 64x1024)

### Community 53 - "com.unity.modules.adaptiveperformance"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.adaptiveperformance

### Community 60 - "manifest.json"
Cohesion: 0.15
Nodes (12): com.unity.modules.ai@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.jsonserialize@1.0.0, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.uielements@1.0.0, com.unity.ugui@2.6.0, com.unity.modules.ai, com.unity.modules.assetbundle (+4 more)

### Community 62 - "com.unity.modules.androidjni"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.androidjni

### Community 66 - "com.unity.modules.xr"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.xr

### Community 92 - "com.unity.render-pipelines.core"
Cohesion: 0.13
Nodes (16): depth, source, version, dependencies, depth, source, version, dependencies (+8 more)

### Community 94 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, version, dependencies, com.unity.ext.nunit, com.unity.ext.nunit

### Community 95 - "com.unity.shadergraph@17.0.3"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, depth, source, version (+3 more)

### Community 97 - "com.unity.ide.visualstudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.visualstudio

### Community 98 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 103 - "com.unity.modules.unityanalytics"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unityanalytics

## Knowledge Gaps
- **82 isolated node(s):** `TealNight`, `TwilightViolet`, `CrimsonPlum`, `IsBusy`, `IsOpen` (+77 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 402 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **51 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.nuget.mono-cecil@1.11.6`, `com.unity.modules.animation@1.0.0`, `com.unity.burst`, `com.unity.modules.accessibility`, `Unity Package Lock (Audio Modules)`, `com.unity.modules.uielements@1.0.0`, `Unity Package Lock (XR Modules)`, `com.unity.modules.jsonserialize@1.0.0`, `com.unity.modules.physics@1.0.0`, `com.unity.settings-manager@1.0.3`, `Unity Package Lock (Visual Scripting)`, `com.unity.splines@2.8.4`, `com.unity.profiling.core`, `com.unity.modules.subsystems@1.0.0`, `Unity Package Lock (Rider IDE)`, `com.unity.ide.rider`, `com.unity.modules.unitywebrequest@1.0.0`, `com.unity.modules.imgui@1.0.0`, `com.unity.test-framework@1.4.6`, `com.unity.visualscripting`, `com.unity.searcher`, `com.unity.modules.adaptiveperformance`, `com.unity.modules.androidjni`, `com.unity.modules.xr`, `com.unity.render-pipelines.core`, `com.unity.modules.imgui@1.0.0`, `com.unity.shadergraph@17.0.3`, `com.unity.ide.visualstudio`, `com.unity.modules.ui@1.0.0`, `com.unity.modules.unityanalytics`?**
  _High betweenness centrality (0.124) - this node is a cross-community bridge._
- **What connects `TealNight`, `TwilightViolet`, `CrimsonPlum` to the rest of the system?**
  _82 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `BattleManager` be split into smaller, more focused modules?**
  _Cohesion score 0.11857707509881422 - nodes in this community are weakly interconnected._
- **Why does `BattleManager` connect `BattleManager` to `CardFlow`, `BlacksmithUI`, `Card Collection and Upgrades`, `Player Stats and Pause Menu`, `PlayerMovement`, `BattleManager.ApplyEffect`, `BattleManager.EndBattle`, `CardDatabase.Get`, `State`, `Animator`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._
- **Should `BlacksmithUI` be split into smaller, more focused modules?**
  _Cohesion score 0.05701592002961866 - nodes in this community are weakly interconnected._
- **Why does `BlacksmithUI` connect `BlacksmithUI` to `Card Collection and Upgrades`, `Shop Manager and Purchase UI`, `Player Stats and Pause Menu`, `PlayerMovement`?**
  _High betweenness centrality (0.036) - this node is a cross-community bridge._
- **Should `Card Collection and Upgrades` be split into smaller, more focused modules?**
  _Cohesion score 0.060191518467852256 - nodes in this community are weakly interconnected._