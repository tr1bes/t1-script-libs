// events.cs  -  mixin that hands the game's own events to your classes.
// Load after std.class (import("std.events") does that for you).
//
//   Class::use("MyClass", "GameEvents");
//
// then define any of these methods on your class. Each one is optional.
// The first argument is always the instance (%this).
//
//   method                                 arguments after %this
//   -------------------------------------  ------------------------------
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
//
// Notes from the game's own event scripts:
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
// (Collector and StatHUD). Connect, disconnect and match events are in std.lifecycle.

Mixin::create("GameEvents");

// Event names this mixin provides, so Obj::Event(%this, "onClientKilled") works too.
EventHub::provide("GameEvents", "GameEvents::wire",
    "onClientJoin onClientDrop onClientChangeTeam onClientScoreAdd onFlagUpdate onFlagTimerUpdate onFlagGrab onFlagPickup onFlagDrop onFlagReturn onFlagStandoffReturn onFlagCap onFlagAssist onFlagCarrierKill onClientDied onClientKilled onClientTeamKilled onClientSuicided onTeamAdd onFlagBonus");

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
function GameEvents::fireClientKilled(%a, %b, %c)       { GameEvents::fire("onClientKilled", %a, %b, %c); }
function GameEvents::fireClientTeamKilled(%a, %b, %c)   { GameEvents::fire("onClientTeamKilled", %a, %b, %c); }
function GameEvents::fireClientSuicided(%a, %b, %c)     { GameEvents::fire("onClientSuicided", %a, %b, %c); }
