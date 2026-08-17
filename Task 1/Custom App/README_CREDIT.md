# Deployment Task 1.2 — Credit Level
## WiX MSI Packaging: UnitConverterApp
**Student:** Khubi Shah | **ID:** 105933114  
**Unit:** Deployment | **Task:** 1.2 (Credit)

---

## 1. Application Purpose

**UnitConverterApp** is a multi-category console-based unit conversion tool written in C# (.NET Framework 4.8). It demonstrates real application logic beyond a simple "Hello World" output.

### Conversion Categories

| Category    | Units Supported                        |
|-------------|----------------------------------------|
| Temperature | Celsius ↔ Fahrenheit ↔ Kelvin         |
| Distance    | Kilometres ↔ Miles ↔ Metres           |
| Weight      | Kilograms ↔ Pounds ↔ Grams            |

### User Flow

1. Application launches and displays a styled main menu.
2. User selects a conversion category (1–3) or exits (4).
3. User enters a numeric value and selects the source unit.
4. Application calculates and displays all converted values.
5. User presses any key to return to the menu.

---

## 2. Source File Overview

| File | Namespace | Purpose |
|------|-----------|---------|
| `CustomApp/Program.cs` | `UnitConverterApp` | Entry point, menu loop, and conversion runners |
| `CustomApp/Utils.cs` | `UnitConverterApp` | `Converter` class (all math) + `ConsoleHelper` class (I/O formatting) |
| `CustomApp/CustomApp.csproj` | — | .NET Framework 4.8 project definition |
| `CustomApp/App.config` | — | Runtime configuration for .NET 4.8 |

### Class Responsibilities

#### `Converter` (in `Utils.cs`)
A pure static class containing all conversion formulas. No state, no dependencies — designed for easy unit testing.

| Method | Formula |
|--------|---------|
| `CelsiusToFahrenheit(c)` | `(c × 9/5) + 32` |
| `FahrenheitToCelsius(f)` | `(f − 32) × 5/9` |
| `CelsiusToKelvin(c)` | `c + 273.15` |
| `KelvinToCelsius(k)` | `k − 273.15` |
| `KilometresToMiles(km)` | `km × 0.621371` |
| `MilesToKilometres(mi)` | `mi × 1.60934` |
| `KilogramsToPounds(kg)` | `kg × 2.20462` |
| `PoundsToKilograms(lb)` | `lb × 0.453592` |

#### `ConsoleHelper` (in `Utils.cs`)
Utility class for consistent console I/O formatting. Provides:
- `PrintHeader(title)` — yellow section header
- `PrintResult(label, value)` — green labelled result line
- `PrintError(message)` — red error message
- `ReadDouble(prompt)` — validated numeric input with retry loop

#### `Program` (in `Program.cs`)
- Hosts the main application loop.
- Delegates all conversion logic to `Converter`.
- Delegates all output formatting to `ConsoleHelper`.

---

## 3. Folder Structure

```
DeploymentTask/
├── CustomApp/
│   ├── Program.cs           ← Entry point, menu, conversion runners
│   ├── Utils.cs             ← Converter logic + ConsoleHelper I/O utilities
│   ├── CustomApp.csproj     ← .NET Framework 4.8 project file
│   └── App.config           ← Runtime config
├── CustomAppSetup/
│   ├── Product.wxs          ← WiX authoring file (installer definition)
│   └── CustomAppSetup.wixproj ← WiX MSBuild project file
└── README_CREDIT.md         ← This document
```

After build, the installer output appears at:
```
CustomAppSetup/
└── bin/
    └── Release/
        ├── CustomAppSetup.msi      ← The installer package
        └── CustomAppSetup.wixpdb   ← WiX debug symbols
```

---

## 4. WiX Installer — How It Packages the App

### Key WiX Concepts Used

#### Product Element
```xml
<Product Id="*"
         Name="UnitConverter Setup"
         Version="1.0.0.0"
         UpgradeCode="5A6B7C8D-9E0F-1234-B5C6-D7E8F9A0B1C2">
```
- `Id="*"` auto-generates a new Product GUID on each build.
- `UpgradeCode` remains fixed across all versions to enable clean upgrades/removals.

#### Install Directory
```xml
<Directory Id="TARGETDIR" Name="SourceDir">
  <Directory Id="ProgramFilesFolder">
    <Directory Id="INSTALLFOLDER" Name="UnitConverter" />
  </Directory>
</Directory>
```
Installs to: `C:\Program Files\UnitConverter\`

#### Two Components
Unlike the Pass task, this installer packages **two components**:

```xml
<!-- Component 1: the .exe -->
<Component Id="MainExecutable" Guid="8B9C0D1E-2F3A-4B5C-6D7E-8F9A0B1C2D3E">
  <File Id="UnitConverterEXE"
        Source="$(var.CustomApp.TargetPath)"
        KeyPath="yes" />
