// lifecycle.cs  -  mixin that calls event methods on every instance of a
// class that uses it. Load after std.class.
//
//   Class::use("MyClass", "Lifecycle");
//
//   method               arguments after %this        when it runs
//   -------------------  ---------------------------  ---------------------------------
//   onConnectionAccepted (none)                       the server accepted you (data still loading)
//   onConnect            (none)                       data finished loading (eventConnected)
//   onMatchStart         (none)                       the match started
//   onMissionChange      %nextMission                 the mission is changing or ending
//   onServerInfo         %version %hostname %mod      server info arrived
//                        %info %favKey
//   onMapLoaded          %missionName %missionType    mission info arrived
//   onPlayGui            (none)                       the play screen was loaded
//   onConnectionRejected %message                     the server rejected you
//   onConnectionLost     %message                     the connection dropped
//   onConnectionTimeout  (none)                       the connection timed out
//   onDisconnect         (none)                       you left the server for ANY reason
//   onExit               (none)                       the game is exiting
//
// onDisconnect (eventLeaveServer) fires for a connection error, a lost or timed
// out connection, a normal disconnect and the end of a demo playback. It does
// NOT fire when the mission changes: use onMissionChange for that.
//
// The game's own event scripts always pass an empty first argument to
// eventServerInfo and eventMissionInfo (the server), so those two methods start
// at the version and the mission name.
//
// All of these event names appear in the game's own event scripts.

Mixin::create("Lifecycle");

// Event names this mixin provides, so Obj::Event(%this, "onConnect") works too.
EventHub::provide("Lifecycle", "Lifecycle::wire",
    "onConnectionAccepted onConnect onMatchStart onMissionChange onServerInfo onMapLoaded onPlayGui onConnectionRejected onConnectionLost onConnectionTimeout onDisconnect onExit");

// Tell every instance that uses the mixin, and every Obj::Event handler.
function Lifecycle::fire(%event, %a0, %a1, %a2, %a3, %a4)
{
    Mixin::broadcast("Lifecycle", %event, %a0, %a1, %a2, %a3, %a4);
    Obj::dispatch(%event, %a0, %a1, %a2, %a3, %a4);
}

// runs once when any class does Class::use(..., "Lifecycle")
function Lifecycle::onUse(%class)
{
    Lifecycle::wire();
}

function Lifecycle::wire()
{
    if ($Lifecycle::wired == 1) {
        return;
    }
    $Lifecycle::wired = 1;

    Event::Attach(eventConnected,     "Lifecycle::fireConnect");
    Event::Attach(eventLeaveServer,   "Lifecycle::fireDisconnect");
    Event::Attach(eventMatchStarted,  "Lifecycle::fireMatchStart");
    Event::Attach(eventChangeMission, "Lifecycle::fireMissionChange");
    Event::Attach(eventMissionInfo,   "Lifecycle::fireMapLoaded");
    Event::Attach(eventConnectionAccepted, "Lifecycle::fireConnectionAccepted");
    Event::Attach(eventConnectionRejected, "Lifecycle::fireConnectionRejected");
    Event::Attach(eventConnectionLost,     "Lifecycle::fireConnectionLost");
    Event::Attach(eventConnectionTimeout,  "Lifecycle::fireConnectionTimeout");
    Event::Attach(eventServerInfo,         "Lifecycle::fireServerInfo");
    Event::Attach(eventLoadPlayGui,   "Lifecycle::firePlayGui");
    Event::Attach(eventExit,          "Lifecycle::fireExit");
}

function Lifecycle::fireConnect()       { Lifecycle::fire("onConnect"); }
function Lifecycle::fireDisconnect()    { Lifecycle::fire("onDisconnect"); }
function Lifecycle::fireMatchStart()    { Lifecycle::fire("onMatchStart"); }
function Lifecycle::fireMissionChange(%next) { Lifecycle::fire("onMissionChange", %next); }

// eventMissionInfo(%server, %missionName, %missionType): skip the empty server
function Lifecycle::fireMapLoaded(%server, %name, %type) { Lifecycle::fire("onMapLoaded", %name, %type); }

function Lifecycle::fireConnectionAccepted()      { Lifecycle::fire("onConnectionAccepted"); }
function Lifecycle::fireConnectionRejected(%msg)  { Lifecycle::fire("onConnectionRejected", %msg); }
function Lifecycle::fireConnectionLost(%msg)      { Lifecycle::fire("onConnectionLost", %msg); }
function Lifecycle::fireConnectionTimeout()       { Lifecycle::fire("onConnectionTimeout"); }

// eventServerInfo(%server, %version, %hostname, %mod, %info, %favKey): skip the empty server
function Lifecycle::fireServerInfo(%server, %version, %hostname, %mod, %info, %favKey)
{
    Lifecycle::fire("onServerInfo", %version, %hostname, %mod, %info, %favKey);
}
function Lifecycle::firePlayGui()       { Lifecycle::fire("onPlayGui"); }
function Lifecycle::fireExit()          { Lifecycle::fire("onExit"); }

// You can also call these by hand from the console to test without events:
//   Lifecycle::fireConnect();
