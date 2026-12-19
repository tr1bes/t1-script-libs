// event_more_demo.cs  -  the GameEvents mixin. Start with event_demo.cs.
//
//   exec("demos\\event_more_demo.cs");
//   EventMoreDemo::run();
//
// A mixin is a set of ready-made functions you add to a class with Class::use. The
// GameEvents mixin is the older way to hear game events: a class that uses it hears
// onConnect, onMatchStart and so on just by having a function with that name. Obj::Event
// does the same job and can also pick a handler name, so it is the one to use in new code.
// The events are fired by hand, so no server is needed.

import("std.class");
import("std.events");

Class::create("EventBoth");
Class::use("EventBoth", "GameEvents");

function EventBoth::init(%this)
{
    Obj::Event(%this, "onConnect");        // also asked for with Obj::Event
}

function EventBoth::onConnect(%this)
{
    echo("both connected");
}

function EventMoreDemo::run()
{
    %b = Obj::new("EventBoth");
    GameEvents::fireConnect();             // both connected   (once, not twice)
    Obj::destroy(%b);
    GameEvents::fireConnect();             // (nothing)
    echo("done");
}
