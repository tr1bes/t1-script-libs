// signal.cs  -  your own events.
//
// A mod announces something, and any other mod hooks it with Obj::Event, the
// same way it hooks a game event.
//
//   import("std.signal");
//
//   Signal::define("onScoreChanged");             // once, in the mod that owns it
//   Signal::emit("onScoreChanged", "Ana", 7);     // tell everyone listening
//
//   function Board::init(%this)
//   {
//       Obj::Event(%this, "onScoreChanged");      // runs Board::onScoreChanged
//   }
//   function Board::onScoreChanged(%this, %name, %score) { ... }
//
// Names start with "on" by habit (onScoreChanged), but any single word works.
// Define a signal before anything hooks it. Handlers run in the order they were
// added and get up to five arguments. As with game events, do not add or remove
// handlers, or destroy objects, from inside a handler.

// Signals have nothing to hook in the game; this only exists so Obj::Event
// has something to call.
function Signal::wire()
{
}

// Say that a signal exists. Safe to call again.
function Signal::define(%event)
{
    EventHub::provide("Signal", "Signal::wire", %event);
}

// Run every handler for the signal, in order. Nothing happens if nobody listens.
function Signal::emit(%event, %a0, %a1, %a2, %a3, %a4)
{
    Obj::dispatch(%event, %a0, %a1, %a2, %a3, %a4);
}
