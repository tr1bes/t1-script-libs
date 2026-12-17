// event_demo.cs  -  try Obj::Event, hooking game events on an instance.
//
//   exec("event_demo.cs");
//   EventDemo::run();
//
// The events are fired by hand, so no server is needed. Expected output is in
// the comments.

exec("libs\\lib.cs");
import("std.class");
import("std.events");

Class::create("EventDemo");

function EventDemo::init(%this)
{
    Obj::Event(%this, "onConnect");                            // calls EventDemo::onConnect
    Obj::Event(%this, "onMatchStart", "EventDemo::started");   // calls the function you name
    Obj::Event(%this, "onMatchStart", "EventDemo::logger");    // a second handler, same event
    Obj::Event(%this, "onClientKilled", "EventDemo::killed");
}

function EventDemo::onConnect(%this)
{
    echo("connected");
}

function EventDemo::started(%this)
{
    echo("match started");
}

function EventDemo::logger(%this)
{
    echo("logger saw the match start");
}

function EventDemo::killed(%this, %killer, %victim, %type)
{
    echo("kill " @ %killer @ " " @ %victim @ " " @ %type);
}

// A class that uses the mixin AND asks for the same event: called once, not twice.
Class::create("EventDemoBoth");
Class::use("EventDemoBoth", "GameEvents");

function EventDemoBoth::init(%this)
{
    Obj::Event(%this, "onConnect");
}

function EventDemoBoth::onConnect(%this)
{
    echo("both connected");
}

function EventDemo::run()
{
    %e = Obj::new("EventDemo");

    echo("--- 1: handlers ---");
    GameEvents::fireConnect();                    // connected
    GameEvents::fireMatchStart();                 // match started
                                                 // logger saw the match start
    GameEvents::fireClientKilled(7, 9, "Disc");  // kill 7 9 Disc

    echo("--- 2: same handler twice is added once ---");
    Obj::Event(%e, "onMatchStart", "EventDemo::started");
    GameEvents::fireMatchStart();                 // match started
                                                 // logger saw the match start

    echo("--- 3: remove one handler ---");
    Obj::EventOff(%e, "onMatchStart", "EventDemo::logger");
    GameEvents::fireMatchStart();                 // match started

    echo("--- 4: mixin and Obj::Event together ---");
    %b = Obj::new("EventDemoBoth");
    GameEvents::fireConnect();                    // connected
                                                 // both connected   (once)

    echo("--- 5: destroy removes the handlers ---");
    Obj::destroy(%e);
    GameEvents::fireConnect();                    // both connected
    Obj::destroy(%b);
    GameEvents::fireConnect();                    // (nothing)
    echo("done");
}
