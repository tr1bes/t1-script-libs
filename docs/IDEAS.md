# Ideas for later

A list to pick from, not a promise. Written 2026-12-20. Items marked **WANTED** were picked by the user and go first.

## Wanted (in this order)

1. **Chat with tabs and filters (WANTED, "wanted this so badly")**: a replacement or companion for the default chat HUD. Tabs for All, Team, Server (and others); a search box; filters by sender or word; colors by kind; scrolls and follows the newest line. Builds on the grid filter, `HudTabs`, and the chat events (see `std.cmd`, `std.events`). Questions to settle first: replace the default chat box or sit beside it; which message kinds to tab; how long a history to keep.
2. **Layout editor (WANTED)**: an edit mode where any HUD panel can be dragged with a snap grid and guide lines, then saved and restored (this is the "workspace presets" idea). Close to what `std.hudsize` and `std.huddock` already do.
3. **Theme editor (WANTED)**: `HudColor` pickers for each theme color with a live preview, saving to a config file. Needs `HudTheme` first: theme tokens (frame, on, text, fill, warn, ok), `HudTheme::use("name")` restyling live, presets (tangerine, green, slate), `$HudKit::FrameColor` and `$HudKit::OnColor` kept working as the `frame` and `on` tokens.
4. **Timeline (WANTED)**: events laid out along a time axis (flag captures, kills, goals in a match), with zoom and a click for details.

## Game-focused

- **Radial menu (pie menu)**: hold a key, wedges around the center pick quick chat, orders or loadouts. Needs a key-break event to close on release (the bind code supports make and break binds; check it first).
- **Minimap or radar**: blips for teammates, flags and turrets from `GameBase::getPosition` and `getTeam`, in team colors. The hard part is world position to map pixels.
- **Compass ribbon**: a strip with the heading and markers (flag, base, objectives) sliding along it.
- **Kill feed**: events that slide in and fade, with colored names. A toast stack with columns.
- **Loadout builder**: a grid of item slots (armor, weapons) with totals that update.
- **Match timer widget**: countdown, stopwatch, laps and alarms.

## Editors

- **Response curve editor**: a graph with draggable points (mouse sensitivity, damage falloff). The drag-handle trick works for the points.
- **Keybind editor**: a table of actions with a button that captures the next key. Needs the key-capture control.

## Data and display

- **Stat card**: a number, a label, a change arrow and a small sparkline, in a row of cards.
- **Log viewer**: a long scrolling list with severity colors, search and "follow the end" (shares most of the chat idea).
- **Stacked bar and donut**: the engine only draws boxes, so a stacked bar is clean and a donut would be chunky.
- **Heatmap**: colored cells for kills, deaths or grabs by area or time.
- **Pie chart**: coarse for the same reason.
- **Editable table**: click a cell to edit it in place (`HudInput` over the cell).
- **Multi-line text area**: several lines with scrolling. The game's text box is one line, so this is the biggest unknown.

## Interaction

- **Drag to reorder** rows in a list, and **drag between lists** (move players between teams).
- **Resizable columns** in `HudGrid` (drag a column edge).
- **Tag input**: type a word, press Enter, get a removable chip.
- **Autocomplete box**: the palette's filter attached to any text box.
- **Range slider** (two knobs on one track) and **number scrubber** (drag a number to change it).
- **Key-bind capture** field: press a key and it records the name.
- **Carousel and wizard**: pages with dots or arrows, and a stepped flow with Back and Next.
- **Breadcrumb trail**, **nested submenu bar upgrades** (hover is not possible: buttons report no hover).
- **Tooltip**: needs cursor polling.
- **Toast upgrade**: slide in and out, colored levels (`std.toast` exists and stacks).

## Foundations (make the rest cheaper)

- **State binding**: `State::set("score", 3)` redraws every label or bar bound to `score`. Best done before `HudForm`.
- **Motion engine**: one-string animations with `String::explode`, for example `"x:300 time:0.25 ease:out"`, `|` for sequences, presets by name. The drawer, dock and workspace presets would use it.
- **`HudForm`**: a list of field descriptions turned into labeled inputs with validation and a submit button.
- **Navigation stack**: named screens with push, pop and back.
- **Undo and redo stack**: records changes made through the controls; every editor wants it.
- **`HudTheme`**: see the theme editor above.

## Ruled out (engine limits found in game)

- **Right-click menus**: only left clicks reach controls; no right button, modifier or double click. Use a "..." cell that opens a popup instead.
- **Spinner and skeleton placeholders**: built and removed; nothing in the game is slow enough to need them.
- **Flag cam as a window**: a sized observer view stays black.
- **Hover effects**: an unskinned button shows nothing on hover and reports none.

## Already built

`std.hud` controls (panel, label, buttons, tabs, slider, toggle, radio, pad, dial, color picker, bar, graph, click map, split, grid, tree table with sort, roll-up and filter, text box, select, list, segment, stepper), `std.hudlayout`, `std.hudsize`, `std.palette`, `std.hudwindow` (modal and drawer), `std.hudchart`, `std.hudaccordion`, `std.hudmenubar`, `std.huddock`. See README.md for the full table.
