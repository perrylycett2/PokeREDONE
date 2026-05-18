# PokeREDONE Starter Architecture

This starter slice sets up a Unity 3D project for a 2.5D Pokémon-style fangame with a 3D overworld, billboarded 2D pixel-art sprites, and additive battles over the still-loaded overworld.

The current vertical slice is intentionally small:

```text
walk in overworld → random encounter → freeze overworld → load Battle_Additive additively → battle placeholder → unload battle → unfreeze at same position
```

No paid assets are required, and this does **not** implement a complete Pokémon battle system.

## Scenes to create

Create these scenes under `Assets/Scenes`:

1. `Overworld_Test`
   - Your 3D overworld test scene.
   - This should be the first scene in Build Settings.
2. `Battle_Additive`
   - The battle overlay scene.
   - Add it to Build Settings after `Overworld_Test`.
   - It is loaded with `LoadSceneMode.Additive` by `SceneTransitionManager`.

## Overworld_Test GameObjects

In `Overworld_Test`, use the menu item:

`Tools/PokeREDONE/Create Starter Scene Objects`

The bootstrap creates or updates these starter objects:

- `GameManager`
  - `GameManager` component.
  - Persists with `DontDestroyOnLoad`.
  - Stores player state and current encounter data.
- `SceneTransitionManager`
  - `SceneTransitionManager` component.
  - Handles placeholder fade/radial transition flow.
  - Loads and unloads `Battle_Additive` additively.
- `Player`
  - `CharacterController`.
  - `OverworldPlayerController`.
  - Child `Sprite` with `SpriteRenderer` and `BillboardSpriteController`.
- `Main Camera`
  - Orthographic camera angled down for an Octopath-inspired 2.5D presentation.
- `EncounterZone Placeholder`
  - Trigger `BoxCollider`.
  - `EncounterZone` component.

You still need to add ground/world geometry manually, such as a plane, tile mesh, or ProBuilder blockout.

## Battle_Additive GameObjects

Create a simple battle scene containing:

- `BattleManager`
  - Add the `BattleManager` component.
  - Assign optional `BattleUnit` references.
- `PlayerBattleUnit`
  - Add `BattleUnit`.
  - Add a child `SpriteRenderer` if you want to preview sprites.
- `EnemyBattleUnit`
  - Add `BattleUnit`.
  - Add a child `SpriteRenderer` if you want to preview sprites.
- Optional battle camera/canvas/UI.
  - If you keep the overworld camera visible, use battle UI/camera layering deliberately.
  - Add a UI Button that calls `BattleManager.EndBattleFromButton()` to return to the overworld.
  - Add another test button that calls `BattleManager.PlayerUseTestAttack()` if you want to step the placeholder turn loop.

## How to test the loop

1. Open `Overworld_Test`.
2. Run `Tools/PokeREDONE/Create Starter Scene Objects`.
3. Add a ground plane so the player has visual context.
4. Add both `Overworld_Test` and `Battle_Additive` to Build Settings.
5. Open `Battle_Additive` and add a `BattleManager` plus two `BattleUnit` objects.
6. Press Play from `Overworld_Test`.
7. Move with the default Unity `Horizontal` and `Vertical` axes.
8. Stand inside `EncounterZone Placeholder` until a random encounter triggers.
9. Confirm the overworld freezes and `Battle_Additive` loads additively.
10. In the battle scene, call `BattleManager.EndBattleFromButton()` from a UI Button or inspector event.
11. Confirm `Battle_Additive` unloads and the player returns to control at the same overworld position.

## Data assets

Create data assets from the Project window:

- `Create > PokeREDONE > Data > Pokemon`
- `Create > PokeREDONE > Data > Move`

`PokemonData` includes:

- Pokémon display name.
- Dex number.
- Base stats.
- Idle, attack, and hurt sprite arrays.
- Move list.

`MoveData` includes:

- Move name.
- Type.
- Power.
- Accuracy.
- Damage category.

## How to add PMD-style sprites later

1. Import sprite sheets into `Assets/Art/Sprites/Pokemon` or a similar project folder.
2. Set Texture Type to `Sprite (2D and UI)`.
3. Set Sprite Mode to `Multiple` for sheets.
4. Use Point filtering and no compression for crisp pixel art.
5. Slice idle, attack, and hurt frames in Unity's Sprite Editor.
6. Create or update a `PokemonData` asset.
7. Drag sliced frames into the correct sprite arrays.
8. Assign that `PokemonData` to an `EncounterZone` possible wild Pokémon entry or to `BattleManager` temporary test fields.

Only use sprite assets you have permission to use. This starter does not include or require paid assets.

## Manual Unity setup still required

- Create the `Overworld_Test` and `Battle_Additive` scenes.
- Add both scenes to Build Settings.
- Add a ground plane or prototype overworld geometry.
- Add real UI canvases/buttons for battle controls and transition visuals.
- Assign `PokemonData` and `MoveData` assets once you create them.
- Configure collision layers if your project needs more specific trigger filtering.
- Replace placeholder fades with a radial HD-2D/Octopath-style transition when art direction is ready.
- Build real battle UI, party data, move resolution, experience, capture, saving, and progression systems later.

## Script map

- `GameManager`: persistent singleton, player state, current encounter data, freeze state.
- `SceneTransitionManager`: async additive battle enter/exit and placeholder fade flow.
- `OverworldPlayerController`: X/Z plane movement with `CharacterController` and sprite-facing parameters.
- `BillboardSpriteController`: camera-facing pixel-art sprite presentation.
- `EncounterZone`: random tall-grass-style encounter trigger.
- `PokemonData`: Pokémon ScriptableObject definition.
- `MoveData`: move ScriptableObject definition and basic enums.
- `BattleManager`: placeholder battle state machine.
- `BattleUnit`: active Pokémon holder, HP, sprite reference, damage function.
- `StarterSceneBootstrap`: Unity Editor menu item that creates the starter overworld objects.
