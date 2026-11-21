<div align="center">

# 🌱 Simple Spawner

**A lightweight mod for *Plants vs. Zombies Fusion* that lets you manually spawn any plant, zombie, pot, card, pet, or item directly from the Almanac or via hotkeys.**

![MelonLoader](https://img.shields.io/badge/MelonLoader-v0.6%2B-brightgreen?style=flat-square)
![BepInEx](https://img.shields.io/badge/BepInEx-v6%20IL2CPP-blue?style=flat-square)
[![Magnetar Client](https://img.shields.io/badge/Supports-Magnetar%20Client-purple?style=flat-square)](https://github.com/Tproplay/Magnetar-Client)

</div>

---

## ✨ Features

* **Instant Spawning** — Place plants or spawn zombies directly at your cursor position.
* **Almanac Selection** — Pick any entity simply by clicking its card in the Almanac.
* **Cards & Pots** — Spawn potted entities or summon seed cards on demand. Spawned cards feature configurable use limits (default: 1) with zero cooldown for instant consecutive placements.
* **Pets & Items** — Summon assisting/decorative pets and power-up items with a single keypress.
* **Time Control** — Freeze and unfreeze gameplay instantly.
* **Magnetar Client Integration** — Full GUI support, configurable card use limits, and profile persistence via [Magnetar Client](https://github.com/Tproplay/Magnetar-Client).

---

## 🎮 Controls

### Modifier Guide
| Modifier | Effect |
| :--- | :--- |
| **Base Key** | Normal Spawn |
| <kbd>Shift</kbd> | Hypnotized Variant |
| <kbd>Alt</kbd> | Pot Variant |
| <kbd>Shift</kbd> + <kbd>Alt</kbd> | Hypnotized Pot Variant |
| <kbd>Ctrl</kbd> | Seed Card Variant |
| <kbd>Ctrl</kbd> + <kbd>Shift</kbd> | Delete All |

### Main & Card Spawning

| Entity | Normal | Hypno | Pot | Hypno Pot | Card | Delete All |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Plant** | <kbd>Z</kbd> | — | <kbd>Alt</kbd>+<kbd>Z</kbd> | — | <kbd>Ctrl</kbd>+<kbd>Z</kbd> | <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>Z</kbd> |
| **Zombie** | <kbd>X</kbd> | <kbd>Shift</kbd>+<kbd>X</kbd> | <kbd>Alt</kbd>+<kbd>X</kbd> | <kbd>Shift</kbd>+<kbd>Alt</kbd>+<kbd>X</kbd> | <kbd>Ctrl</kbd>+<kbd>X</kbd> | <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>X</kbd> |
| **Zomboss 1** | <kbd>6</kbd> | <kbd>Shift</kbd>+<kbd>6</kbd> | <kbd>Alt</kbd>+<kbd>6</kbd> | <kbd>Shift</kbd>+<kbd>Alt</kbd>+<kbd>6</kbd> | <kbd>Ctrl</kbd>+<kbd>6</kbd> | — |
| **Zomboss 2** | <kbd>7</kbd> | <kbd>Shift</kbd>+<kbd>7</kbd> | <kbd>Alt</kbd>+<kbd>7</kbd> | <kbd>Shift</kbd>+<kbd>Alt</kbd>+<kbd>7</kbd> | <kbd>Ctrl</kbd>+<kbd>7</kbd> | — |

* **Freeze / Unfreeze (Toggle Time Scale):** <kbd>`</kbd> *(Backquote)*

### Item & Pet Spawning

| Key | Item *(Base Key)* | Pet *(Hold <kbd>Shift</kbd>)* |
| :---: | :--- | :--- |
| <kbd>F2</kbd> | Fertilizer | Pet Gargantuar |
| <kbd>F3</kbd> | Bucket | Pet Football |
| <kbd>F4</kbd> | Helmet | Pet Drown |
| <kbd>F5</kbd> | Jackbox | Pet Jackbox |
| <kbd>F6</kbd> | Pickaxe | Pet Snow Boss |
| <kbd>F7</kbd> | Machine | Pet Horse |
| <kbd>F8</kbd> | Super Machine | Pet Imp |
| <kbd>F9</kbd> | Portal Heart | Pet Kirov |
| <kbd>F10</kbd> | Sprout Pot Prize | Pet Paper |

> [!TIP]
> **Keybind Customization:** All hotkeys can be remapped directly in the **Magnetar Client UI**, or manually in your config file:
> * **MelonLoader:** `UserData\MelonPreferences.cfg`
> * **BepInEx:** `BepInEx\config\com.tproplay.simplespawner.cfg`

---

## 🛠️ Installation

Make sure you have **MelonLoader (v0.6+)** or **BepInEx (v6 IL2CPP)** installed for *PlantsVsZombiesRH*, then drop the matching DLL into your game directory and launch the game:

| Mod Loader | File | Destination Folder |
| :--- | :--- | :--- |
| **MelonLoader** | `SimpleSpawner.melonloader.dll` | `Mods\` |
| **BepInEx** | `SimpleSpawner.bepinex.dll` | `BepInEx\plugins\` |

---

## 📝 How to Use

1. Open the **Almanac**.
2. Click any **Plant** or **Zombie** card to select it.
3. Close the Almanac and hover your cursor over the lawn.
4. Press <kbd>Z</kbd> to spawn the selected plant or <kbd>X</kbd> to spawn the selected zombie.