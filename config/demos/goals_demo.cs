// goals_demo.cs  -  get told when a stat reaches a number.
//
//   exec("demos\\goals_demo.cs");
//   GoalsDemo::run();
//
// No server needed: it fires the game's events by hand, as if kills were happening.

import("std.goals");

function GoalsDemo::name(%cl)
{
    if (%cl == 1) { return "Ana"; }
    return "Zed";
}

function GoalsDemo::onGoal(%goal, %name, %value)
{
    echo("GOAL " @ %goal @ ": " @ %name @ " reached " @ %value);
}

function GoalsDemo::run()
{
    $PlayerStats::NameFn = "GoalsDemo::name";
    PlayerStats::reset();
    Goal::clear();

    Goal::add("fragger", "kills", 3, "GoalsDemo::onGoal");
    Goal::list();

    for (%i = 0; %i < 5; %i++) {
        GameEvents::fireClientKilled(1, 2, "Disc");
    }
    // GOAL fragger: Ana reached 3        (printed once, not again at 4 and 5)

    PlayerStats::reset();                        // a new match: it can fire again
    for (%i = 0; %i < 3; %i++) {
        GameEvents::fireClientKilled(1, 2, "Disc");
    }
    // GOAL fragger: Ana reached 3

    echo(Goal::remove("fragger"));         // 1
    echo(Goal::count());                   // 0
}
