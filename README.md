# Pixel Garage

> A relaxing pixel art color-by-number game where you paint cars and build your own garage collection.

Name: Muhammet İslam Soylu · Student No: 240404024 · GitHub: IslamSoylu  
Unity version: 6000.4.7f1  
Figma board: [link]

## 1. Concept

Pixel Garage is a color-by-number game about cars. The player chooses a country, picks a vehicle and paints its pixel art cell by cell using the numbered palette. The goal is to finish every painting and complete the vehicle collection. The German collection has 10 performance cars; Japanese and Italian collections are planned.

## 2. Core Mechanic

- The player: selects a color and taps or drags over the cells that have the same number.
- Win when: every numbered cell of the vehicle is painted.
- Lose when: there is no lose state. It is a calm game with no timer and no lives, and progress is saved.

## 3. Controls

| Key / Input | Action |
|---|---|
| Left click / Tap | Press buttons, select a color, paint a cell |
| Drag | Paint several cells (or move the board in pan mode) |
| `+` / `-` / `Fit` buttons | Zoom in, zoom out, fit the board |
| ESC | Go back (will open Pause on the Game HUD) |

## 4. UI Vision

- **Feel:** warm, playful and calm, like a small workshop at sunset.
- **Inspiration:** color-by-number apps (numbered grid and large color swatches) and cozy pixel art games such as Stardew Valley (chunky frames, readable panels).
- **How it helps:** the selected color is highlighted, each cell shows its number, and the progress counter shows how much is left at a glance.

## 5. Style Guide

| Item | Choice |
|---|---|
| Font | Pixelify Sans (titles and body), planned. The game currently uses Unity's built-in font. |
| Colours | `#2A1E3F` (background), `#7B4A8C` (panels), `#FF8A3D` (accent), `#FFC845` (buttons), `#FFF1DC` (text) |
| Button style | Pixel art frame with dark outline and cut corners, icon on the left, 9-sliced |
| Reference resolution | 1080 × 1920 (portrait), Match 0.5 |

## 6. Project Structure

```
Assets/
  Scenes/    MainMenu (Splash and Game are planned)
  Scripts/
  Art/UI/
  Plugins/   DOTween
  Settings/  URP settings
  Tests/     PlayMode tests
References/  concept images
```

`Fonts/`, `Prefabs/` and `Audio/` will be added together with their first files.

- Scenes in Build order (target): 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `GarageMenu.cs`)

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | Planned |
| 2 | Main Menu | Title, Play, Settings, Quit | Game, Settings | In Unity |
| 3 | Settings | Volume steps, music toggle, quality dropdown, Back | Main Menu / Pause | In Unity (volume and Back only) |
| 4 | Game HUD | Vehicle selection, painting board, progress, palette, zoom, Pause | Pause, Win | In Unity (no Pause button yet) |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Planned |
| 6 | Win | Finished painting, cells painted, Paint Again, Main Menu | Game, Main Menu | Planned |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Planned |
| 4 | Progress text | Pop | Cell painted | DOPunchScale | Planned |
| 5 | Win panel | Scale in + fade | Painting completed | DOScale, DOFade | Planned |

## 9. Playtest

(Filled in class on 17 December.)

- Tester:
- What confused them:
- What they liked:
- What I changed after the test:

## 10. AI Use

I used Claude and an AI image tool.

## 11. Credits & Licences

- [DOTween](https://dotween.demigiant.com) v1.3.045 by Demigiant, free version, [DOTween licence](https://dotween.demigiant.com/license.php).
- BMW M8 card art and pixel map: made with an AI image tool from a reference picture found on Google.
- Car names and designs belong to their manufacturers. This is a non-commercial student project.
- Other images, fonts and sounds: to be completed.
