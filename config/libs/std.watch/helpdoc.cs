// helpdoc.cs  -  the function descriptions std.help shows for std.watch.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.watch", "std.watch: react when a variable changes");
Help::add("std.watch", "Watch::var", "Watch::var(\"$variable\", \"Function\", seconds)", "Start watching. Your function gets (name, oldValue, newValue). seconds is optional and defaults to 1. The name must start with $. Watching the same variable with the same function twice does nothing, so it is safe to run your script again.");
Help::line("function MyMod::changed(%name, %old, %new)");
Help::line("{");
Help::line("    echo(%name @ \" went from \" @ %old @ \" to \" @ %new);");
Help::line("}");
Help::line("");
Help::line("Watch::var(\"$MyMod::mode\", \"MyMod::changed\");");
Help::add("std.watch", "Watch::stop", "Watch::stop(\"$variable\")", "Stop watching one variable.");
Help::line("Watch::stop(\"$MyMod::mode\");");
Help::add("std.watch", "Watch::stopAll", "Watch::stopAll()", "Stop every watch.");
Help::line("Watch::stopAll();");
Help::add("std.watch", "Watch::count", "Watch::count()", "How many watches are running.");
Help::line("echo(Watch::count());");
Help::add("std.watch", "Watch::list", "Watch::list()", "Print every watch and the value it last saw.");
Help::line("Watch::list();");
