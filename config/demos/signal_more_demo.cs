// signal_more_demo.cs  -  signals that std.stats sends, and a mistake to avoid.
// Start with signal_demo.cs.
//
//   exec("demos\\signal_more_demo.cs");
//   SignalMoreDemo::run();
//
// Expected output is in the comments.

import("std.class");
import("std.signal");
import("std.stats");

Class::create("SigC");
Class::create("SigD");

function SigC::init(%this)
{
    Obj::Event(%this, "onStatChanged");                 // a signal from std.stats
    Obj::Event(%this, "onStatsReset");
}

function SigC::onStatChanged(%this, %name, %stat)
{
    echo("C: " @ %name @ " " @ %stat @ " changed");
}

function SigC::onStatsReset(%this)
{
    echo("C: stats were reset");
}

function SignalMoreDemo::run()
{
    echo("--- 1: signals from std.stats ---");
    PlayerStats::reset();
    %c = Obj::new("SigC");
    PlayerStats::add("Ana", "kills");
    PlayerStats::add("Ana", "deaths", 2);
    // C: Ana kills changed
    // C: Ana deaths changed
    PlayerStats::reset();
    // C: stats were reset
    Obj::destroy(%c);

    echo("--- 2: an event nobody defined ---");
    %d = Obj::new("SigD");
    Obj::Event(%d, "onNeverDefined");
    // Obj::Event: unknown event 'onNeverDefined' (import std.events, or Signal::define it first)
    Obj::destroy(%d);
    echo("done");
}
