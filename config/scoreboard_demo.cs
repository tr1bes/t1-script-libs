// scoreboard_demo.cs  -  try the scoreboard with made-up players.
//
//   exec("scoreboard_demo.cs");
//   ScoreboardDemo::run();        // draw it
//   ScoreboardDemo::more();       // change the numbers and watch it update
//   ScoreboardDemo::stop();       // remove it
//
// Needs your HUD manager script (the one with Hud::New) to be loaded. The panel
// appears straight away if the play screen is open, otherwise when it next opens.

import("std.scoreboard");

function ScoreboardDemo::run()
{
    PlayerStats::reset();
    $ScoreboardDemo::Board = Scoreboard::create("DemoBoard", 440, 8, "kills deaths caps");

    PlayerStats::add("Ana", "kills", 7);
    PlayerStats::add("Ana", "deaths", 2);
    PlayerStats::add("Ana", "caps", 1);
    PlayerStats::add("Zed", "kills", 5);
    PlayerStats::add("Zed", "deaths", 3);
    PlayerStats::add("[TR] Cat", "kills", 1);
    // After a moment the panel shows (best first):
    //   Name        K   D   C
    //   Ana         7   2   1
    //   Zed         5   3   0
    //   [TR] Cat    1   0   0
}

function ScoreboardDemo::more()
{
    PlayerStats::add("[TR] Cat", "kills", 10);       // Cat jumps to the top (11 kills)
    PlayerStats::add("Bob", "deaths", 4);            // a new player appears
    Scoreboard::sortBy($ScoreboardDemo::Board, "deaths");
    // now ranked by deaths: Bob 4, Zed 3, Ana 2, then Cat 0
}

function ScoreboardDemo::stop()
{
    Obj::destroy($ScoreboardDemo::Board);
    PlayerStats::reset();
}
