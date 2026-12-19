// match_demo.cs  -  server and map info, without a server.
//
//   exec("demos\\match_demo.cs");
//   MatchDemo::run();
//
// No server needed: it fires the game's events by hand, as if a server and map loaded.

import("std.match");

function MatchDemo::run()
{
    GameEvents::fireServerInfo(7, "1.40", "Demo Server", "base", "Welcome", "");
    GameEvents::fireMapLoaded(7, "Raindance", "CTF");

    echo(Match::server());     // Demo Server
    echo(Match::mod());        // base
    echo(Match::version());    // 1.40
    echo(Match::map());        // Raindance
    echo(Match::type());       // CTF

    // the clock is hooked the first time you ask for it
    echo("[" @ Match::clock() @ "]");      // []   (nothing yet)
    GameEvents::fireUpdateTime(4, 7);
    echo(Match::clock());                  // 4:07

    GameEvents::fireMissionChange("Iceland");
    echo("[" @ Match::map() @ "]");        // []

    GameEvents::fireDisconnect();
    echo("[" @ Match::server() @ "]");     // []
}
