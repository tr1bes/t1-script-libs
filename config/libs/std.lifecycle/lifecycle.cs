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

function Lifecycle::fireConnect()       { Mixin::broadcast("Lifecycle", "onConnect"); }
function Lifecycle::fireDisconnect()    { Mixin::broadcast("Lifecycle", "onDisconnect"); }
function Lifecycle::fireMatchStart()    { Mixin::broadcast("Lifecycle", "onMatchStart"); }
function Lifecycle::fireMissionChange(%next) { Mixin::broadcast("Lifecycle", "onMissionChange", %next); }

// eventMissionInfo(%server, %missionName, %missionType): skip the empty server
function Lifecycle::fireMapLoaded(%server, %name, %type) { Mixin::broadcast("Lifecycle", "onMapLoaded", %name, %type); }

function Lifecycle::fireConnectionAccepted()      { Mixin::broadcast("Lifecycle", "onConnectionAccepted"); }
function Lifecycle::fireConnectionRejected(%msg)  { Mixin::broadcast("Lifecycle", "onConnectionRejected", %msg); }
function Lifecycle::fireConnectionLost(%msg)      { Mixin::broadcast("Lifecycle", "onConnectionLost", %msg); }
function Lifecycle::fireConnectionTimeout()       { Mixin::broadcast("Lifecycle", "onConnectionTimeout"); }

// eventServerInfo(%server, %version, %hostname, %mod, %info, %favKey): skip the empty server
function Lifecycle::fireServerInfo(%server, %version, %hostname, %mod, %info, %favKey)
{
    Mixin::broadcast("Lifecycle", "onServerInfo", %version, %hostname, %mod, %info, %favKey);
}
function Lifecycle::firePlayGui()       { Mixin::broadcast("Lifecycle", "onPlayGui"); }
function Lifecycle::fireExit()          { Mixin::broadcast("Lifecycle", "onExit"); }

// You can also call these by hand from the console to test without events:
//   Lifecycle::fireConnect();
