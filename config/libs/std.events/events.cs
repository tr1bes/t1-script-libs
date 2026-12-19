// events.cs  -  hands the game's own events to your classes: connecting, the
// match, players, flags and kills.
// Load after std.class (import("std.events") does that for you).
//
//   Class::use("MyClass", "GameEvents");
//
// then define any of these methods on your class. Each one is optional.
// The first argument is always the instance (%this).
//
//   method                                 arguments after %this
//   -------------------------------------  ------------------------------
// Connecting and the match:
//   onConnectionAccepted                   (none)   the server accepted you (data still loading)
//   onConnect                              (none)   data finished loading
//   onMatchStart                           (none)   the match started
//   onMissionChange                        %nextMission   the mission is changing or ending
//   onMissionEnd                           the same event under a clearer name (an alias)
//   onServerInfo                           %version, %hostname, %mod, %info, %favKey
//   onMapLoaded                            %missionName, %missionType
//   onPlayGui                              (none)   the play screen was loaded
//   onConnectionRejected                   %message
//   onConnectionLost                       %message
//   onConnectionTimeout                    (none)
//   onDisconnect                           (none)   you left the server for ANY reason
//   onExit                                 (none)   the game is exiting
//
// Players, flags and kills:
//   onClientJoin                           %cl
//   onClientDrop                           %cl
//   onClientChangeTeam                     %cl, %newTeam
//   onClientScoreAdd                       %cl, %scoreAdd
//   onFlagUpdate                           %cl      a flag changed state (%cl is the client involved)
//   onFlagTimerUpdate                      (none)   ticks while a flag lies dropped
//   onFlagGrab                             %flagTeam, %cl
//   onFlagPickup                           %flagTeam, %cl
//   onFlagDrop                             %flagTeam, %cl
//   onFlagReturn                           %flagTeam, %cl   (%cl is 0 on an automatic return)
//   onFlagStandoffReturn                   %flagTeam, %cl
//   onFlagCap                              %flagTeam, %cl
//   onFlagAssist                           %flagTeam, %cl
//   onFlagBonus                            %cl
//   onFlagCarrierKill                      %killer
//   onClientDied                           %victim
//   onClientKilled                         %killer, %victim, %damageType
//   onClientTeamKilled                     %killer, %victim   (no damage type)
//   onClientSuicided                       %victim            (no damage type)
//   onTeamAdd                              %team, %name
//   onItemReceived, onItemDropped, onItemUsed   (arguments as the game passes them)
//   onEnterStation                         %type   the station type, for example Inventory
//   onExitStation                          (none)
//   onUpdateTime                           %min, %sec   every second (see below)
//
// The same kills, only when they are about you (so you never compare with getManagerId):
//   onMyKill                               %victim, %damageType   you killed an enemy
//   onMyTeamKill                           %victim                you killed a teammate
//   onMyDeath                              %killer, %damageType   someone killed you
//                                                                 (%damageType is "Team" for a team kill)
//   onMySuicide                            (none)                 you killed yourself
// To try them without a server, set $GameEvents::Me to the client id that counts as you.
//
// onUpdateTime fires every second, so it is NOT hooked with the rest. It is hooked
// the first time something asks for it with Obj::Event(%this, "onUpdateTime"); a
// class that only uses the GameEvents mixin never gets it. Name a function when you
// hook it: Obj::Event(%this, "onUpdateTime", "MyMod::tick").
//
// Notes from the game's own event scripts:
//   - onDisconnect fires for a connection error, a lost or timed out connection,
//     a normal disconnect and the end of a demo playback. It does NOT fire when
//     the mission changes: use onMissionChange for that.
//   - The game passes an empty first argument to its server info and mission
//     info events, so onServerInfo starts at the version and onMapLoaded at the
//     mission name.
//   - onClientDied runs for EVERY death (a kill, a team kill or a suicide), after
//     the kill or suicide event. Count deaths here and kills in onClientKilled.
//   - In onClientKilled, Grenade and Mine are reported as "Explosive".
//   - onFlagUpdate runs after a pickup, grab, drop, return or cap, not after a
//     standoff return or an assist.
//
// %cl, %killer and %victim are client ids. Use Client::getName(%cl) and
// Client::getTeam(%cl) for names and teams.
//
// The first argument of the flag events is the team whose FLAG it is, not the
// team of the player. A working stats script (Collector) credits a grab to
// the opposite team (%flagTeam ^ 1). To find which team a flag carrier is on,
// ask the player: Client::getTeam(%cl).
//
// The event names and argument lists come from working stats scripts
// (Collector and StatHUD). The connect, match and mission events come from the
// game's own event scripts.

