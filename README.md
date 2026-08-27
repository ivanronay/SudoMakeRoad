# 🚗 Sudo Make Road

A grid-based **Transport Tycoon**-inspired sandbox game built with WPF and .NET 8.

Build road networks, manage vehicles, connect cities to industrial supply chains, and grow your transport empire — all at your own pace with no fixed end goal.

---

## 📋 Description

**Sudo Make Road** is a 2D top-down simulation game where players construct transport infrastructure on a procedurally generated map.

The core gameplay loop:
1. **Build** roads, bridges, and stations next to cities and industrial buildings
2. **Spawn** vehicles and assign them routes between stations
3. **Transport** raw materials through production chains to cities
4. **Earn money** from each successful delivery (longer routes = higher revenue)
5. **Grow cities** by supplying them with goods — more population means more passengers to transport

---

## 🎬 Demo Video

[![Sudo Make Road – Demo](https://img.youtube.com/vi/kVHk-r--tEk/maxresdefault.jpg)](https://www.youtube.com/watch?v=kVHk-r--tEk)

---

### 🏭 Production Chains

| Chain | Flow |
|-------|------|
| **Metallurgy** | Mine → *(Iron Ore)* → Iron Smelter → *(Iron)* → Rail Factory → *(Rail)* → City |
| **Agriculture** | Farm → *(Grain)* → Bakery → *(Bread)* → City |
| **Passengers** | City A → *(People)* → City B |

---

## ✨ Features

- 🗺️ **Procedurally generated maps** — rivers, lakes, forests, cities, and industrial zones
- 🛣️ **Road & bridge building** — connect any two points on the grid
- 🚌 **Three vehicle types:**
  - **Bus** — transports passengers between cities
  - **AgriTruck** — hauls grain and bread along the agricultural chain
  - **MetallurgyTruck** — moves iron ore, iron ingots, and rails along the metallurgical chain
- 🏙️ **City growth system** — cities grow in population as they receive goods, generating more passengers
- 🔧 **Vehicle condition & repair** — vehicles degrade over time; garages auto-repair them (or you can send them manually)
- 💰 **Distance-based economy** — longer routes earn more revenue per unit delivered
- ⏩ **Simulation speed control** — run at 1×, 2×, or 4× speed, or pause at any time
- 🚦 **Traffic light junctions** — manage intersections on busy networks
- 💸 **Sell infrastructure** — remove roads, stations, and vehicles to recover funds

---

## 📈 Project Complexity

The base project value is **2.0 units**. With the implemented extra features, the total complexity is **6.5 units**.

| Feature | Complexity | Status |
| :--- | :---: | :---: |
| **Core Requirements** (2D simulator, economy, roads) | 2.0 | [x] Completed |
| **Forests** (Growth, spreading, clearing costs) | 0.5 | [x] Completed |
| **Waterbodies** (Rivers/Lakes, 3 bridge types) | 0.5 | [x] Completed |
| **Garage** (Buying, selling, auto-maintenance) | 0.5 | [x] Completed |
| **Traffic Lights** (Interactive junction control) | 1.0 | [x] Completed |
| **Minimap** (Navigable real-time minimap) | 0.5 | [x] Completed |
| **Map Generation** (Procedural algorithm) | 0.5 | [x] Completed |
| **Smooth Movement** (Sub-tile animation & interpolation) | 0.5 | [x] Completed |

---

## ⚡ Performance & Rendering

The rendering engine (`GameMapRenderer`) is custom-built on top of WPF's `DrawingContext` / `FrameworkElement` for maximum control and performance on large maps.

### 🗂️ Chunking & Lazy Rendering
The map is divided into fixed-size **chunks** (tiles × `CHUNK_SIZE_TILES`). Each chunk is **pre-baked** asynchronously into a frozen `RenderTargetBitmap` (`BakeStaticLayer` / `BakePlaceableLayer`) and cached. Only chunks that fall within the current camera viewport (plus a 2-chunk lookahead buffer) are ever baked or rendered — chunks far off-screen are never touched.

When infrastructure changes (e.g. a road is placed), only the **affected chunk** is marked dirty (`MarkLayerDirty`) and re-baked in the background. Chunks that are too far from the viewport stay dirty and are simply re-baked the next time the player scrolls there (**amortized rebaking**).

### 🎞️ Render Layers (Z-Order)
Each frame, the renderer draws the following layers in strict Z-order:
1. **Static layer** — terrain, cities, industrial buildings (pre-baked per chunk, never changes)
2. **Placeable layer** — roads, stations, bridges (per chunk, rebaked on change)
3. **Dynamic water** — animated water tiles & bridges
4. **Dynamic infrastructure** — animated garages and traffic lights
5. **Dynamic forests** — animated trees with variable density (1–4 trees per tile with clipping)
6. **Ghost layer** — semi-transparent road preview while dragging
7. **Vehicles** — smooth sub-tile interpolated positions via Bézier curves
8. **UI overlays** — station selection blink, remove-tool highlight, floating economy text
9. **Weather & minimap** — drawn outside the camera transform

### 🔍 LOD (Level of Detail)
Animated details (trees, water ripples, traffic light frames, garage animations) are **only rendered above a zoom threshold** (`_LODOffset = 0.34`). When zoomed out, the engine skips all animated tile rendering entirely — the static pre-baked chunk image is sufficient at that scale.

### 🧵 Async Chunk Baking (Virtualization)
Chunk baking runs on a **background thread** via `Task.Run`. An atomic integer flag (`_isBaking`) ensures only one baking task runs at a time. A `ConcurrentQueue` + `ConcurrentDictionary` guard against duplicate bake requests for the same chunk. Each chunk yields (`await Task.Yield()`) between bakes to avoid starving the UI thread.

Memory is managed by periodically pruning chunks that have scrolled too far from the viewport (`PruneFarChunks`, 10-chunk margin).

### 🎬 Animation System
All animations are driven by frame counters decoupled from any fixed frame-rate. The engine hooks into WPF's `CompositionTarget.Rendering` event (fires every display refresh) and computes a real `deltaTime` via a `Stopwatch`. Sprite sheets support **any number of frames** — there is no hardcoded frame limit anywhere in the animation pipeline. Global animators (`GlobalForestAnimator`, `GlobalWaterAnimator`) are shared across all tiles of the same type to avoid redundant per-tile updates.

---

## 🖥️ Requirements

- **OS:** Windows 10 or later (WPF — Windows only)
- **Runtime:** [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- **IDE (for development):** Visual Studio 2022+

---

## 🚀 Running the Game

### Option A – Visual Studio (Development)
1. Open `Sudo_Make_Road.sln` in Visual Studio 2022
2. Set `Sudo_Make_Road` as the startup project
3. Press **F5** or click **Run**

### Option B – Published Release
1. In Visual Studio, go to **Build → Publish Sudo_Make_Road**
2. Choose a folder profile and publish
3. Run the generated `Sudo_Make_Road.exe`

Or via CLI:
```bash
dotnet publish Sudo_Make_Road/Sudo_Make_Road.csproj -c Release -r win-x64 --self-contained
```

---

## 🧪 Running Tests

```bash
dotnet test Sudo_Make_Road_UnitTests/Sudo_Make_Road_UnitTests.csproj
```

Test coverage is restricted to the **Model** layer. The test suite covers:
- Economy logic
- Vehicle cargo and routing
- Building production and storage
- Map generation
- Traffic registry and pathfinding

---

## 🏗️ Architecture

The project follows the **MVVM** pattern:

```
Sudo_Make_Road/
├── Model/          # Core simulation logic (game state, vehicles, buildings, map)
├── ViewModel/      # Data binding layer between Model and View
└── View/           # WPF UI (XAML)

Sudo_Make_Road_UnitTests/
└── Model/          # xUnit tests for the Model layer
```

---

## 👥 Authors

- **[Abay Dániel](https://github.com/Kocsihh)**
- **Rónay Iván**
- **[Kiss Márton](https://github.com/KissMarton123456789)**

*ELTE IK — Software Technology Project, 2025/26 Spring Semester*
