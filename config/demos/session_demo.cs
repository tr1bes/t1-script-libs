// session_demo.cs  -  totals across matches, without a server.
//
//   exec("demos\\session_demo.cs");
//   SessionDemo::run();

import("std.session");

function SessionDemo::name(%cl)
{
    if (%cl == 1) { return "Ana"; }
    return "Zed";
}

function SessionDemo::run()
{
    $PlayerStats::NameFn = "SessionDemo::name";
    PlayerStats::reset();
    Session::reset();

    // match 1 on Raindance: Ana kills Zed twice
    GameEvents::fireMapLoaded(7, "Raindance", "CTF");
    GameEvents::fireClientKilled(1, 2, "Disc");   GameEvents::fireClientDied(2);
    GameEvents::fireClientKilled(1, 2, "Disc");   GameEvents::fireClientDied(2);
    echo(Session::get("Ana", "kills"));            // 2  (the match in progress counts)

    // the next mission: stats start again, the session keeps the totals
    GameEvents::fireMissionChange("Iceland");
    echo(PlayerStats::get("Ana", "kills"));              // 0
    echo(Session::get("Ana", "kills"));            // 2
    echo(Session::matches());                      // 1

    // match 2 on Iceland: Zed kills Ana once, Ana kills Zed once
    GameEvents::fireMapLoaded(7, "Iceland", "CTF");
    GameEvents::fireClientKilled(2, 1, "Disc");   GameEvents::fireClientDied(1);
    GameEvents::fireClientKilled(1, 2, "Disc");   GameEvents::fireClientDied(2);

    echo(Session::get("Ana", "kills"));            // 3
    echo(Session::getOn("Raindance", "Ana", "kills"));   // 2
    echo(Session::getOn("Iceland", "Ana", "kills"));     // 1

    Session::sort("kills");
    echo(Session::nameAt(0) @ " " @ Session::valueAt("kills", 0));   // Ana 3
    Session::dump();
}
