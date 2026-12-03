# Graph Report - Crumbs_and_Candy  (2026-12-03)

## Corpus Check
- 61 files · ~21,360 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 581 file(s) not represented in the graph (top: .meta 361, .asset 61, .fbx 33)
- WARNING: 581 of 687 files seen (85%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1121 nodes · 2040 edges · 105 communities (53 shown, 52 thin omitted)
- Extraction: 96% EXTRACTED · 4% INFERRED · 0% AMBIGUOUS · INFERRED: 91 edges (avg confidence: 0.83)
- Token cost: 1,400 input · 1,300 output

## Graph Freshness
- Built from commit: `80ee8c32`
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
- CharacterController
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
- MonoBehaviour
- com.unity.modules.physics@1.0.0
- Card Data and Database
- com.unity.modules.animation@1.0.0
- dependencies
- com.unity.ide.visualstudio
- Project Docs and Font Licenses
- Unity Package Lock (Visual Scripting)
- Shop Database and Catalog
- com.unity.splines@2.8.4
- com.unity.burst
- Card Classes
- CardFlow
- UI Sprites and Screen Backdrops
- com.unity.modules.subsystems@1.0.0
- Unity Package Lock (Rider IDE)
- com.unity.ide.rider
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.ugui
- packages-lock.json
- com.unity.modules.assetbundle
- Solution and Assembly Definitions
- com.unity.modules.tetgen
- State
- com.unity.searcher
- com.unity.modules.accessibility
- Tree Texture Strips
- Graphify Usage Rules
- Wood Material Textures
- Universal Render Pipeline Icon
- BlacksmithInteraction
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
- GameObject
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
- com.unity.mathematics
- com.unity.modules.unitywebrequest@1.0.0
- dependencies
- com.unity.modules.imgui@1.0.0
- com.unity.modules.xr@1.0.0
- com.unity.postprocessing
- com.unity.probuilder
- com.unity.postprocessing@3.5.4
- com.unity.test-framework@1.8.0
- com.unity.modules.terrain
- com.unity.modules.vehicles
- com.unity.settings-manager@1.0.3
- com.unity.modules.umbra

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

## Communities (105 total, 52 thin omitted)

### Community 2 - "Card Collection and Upgrades"
Cohesion: 0.08
Nodes (18): CardCollection, CardAcquisitionLog, CardAcquisitionSource, EnemyReward, InitialDeck, RandomChest, Shop, PlayerCardCollectionSaveData (+10 more)

### Community 3 - "Shop Manager and Purchase UI"
Cohesion: 0.05
Nodes (11): ShopCardItem, ShopUI, DamagePopup, CardInspectorItem, PlayerDataViewer, PlayerProfileSnapshot, PlayerProfile, MaxHp (+3 more)

### Community 4 - "unityengine"
Cohesion: 0.06
Nodes (4): GameReset, GlobalHUD, PersistentUI, SceneUIController

### Community 5 - "PlayerMovement"
Cohesion: 0.11
Nodes (7): PlayerMovement, Controller, CurrentInput, IsMoving, MoveSpeed, BattleTransfer, NPCBattleTrigger

### Community 6 - "FairytalePostProcessingSetup"
Cohesion: 0.10
Nodes (7): FairytalePostProcessingSetup, Mood, CrimsonPlum, TealNight, TwilightViolet, MoodValues, SceneEntry

### Community 7 - "Game Stats Manager"
Cohesion: 0.12
Nodes (5): GameStatsManager, Instance, StatBlock, StatBar, VolumeSettings

### Community 8 - "CharacterController"
Cohesion: 0.16
Nodes (3): DoorExit, ShopInteraction, RandomChest

### Community 10 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 11 - "Enemy Database and Battle Triggers"
Cohesion: 0.29
Nodes (3): EnemyCardEntry, EnemyData, EnemyDatabase

### Community 12 - "Tutorial Readme Editor"
Cohesion: 0.08
Nodes (14): PlayerStats, atkValue, defValue, hpValue, spdValue, PlayerDataViewerEditor, ReadmeEditor, BodyStyle (+6 more)

### Community 13 - "com.unity.render-pipelines.core"
Cohesion: 0.08
Nodes (28): dependencies, depth, source, version, depth, source, version, dependencies (+20 more)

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
Cohesion: 0.05
Nodes (37): dependencies, depth, source, url, version, dependencies, depth, source (+29 more)

### Community 20 - "Unity Package Lock (XR Modules)"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 21 - "MonoBehaviour"
Cohesion: 0.22
Nodes (3): CardInventoryUI, CardPrefabManager, CardUI

### Community 22 - "com.unity.modules.physics@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 23 - "Card Data and Database"
Cohesion: 0.22
Nodes (5): CardData, CardDatabase, Secondary, Tertiary, Value

### Community 25 - "dependencies"
Cohesion: 0.15
Nodes (13): dependencies, com.unity.ai.navigation@2.0.16, com.unity.cinemachine@6.6.0, com.unity.modules.tetgen@1.0.0, com.unity.modules.umbra@1.0.0, com.unity.modules.unitywebrequestaudio@1.0.0, com.unity.modules.video@1.0.0, com.unity.modules.unitywebrequestaudio (+5 more)

### Community 26 - "com.unity.ide.visualstudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.visualstudio

### Community 27 - "Project Docs and Font Licenses"
Cohesion: 0.17
Nodes (13): Liberation Sans Font (Arimo/Tinos/Cousine lineage), SIL Open Font License 1.1, Line-Breaking Following (Closing) Character Set, Line-Breaking Leading (Opening) Character Set, TextMesh Pro Line-Breaking Character Pairing, EmojiOne Emoji Set, Unity Editor Version 6000.6.8f1, Card-Based Combat, Exploration and Resource Management (+5 more)

### Community 28 - "Unity Package Lock (Visual Scripting)"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 29 - "Shop Database and Catalog"
Cohesion: 0.17
Nodes (5): ShopDatabase, ShopItem, CanPurchase, CardClass, CardName

### Community 30 - "com.unity.splines@2.8.4"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, depth, source, url, version (+3 more)

### Community 31 - "com.unity.burst"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, url (+6 more)

### Community 32 - "Card Classes"
Cohesion: 0.22
Nodes (8): CardClass, Basic, Berserker, Enemy, Mage, Normal, Trickster, Warrior

### Community 33 - "CardFlow"
Cohesion: 0.24
Nodes (3): CardFlow, CardInstance, Level

### Community 34 - "UI Sprites and Screen Backdrops"
Cohesion: 0.33
Nodes (6): Close Button Icon (Red X), Card UI Template, Main Menu Backdrop Scene (Purple Candy Forest), Pause Menu Backdrop (Pastel Low-Poly Gradient), Crumbs and Candy Low-Poly Candy Forest World, Playable Candy-Themed World Setting

### Community 35 - "com.unity.modules.subsystems@1.0.0"
Cohesion: 0.13
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 36 - "Unity Package Lock (Rider IDE)"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 37 - "com.unity.ide.rider"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 38 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.08
Nodes (28): dependencies, depth, source, version, dependencies, depth, source, version (+20 more)

### Community 39 - "com.unity.ugui"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, url (+4 more)

### Community 40 - "packages-lock.json"
Cohesion: 0.09
Nodes (24): dependencies, depth, source, version, dependencies, depth, source, url (+16 more)

### Community 41 - "com.unity.modules.assetbundle"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 44 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 46 - "State"
Cohesion: 0.40
Nodes (5): State, Ended, EnemyTurn, Inactive, PlayerTurn

### Community 47 - "com.unity.searcher"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.searcher, com.unity.searcher

### Community 48 - "com.unity.modules.accessibility"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.accessibility

### Community 49 - "Tree Texture Strips"
Cohesion: 0.67
Nodes (4): Tree Diffuse Color Texture Strip (near-uniform 64x1024), Tree Normal/Specular Texture Strip (near-uniform green-tinted 64x1024), Tree Shadow Texture Strip (near-uniform 64x1024), Tree Translucency/Gloss Texture Strip (near-uniform blue 64x1024)

### Community 60 - "manifest.json"
Cohesion: 0.15
Nodes (12): com.unity.modules.ai@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.jsonserialize@1.0.0, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.uielements@1.0.0, com.unity.ugui@2.6.0, com.unity.modules.ai, com.unity.modules.assetbundle (+4 more)

### Community 62 - "com.unity.modules.wind"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.wind

### Community 66 - "GameObject"
Cohesion: 0.11
Nodes (4): HUDVisibilityController, StartBt, DefeatUI, EscapeUI

### Community 92 - "com.unity.mathematics"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, version, dependencies, com.unity.mathematics, com.unity.mathematics

### Community 94 - "dependencies"
Cohesion: 0.09
Nodes (23): dependencies, depth, source, version, dependencies, depth, source, version (+15 more)

### Community 95 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.imgui@1.0.0, com.unity.modules.imgui

### Community 97 - "com.unity.postprocessing"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.postprocessing

### Community 98 - "com.unity.probuilder"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.probuilder

### Community 101 - "com.unity.modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 102 - "com.unity.modules.vehicles"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.vehicles

### Community 104 - "com.unity.settings-manager@1.0.3"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.settings-manager@1.0.3, com.unity.settings-manager

### Community 108 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

## Knowledge Gaps
- **82 isolated node(s):** `Controller`, `CurrentInput`, `MoveSpeed`, `IsMoving`, `Inactive` (+77 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 404 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **52 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `com.unity.modules.subsystems@1.0.0` to `com.unity.modules.ui@1.0.0`, `com.unity.render-pipelines.core`, `Unity Package Lock (Audio Modules)`, `com.unity.modules.uielements@1.0.0`, `Unity Package Lock (XR Modules)`, `com.unity.modules.physics@1.0.0`, `com.unity.ide.visualstudio`, `Unity Package Lock (Visual Scripting)`, `com.unity.splines@2.8.4`, `com.unity.burst`, `Unity Package Lock (Rider IDE)`, `com.unity.ide.rider`, `com.unity.modules.unitywebrequest@1.0.0`, `com.unity.ugui`, `packages-lock.json`, `com.unity.modules.assetbundle`, `com.unity.modules.tetgen`, `com.unity.searcher`, `com.unity.modules.accessibility`, `com.unity.modules.wind`, `com.unity.mathematics`, `dependencies`, `com.unity.modules.imgui@1.0.0`, `com.unity.postprocessing`, `com.unity.probuilder`, `com.unity.modules.terrain`, `com.unity.modules.vehicles`, `com.unity.settings-manager@1.0.3`, `com.unity.modules.umbra`?**
  _High betweenness centrality (0.115) - this node is a cross-community bridge._
- **What connects `Controller`, `CurrentInput`, `MoveSpeed` to the rest of the system?**
  _82 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `BattleManager` be split into smaller, more focused modules?**
  _Cohesion score 0.12318840579710146 - nodes in this community are weakly interconnected._
- **Why does `BlacksmithUI` connect `BlacksmithUI` to `Card Collection and Upgrades`, `Shop Manager and Purchase UI`, `unityengine`, `GameObject`, `PlayerMovement`, `Game Stats Manager`, `BlacksmithUI.PopulateUpgradeableCards`, `MonoBehaviour`, `BlacksmithInteraction`?**
  _High betweenness centrality (0.045) - this node is a cross-community bridge._
- **Should `Card Collection and Upgrades` be split into smaller, more focused modules?**
  _Cohesion score 0.07834101382488479 - nodes in this community are weakly interconnected._
- **Why does `BattleManager` connect `BattleManager` to `CardFlow`, `BlacksmithUI`, `GameObject`, `unityengine`, `PlayerMovement`, `Card Collection and Upgrades`, `Game Stats Manager`, `BattleManager.ApplyEffect`, `BattleManager.EndBattle`, `VictoryRewardUI`, `State`, `Animator`, `MonoBehaviour`?**
  _High betweenness centrality (0.042) - this node is a cross-community bridge._
- **Should `Shop Manager and Purchase UI` be split into smaller, more focused modules?**
  _Cohesion score 0.05146242132543503 - nodes in this community are weakly interconnected._