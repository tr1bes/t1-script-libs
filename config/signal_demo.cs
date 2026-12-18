// signal_demo.cs  -  try your own events. No server needed.
//
//   exec("signal_demo.cs");
//   SignalDemo::run();
//
// Expected output is in the comments.

import("std.signal");
import("std.stats");

Class::create("SigA");
Class::create("SigB");
Class::create("SigC");

function SigA::init(%this)
{
    Obj::Event(%this, "onScoreChanged");                // calls SigA::onScoreChanged
}

function SigA::onScoreChanged(%this, %name, %score)
{
    echo("A: " @ %name @ " now has " @ %score);
}

function SigB::init(%this)
{
    Obj::Event(%this, "onScoreChanged", "SigB::show");  // calls a function you name
}

function SigB::show(%this, %name, %score)
{
    echo("B saw " @ %name @ " = " @ %score);
}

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

function SignalDemo::run()
{
    echo("--- 1: define, listen, emit ---");
    Signal::define("onScoreChanged");
    %a = Obj::new("SigA");
    %b = Obj::new("SigB");
    Signal::emit("onScoreChanged", "Ana", 7);
    // A: Ana now has 7
    // B saw Ana = 7

    echo("--- 2: stop listening ---");
    Obj::EventOff(%a, "onScoreChanged", "*");
    Signal::emit("onScoreChanged", "Zed", 3);
    // B saw Zed = 3

    echo("--- 3: destroyed objects stop listening ---");
    Obj::destroy(%b);
    Signal::emit("onScoreChanged", "Bob", 1);
    // (nothing)

    echo("--- 4: signals from std.stats ---");
    PlayerStats::reset();
    %c = Obj::new("SigC");
    PlayerStats::add("Ana", "kills");
    PlayerStats::add("Ana", "deaths", 2);
    // C: Ana kills changed
    // C: Ana deaths changed
    PlayerStats::reset();
    // C: stats were reset
    Obj::destroy(%c);
    Obj::destroy(%a);

    echo("--- 5: an event nobody defined ---");
    %d = Obj::new("SigA");
    Obj::Event(%d, "onNeverDefined");
    // Obj::Event: unknown event 'onNeverDefined' (import std.events, or Signal::define it first)
    Obj::destroy(%d);
}
