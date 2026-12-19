// helpdoc.cs  -  the function descriptions std.help shows for std.signal.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.signal", "std.signal: your own events");
Help::add("std.signal", "Signal::define", "Signal::define(\"onScoreChanged\")", "Say that a signal exists. Do this once, in the mod that owns it, before anything listens. Safe to call again.");
Help::line("Signal::define(\"onScoreChanged\");");
Help::add("std.signal", "Signal::emit", "Signal::emit(\"onScoreChanged\", arg1, arg2, ...)", "Tell everyone who is listening, in the order they signed up. Up to five arguments. Nothing happens if nobody listens.");
Help::line("Signal::emit(\"onScoreChanged\", \"Ana\", 7);");
