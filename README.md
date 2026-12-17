# Connect Word

A small word-sorting puzzle made with Unity. Sixteen words are shuffled on a 4x4 board. Drag a word onto another to swap them, and fill every row with words from the same category.

<img src="Docs/screenshot.png" width="270" alt="Gameplay: two solved rows and a word being dragged">

## Features

- Drag and drop with mouse or touch
- Solved rows lock and reveal their category
- 5 levels, with progress saved between sessions
- Move counter and restart

## Getting started

1. Clone the repository.
2. Open the folder with **Unity 2022.3.62f3**.
3. Open `Assets/Scenes/Game.unity` and press Play. Use a portrait Game view, such as 1080x1920.

## Project structure

```
Assets/
├── Data/Levels/   Level assets
├── Prefabs/       Row, Slot, WordTile
├── Scenes/        Game
├── Scripts/
│   ├── Board/     Board > BoardRow > BoardSlot
│   ├── Core/      GameManager (game flow), LevelProgress (saving)
│   ├── Data/      LevelData, WordGroup
│   ├── Tiles/     DraggableTile (base) > WordTile
│   ├── UI/        HudView, UIPanel (base) > LevelCompletePanel, GameCompletePanel
│   └── Utils/     Tween, list shuffle
└── Sprites/
```

`GameManager` controls the flow. The board and UI don't know about it; they only raise events.

## Adding a level

1. In the Project window, choose **Create > Connect Word > Level**.
2. Add 4 groups with a name, a color and 4 words each.
3. Add the asset to the `Levels` list on the `GameManager` object in the `Game` scene.

Make sure each word fits only one solution. Decoys are fine: "Palm" could be a body part, but Trees needs it.
