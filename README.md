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

- **Abay Dániel**
- **Rónay Iván**
- **Kiss Márton**

*ELTE IK — Software Technology Project, 2025/26 Spring Semester*
