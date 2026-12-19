// helpdoc.cs  -  the function descriptions std.help shows for std.match.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.match", "std.match: where you are");
Help::add("std.match", "Match::map", "Match::map()", "The mission name.");
Help::line("echo(Match::map());");
Help::add("std.match", "Match::type", "Match::type()", "The mission type, for example CTF.");
Help::line("echo(Match::type());");
Help::add("std.match", "Match::server", "Match::server()", "The server's host name.");
Help::line("echo(Match::server());");
Help::add("std.match", "Match::mod", "Match::mod()", "The server's mod.");
Help::line("echo(Match::mod());");
Help::add("std.match", "Match::version", "Match::version()", "The server's version.");
Help::line("echo(Match::version());");
Help::add("std.match", "Match::info", "Match::info()", "The server's info text.");
Help::line("echo(Match::info());");
Help::add("std.match", "Match::clock", "Match::clock()", "The game clock as mm:ss, or empty until the first second has ticked. The once-a-second time event is hooked the first time you call this, and not before. The game's clock may count up or down; it is shown as the game reports it.");
Help::line("echo(Match::clock());    // 4:07");
Help::add("std.match", "Match::carrier", "Match::carrier(%flagTeam)", "The name of the player carrying that team's flag right now, or empty. The number is the team whose flag it is, so Match::carrier(Team::Friendly()) is the enemy who has your flag.");
Help::line("echo(Match::carrier(Team::Friendly()));");
Help::add("std.match", "Match::lastCarrier", "Match::lastCarrier(%flagTeam)", "The same, but a dropped flag still names who dropped it, until the flag is returned, captured or taken again. Use it when a kill and the drop can arrive in either order, for example to check whether the player you just killed was the carrier. Both are cleared when the mission changes and when you leave the server.");
Help::line("echo(Match::lastCarrier(Team::Friendly()));");
