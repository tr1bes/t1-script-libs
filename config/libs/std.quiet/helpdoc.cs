// helpdoc.cs  -  the function descriptions std.help shows for std.quiet.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.quiet", "std.quiet: keep a server's sound from playing");
Help::add("std.quiet", "Quiet::always", "Quiet::always(\"buysell\")", "Never play a server sound whose name contains that word. Any part of the name works, in any letter case, with no spaces. It stays on until Quiet::off.");
Help::line("Quiet::always(\"buysell\");");
Help::add("std.quiet", "Quiet::next", "Quiet::next(\"buysell\")", "Drop only the next matching sound, so you can call it right before you play your own, as MACkillPop does. A word that no sound ever matches stays until one does.");
Help::line("Quiet::next(\"buysell\");");
Help::line("localSound(\"crash\");");
Help::add("std.quiet", "Quiet::off", "Quiet::off(\"buysell\")", "Let that sound play again. It removes the word from both always and next.");
Help::line("Quiet::off(\"buysell\");");
Help::add("std.quiet", "Quiet::watch", "Quiet::watch(1)", "Echo every sound tag the server sends, with what is muted at that moment, to find the name you need. Quiet::watch(0) turns it off.");
Help::line("Quiet::watch(1);");
Help::add("std.quiet", "Quiet::list", "Quiet::list()", "Print what is muted now: the always words and the next words.");
Help::line("Quiet::list();    // quiet: always [buysell] next []");
