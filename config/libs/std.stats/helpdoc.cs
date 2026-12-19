// helpdoc.cs  -  the function descriptions std.help shows for std.stats.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.stats", "std.stats: kills, deaths and flag counts");
Help::add("std.stats", "PlayerStats::get", "PlayerStats::get(\"name\", \"stat\")", "The number for a player and a stat, or 0 if there is none yet. Names ignore upper and lower case.");
Help::line("echo(PlayerStats::get(\"Ana\", \"kills\"));    // 7");
Help::add("std.stats", "PlayerStats::players", "PlayerStats::players()", "How many players have been seen.");
Help::line("echo(PlayerStats::players());");
Help::add("std.stats", "PlayerStats::sort", "PlayerStats::sort(\"stat\")", "Put the players in order of one stat, highest first. Then read them by position with nameAt and valueAt.");
Help::line("PlayerStats::sort(\"kills\");");
Help::add("std.stats", "PlayerStats::nameAt", "PlayerStats::nameAt(position)", "The name at a position in the sorted order, counted from 0.");
Help::line("echo(PlayerStats::nameAt(0));    // the top player");
Help::add("std.stats", "PlayerStats::valueAt", "PlayerStats::valueAt(\"stat\", position)", "The value of a stat for the player at that position.");
Help::line("PlayerStats::sort(\"kills\");");
Help::line("for (%i = 0; %i < PlayerStats::players(); %i++) {");
Help::line("    echo(PlayerStats::nameAt(%i) @ \": \" @ PlayerStats::valueAt(\"kills\", %i));");
Help::line("}");
Help::add("std.stats", "PlayerStats::add", "PlayerStats::add(\"name\", \"stat\", by)", "Count something yourself. by is optional and defaults to 1. A new stat name is created on the fly (one word, letters, digits and underscores).");
Help::line("PlayerStats::add(\"Zed\", \"headshots\");");
Help::line("PlayerStats::add(\"Zed\", \"headshots\", 4);    // 5 in total");
Help::add("std.stats", "PlayerStats::reset", "PlayerStats::reset()", "Forget every number and every player.");
Help::line("PlayerStats::reset();");
Help::add("std.stats", "PlayerStats::seed", "PlayerStats::seed()", "Add everyone on the server right now, with zeros, using Client::getFirst and Client::getNext. It runs for you when a match, mission or connection starts and when the library loads, so a player who has not done anything yet, or who was there before you joined, still shows up. Nothing happens if those functions are missing.");
Help::line("PlayerStats::seed();");
Help::add("std.stats", "PlayerStats::stats", "PlayerStats::stats()", "The names of all the stats, as one text with spaces.");
Help::line("echo(PlayerStats::stats());    // kills deaths teamkills ...");
Help::add("std.stats", "PlayerStats::dump", "PlayerStats::dump()", "Print the whole table to the console.");
Help::line("PlayerStats::dump();");
