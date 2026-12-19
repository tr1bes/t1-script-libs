// stats_demo.cs  -  try the stats library without a server.
//
//   exec("demos\\stats_demo.cs");
//   StatsDemo::run();
//
// It pretends three players (ids 1, 2 and 3) play a short round by firing the
// game's events by hand. Expected output is in the comments.

import("std.stats");

function StatsDemo::name(%cl)
{
    if (%cl == 1) { return "Ana"; }
    if (%cl == 2) { return "Zed"; }
    return "Bob";
}

function StatsDemo::run()
{
    $PlayerStats::NameFn = "StatsDemo::name";        // so ids 1, 2, 3 become names
    PlayerStats::reset();

    // Ana kills Zed, Ana kills Bob, Zed kills Ana
    GameEvents::fireClientKilled(1, 2, "Disc");   GameEvents::fireClientDied(2);
    GameEvents::fireClientKilled(1, 3, "Chain");  GameEvents::fireClientDied(3);
    GameEvents::fireClientKilled(2, 1, "Disc");   GameEvents::fireClientDied(1);
    // Bob suicides, then Ana team kills Bob
    GameEvents::fireClientSuicided(3);            GameEvents::fireClientDied(3);
    GameEvents::fireClientTeamKilled(1, 3);       GameEvents::fireClientDied(3);
    // Ana grabs and caps, an automatic return (nobody), Zed returns a flag
    GameEvents::fireFlagGrab(1, 1);
    GameEvents::fireFlagCap(1, 1);
    GameEvents::fireFlagReturn(0, 0);
    GameEvents::fireFlagReturn(0, 2);

    echo("--- 1: reading numbers ---");
    echo(PlayerStats::get("Ana", "kills"));          // 2
    echo(PlayerStats::get("ana", "kills"));          // 2   (ignores letter case)
    echo(PlayerStats::get("Zed", "kills"));          // 1
    echo(PlayerStats::get("Bob", "deaths"));         // 3   (a kill, a suicide and a team kill)
    echo(PlayerStats::get("Bob", "suicides"));       // 1
    echo(PlayerStats::get("Ana", "teamkills"));      // 1
    echo(PlayerStats::get("Ana", "caps"));           // 1
    echo(PlayerStats::get("Zed", "returns"));        // 1   (the automatic return counted for nobody)
    echo(PlayerStats::get("Nobody", "kills"));       // 0
    echo(PlayerStats::players());                    // 3

    echo("--- 2: a ranked list ---");
    PlayerStats::sort("kills");
    for (%i = 0; %i < PlayerStats::players(); %i++) {
        echo((%i + 1) @ ". " @ PlayerStats::nameAt(%i) @ "  " @ PlayerStats::valueAt("kills", %i));
    }
    // 1. Ana  2
    // 2. Zed  1
    // 3. Bob  0

    echo("--- 3: your own stat ---");
    PlayerStats::add("Zed", "headshots");
    PlayerStats::add("Zed", "headshots", 4);
    echo(PlayerStats::get("Zed", "headshots"));      // 5

    echo("--- 4: the whole table ---");
    PlayerStats::dump();
    // Stats (3 players)
    //   Ana: kills=2 deaths=1 teamkills=1 suicides=0 grabs=1 caps=1 returns=0 assists=0 pickups=0 carrierkills=0 score=0 headshots=0
    //   Zed: kills=1 deaths=1 teamkills=0 suicides=0 grabs=0 caps=0 returns=1 assists=0 pickups=0 carrierkills=0 score=0 headshots=5
    //   Bob: kills=0 deaths=3 teamkills=0 suicides=1 grabs=0 caps=0 returns=0 assists=0 pickups=0 carrierkills=0 score=0 headshots=0
    // (players keep the order they were first seen, unless you sorted)

    echo("--- 5: reset ---");
    PlayerStats::reset();
    echo(PlayerStats::players());                    // 0
    echo(PlayerStats::get("Ana", "kills"));          // 0
    $PlayerStats::NameFn = "";                       // back to real player names
}
