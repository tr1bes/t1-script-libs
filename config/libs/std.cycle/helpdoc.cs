// helpdoc.cs  -  the function descriptions std.help shows for std.cycle.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.cycle", "std.cycle: step through a list");
Help::add("std.cycle", "Cycle::add", "Cycle::add(\"name\", \"item\")", "Put an item at the end of the cycle. Returns how many items there are now.");
Help::line("Cycle::add(\"tips\", \"Press F10 for scripts\");");
Help::line("Cycle::add(\"tips\", \"Press F9 for settings\");");
Help::add("std.cycle", "Cycle::create", "Cycle::create(\"name\", \"one\", \"two\", \"three\")", "Start the cycle again from the items you give (up to eight). Anything that was in it is removed.");
Help::line("Cycle::create(\"colors\", \"red\", \"green\", \"blue\");");
Help::add("std.cycle", "Cycle::next", "Cycle::next(\"name\")", "The next item in order. After the last one it gives the first again.");
Help::line("echo(Cycle::next(\"tips\"));");
Help::add("std.cycle", "Cycle::random", "Cycle::random(\"name\")", "A random item. None comes up twice until every item has been used, and a new round never starts with the item that ended the last one.");
Help::line("echo(Cycle::random(\"tips\"));");
Help::add("std.cycle", "Cycle::peek", "Cycle::peek(\"name\")", "The item Cycle::next would give, without moving on.");
Help::line("echo(Cycle::peek(\"tips\"));");
Help::add("std.cycle", "Cycle::count", "Cycle::count(\"name\")", "How many items are in the cycle.");
Help::line("echo(Cycle::count(\"tips\"));");
Help::add("std.cycle", "Cycle::reset", "Cycle::reset(\"name\")", "Cycle::next starts from the first item again, and Cycle::random forgets which items it used.");
Help::line("Cycle::reset(\"tips\");");
Help::add("std.cycle", "Cycle::clear", "Cycle::clear(\"name\")", "Remove every item.");
Help::line("Cycle::clear(\"tips\");");
