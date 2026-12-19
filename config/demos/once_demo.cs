// once_demo.cs  -  run something only one time.
//
//   exec("demos\\once_demo.cs");
//   OnceDemo::run();

import("std.once");

function OnceDemo::say(%text)
{
    echo("said: " @ %text);
}

function OnceDemo::run()
{
    echo(Once::map("welcome", "OnceDemo::say", "hello"));   // said: hello   then 1
    echo(Once::map("welcome", "OnceDemo::say", "hello"));   // 0   (already ran)
    echo(Once::done("map", "welcome"));                     // 1
    echo(Once::match("welcome", "OnceDemo::say", "again")); // said: again   then 1  (other scope)

    GameEvents::fireMissionChange("NextMap");               // leaving the map: map and match start fresh
    echo(Once::done("map", "welcome"));                     // 0
    echo(Once::map("welcome", "OnceDemo::say", "hello"));   // said: hello   then 1

    GameEvents::fireMatchStart();                           // only the match scope starts fresh
    echo(Once::done("map", "welcome"));                     // 1
    echo(Once::done("match", "welcome"));                   // 0

    Once::forget("map", "welcome");
    echo(Once::done("map", "welcome"));                     // 0
    echo(Once::session("tip", "OnceDemo::say", "a tip"));   // said: a tip   then 1
    echo(Once::session("tip", "OnceDemo::say", "a tip"));   // 0
}
