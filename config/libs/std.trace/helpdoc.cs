// helpdoc.cs  -  the function descriptions std.help shows for std.trace.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.trace", "std.trace: watch a function being called");
Help::add("std.trace", "Trace::on", "Trace::on(\"Target::function\", \"name stat\")", "Start tracing a function. The second part lists its parameter names and can be left out for a function with none. Every call prints trace: -> PlayerStats::get(Zed, kills) and then trace: <- PlayerStats::get(Zed, kills) = 5. Gives 1, or 0 if it could not be set up.");
Help::line("Trace::on(\"PlayerStats::get\", \"name stat\");");
Help::add("std.trace", "Trace::off", "Trace::off(\"Target::function\")", "Stop tracing one function.");
Help::line("Trace::off(\"PlayerStats::get\");");
Help::add("std.trace", "Trace::offAll", "Trace::offAll()", "Stop tracing everything.");
Help::line("Trace::offAll();");
Help::add("std.trace", "Trace::count", "Trace::count(\"Target::function\")", "How many times the function has been called while it was traced.");
Help::line("echo(Trace::count(\"PlayerStats::get\"));");
Help::add("std.trace", "Trace::list", "Trace::list()", "Print what is being traced, with the call counts.");
Help::line("Trace::list();");
