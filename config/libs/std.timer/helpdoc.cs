// helpdoc.cs  -  the function descriptions std.help shows for std.timer.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.timer", "std.timer: delays and cooldowns");
Help::add("std.timer", "Timer::after", "Timer::after(%obj, \"method\", seconds, arg)", "Call the method once after a delay. arg is optional and is passed to the method. Returns a timer number. The shortest delay is 0.1 seconds.");
Help::line("function Warner::onWarn(%this, %msg)");
Help::line("{");
Help::line("    echo(\"Warning: \" @ %msg);");
Help::line("}");
Help::line("");
Help::line("Timer::after(%w, \"onWarn\", 5, \"five seconds passed\");");
Help::add("std.timer", "Timer::every", "Timer::every(%obj, \"method\", seconds, arg)", "Call the method again and again. Returns a timer number. The method may cancel its own timer.");
Help::line("%t = Timer::every(%w, \"onWarn\", 10, \"still here\");");
Help::add("std.timer", "Timer::cancel", "Timer::cancel(%timer)", "Stop one timer.");
Help::line("Timer::cancel(%t);");
Help::add("std.timer", "Timer::cancelAll", "Timer::cancelAll(%obj)", "Stop every timer belonging to an object.");
Help::line("Timer::cancelAll(%w);");
Help::add("std.timer", "Timer::isActive", "Timer::isActive(%timer)", "1 if the timer will still fire.");
Help::line("if (Timer::isActive(%t)) { echo(\"running\"); }");
Help::add("std.timer", "Cooldown::try", "Cooldown::try(%obj, \"name\", seconds)", "The easy one. If the cooldown is over, it starts it and gives 1. Otherwise it gives 0.");
Help::line("if (Cooldown::try(%w, \"greet\", 30)) {");
Help::line("    echo(\"hello\");        // at most once every 30 seconds");
Help::line("}");
Help::add("std.timer", "Cooldown::start", "Cooldown::start(%obj, \"name\", seconds)", "Begin a cooldown. Starting again restarts it.");
Help::line("Cooldown::start(%w, \"greet\", 30);");
Help::add("std.timer", "Cooldown::ready", "Cooldown::ready(%obj, \"name\")", "1 when the cooldown is over.");
Help::line("if (Cooldown::ready(%w, \"greet\")) { echo(\"ready\"); }");
Help::addLib("std.timer", "std.timer: running a plain function on a timer");
Help::add("std.timer", "Timer::run", "Timer::run(\"MyMod::tick\", 0.1)", "Call MyMod::tick() every 0.1 seconds, starting at load time, and keep going across map changes. A timer set before you first join a server is started again when you connect. An optional third argument is passed to the function.");
Help::line("Timer::run(\"MyMod::tick\", 0.1);");
Help::add("std.timer", "Timer::stop", "Timer::stop(\"MyMod::tick\")", "End a timer started with Timer::run.");
Help::line("Timer::stop(\"MyMod::tick\");");
