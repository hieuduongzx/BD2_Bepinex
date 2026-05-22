# AGENTS.md - BD2MOD Development Guide

## Overview
BD2MOD is a BepInEx mod for Brown Dust 2 (Unity game). It provides game enhancements including:
- Time speed control
- Resolution management
- Object teleport/interact functionality
- Fishing mod (always crit)
- Equipment mod (unlimited upgrade)

## Build Commands

### Build Project
```bash
dotnet build
```

### Build Release
```bash
dotnet build -c Release
```

### Clean Build
```bash
dotnet clean
```

### Run (for debugging)
The project outputs a DLL that must be placed in the game's BepInEx plugins folder to run.

## Project Structure
```
BD2MOD/
├── Core/                  # Main plugin entry point
├── Constants/             # Configuration and game constants
├── Managers/              # Feature managers
│   ├── Features/
│   │   ├── Equipment/    # Equipment mod
│   │   └── Fishing/       # Fishing mod
├── UI/                    # ImGui UI management
├── Patching/              # Harmony patch management
├── Extensions/            # Extension methods
└── Utils/                 # Utility classes
```

## Code Style Guidelines

### Naming Conventions
- **Classes**: PascalCase (e.g., `ObjectManager`, `UIManager`)
- **Methods**: PascalCase (e.g., `InitializeCoreManagers`, `ProcessPendingUpdate`)
- **Properties**: PascalCase (e.g., `ShowMenu`, `IsOperationInProgress`)
- **Private fields**: camelCase with underscore prefix (e.g., `_timeScaleManager`, `_cachedProperties`)
- **Constants**: PascalCase (e.g., `HarmonyId`, `UpdateCooldown`)

### Import Organization
Order imports by category with blank lines between groups:
1. System namespaces (`System.*`)
2. Unity namespaces (`UnityEngine.*`, `UnityEngine.SceneManagement`)
3. Third-party libraries (`BepInEx`, `HarmonyLib`, `ImGui`)
4. Project namespaces (`BD2MOD.*`)

Example:
```csharp
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using HarmonyLib;
using BD2MOD.Managers;
using BD2MOD.Constants;
```

### Documentation
Use XML documentation comments for public APIs:
```csharp
/// <summary>
/// Quản lý game objects - reflection, caching, teleport, interact
/// </summary>
public class ObjectManager
{
    /// <summary>
    /// Kiểm tra xem object có hợp lệ không (không null, active)
    /// </summary>
    public static bool IsValidObject(this object obj)
```

### Code Organization
- Use `#region` directives to group related code sections
- Group members in this order: Fields, Properties, Constructors, Public Methods, Private Methods
- Keep methods focused and single-purpose
- Use early returns to reduce nesting

Example regions:
```csharp
#region Reflection Cache - Tối ưu performance
// ... cache-related code
#endregion

#region Public API
// ... public methods
#endregion
```

### Error Handling
- Use try-catch blocks for reflection and Unity API calls
- Log errors with appropriate level (`Debug.LogWarning`, `Debug.LogError`)
- Use null-conditional operators (`?.`) when safe
- Validate inputs in public methods

Example:
```csharp
try
{
    var instance = GetGameFieldManagerInstance();
    if (instance == null)
    {
        Debug.LogWarning("[AmriMod] GameFieldManager instance not found");
        return;
    }
}
catch (System.Exception e)
{
    Debug.LogError($"[AmriMod] Error updating list: {e.Message}");
}
```

### Performance Guidelines
- Cache reflection results (types, properties, methods)
- Use dictionaries for lookups instead of repeated reflection
- Limit displayed objects with max count (e.g., `maxDisplay = 100`)
- Clear and trim lists when scene unloads
- Use texture/color caching in UI code

### Unity-Specific Patterns
- Use `MonoBehaviour` for coroutine runners
- Subscribe/unsubscribe to scene events properly
- Use `DontDestroyOnLoad` for persistent managers
- Handle scene transitions (clear caches on unload)

### Testing
This project does not have a formal test suite. Test by:
1. Building the DLL: `dotnet build`
2. Copying to game BepInEx plugins folder
3. Running the game and verifying functionality

## Dependencies
- .NET Framework 4.7.2
- BepInEx (core)
- HarmonyLib (patching)
- ImGui.NET (UI)
- UnityEngine (game integration)

## Key Files
- `BD2MOD.csproj` - Project configuration
- `Core/BD2ModPlugin.cs` - Main entry point, lifecycle management
- `Managers/ObjectManager.cs` - Object reflection and manipulation
- `UI/UIManager.cs` - ImGui-based UI
- `Patching/HarmonyManager.cs` - Harmony patch management
