// helpdoc.cs  -  the function descriptions std.help shows for std.toast.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.toast", "std.toast: short messages on screen");
Help::add("std.toast", "Toast::show", "Toast::show(\"text\", seconds, color)", "Show a message. seconds is optional and defaults to 4. color is optional and is a number as used by HudText::color.");
Help::line("Toast::show(\"Ana captured the flag\");");
Help::line("Toast::show(\"Warning!\", 5, 3);");
Help::add("std.toast", "Toast::clear", "Toast::clear()", "Remove every message, including the ones waiting.");
Help::line("Toast::clear();");
Help::add("std.toast", "Toast::count", "Toast::count()", "How many are showing right now, not counting ones waiting.");
Help::line("echo(Toast::count());");