Mixin::create("GameEvents");

// Event names this mixin provides, so Obj::Event(%this, "onClientKilled") works too.
EventHub::provide("GameEvents", "GameEvents::wire",
    "onConnectionAccepted onConnect onMatchStart onMissionChange onServerInfo onMapLoaded onPlayGui onConnectionRejected onConnectionLost onConnectionTimeout onDisconnect onExit onClientJoin onClientDrop onClientChangeTeam onClientScoreAdd onFlagUpdate onFlagTimerUpdate onFlagGrab onFlagPickup onFlagDrop onFlagReturn onFlagStandoffReturn onFlagCap onFlagAssist onFlagCarrierKill onClientDied onClientKilled onClientTeamKilled onClientSuicided onTeamAdd onFlagBonus onItemReceived onItemDropped onItemUsed onEnterStation onExitStation onMyKill onMyTeamKill onMyDeath onMySuicide");

// Another name for the same event (see EventHub::alias in std.class).
EventHub::alias("onMissionEnd", "onMissionChange");

// Tell every instance that uses the mixin, and every Obj::Event handler.
function GameEvents::fire(%event, %a0, %a1, %a2, %a3, %a4)
{
    Mixin::broadcast("GameEvents", %event, %a0, %a1, %a2, %a3, %a4);
    Obj::dispatch(%event, %a0, %a1, %a2, %a3, %a4);
}

// runs once when any class does Class::use(..., "GameEvents")
function GameEvents::onUse(%class)
{
    GameEvents::wire();
}

function GameEvents::wire()
{
    if ($GameEvents::wired == 1) {
        return;
    }
    $GameEvents::wired = 1;

    Event::Attach(eventClientJoin,           "GameEvents::fireClientJoin");
    Event::Attach(eventClientDrop,           "GameEvents::fireClientDrop");
    Event::Attach(eventClientChangeTeam,     "GameEvents::fireClientChangeTeam");
    Event::Attach(eventClientScoreAdd,       "GameEvents::fireClientScoreAdd");

    Event::Attach(eventFlagUpdate,           "GameEvents::fireFlagUpdate");
    Event::Attach(eventFlagTimerUpdate,      "GameEvents::fireFlagTimerUpdate");

    Event::Attach(eventFlagGrab,             "GameEvents::fireFlagGrab");
    Event::Attach(eventFlagPickup,           "GameEvents::fireFlagPickup");
    Event::Attach(eventFlagDrop,             "GameEvents::fireFlagDrop");
    Event::Attach(eventFlagReturn,           "GameEvents::fireFlagReturn");
    Event::Attach(eventFlagStandoffReturn,   "GameEvents::fireFlagStandoffReturn");
    Event::Attach(eventFlagCap,              "GameEvents::fireFlagCap");
    Event::Attach(eventFlagAssist,           "GameEvents::fireFlagAssist");
    Event::Attach(eventFlagCarrierKill,      "GameEvents::fireFlagCarrierKill");

    Event::Attach(eventClientDied,           "GameEvents::fireClientDied");
    Event::Attach(eventTeamAdd,              "GameEvents::fireTeamAdd");
    Event::Attach(eventFlagBonus,            "GameEvents::fireFlagBonus");
    Event::Attach(eventClientKilled,         "GameEvents::fireClientKilled");
    Event::Attach(eventClientTeamKilled,     "GameEvents::fireClientTeamKilled");
    Event::Attach(eventClientSuicided,       "GameEvents::fireClientSuicided");

    Event::Attach(eventConnectionAccepted,   "GameEvents::fireConnectionAccepted");
    Event::Attach(eventConnected,            "GameEvents::fireConnect");
    Event::Attach(eventMatchStarted,         "GameEvents::fireMatchStart");
    Event::Attach(eventChangeMission,        "GameEvents::fireMissionChange");
    Event::Attach(eventServerInfo,           "GameEvents::fireServerInfo");
    Event::Attach(eventMissionInfo,          "GameEvents::fireMapLoaded");
    Event::Attach(eventLoadPlayGui,          "GameEvents::firePlayGui");
    Event::Attach(eventConnectionRejected,   "GameEvents::fireConnectionRejected");
    Event::Attach(eventConnectionLost,       "GameEvents::fireConnectionLost");
    Event::Attach(eventConnectionTimeout,    "GameEvents::fireConnectionTimeout");
    Event::Attach(eventLeaveServer,          "GameEvents::fireDisconnect");
    Event::Attach(eventExit,                 "GameEvents::fireExit");

    Event::Attach(eventItemReceived,         "GameEvents::fireItemReceived");
    Event::Attach(eventItemDropped,          "GameEvents::fireItemDropped");
    Event::Attach(eventItemUsed,             "GameEvents::fireItemUsed");
    Event::Attach(eventEnterStation,         "GameEvents::fireEnterStation");
    Event::Attach(eventExitStation,          "GameEvents::fireExitStation");
}

