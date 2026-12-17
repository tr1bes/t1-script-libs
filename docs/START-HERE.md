# T1 Script Libraries: start here

Four steps. Each one is a few lines, and you can stop after any of them.

**1. Load the libraries.** Copy the `config\` folder into your Tribes `config` folder, then in your script:

```
exec("libs\\lib.cs");
import("std.events");
```

**2. React to the game.** Write a function named after the event. It runs whenever that event happens:

```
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

**3. Count things.** A map is a list of name and number pairs:

```
import("std.map");
%kills = Map::create();
Map::incr(%kills, "Ana");          // Ana has 1
Map::incr(%kills, "Ana");          // Ana has 2
echo(Map::get(%kills, "Ana"));     // 2
```

**4. Show it on screen.** A `HudBox` is a box with text in it:

```
import("std.hud");
$Box = Obj::named("MyHud", "HudBox", 440, 8, 200, 40);
HudBox::setText($Box, "hello");
```

That is the whole beginner path. Real examples are in `examples\`: `hello_hud.cs` (about 10 lines) shows who killed whom, and `stats_hud.cs` (about 45 lines) is a ranked kills/deaths panel. Everything else in this document (inheritance, mixins, timers, the matcher, the importer's internals) is optional and can wait until you need it.