</Component>

<!-- Component 2: the runtime config -->
<Component Id="AppConfig" Guid="9C0D1E2F-3A4B-5C6D-7E8F-9A0B1C2D3E4F">
  <File Id="UnitConverterConfig"
        Source="$(var.CustomApp.TargetPath).config"
        KeyPath="yes" />
</Component>
```

- `$(var.CustomApp.TargetPath)` resolves to `UnitConverterApp.exe` via the Project Reference.
- `$(var.CustomApp.TargetPath).config` resolves to the corresponding `App.config` runtime file.
- Each component has a unique, stable GUID — required by Windows Installer.

#### Feature
```xml
<Feature Id="ProductFeature" Title="UnitConverter" Level="1">
  <ComponentRef Id="MainExecutable" />
  <ComponentRef Id="AppConfig" />
</Feature>
```
Both components are included in the default install feature.

---

## 5. Build Instructions

### Prerequisites
- Visual Studio 2022 or 2026
- WiX Toolset v3 Build Tools installed
- WiX Toolset Visual Studio Extension (or HeatWave for VS 2026)

### Steps

1. Open Visual Studio and create a new **blank solution**.
2. Add → Existing Project: add `CustomApp.csproj`.
3. Add → Existing Project: add `CustomAppSetup.wixproj`.
4. In `CustomAppSetup`, right-click **References → Add Reference → Projects** → select `CustomApp`.
5. Set the solution configuration to **Release**.
6. Right-click `CustomAppSetup` → **Build**.
7. Locate the installer:
   ```
   CustomAppSetup\bin\Release\CustomAppSetup.msi
   ```

---

## 6. Installation Steps

1. Navigate to `CustomAppSetup\bin\Release\`.
2. Double-click `CustomAppSetup.msi`.
3. Follow the Windows Installer wizard: **Next → Install → Finish**.
4. Installed files will appear at:
   ```
   C:\Program Files\UnitConverter\UnitConverterApp.exe
   C:\Program Files\UnitConverter\UnitConverterApp.exe.config
   ```
5. Launch `UnitConverterApp.exe` to verify the application runs.

---

## 7. Uninstallation Steps

**Option A — Apps & Features:**
1. Open **Settings → Apps → Apps & Features**.
2. Search for `UnitConverter Setup`.
3. Click it → **Uninstall**.

**Option B — Control Panel:**
1. Open **Control Panel → Programs → Programs and Features**.
2. Right-click `UnitConverter Setup` → **Uninstall**.

**Option C — Re-run the MSI:**
1. Double-click `CustomAppSetup.msi` again.
2. Select **Remove** when prompted.

Both the `.exe` and `.exe.config` are removed. The `C:\Program Files\UnitConverter\` directory is deleted.

---

## 8. Evidence — Screenshot Placeholders

> **Replace each placeholder below with the actual screenshot captured during your demonstration.**

### Screenshot 1 — Application Running: Main Menu
*Insert screenshot of UnitConverterApp console window showing the main menu.*

---

### Screenshot 2 — Temperature Conversion in Action
*Insert screenshot showing a temperature conversion result (e.g., 100°C → °F and K).*

---

### Screenshot 3 — Distance or Weight Conversion in Action
*Insert screenshot showing a distance or weight conversion result.*

---

### Screenshot 4 — Successful Build in Visual Studio
*Insert screenshot of the Visual Studio Output Window showing "Build succeeded" for CustomAppSetup.*

---

### Screenshot 5 — .msi File in Explorer
*Insert screenshot showing `CustomAppSetup.msi` inside `CustomAppSetup\bin\Release\`.*

---

### Screenshot 6 — Installer Wizard Running
*Insert screenshot of the Windows Installer wizard during installation.*

---

### Screenshot 7 — Installed Files in Program Files
*Insert screenshot of File Explorer showing `UnitConverterApp.exe` and `UnitConverterApp.exe.config` inside `C:\Program Files\UnitConverter\`.*

---

### Screenshot 8 — Uninstallation via Apps & Features
*Insert screenshot of Apps & Features showing UnitConverter Setup before clicking Uninstall.*

---

### Screenshot 9 — Post-Uninstall Confirmation
*Insert screenshot confirming UnitConverter Setup no longer appears in Apps & Features.*

---

## 9. Notes

- This application uses `.NET Framework 4.8`, which is pre-installed on Windows 10 and Windows 11. No additional runtime installation is required on the target machine.
- The `App.config` file is packaged as a second WiX component to ensure the .NET runtime configuration is correctly deployed alongside the executable.
- Each WiX Component GUID must remain stable across patch builds. Only a major upgrade (new `UpgradeCode`) should require new Component GUIDs.
- The `MajorUpgrade` element prevents installing an older version over a newer one, ensuring clean version management.
