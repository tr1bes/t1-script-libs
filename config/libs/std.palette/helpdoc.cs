// helpdoc.cs  -  the function descriptions std.help shows for std.palette.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.palette", "std.palette: a command palette");
Help::add("std.palette", "Palette::add", "Palette::add(\"text\", \"Function\", arg, \"group\")", "Add a command. Function(arg) runs when it is chosen. The group is optional and shows at the right.");
Help::line("Palette::add(\"Say good game\", \"MyMod::say\", \"gg\", \"Chat\");");
Help::add("std.palette", "Palette::bind", "Palette::bind(\"key\")", "The key that opens and closes the palette.");
Help::line("Palette::bind(\"p\");");
Help::add("std.palette", "Palette::clear", "Palette::clear()", "Forget every command.");
Help::line("Palette::clear();");
