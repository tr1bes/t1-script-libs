// helpdoc.cs  -  the function descriptions std.help shows for std.menu.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.menu", "std.menu: a keyboard menu on screen");
Help::add("std.menu", "KeyMenu::create", "KeyMenu::create(\"Key\", \"Title\", x, y, width, rows)", "Make a menu. The key must be unique (letters and digits only). rows is how many items show at once and defaults to 8; a longer menu scrolls. Running your script again gives back the same menu with its items cleared, so you just add them again.");
Help::line("$Main = KeyMenu::create(\"MyMenu\", \"My menu\", 200, 100, 180, 6);");
Help::add("std.menu", "KeyMenu::add", "KeyMenu::add(%menu, \"label\", \"Function\", arg)", "Add an item. When it is picked the menu closes, then your function is called with (arg, label), so it can open another menu if it wants. Long labels are cut to fit.");
Help::line("function MyMod::pick(%arg, %label)");
Help::line("{");
Help::line("    echo(\"picked \" @ %label @ \" (\" @ %arg @ \")\");");
Help::line("}");
Help::line("");
Help::line("KeyMenu::add($Main, \"Say hello\", \"MyMod::pick\", \"hi\");");
Help::add("std.menu", "KeyMenu::addMenu", "KeyMenu::addMenu(%menu, \"label\", %submenu)", "Add an item that opens a sub-menu. Escape comes back to the menu you came from.");
Help::line("KeyMenu::addMenu($Main, \"Colors\", $ColorMenu);");
Help::add("std.menu", "KeyMenu::keepOpen", "KeyMenu::keepOpen(%menu, 1)", "Make the menu stay open after something is picked, which suits toggles. Use 0 to go back to closing.");
Help::line("KeyMenu::keepOpen($Main, 1);");
Help::add("std.menu", "KeyMenu::open", "KeyMenu::open(%menu)", "Show a menu and start listening for its keys.");
Help::line("KeyMenu::open($Main);");
Help::add("std.menu", "KeyMenu::close", "KeyMenu::close()", "Close every open menu.");
Help::line("KeyMenu::close();");
Help::add("std.menu", "KeyMenu::back", "KeyMenu::back()", "Close the open menu and show the one it was opened from, if any. This is what escape does.");
Help::line("KeyMenu::back();");
Help::add("std.menu", "KeyMenu::toggle", "KeyMenu::toggle(%menu)", "Open the menu if none is open, otherwise close it.");
Help::line("KeyMenu::toggle($Main);");
Help::add("std.menu", "KeyMenu::openKey", "KeyMenu::openKey(%menu, \"key\")", "Bind a key that opens the menu and closes it again. Call it once from your script; it has its own action map, so config.cs is left alone.");
Help::line("KeyMenu::openKey($Main, \"m\");");
Help::add("std.menu", "KeyMenu::isOpen", "KeyMenu::isOpen()", "1 if any menu is open. KeyMenu::current() gives which one.");
Help::line("if (KeyMenu::isOpen()) { echo(\"a menu is open\"); }");
Help::add("std.menu", "KeyMenu::title", "KeyMenu::title(%menu, \"text\")", "Change the title. KeyMenu::clear(%menu) removes every item.");
Help::line("KeyMenu::title($Main, \"Options\");");
Help::add("std.menu", "KeyMenu::setKey", "KeyMenu::setKey(\"Select\", \"key\")", "Change one of the four keys: Up, Down, Select or Back. Do it before the menu is opened.");
Help::line("KeyMenu::setKey(\"Select\", \"space\");");
Help::add("std.menu", "KeyMenu::bindKey", "KeyMenu::bindKey(\"m\", \"Command();\")", "Bind any key to any command, for the whole game, not only while a menu is open.");
Help::line("KeyMenu::bindKey(\"m\", \"echo(1);\");");