// One small function per event: pass the arguments on to every instance.
function GameEvents::fireClientJoin(%a, %b, %c)         { GameEvents::fire("onClientJoin", %a, %b, %c); }
function GameEvents::fireClientDrop(%a, %b, %c)         { GameEvents::fire("onClientDrop", %a, %b, %c); }
function GameEvents::fireClientChangeTeam(%a, %b, %c)   { GameEvents::fire("onClientChangeTeam", %a, %b, %c); }
function GameEvents::fireClientScoreAdd(%a, %b, %c)     { GameEvents::fire("onClientScoreAdd", %a, %b, %c); }
function GameEvents::fireFlagUpdate(%a, %b, %c)         { GameEvents::fire("onFlagUpdate", %a, %b, %c); }
function GameEvents::fireFlagTimerUpdate(%a, %b, %c)    { GameEvents::fire("onFlagTimerUpdate", %a, %b, %c); }

function GameEvents::fireFlagGrab(%a, %b, %c)           { GameEvents::fire("onFlagGrab", %a, %b, %c); }
function GameEvents::fireFlagPickup(%a, %b, %c)         { GameEvents::fire("onFlagPickup", %a, %b, %c); }
function GameEvents::fireFlagDrop(%a, %b, %c)           { GameEvents::fire("onFlagDrop", %a, %b, %c); }
function GameEvents::fireFlagReturn(%a, %b, %c)         { GameEvents::fire("onFlagReturn", %a, %b, %c); }
function GameEvents::fireFlagStandoffReturn(%a, %b, %c) { GameEvents::fire("onFlagStandoffReturn", %a, %b, %c); }
function GameEvents::fireFlagCap(%a, %b, %c)            { GameEvents::fire("onFlagCap", %a, %b, %c); }
function GameEvents::fireFlagAssist(%a, %b, %c)         { GameEvents::fire("onFlagAssist", %a, %b, %c); }
function GameEvents::fireFlagCarrierKill(%a, %b, %c)    { GameEvents::fire("onFlagCarrierKill", %a, %b, %c); }

function GameEvents::fireTeamAdd(%a, %b, %c)            { GameEvents::fire("onTeamAdd", %a, %b, %c); }
function GameEvents::fireFlagBonus(%a, %b, %c)          { GameEvents::fire("onFlagBonus", %a, %b, %c); }
function GameEvents::fireClientDied(%a, %b, %c)         { GameEvents::fire("onClientDied", %a, %b, %c); }
function GameEvents::fireClientKilled(%a, %b, %c)       { GameEvents::fire("onClientKilled", %a, %b, %c); GameEvents::mine(%a, %b, %c); }
function GameEvents::fireClientTeamKilled(%a, %b, %c)   { GameEvents::fire("onClientTeamKilled", %a, %b, %c); GameEvents::mine(%a, %b, "Team"); }
function GameEvents::fireClientSuicided(%a, %b, %c)     { GameEvents::fire("onClientSuicided", %a, %b, %c); GameEvents::mine(%a, %a, "Suicide"); }

