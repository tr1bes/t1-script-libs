// helpdoc.cs  -  the function descriptions std.help shows for std.cmd.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.cmd", "std.cmd: chat commands");
Help::add("std.cmd", "Cmd::add", "Cmd::add(\"!kit\", \"MyMod::kit\", \"use a repair kit\")", "Register a command. The word includes its ! or /, so you choose the style. Case does not matter. Your function gets (args, channel): everything after the command word, and the chat channel (0 is normal chat). Registering the same word again replaces it, so reloading is safe.");
Help::line("function MyMod::kit(%args, %channel)");
Help::line("{");
Help::line("    echo(\"kit command, args: \" @ %args);");
Help::line("}");
Help::line("Cmd::add(\"!kit\", \"MyMod::kit\", \"use a repair kit\");");
Help::add("std.cmd", "Cmd::remove", "Cmd::remove(\"!kit\")", "Remove a command.");
