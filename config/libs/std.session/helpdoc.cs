// helpdoc.cs  -  the function descriptions std.help shows for std.session.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.session", "std.session: totals across matches");
Help::add("std.session", "Session::get", "Session::get(\"name\", \"stat\")", "The total for a player and a stat over every match so far.");
Help::line("echo(Session::get(\"Ana\", \"kills\"));    // 41");
Help::add("std.session", "Session::getOn", "Session::getOn(\"map\", \"name\", \"stat\")", "The same, but only on one map.");
Help::line("echo(Session::getOn(\"Raindance\", \"Ana\", \"kills\"));");
Help::add("std.session", "Session::matches", "Session::matches()", "How many finished matches are counted.");
Help::line("echo(Session::matches());");
Help::add("std.session", "Session::players", "Session::players()", "How many players have been seen.");
Help::line("echo(Session::players());");
Help::add("std.session", "Session::sort", "Session::sort(\"stat\")", "Put the players in order of one stat, highest first. Then read them by position.");
Help::line("Session::sort(\"kills\");");
Help::add("std.session", "Session::nameAt", "Session::nameAt(position)", "The player at a position in the sorted order.");
Help::line("echo(Session::nameAt(0));");
Help::add("std.session", "Session::valueAt", "Session::valueAt(\"stat\", position)", "The total for the player at that position.");
Help::line("echo(Session::valueAt(\"kills\", 0));");
Help::add("std.session", "Session::reset", "Session::reset()", "Forget every total and start the session again.");
Help::line("Session::reset();");
Help::add("std.session", "Session::dump", "Session::dump()", "Print the totals to the console.");
Help::line("Session::dump();");