// your own client id ($GameEvents::Me stands in for it when testing without a server)
function GameEvents::me()
{
    if (String::len($GameEvents::Me) > 0) {
        return $GameEvents::Me;
    }
    return getManagerId();
}

// turn a kill, team kill or suicide into the onMy... events when it is about you
function GameEvents::mine(%killer, %victim, %damageType)
{
    %me = GameEvents::me();
    if (%victim == %me) {
        if (%killer == %me || %damageType == "Suicide") {
            GameEvents::fire("onMySuicide");
            return;
        }
        GameEvents::fire("onMyDeath", %killer, %damageType);
        return;
    }
    if (%killer != %me) {
        return;
    }
    if (%damageType == "Team") {
        GameEvents::fire("onMyTeamKill", %victim);
        return;
    }
    GameEvents::fire("onMyKill", %victim, %damageType);
}

function GameEvents::fireConnectionAccepted()           { GameEvents::fire("onConnectionAccepted"); }
function GameEvents::fireConnect()                      { GameEvents::fire("onConnect"); }
function GameEvents::fireMatchStart()                   { GameEvents::fire("onMatchStart"); }
function GameEvents::fireMissionChange(%next)           { GameEvents::fire("onMissionChange", %next); }
function GameEvents::firePlayGui()                      { GameEvents::fire("onPlayGui"); }
function GameEvents::fireConnectionRejected(%msg)       { GameEvents::fire("onConnectionRejected", %msg); }
function GameEvents::fireConnectionLost(%msg)           { GameEvents::fire("onConnectionLost", %msg); }
function GameEvents::fireConnectionTimeout()            { GameEvents::fire("onConnectionTimeout"); }
function GameEvents::fireDisconnect()                   { GameEvents::fire("onDisconnect"); }
function GameEvents::fireExit()                         { GameEvents::fire("onExit"); }
function GameEvents::fireItemReceived(%a, %b, %c)       { GameEvents::fire("onItemReceived", %a, %b, %c); }
function GameEvents::fireItemDropped(%a, %b, %c)        { GameEvents::fire("onItemDropped", %a, %b, %c); }
function GameEvents::fireItemUsed(%a, %b, %c)           { GameEvents::fire("onItemUsed", %a, %b, %c); }
function GameEvents::fireEnterStation(%type)            { GameEvents::fire("onEnterStation", %type); }
function GameEvents::fireExitStation()                  { GameEvents::fire("onExitStation"); }

// eventMissionInfo(%server, %missionName, %missionType): skip the empty server
function GameEvents::fireMapLoaded(%server, %name, %type) { GameEvents::fire("onMapLoaded", %name, %type); }

// eventServerInfo(%server, %version, %hostname, %mod, %info, %favKey): skip the empty server
function GameEvents::fireServerInfo(%server, %version, %hostname, %mod, %info, %favKey)
{
    GameEvents::fire("onServerInfo", %version, %hostname, %mod, %info, %favKey);
}

// You can also call any of these by hand from the console to test without the
// game: GameEvents::fireConnect(); GameEvents::fireClientKilled(7, 9, "Disc");

// ------------------------------------------------------------
// onUpdateTime: only hooked when something asks for it
// ------------------------------------------------------------
EventHub::provide("GameEvents", "GameEvents::wireTime", "onUpdateTime");

function GameEvents::wireTime()
{
    if ($GameEvents::wiredTime == 1) {
        return;
    }
    $GameEvents::wiredTime = 1;
    Event::Attach(eventUpdateTime, "GameEvents::fireUpdateTime");
}

// eventUpdateTime(%min, %sec)
function GameEvents::fireUpdateTime(%min, %sec)
{
    GameEvents::fire("onUpdateTime", %min, %sec);
}
