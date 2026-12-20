// helpdoc.cs  -  the function descriptions std.help shows for std.break.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.break", "std.break: take a break?");
Help::add("std.break", "Break::every", "Break::every(120)", "Ask after this many minutes, and again every this many minutes. Calling it again starts the time over.");
Help::line("Break::every(120);");
Help::add("std.break", "Break::ask", "Break::ask()", "Show the box right now.");
Help::line("Break::ask();");
Help::add("std.break", "Break::stop", "Break::stop()", "Stop asking. A box that is already open stays until you click it.");
Help::line("Break::stop();");
Help::add("std.break", "Break::observe", "Break::observe()", "What Yes does: the three steps of the game's own Options, Change Teams, Observer menu. You can call it from your own button. If the server will not let you change team (tournament mode in a running match), nothing happens.");
Help::line("Break::observe();");
