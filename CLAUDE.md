# T1 Script Libraries: notes for Claude

Plain Tribes 1 (v1.40) console script: classes, mixins, an import system and standard libraries. No plugin. Client-side first. Standalone: do not reference other projects.

Goal: make scripting simpler. If something looks like combobulated junk, it is wrong. New ideas are function calls, not new syntax. Keep it T1-style and beginner-friendly.

## Layout
- `config/` is the game's config folder. `lib.cs` is loaded once from `autoexec.cs`.
- `config/libs/<std.name>/` holds one library each (`library.cs` manifest plus code, and its demo in `config/demos/`).
- `config/tests/` holds the in-game checks: `selftest.cs` (expect `Tests: 11 run, 11 passed, 0 failed`), `probe.cs`, `probe_engine.cs`, `menu_probe.cs` and `keys_probe.cs`.
- `examples/` holds rewritten user scripts (for example `StatHUD.acs.cs`).
- `docs/SPEC.md`, `docs/START-HERE.md`, `T1-Script-Libraries.md` and the README are the docs. START-HERE and `helpdata.cs` are generated.

## Conventions
- American English spelling (color, behavior, centers).
- Keep mixins. Do not add dot syntax, `Setting::` functions, `std.notify`, `std.alias`, `std.anchor`, `std.pair`, `std.layout` or `std.decorate`.
- Do not make users wire events by hand: use `Obj::Event(%this, event, function)`.
- HUD and app code must be safe to re-run: use `Obj::named` and `isLoaded`. `Hud.cs` runs once.
- Library and function names must not clash with user scripts. Function names are case-insensitive (this is why `Stack::` became `Pile::`, `Menu::` became `KeyMenu::` and `Stats::` became `PlayerStats::`: the game's own server scripts define `menu::add`, `Stats::Get` and `Stats::Reset`). Before adding a library, run `sh tools/check_clashes.sh "<tribes install root>"`; no output means no clashes.
- Add a new library to the manifest check, `gen_start.py` and `build.py` (build asserts every file under `config/` is listed).

## T1 script facts and traps
- `==` and `!=` on strings are case-insensitive. `getWord` returns -1 past the end.
- Locals last one function or typed line. Do not rely on `&&` or `||` short-circuiting.
- No bare top-level `if` blocks (they may not run in 1.40): wrap in a function.
- `bindCommand(keyboard0, make, "key", TO, "command")` is a plain engine function and can take variables, so no `eval`. Every key needs a make bind and a break bind. Use an action map (`EditActionMap`, `PushActionMap`, `PopActionMap`). Enter's key name is not `return` and is still unknown, so the default Select key is `space`.
- A HUD panel attached to `playGui` must be addressed by the full path `playGui\\PanelName` in `addToSet` (`HudKit::addChild` handles this). Shaded panels call `Hud::New(..., "shaded")` directly.
- Clickable HUD controls: only `FearGui::FGUniversalButton` runs `consoleCommand` on click (checked by the user in game; `FGMenuItem` hovers and flashes but never runs the command, and `echo` printed nothing from it). A text button is a `FearGuiFormattedText` label with an unskinned FGUniversalButton added AFTER it (a label on top swallows the click). No hover look is possible this way (checked in game: border, fill and ghost props on an unskinned FGUniversalButton show nothing on hover). Needs `cursorOn(MainWindow)`. Build the path as `"playGui\\" @ name`; one string with the name inside it lost its backslash.
- Zips: a zip in the config folder mounts with `newObject(Name, SimVolume, "x.zip")` using the plain name (a path with config/ in it fails). Files inside then `exec` with forward slashes only (backslashes fail), `File::findFirst` sees them and `isFile` does not (checked in game). `lib.cs` converts paths and falls back to findFirst; `tools/package.ps1` builds `std-libs.zip` (PowerShell: no Python or zip on this machine).
- Extending functions (`std.hook`): hook params must match the target's by name; one hook function can sit on only one target.
- No script clock can time a loop: `getSimTime()` advances in fixed game ticks and ignores how long a script takes (checked with `dev.cs`: 200,000 calls per tick gave the same tick count as an empty loop). A `schedule(..., 0)` that waits for the clock hangs the game, so use a delay of 0.1 or more and a batch cap.
- `Watch::read` uses `eval` on every check. At 10 checks a second this is free; at 200,000 a second it stutters. Fine for a handful of watches.

## Build and publish docs
In `md_build` (outside the repo, if present): `python3 build.py` rewrites `T1-Script-Libraries.md`, `docs/SPEC.md`, `docs/START-HERE.md`. Update README rows, then commit and push to `main`. Nothing has been run in-game by Claude; only the user's in-game reports count as verification.

## Open unknowns
- Whether `eval` can define a function (probe 12g; `std.trace` and `std.mock` depend on it).
- Enter's real key name; the cause of the early eval-built bind failures.
- `Match::clock()` direction, units of `getSimTime()`, `<jc>` in toast.
- Whether the `$Collector::*` stats and the event scripts disagree (flag assists, teamkill damage type).
- Name clashes with user scripts (probe 12f); hook ordering with several hooks on one target.
- Confirmed in game by the user: std.timer (Timer::run from load time), std.item, std.cmd (normal and team chat), std.settings saving to ClientPrefs.cs, AutoKit on Timer::run and Item::useIf, and the native controls tried in dev.cs and dev2.cs (a menu item with hover and click, checkbox, slider, a titled outline with a black-filled label). HudButton (label under an unskinned FGUniversalButton), a clicked confirm box (Yes passes its argument) and the title-tab minimize and close work in game. The std.hud title-tab frame (a bordered black-filled box whose bottom edge sits on the content box) works in game. std.scripts saves its off-list to config/scripts_off.cs with export() (a $pref:: value was empty after the next start) and the startup line `scripts: skipping Modules/<name>` shows in the console; a skipped script (FlappyBird) really stays unloaded.
- Untested by the user: <jc>/<jr> text tags do not line up the scoreboard (columns are left aligned instead), the scripts list F10 key and its 1.1.0 trim (List::sort for the order, HudButton note and right-aligned next in the footer), the settings panel look and its key, once, trace, mock, help, `StatHUD.acs.cs`, roster id lookups.

## Deferred ideas
`std.binds`, `std.bridge` (needs a real server script), standalone `std.pile`, and a license before the repo goes public.

## Test install workflow
The game caches the config folder listing at startup: a file that is new since then cannot be exec'd until `Bootstrap::evalSearchPath()` runs (it re-fires other scripts' `after Bootstrap::evalSearchPath` hooks, and a full-path exec does not get around it). So the test install `C:\retro_141_tribes - Copy\config` has scratch files `dev.cs` and `dev2.cs`. Rewrite those for new tests (edits to files that already exist are read fresh) and copy any other new file in before the game starts.
