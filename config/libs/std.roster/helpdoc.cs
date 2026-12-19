// helpdoc.cs  -  the function descriptions std.help shows for std.roster.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.roster", "std.roster: who is on the server");
Help::add("std.roster", "Roster::count", "Roster::count()", "How many players are on the server.");
Help::line("echo(Roster::count());");
Help::add("std.roster", "Roster::has", "Roster::has(\"name\")", "1 if that player is here.");
Help::line("if (Roster::has(\"Zed\")) { echo(\"Zed is here\"); }");
Help::add("std.roster", "Roster::team", "Roster::team(\"name\")", "The player's team, or empty if they are not here.");
Help::line("echo(Roster::team(\"Zed\"));    // 1");
Help::add("std.roster", "Roster::nameAt", "Roster::nameAt(position)", "The name at a position, counted from 0. With teamAt this lets you loop without making a list.");
Help::line("for (%i = 0; %i < Roster::count(); %i++) {");
Help::line("    echo(Roster::nameAt(%i) @ \" is on team \" @ Roster::teamAt(%i));");
Help::line("}");
Help::add("std.roster", "Roster::teamAt", "Roster::teamAt(position)", "The team of the player at that position.");
Help::line("echo(Roster::teamAt(0));");
Help::add("std.roster", "Roster::onTeam", "Roster::onTeam(team)", "A new list of the names on one team.");
Help::line("%names = Roster::onTeam(1);");
Help::line("echo(List::join(%names, \", \"));");
Help::line("List::destroy(%names);");
Help::add("std.roster", "Roster::all", "Roster::all()", "A new list of every name.");
Help::line("%all = Roster::all();");
Help::line("List::destroy(%all);");
Help::add("std.roster", "Roster::refresh", "Roster::refresh()", "Read everyone from the game again. This happens for you, so you rarely need it.");
Help::line("Roster::refresh();");
Help::add("std.roster", "Roster::dump", "Roster::dump()", "Print the roster to the console.");
Help::line("Roster::dump();");
Help::add("std.roster", "Roster::name", "Roster::name(%cl)", "The player's name for a client id, or empty if that id is not on the server.");
Help::line("echo(Roster::name(2049));");
Help::add("std.roster", "Roster::hasClient", "Roster::hasClient(%cl)", "1 if that client id is on the server, 0 if not.");
Help::add("std.roster", "Roster::teamOfClient", "Roster::teamOfClient(%cl)", "The team of a client id, or empty if that id is not here.");
Help::add("std.roster", "Roster::clientOf", "Roster::clientOf(\"Zed\")", "The client id for a name, or -1 if that player is not here.");
Help::line("echo(Roster::clientOf(\"Zed\"));");
Help::add("std.roster", "Roster::ids", "Roster::ids()", "A map (see std.map) of client id to name, if you want to walk every player yourself.");
