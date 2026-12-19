// helpdoc.cs  -  the function descriptions std.help shows for std.item.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.item", "std.item: the items you carry");
Help::add("std.item", "Item::count", "Item::count(\"Repair Kit\")", "How many you carry. An unknown name counts as 0.");
Help::add("std.item", "Item::has", "Item::has(\"Repair Kit\")", "1 if you carry at least one.");
Help::add("std.item", "Item::useIf", "Item::useIf(\"Repair Kit\")", "Use one if you have one. Gives 1 if it did, 0 if not.");
Help::line("if ($Health < 40) { Item::useIf(\"Repair Kit\"); }");
Help::add("std.item", "Item::known", "Item::known(\"Repair Kit\")", "1 if the game knows an item by that name.");
