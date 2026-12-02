---
layout: default
---

# Keyboard shortcuts

[← back to monocle](index.html)

These are all of the keyboard shortcuts monocle adds to Dynamo. Every shortcut below is registered on the Dynamo window, so it works anywhere in Dynamo while a graph is open (unless a row says otherwise).

_The shortcut keys are built into monocle. There is currently no setting to change or turn off individual shortcuts._

## Shortcuts

| Tool | Shortcut | What it does | Notes |
|---|---|---|---|
| Better Save | `Ctrl` + `Alt` + `S` | **Quick Save**. Saves a date/time stamped "snapshot" of the current file. | Also in the menu: File > Better Save > Quick Save (Dynamo 2.12 and newer). The timestamp format is set by `QuickSaveDateFormat` in the [monocle settings file](#settings-that-affect-shortcuts). |
| Fancy Paste | `Ctrl` + `Shift` + `V` | **Paste Without Wires**. Pastes the copied nodes without the wires between them. | Also in the menu: Edit > Fancy Paste > Paste Without Wires. Does nothing if nothing has been copied. |
| FOCA | `Alt` + `←` | Align the selection to the left. | Needs 2 or more nodes/notes selected. |
| FOCA | `Alt` + `→` | Align the selection to the right. | Needs 2 or more nodes/notes selected. |
| FOCA | `Alt` + `↑` | Align the selection to the top. | Needs 2 or more nodes/notes selected. |
| FOCA | `Alt` + `↓` | Align the selection to the bottom. | Needs 2 or more nodes/notes selected. |
| Package Usage | `Ctrl` + `Shift` + `P` | Opens the **package usage boring mode** window. | Also in the menu: monocle > package usage > package usage boring mode. |
| Node Identifiers | `Ctrl` + `Alt` + `H` | **Enable highlighting** of custom nodes. | Also in the menu: monocle > node identifiers. |
| Node Identifiers | `Ctrl` + `Alt` + `R` | **Disable highlighting** of custom nodes (resets the highlights). | Also in the menu: monocle > node identifiers. |
| Node Identifiers | `Ctrl` + `Alt` + `I` | **Mega input identifier**. | Also in the menu: monocle > node identifiers. |
| Simple Search | `Ctrl` + `F` | Turns on **simple search** (same as checking "simple search" in the monocle menu). | Opens in the Extensions side bar in Dynamo 2.5 and newer, otherwise in its own window. |
| Simple Search | `Shift` + `Space` | Opens **in-canvas simple search** as a popup at the mouse cursor. | Needs at least one node on the canvas. Ignored while you are typing in a code block. Only available when in-canvas search is enabled (it is on by default, see [settings](#settings-that-affect-shortcuts)). |

## Inside the simple search box

These keys only work while the simple search text box has focus.

| Shortcut | What it does |
|---|---|
| `↓` | Moves the selection down the results. |
| `↑` | Moves the selection up the results. |
| `Enter` or `Tab` | Places the selected result on the canvas. If nothing is selected, the first result is placed. |

## Hold-a-key behaviors

These are not shortcuts you press. monocle checks whether a key is held down when you do something with the mouse (or start Dynamo). monocle checks the **left** key specifically.

| Tool | Key | What it does |
|---|---|---|
| Node Swapper | Hold `Alt` (left) when you click the node to swap | After the swap, the node you swapped **to** (the one you picked as the replacement) is deleted as well as the node being replaced. |
| Inline node connect-o-matic | Hold `Alt` (left) when you release the mouse after dragging a node over a wire | Connects the selected node into that wire. Only works when "inline node connect-o-matic" is checked in the monocle menu. |
| Package usage doge | Hold `Ctrl` (left) when the doge window opens | Shows a different image in the window. |
| Starting Dynamo | Hold `Shift` (left) while Dynamo loads monocle | monocle does **not** load. Useful when you don't want your packages or monocle on screen, e.g. when recording videos. |

## Settings that affect shortcuts

monocle's settings are stored in an XML file (monocle > monocle settings has the load, save and restore options). Two of its settings change whether a gesture does anything:

- `InCanvasSearchEnabled` (default `true`): when `false`, the `Shift` + `Space` in-canvas search is not set up.
- `IsConnectoEnabled` (default `true` in the shipped settings file): when `false`, the `Alt` connect-o-matic behavior does nothing. You can also toggle this from the monocle menu.

Note: the FOCA alignment shortcuts (`Alt` + arrows) are not switched off by the "enable FOCA" menu toggle. They are always available.
