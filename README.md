# t1-script-libs

**New here? Read [docs/START-HERE.md](docs/START-HERE.md): every library and function with examples.**

Classes, mixins and importable libraries for **Starsiege: Tribes** (Tribes 1, version 1.40), written entirely in plain T1 script. No plugin and no executable changes. Client-side.

> [!WARNING]
> **These libraries are still experimental.** Not everything has been tried in the game yet, and some things may not work on your setup. Try them in a **separate test copy of your Tribes folder** first, not your everyday install, so a bad script cannot break the game you play on.
>
> If one does not work, please [report it](https://github.com/tr1bes/t1-script-libs/issues): say which library or function, what you did, and what the console printed.

```
import("std.class");
import("std.events");

Class::create("Greeter");

function Greeter::init(%this)
{
    Obj::Event(%this, "onConnect");        // run Greeter::onConnect when you connect
}

function Greeter::onConnect(%this)
{
    echo("Welcome to the server!");
}

Obj::new("Greeter");
```

## Install

1. Copy the contents of `config/` into your Tribes `config\` folder.
2. Add this line near the top of `config\autoexec.cs`. It is the only place it is needed; scripts and demos just call `import(...)`:

   ```
   exec("libs\\lib.cs");
   ```

   **Or keep all the libraries in one zip.** Build it with `powershell -File tools\package.ps1`, put `std-libs.zip` in `config\`, remove the loose `libs\` folder, and use these two lines instead:
   ```
   newObject(StdLibsVolume, SimVolume, "std-libs.zip");
   exec("libs/lib.cs");
   ```
   (Use the plain zip name and a forward slash: the game does not find a zip given with a folder in front, and cannot run a file inside a zip by a backslash path.)

## Libraries

| Library | What it does |
|---|---|
| `std.break` | a "you have been playing for over two hours, take a break?" box on a dimmed screen: Break::every(120) |
| `std.class` | classes, instances, inheritance, mixins |
| `std.cmd` | chat commands: Cmd::add("!kit", "MyMod::kit") runs a function and keeps the text out of chat |
| `std.confirm` | a yes or no question on screen (needs the HUD manager) |
| `std.cycle` | step through a list one at a time, or at random with no repeats: Cycle::next("tips") |
| `std.events` | the game's own events (flags, kills, joins) as class methods |
| `std.goals` | be told when a stat reaches a number |
| `std.help` | look up a library function from inside the game |
| `std.hook` | run your function before or after another one, change its arguments or result, or stop it |
| `std.hub` | one key that opens a list of your panels (scripts, settings, when rules, your own): Hub::openKey("F7") |
| `std.hud` | `HudBox`, a box with text on screen, framed panels, buttons, boxes, tabs, sliders, sortable tables, dials, pads, color pickers, text boxes, drop-downs, lists, bars, graphs, split panels, resizable panels and tree views (needs a `Hud::New` manager script) |
| `std.hudlayout` | place HUD controls in a column, a row, or rows that wrap, without counting pixels |
| `std.hudmove` | move the game's HUDs with a snap grid and guide lines, and save layouts |
| `std.hudtheme` | change the colors of every HUD control live, with presets, or give one part of a HUD its own color (design them in `std.hudstudio`) |
| `std.hudstudio` | a Studio window laid out like a paint program: mock game screens and a card for every control, Color, Screens and Properties panels, a blue box on what you chose, a layout map for moving your HUDs, My HUDs for coloring each part of your own HUDs, undo and redo, export and import |
| `std.hudsize` | resize the chat box and the Tab score screen by dragging a grip; sizes are remembered |
| `std.item` | count and use the items you carry: Item::count, has, useIf |
| `std.list` | lists, with sorting, joining and splitting |
| `std.listen` | advanced: turn server text into method calls |
| `std.map` | key/value maps: `incr`, `sortByValue`, `each` (a fast mode is in the Advanced section) |
| `std.match` | the server, map, mission type, game clock, and who carries each flag |
| `std.menu` | a keyboard-driven list menu on screen, with sub-menus (needs the HUD manager) |
| `std.mock` | stand in for a function while testing, then put it back |
| `std.once` | run something only one time per map, per match or per session |
| `std.phase` | offline, loading, warmup, playing or ended, with a signal when it changes |
| `std.pile` | a pile of items, last in first out (named Pile to avoid clashing with other Stack:: scripts) |
| `std.profiles` | named sets of variable values, applied in one call or when a map loads |
| `std.queue` | a line of items, first in first out, with a one-at-a-time hand out |
| `std.quiet` | keep a server's sound from playing: Quiet::always("buysell"), Quiet::next("buysell") |
| `std.roster` | who is on the server and which team they are on, kept up to date |
| `std.scoreboard` | a ranked player panel that keeps itself up to date (needs the HUD manager) |
| `std.scripts` | a script manager: turn your Modules scripts on or off from a list, saved between games (needs the HUD manager) |
| `std.session` | stat totals across matches, per map too |
| `std.set` | sets: values with no duplicates, union and intersect |
| `std.settings` | a settings panel of checkboxes and sliders that saves itself (needs the HUD manager) |
| `std.signal` | your own events, hooked with `Obj::Event` |
| `std.stats` | kills, deaths and flag counts per player, kept for you |
| `std.test` | checks (`Assert::equal`, ...) and named tests you can run, with a self-test for the libraries |
| `std.textfit` | measure text in pixels, cut it or wrap it to fit |
| `std.timer` | delayed and repeating calls, cooldowns |
| `std.palette` | a command palette: press a key, type, press Enter (needs std.hud and std.menu) |
| `std.hudaccordion` | stacked sections with headers you click to open and close |
| `std.hudmenubar` | a menu bar with drop-down menus and submenus |
| `std.chattabs` | tabs on the game's chat box, with unread counts |
| `std.huddock` | panels that share the screen edges and snap to them |
| `std.hudchart` | a line chart with a left axis, grid lines and a legend you can click |
| `std.hudwindow` | a dialog over a dimmed screen (`HudModal`) and a panel that slides in from an edge (`HudDrawer`) |
| `std.toast` | short messages that stack on screen and fade (needs the HUD manager) |
| `std.trace` | print every call to a function with its arguments and result |
| `std.watch` | call a function when a variable changes |
| `std.when` | one-line rules: When::onMyKill("sound", "crash"), When::onFlagCap("toast", "{player} scored") |

## Try it

Start here, in this order. Every demo says in its first lines what it shows and what to expect, and most print the expected output in comments beside each line.

```
exec("demos\\list_demo.cs");    ListDemo::run();      // lists: sort, join, split
exec("demos\\map_demo.cs");     MapDemo::run();       // maps: names to numbers
exec("demos\\demo_classes.cs"); Demo::run();          // classes and objects
exec("demos\\event_demo.cs");   EventDemo::run();     // hearing game events
exec("demos\\timer_demo.cs");   TimerDemo::run();     // delayed and repeating calls
exec("demos\\stats_demo.cs");   StatsDemo::run();     // kills, deaths and flags per player
exec("demos\\import_demo.cs");  ImportDemo::run();    // a small mod built from libraries
```

Then, in any order: `signal_demo.cs` (your own events), `watch_demo.cs`, `hook_demo.cs`, `queue_demo.cs`, `roster_demo.cs`, `session_demo.cs`, `goals_demo.cs`, `once_demo.cs`, `test_demo.cs`. The longer follow-ups are `map_more_demo.cs`, `event_more_demo.cs` and `signal_more_demo.cs`. The demos for windows and menus (`menu_demo.cs`, `confirm_demo.cs`, `toast_demo.cs`, `scoreboard_demo.cs`, `settings_demo.cs`, `scripts_demo.cs`) need a running game.

Checks that your build behaves the way the libraries expect:

```
exec("tests\\probe.cs");        Probe::run();
exec("tests\\probe_engine.cs"); ProbeEngine::run();   // function hooking
exec("tests\\selftest.cs");     SelfTest::run();
```

HUD examples (need your HUD manager, Hud.cs, loaded):

```
exec("examples\\hello_hud.cs");       // the smallest HUD, about 10 lines
exec("examples\\stats_hud.cs");       // ranked kills/deaths panel, about 45 lines
```

See [docs/SPEC.md](docs/SPEC.md) for the full specification, reference and known limitations. Some engine assumptions are still unconfirmed on a real build; the spec lists them.

## License

MIT. See [LICENSE](LICENSE).
