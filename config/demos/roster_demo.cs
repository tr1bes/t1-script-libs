// roster_demo.cs  -  who is on the server, without a server.
//
//   exec("demos\\roster_demo.cs");
//   RosterDemo::run();
//
// It pretends three players join, one changes team and one leaves, by firing the
// game's events by hand. It puts the real roster back at the end.

import("std.roster");

Class::create("RosterDemo");

function RosterDemo::init(%this)
{
    Obj::Event(%this, "onRosterChanged");
}

function RosterDemo::onRosterChanged(%this, %name, %what, %team)
{
    echo("changed: " @ %name @ " " @ %what @ " " @ %team);
}

function RosterDemo::name(%cl)
{
    if (%cl == 1) { return "Ana"; }
    if (%cl == 2) { return "Zed"; }
    return "Bob";
}

function RosterDemo::team(%cl)
{
    if (%cl == 1) { return 0; }
    return 1;
}

function RosterDemo::run()
{
    Obj::named("RosterDemoApp", "RosterDemo");
    $Roster::NameFn = "RosterDemo::name";
    $Roster::TeamFn = "RosterDemo::team";
    Roster::clear();

    GameEvents::fireClientJoin(1);       // changed: Ana join 0
    GameEvents::fireClientJoin(2);       // changed: Zed join 1
    GameEvents::fireClientJoin(3);       // changed: Bob join 1
    echo(Roster::count());               // 3
    echo(Roster::team("zed"));           // 1   (letter case ignored)
    echo(Roster::has("Cat"));            // 0
    echo(Roster::name(2));               // Zed
    echo(Roster::teamOfClient(2));       // 1
    echo(Roster::clientOf("ana"));       // 1
    echo(Roster::hasClient(9));          // 0

    %t1 = Roster::onTeam(1);
    echo(List::size(%t1));               // 2
    echo(List::join(%t1, ", "));         // Zed, Bob
    List::destroy(%t1);

    GameEvents::fireClientChangeTeam(2, 0);   // changed: Zed team 0
    echo(Roster::team("Zed"));           // 0

    GameEvents::fireClientDrop(3);       // changed: Bob drop
    echo(Roster::count());               // 2
    echo(Roster::has("Bob"));            // 0
    Roster::dump();
    // Roster (2 players):
    //   Ana  team 0
    //   Zed  team 0

    // back to the real game
    $Roster::NameFn = "";
    $Roster::TeamFn = "";
    Roster::refresh();                   // changed:  refresh
}
