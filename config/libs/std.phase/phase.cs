// phase.cs  -  what stage the match is in.
//
//   import("std.phase");
//
//   Phase::now();            "playing"
//   Phase::is("warmup");     1 or 0
//
//   Obj::Event(%this, "onPhase");            // call MyClass::onPhase(%this, %phase, %old)
//
// The phases, and what moves you between them:
//   unknown   nothing seen yet (you loaded this while already in a game)
//   offline   not on a server               onDisconnect, onExit
//   loading   connected, loading            onConnect, onConnectionAccepted
//   warmup    mission loaded, not started   onMapLoaded
//   playing   the match is on               onMatchStart
//   ended     the mission is ending         onMissionChange (you may know it as onMissionEnd)
//
//   Phase::since();          seconds spent in this phase (from getSimTime)
//
// So a HUD can show itself while "playing" and hide itself otherwise, instead of
// each mod guessing from raw events. If you join a match that is already running
// and the game never sends a match-start, the phase stays "warmup" until the next
// mission. Phase::set("name") lets you correct it yourself.

Class::create("PhaseTracker");

function PhaseTracker::init(%this)
{
    Obj::Event(%this, "onConnectionAccepted");
    Obj::Event(%this, "onConnect");
    Obj::Event(%this, "onMapLoaded");
    Obj::Event(%this, "onMatchStart");
    Obj::Event(%this, "onMissionChange");
    Obj::Event(%this, "onDisconnect");
    Obj::Event(%this, "onExit");
}

function PhaseTracker::onConnectionAccepted(%this) { Phase::set("loading"); }
function PhaseTracker::onConnect(%this)            { Phase::set("loading"); }
function PhaseTracker::onMapLoaded(%this)          { Phase::set("warmup"); }
function PhaseTracker::onMatchStart(%this)         { Phase::set("playing"); }
function PhaseTracker::onMissionChange(%this)      { Phase::set("ended"); }
function PhaseTracker::onDisconnect(%this)         { Phase::set("offline"); }
function PhaseTracker::onExit(%this)               { Phase::set("offline"); }

function Phase::now()
{
    if (String::len($Phase::Now) == 0) {
        return "unknown";
    }
    return $Phase::Now;
}

function Phase::is(%phase)
{
    if (Str::eq(Phase::now(), %phase)) {
        return 1;
    }
    return 0;
}

// seconds spent in the current phase (0 before the first change). It uses
// getSimTime, which your scripts use as a time in seconds.
function Phase::since()
{
    if (String::len($Phase::At) == 0) {
        return 0;
    }
    return getSimTime() - $Phase::At;
}

// change the phase and tell everyone who listens (nothing happens if it is the same)
function Phase::set(%phase)
{
    if (Str::eq(Phase::now(), %phase)) {
        return;
    }
    %old = Phase::now();
    $Phase::Now = %phase;
    $Phase::At = getSimTime();
    Signal::emit("onPhase", %phase, %old);
}

Signal::define("onPhase");
Obj::named("PhaseApp", "PhaseTracker");
