// signal_demo.cs  -  try your own events. No server needed.
//
//   exec("demos\\signal_demo.cs");
//   SignalDemo::run();
//
// A signal is an event you make up yourself: define it, let objects listen with
// Obj::Event, then emit it with the values you want to pass along.
// Expected output is in the comments. More (signals from std.stats, a signal nobody
// defined): signal_more_demo.cs

import("std.class");
import("std.signal");

Class::create("SigA");
Class::create("SigB");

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
    Obj::destroy(%a);
    echo("done");
}
