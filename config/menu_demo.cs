// menu_demo.cs  -  a menu with a sub-menu. Needs your HUD manager script.
//
//   exec("menu_demo.cs");
//   MenuDemo::run();
//
// A box appears. Up and down move, return picks, escape goes back. You can also
// drive it by hand, with no keys:
//
//   Menu::keyDown();      the highlight moves to "Colours >"
//   Menu::keySelect();    the Colours sub-menu opens
//   Menu::keySelect();    picks "Red":  picked Red (1)   and the menu closes
//   Menu::isOpen();       0
//
// To open it with a key, once the menu exists (the run() below does this):
//   Menu::openKey($MenuDemo::Main, "m");     "m" opens and closes it

import("std.menu");

function MenuDemo::pick(%arg, %label)
{
    echo("picked " @ %label @ " (" @ %arg @ ")");
}

function MenuDemo::run()
{
    $MenuDemo::Sub = Menu::create("DemoSub", "Colours", 200, 100, 180, 6);
    Menu::add($MenuDemo::Sub, "Red", "MenuDemo::pick", 1);
    Menu::add($MenuDemo::Sub, "Green", "MenuDemo::pick", 2);
    Menu::add($MenuDemo::Sub, "Blue", "MenuDemo::pick", 3);

    $MenuDemo::Main = Menu::create("DemoMenu", "Demo menu", 200, 100, 180, 6);
    Menu::add($MenuDemo::Main, "Say hello", "MenuDemo::pick", "hi");
    Menu::addMenu($MenuDemo::Main, "Colours", $MenuDemo::Sub);
    Menu::add($MenuDemo::Main, "A rather long menu item that has to be cut to fit", "MenuDemo::pick", "long");

    Menu::openKey($MenuDemo::Main, "m");
    Menu::open($MenuDemo::Main);
}
