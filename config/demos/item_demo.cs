// item_demo.cs  -  ask about the items you carry. Run it in a game.
//
//   exec("demos\\item_demo.cs");
//   ItemDemo::run();
//
// Prints how many Repair Kits and Mines you carry. Item::useIf uses a kit, so the last
// line really does use one if you have one: only run the whole demo when you are happy
// to spend it, or use ItemDemo::count() to just look.

import("std.item");

function ItemDemo::count()
{
    echo("Repair Kit: " @ Item::count("Repair Kit"));
    echo("Mine: " @ Item::count("Mine"));
    echo("Nonsense: " @ Item::count("Nonsense") @ "   known: " @ Item::known("Nonsense"));    // 0   0
}

function ItemDemo::run()
{
    ItemDemo::count();
    echo("has a kit: " @ Item::has("Repair Kit"));
    echo("used one: " @ Item::useIf("Repair Kit"));        // 1 if you had one, else 0
}
