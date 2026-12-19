// stats.cs  -  per-player kill, death and flag counts, kept for you.
//
//   import("std.stats");
//
// As soon as it is imported it listens to the game's events and keeps a tally
// for every player it sees. There is nothing to create or hook up.
//
//   PlayerStats::get("Ana", "kills")       7        (0 if there is nothing yet)
//   PlayerStats::players()                 how many players have been seen
//   PlayerStats::sort("kills")             order the players, highest first ...
//   PlayerStats::nameAt(0)                 ... then read them by position
//   PlayerStats::valueAt("kills", 0)       the value of that stat for that position
//   PlayerStats::add("Ana", "kills", 1)    count something yourself (by is optional)
//   PlayerStats::reset()                   forget everything
//   PlayerStats::seed()                    add everyone on the server right now, with zeros
//   PlayerStats::dump()                    print the table to the console
//
// Signals tell other mods when something changed (see std.signal):
//   onStatChanged    %name, %stat    a number went up
//   onStatsResetting                 everything is about to be cleared (the numbers are still there)
//   onStatsReset                     everything was cleared
//
//   PlayerStats::stats()                   the names of all the stats, as one text with spaces
//
// The stats it keeps
//   kills       onClientKilled   credited to the killer
//   deaths      onClientDied     every death, including suicides and team kills
//   teamkills   onClientTeamKilled  credited to the killer
//   suicides    onClientSuicided
//   grabs       onFlagGrab       credited to the player who took the flag
//   caps        onFlagCap
//   returns     onFlagReturn     (an automatic return has no player and is skipped)
//   assists     onFlagAssist     credited to the player who got the assist
//   pickups     onFlagPickup     credited to the player who picked up a flag
//   carrierkills onFlagCarrierKill  credited to the killer of a flag carrier
//   score       onClientScoreAdd  the game's own score points, added up
//
// Everyone already on the server is added, with zeros, when a match, mission or
// connection starts (and when this library loads), so a player who has not done
// anything yet still shows up, and so does one who was there before you joined.
//
// Your own stats work too: PlayerStats::add("Ana", "headshots") creates "headshots".
// Stat names are one word of letters, digits and underscores, and ignore case.
// Player names ignore case and may contain spaces.
//
// Numbers start again on a new connection, a new match and a new mission. If you
// join a match that is already running, the numbers start from when you joined.
//
// Testing without a game: set $PlayerStats::NameFn to the name of a function that turns
// a client id into a name, then call the GameEvents::fire... functions by hand.
// See demos\stats_demo.cs.

// ------------------------------------------------------------
// Looking things up
// ------------------------------------------------------------

// the map holding one stat (created the first time it is needed)
function PlayerStats::map(%stat)
{
    if (String::len($PlayerStats::Map[%stat]) == 0) {
        $PlayerStats::Map[%stat] = Map::create();
        if (String::len($PlayerStats::Names) == 0) {
            $PlayerStats::Names = %stat;
        }
        else {
            $PlayerStats::Names = $PlayerStats::Names @ " " @ %stat;
        }
    }
    return $PlayerStats::Map[%stat];
}

// the map of every player seen so far (name, then the value we last sorted by)
function PlayerStats::playerMap()
{
    if (String::len($PlayerStats::Players) == 0) {
        $PlayerStats::Players = Map::create();
    }
    return $PlayerStats::Players;
}

function PlayerStats::get(%name, %stat)
{
    return Map::getOr(PlayerStats::map(%stat), %name, 0);
}

function PlayerStats::players()
{
    return Map::size(PlayerStats::playerMap());
}

// Put the players in order of one stat, highest first. Then read them with
// PlayerStats::nameAt(0), PlayerStats::nameAt(1) ... for PlayerStats::players() positions.
function PlayerStats::sort(%stat)
{
    %p = PlayerStats::playerMap();
    %n = Map::size(%p);
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%p, %i);
        Map::set(%p, %name, PlayerStats::get(%name, %stat));
    }
    Map::sortByValue(%p);
}

function PlayerStats::nameAt(%i)
{
    return Map::keyAt(PlayerStats::playerMap(), %i);
}

function PlayerStats::valueAt(%stat, %i)
{
    return PlayerStats::get(PlayerStats::nameAt(%i), %stat);
}

// ------------------------------------------------------------
// Counting
// ------------------------------------------------------------

function PlayerStats::add(%name, %stat, %by)
{
    if (String::len(%name) == 0) {
        return;
    }
    if (String::len(%by) == 0) {
        %by = 1;
    }
    Map::incr(PlayerStats::playerMap(), %name, 0);     // make sure the player is listed
    Map::incr(PlayerStats::map(%stat), %name, %by);
    Signal::emit("onStatChanged", %name, %stat);
}

function PlayerStats::stats()
{
    return $PlayerStats::Names;
}

function PlayerStats::reset()
{
    Signal::emit("onStatsResetting");
    %n = Str::wordCount($PlayerStats::Names);
    for (%i = 0; %i < %n; %i++) {
        Map::clear($PlayerStats::Map[getWord($PlayerStats::Names, %i)]);
    }
    Map::clear(PlayerStats::playerMap());
    Signal::emit("onStatsReset");
}

