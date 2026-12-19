// helpdoc.cs  -  the function descriptions std.help shows for std.phase.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.phase", "std.phase: what stage the match is in");
Help::add("std.phase", "Phase::now", "Phase::now()", "The current phase.");
Help::line("echo(Phase::now());    // playing");
Help::add("std.phase", "Phase::is", "Phase::is(\"phase\")", "1 if you are in that phase.");
Help::line("if (Phase::is(\"playing\")) { HudBox::show($Box); }");
Help::add("std.phase", "Phase::since", "Phase::since()", "Seconds spent in the current phase, from getSimTime. It is 0 before the first change.");
Help::line("echo(Phase::since());");
Help::add("std.phase", "Phase::set", "Phase::set(\"phase\")", "Change the phase yourself, for example to correct it. Listeners are told, unless it is already that phase.");
Help::line("Phase::set(\"playing\");");
