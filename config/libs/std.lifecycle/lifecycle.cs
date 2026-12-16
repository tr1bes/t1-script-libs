// lifecycle.cs  -  mixin that calls event methods on every instance of a
// class that uses it. Load after std.class.
//
//   Class::use("MyClass", "Lifecycle");
//
//   method            when it runs                          event
//   ----------------  ------------------------------------  ----------------------
//   onConnect         you connected to a server             eventConnected
//   onDisconnect      you left the server                   eventLeaveServer
//   onMatchStart      the match started                     eventMatchStarted
//   onMissionChange   the mission is changing or ending     eventChangeMission
//   onMapLoaded       mission info arrived                  eventMissionInfo
//   onPlayGui         the play screen was loaded            eventLoadPlayGui
//   onExit            the game is exiting                   eventExit
//
// All of these event names appear in working T1 scripts. Another connect
// event, eventConnectionAccepted, also exists; if onConnect fires too early
// for what you need, swap it into the wire function below.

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
    Event::Attach(eventLoadPlayGui,   "Lifecycle::firePlayGui");
    Event::Attach(eventExit,          "Lifecycle::fireExit");
}

function Lifecycle::fireConnect()       { Mixin::broadcast("Lifecycle", "onConnect"); }
function Lifecycle::fireDisconnect()    { Mixin::broadcast("Lifecycle", "onDisconnect"); }
function Lifecycle::fireMatchStart()    { Mixin::broadcast("Lifecycle", "onMatchStart"); }
function Lifecycle::fireMissionChange() { Mixin::broadcast("Lifecycle", "onMissionChange"); }
function Lifecycle::fireMapLoaded()     { Mixin::broadcast("Lifecycle", "onMapLoaded"); }
function Lifecycle::firePlayGui()       { Mixin::broadcast("Lifecycle", "onPlayGui"); }
function Lifecycle::fireExit()          { Mixin::broadcast("Lifecycle", "onExit"); }

// You can also call these by hand from the console to test without events:
//   Lifecycle::fireConnect();