// Add every player on the server right now, with zeros (nothing is counted).
// Uses Client::getFirst and Client::getNext; does nothing when they are not there.
function PlayerStats::seed()
{
    if (!isFunction("Client::getFirst")) {
        return;
    }
    for (%cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl)) {
        %name = PlayerStats::nameOf(%cl);
        if (String::len(%name) > 0) {
            Map::incr(PlayerStats::playerMap(), %name, 0);
        }
    }
}

function PlayerStats::dump()
{
    %p = PlayerStats::playerMap();
    %n = Map::size(%p);
    echo("Stats (" @ %n @ " players)");
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%p, %i);
        %line = "  " @ %name @ ":";
        %k = Str::wordCount($PlayerStats::Names);
        for (%j = 0; %j < %k; %j++) {
            %stat = getWord($PlayerStats::Names, %j);
            %line = %line @ " " @ %stat @ "=" @ PlayerStats::get(%name, %stat);
        }
        echo(%line);
    }
}

// ------------------------------------------------------------
// Listening to the game
// ------------------------------------------------------------

// client id to name. 0 and empty mean "nobody" (for example an automatic flag return).
function PlayerStats::nameOf(%cl)
{
    if (String::len(%cl) == 0 || %cl == 0) {
        return "";
    }
    if (String::len($PlayerStats::NameFn) > 0) {
        return Fn::call($PlayerStats::NameFn, %cl);
    }
    return Client::getName(%cl);
}

Class::create("StatsTracker");

function StatsTracker::init(%this)
{
    Obj::Event(%this, "onClientKilled");
    Obj::Event(%this, "onClientDied");
    Obj::Event(%this, "onClientTeamKilled");
    Obj::Event(%this, "onClientSuicided");
    Obj::Event(%this, "onFlagGrab");
    Obj::Event(%this, "onFlagCap");
    Obj::Event(%this, "onFlagReturn");
    Obj::Event(%this, "onFlagAssist");
    Obj::Event(%this, "onFlagPickup");
    Obj::Event(%this, "onFlagCarrierKill");
    Obj::Event(%this, "onClientScoreAdd");

    Obj::Event(%this, "onConnect", "StatsTracker::reset");
    Obj::Event(%this, "onMatchStart", "StatsTracker::reset");
    Obj::Event(%this, "onMissionChange", "StatsTracker::reset");
}

function StatsTracker::reset(%this)
{
    PlayerStats::reset();
    PlayerStats::seed();
}

function StatsTracker::onClientKilled(%this, %killer, %victim, %how)
{
    PlayerStats::add(PlayerStats::nameOf(%killer), "kills");
}

function StatsTracker::onClientDied(%this, %victim)
{
    PlayerStats::add(PlayerStats::nameOf(%victim), "deaths");
}

function StatsTracker::onClientTeamKilled(%this, %killer, %victim)
{
    PlayerStats::add(PlayerStats::nameOf(%killer), "teamkills");
}

function StatsTracker::onClientSuicided(%this, %victim)
{
    PlayerStats::add(PlayerStats::nameOf(%victim), "suicides");
}

// the flag events pass the flag's team first, then the player
function StatsTracker::onFlagGrab(%this, %flagTeam, %cl)
{
    PlayerStats::add(PlayerStats::nameOf(%cl), "grabs");
}

function StatsTracker::onFlagCap(%this, %flagTeam, %cl)
{
    PlayerStats::add(PlayerStats::nameOf(%cl), "caps");
}

function StatsTracker::onFlagReturn(%this, %flagTeam, %cl)
{
    PlayerStats::add(PlayerStats::nameOf(%cl), "returns");
}


function StatsTracker::onFlagAssist(%this, %flagTeam, %cl)
{
    PlayerStats::add(PlayerStats::nameOf(%cl), "assists");
}

function StatsTracker::onFlagPickup(%this, %flagTeam, %cl)
{
    PlayerStats::add(PlayerStats::nameOf(%cl), "pickups");
}

// the carrier-kill event passes only the killer
function StatsTracker::onFlagCarrierKill(%this, %killer)
{
    PlayerStats::add(PlayerStats::nameOf(%killer), "carrierkills");
}

// the game's own score points, added up
function StatsTracker::onClientScoreAdd(%this, %cl, %scoreAdd)
{
    PlayerStats::add(PlayerStats::nameOf(%cl), "score", %scoreAdd);
}
// ------------------------------------------------------------
// Start-up (safe to run again)
// ------------------------------------------------------------
Signal::define("onStatChanged");
Signal::define("onStatsResetting");
Signal::define("onStatsReset");

PlayerStats::map("kills");
PlayerStats::map("deaths");
PlayerStats::map("teamkills");
PlayerStats::map("suicides");
PlayerStats::map("grabs");
PlayerStats::map("caps");
PlayerStats::map("returns");
PlayerStats::map("assists");
PlayerStats::map("pickups");
PlayerStats::map("carrierkills");
PlayerStats::map("score");
PlayerStats::playerMap();
PlayerStats::seed();

Obj::named("StatsTrackerApp", "StatsTracker");
