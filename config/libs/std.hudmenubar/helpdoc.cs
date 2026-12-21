// helpdoc.cs  -  the function descriptions std.help shows for std.hudmenubar.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudmenubar", "std.hudmenubar: a menu bar with drop-down menus");
Help::add("std.hudmenubar", "Obj::named HudMenuBar", "Obj::named(\"Bar\", \"HudMenuBar\", %panel, x, y)", "The bar's names go along from x, 20 pixels high. It starts empty; add items, then use it.");
Help::line("%m = Obj::named(\"Bar\", \"HudMenuBar\", %panel, 14, 30);");
Help::add("std.hudmenubar", "HudMenuBar::add", "HudMenuBar::add(%bar, \"Menu/Item\", \"Function\", arg)", "Add an item by its path: the menu's name, then the item, then (for a submenu) its item, up to three names separated by /. A name that is already there is reused, so adding File/Open and File/Quit makes one File menu. An item with items under it opens them to the side; any other item runs Function(arg) and closes the menus. Add every item before the first click.");
Help::line("HudMenuBar::add(%m, \"File/Open\", \"MyMod::open\");");
Help::line("HudMenuBar::add(%m, \"File/Recent/Map one\", \"MyMod::recent\", \"one\");");
Help::add("std.hudmenubar", "HudMenuBar::close", "HudMenuBar::close(%bar)", "Close whatever is open.");
Help::line("HudMenuBar::close(%m);");
