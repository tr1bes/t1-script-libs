// helpdoc.cs  -  the function descriptions std.help shows for std.scoreboard.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.scoreboard", "std.scoreboard: a ranked player panel");
Help::add("std.scoreboard", "Scoreboard::create", "Scoreboard::create(\"Key\", x, y, \"stat stat stat\")", "Make a scoreboard. The key must be unique (letters and digits only). The columns are any stats from std.stats, including your own, and it ranks by the first one. Running your script again gives back the same scoreboard.");
Help::line("$Board = Scoreboard::create(\"MyBoard\", 440, 8, \"kills deaths caps\");");
Help::add("std.scoreboard", "Scoreboard::sortBy", "Scoreboard::sortBy(%board, \"stat\")", "Rank by a different stat.");
Help::line("Scoreboard::sortBy($Board, \"deaths\");");
Help::add("std.scoreboard", "Scoreboard::show", "Scoreboard::show(%board)", "Show the panel.");
Help::line("Scoreboard::show($Board);");
Help::add("std.scoreboard", "Scoreboard::hide", "Scoreboard::hide(%board)", "Hide the panel.");
Help::line("Scoreboard::hide($Board);");
Help::add("std.scoreboard", "Scoreboard::redraw", "Scoreboard::redraw(%board)", "Draw it right now. You rarely need this, because it redraws itself when a number changes.");
Help::line("Scoreboard::redraw($Board);");
