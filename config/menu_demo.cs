// menu_demo.cs  -  a menu with a sub-menu. Needs your HUD manager script.
//
//   exec("menu_demo.cs");
//   MenuDemo::run();
//
// A box appears. Up and down move, space picks, escape goes back. You can also
// drive it by hand, with no keys:
//
//   KeyMenu::keyDown();      the highlight moves to "Colors >"
//   KeyMenu::keySelect();    the Colors sub-menu opens
//   KeyMenu::keySelect();    picks "Red":  picked Red (1)   and the menu closes
//   KeyMenu::isOpen();       0
//
// To open it with a key, once the menu exists (the run() below does this):
//   KeyMenu::openKey($MenuDemo::Main, "m");     "m" opens and closes it

import("std.menu");

function MenuDemo::pick(%arg, %label)
{
    echo("picked " @ %label @ " (" @ %arg @ ")");
}

function MenuDemo::run()
{
    $MenuDemo::Sub = KeyMenu::create("DemoSub", "Colors", 200, 100, 180, 6);
    KeyMenu::add($MenuDemo::Sub, "Red", "MenuDemo::pick", 1);
    KeyMenu::add($MenuDemo::Sub, "Green", "MenuDemo::pick", 2);
    KeyMenu::add($MenuDemo::Sub, "Blue", "MenuDemo::pick", 3);

    $MenuDemo::Main = KeyMenu::create("DemoMenu", "Demo menu", 200, 100, 180, 6);
    KeyMenu::add($MenuDemo::Main, "Say hello", "MenuDemo::pick", "hi");
    KeyMenu::addMenu($MenuDemo::Main, "Colors", $MenuDemo::Sub);
    KeyMenu::add($MenuDemo::Main, "A rather long menu item that has to be cut to fit", "MenuDemo::pick", "long");

    KeyMenu::openKey($MenuDemo::Main, "m");
    KeyMenu::open($MenuDemo::Main);
}
