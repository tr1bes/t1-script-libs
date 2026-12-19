// helpdoc.cs  -  the function descriptions std.help shows for std.help.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.help", "std.help: look up a function from inside the game");
Help::add("std.help", "Help::libs", "Help::libs()", "List every library with a one-line title.");
Help::line("Help::libs();");
Help::add("std.help", "Help::lib", "Help::lib(\"std.menu\")", "List the functions in one library.");
Help::line("Help::lib(\"std.menu\");");
Help::add("std.help", "Help::fn", "Help::fn(\"KeyMenu::open\")", "Show what one function does, with its example.");
Help::line("Help::fn(\"KeyMenu::open\");");
Help::add("std.help", "Help::find", "Help::find(\"cooldown\")", "List every function whose name or description has the word. Letter case is ignored.");
Help::line("Help::find(\"cooldown\");");
