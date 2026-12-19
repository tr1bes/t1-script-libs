// watch_demo.cs  -  try watching a variable. Takes about five seconds.
//
//   exec("demos\\watch_demo.cs");
//   WatchDemo::run();
//
// Expected output is in the comments.

import("std.watch");

function WatchDemo::changed(%name, %old, %new)
{
    echo("changed: " @ %name @ "  " @ %old @ " -> " @ %new);
}

function WatchDemo::run()
{
    $WatchDemo::Mode = "idle";
    Watch::var("$WatchDemo::Mode", "WatchDemo::changed", 0.5);
    Watch::var("$WatchDemo::Mode", "WatchDemo::changed", 0.5);   // same watch again: ignored
    echo(Watch::count());                                        // 1
    Watch::list();
    // Watching 1 variable(s):
    //   $WatchDemo::Mode -> WatchDemo::changed  (now: idle)

    Schedule::Add("$WatchDemo::Mode = \"playing\";", 1);
    Schedule::Add("$WatchDemo::Mode = \"ended\";", 2);
    Schedule::Add("WatchDemo::stopIt();", 3.5);
    Schedule::Add("$WatchDemo::Mode = \"nobody is watching\";", 4);
    Schedule::Add("WatchDemo::done();", 5);
    // after about 1.5 seconds:  changed: $WatchDemo::Mode  idle -> playing
    // after about 2.5 seconds:  changed: $WatchDemo::Mode  playing -> ended
}

function WatchDemo::stopIt()
{
    Watch::stop("$WatchDemo::Mode");
    echo(Watch::count());                                        // 0
}

function WatchDemo::done()
{
    // the change at 4 seconds happened after Watch::stop, so there is no message for it
    echo("done");
}
