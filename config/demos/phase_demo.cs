// phase_demo.cs  -  match phases and an event alias, without a server.
//
//   exec("demos\\phase_demo.cs");
//   PhaseDemo::run();
//
// No server needed: it fires the game's events by hand, walking through a whole match.
// A phase is where the game is right now: offline, loading, warmup, playing or ended.

import("std.phase");

Class::create("PhaseDemo");

function PhaseDemo::init(%this)
{
    Obj::Event(%this, "onPhase");
    Obj::Event(%this, "onMissionEnd");      // an alias of onMissionChange
}

function PhaseDemo::onPhase(%this, %phase, %old)
{
    echo("phase: " @ %old @ " -> " @ %phase);
}

function PhaseDemo::onMissionEnd(%this, %next)
{
    echo("mission ending, next is " @ %next);
}

function PhaseDemo::run()
{
    Obj::named("PhaseDemoApp", "PhaseDemo");

    GameEvents::fireDisconnect();
    // phase: unknown -> offline      (the first time; later runs start from "offline" and print nothing)
    GameEvents::fireConnect();
    // phase: offline -> loading
    GameEvents::fireMapLoaded(7, "Raindance", "CTF");
    // phase: loading -> warmup
    echo(Phase::is("warmup"));          // 1
    GameEvents::fireMatchStart();
    // phase: warmup -> playing
    echo(Phase::now());                 // playing
    echo(Phase::since() >= 0);          // 1   (seconds in this phase, from getSimTime)
    GameEvents::fireMissionChange("Iceland");
    // mission ending, next is Iceland
    // phase: playing -> ended
    GameEvents::fireDisconnect();
    // phase: ended -> offline
}
