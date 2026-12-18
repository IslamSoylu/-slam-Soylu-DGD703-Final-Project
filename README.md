# Pixel Garage

> A relaxing pixel art color-by-number game where you paint cars and build your own garage collection.

Name: Muhammet İslam Soylu · Student No: 240404024 · GitHub: IslamSoylu  
Unity version: 6000.4.7f1  
Figma board: [Pixel Garage on Figma](https://www.figma.com/design/hwwlI411xdggpx24fRXNie/Pixel-Garage?node-id=1-2&t=sPrE6dpE7TaGXUZa-1)  
Gameplay video: `Video/Muhammet-Islam-Soylu-Gameplay.mp4`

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
| Two fingers / Mouse wheel | Zoom the board |
| ESC | Go back, open or close Pause on the Game HUD |

## 4. UI Vision

- **Feel:** warm, playful and calm, like a small workshop at sunset.
- **Inspiration:** color-by-number apps (numbered grid and large color swatches) and cozy pixel art games such as Stardew Valley (chunky frames, readable panels).
- **How it helps:** the selected color is highlighted, each cell shows its number, and the progress counter shows how much is left at a glance.

## 5. Style Guide

| Item | Choice |
|---|---|
| Font | Pixelify Sans (titles and body, TextMeshPro). Paint numbers use Liberation Sans so they stay easy to read. |
| Colours | `#2A1E3F` (background), `#7B4A8C` (panels), `#FF8A3D` (accent), `#FFC845` (buttons), `#FFF1DC` (text) |
| Button style | Pixel art frame with dark outline and cut corners, 9-sliced (`UI_Button_Pixel.png`) |
| Reference resolution | 1080 × 1920 (portrait), Match 0.5 |

## 6. Project Structure

```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/     Pixelify Sans and its TMP font asset
  Audio/
  Prefabs/   SettingsPanel
  Plugins/   DOTween
  Settings/  URP settings
  Tests/     PlayMode tests
  Resources/ DOTween settings
  TextMesh Pro/  TMP essential resources
References/  concept images
Video/       gameplay video
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `GarageMenu.cs`)

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, loading bar, fade out | Main Menu (auto) | In Unity |
| 2 | Main Menu | Title, Play, Settings, Quit | Game, Settings | In Unity |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | In Unity |
| 4 | Game HUD | Vehicle selection, painting board, progress text and completion bar, palette, zoom, Clear, Pause | Pause, Win | In Unity |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | In Unity |
| 6 | Win | Finished painting, cells painted, Try Again, Main Menu | Game, Main Menu | In Unity |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 4 | Progress text | Pop | Cell painted | DOPunchScale | Done |
| 5 | Win panel | Scale in + fade | Painting completed | DOScale, DOFade | Done |
| 6 | Painted cell | Pop, sparks and a soft blip | Tap or drag painting | DOScale, DOAnchorPos, DOFade | Done |
| 7 | Splash logo | Drop in + fade | Scene start | DOAnchorPosY, DOFade | Done |
| 8 | Settings panel | Pop in, shrink out | Open / Back | DOScale, DOFade | Done |
| 9 | Splash screen | Fade out | Loading bar full | DOFade | Done |
| 10 | Selected color | Grow | Color picked | DOScale | Done |
| 11 | Finished color | Tick pop | Last cell of a color | DOPunchScale | Done |
| 12 | Completion bar | Smooth fill | Cell painted | DOAnchorMax | Done |
| 13 | Combo words | Pop and fade | Long paint stroke | DOScale, DOFade | Done |
| 14 | Confetti | Falling and spinning | Car completed | DOAnchorMin, DORotate | Done |

## 9. Playtest

(Filled in class on 17 December.)

- Testers: Enes Yoraz, Kezban Zeynep Şen, Mustafa Küçükbaş
- What confused them:
  - The pause button "II" looked like the Roman numeral 2.
  - It was not clear which color was selected or which colors were already finished.
- What they liked: the pixel art car images and the combo feedback while drag painting.
- What they asked for: a tick on finished colors, a bigger reward when a car is completed, combo feedback while drag painting and a completion bar, a clearer volume label and a volume control that can be held and dragged.
- What I changed after the test:
  - The volume label is now readable text with a percentage, and the volume bar can be held and dragged like a slider.
  - The pause button now says "Pause".
  - Finished colors turn dark and get a tick. The selected color grows and has a marker; the frames around the colors are gone.
  - Completing a car shows a congratulations message, confetti and a fanfare.
  - Long paint strokes show "Nice!", "Great!", "Excellent!" and "Amazing!".
  - A completion bar shows the painted percentage.

## 10. AI Use

I used Claude for code, project setup and sounds, Google Gemini and other AI image tools for the car art, and ChatGPT for the backgrounds and menu buttons. The gameplay video was recorded by a script written with Claude.

## 11. Credits & Licences

- [DOTween](https://dotween.demigiant.com) v1.3.045 by Demigiant, free version, [DOTween licence](https://dotween.demigiant.com/license.php).
- BMW M8 card art: made with an AI image tool from a reference picture found on Google.
- Paint grids of the cars: sampled from the card art by a script.
- Card art of the other vehicles: generated with Google Gemini (AI).
- Car names and designs belong to their manufacturers. This is a non-commercial student project.
- Music loop, click and paint sounds and pixel button frame: original, generated by code for this project.
- [Pixelify Sans](https://fonts.google.com/specimen/Pixelify+Sans) by The Pixelify Sans Project Authors, SIL Open Font License 1.1.
- Liberation Sans (included with TextMesh Pro), SIL Open Font License 1.1.
- Backgrounds and menu button art: generated with ChatGPT (OpenAI).
- Title logo and small settings icons: to be completed.
