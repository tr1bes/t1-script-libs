// helpdoc.cs  -  the function descriptions std.help shows for std.once.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.once", "std.once: run something only one time");
Help::add("std.once", "Once::map", "Once::map(\"key\", \"Function\", arg)", "Run the function once per map. The key is any text you choose.");
Help::line("Once::map(\"welcome\", \"MyMod::welcome\");");
Help::add("std.once", "Once::match", "Once::match(\"key\", \"Function\", arg)", "Run the function once per match.");
Help::line("Once::match(\"announce\", \"MyMod::say\", \"good luck\");");
Help::add("std.once", "Once::session", "Once::session(\"key\", \"Function\", arg)", "Run the function once until you quit the game.");
Help::line("Once::session(\"tip\", \"MyMod::showTip\");");
Help::add("std.once", "Once::done", "Once::done(\"map\", \"key\")", "1 if that key has already run in that scope (map, match or session).");
Help::line("if (Once::done(\"map\", \"welcome\")) { echo(\"already shown\"); }");
Help::add("std.once", "Once::forget", "Once::forget(\"map\", \"key\")", "Let one key run again.");
Help::line("Once::forget(\"map\", \"welcome\");");
