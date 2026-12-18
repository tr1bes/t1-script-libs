// stats.cs  -  per-player kill, death and flag counts, kept for you.
//
//   import("std.stats");
//
// As soon as it is imported it listens to the game's events and keeps a tally
// for every player it sees. There is nothing to create or hook up.
//
//   Stats::get("Ana", "kills")       7        (0 if there is nothing yet)
//   Stats::players()                 how many players have been seen
//   Stats::sort("kills")             order the players, highest first ...
//   Stats::nameAt(0)                 ... then read them by position
//   Stats::valueAt("kills", 0)       the value of that stat for that position
//   Stats::add("Ana", "kills", 1)    count something yourself (by is optional)
//   Stats::reset()                   forget everything
//   Stats::seed()                    add everyone on the server right now, with zeros
//   Stats::dump()                    print the table to the console
//
// Signals tell other mods when something changed (see std.signal):
//   onStatChanged    %name, %stat    a number went up
//   onStatsResetting                 everything is about to be cleared (the numbers are still there)
//   onStatsReset                     everything was cleared
//
//   Stats::stats()                   the names of all the stats, as one text with spaces
//
// The stats it keeps
//   kills       onClientKilled   credited to the killer
//   deaths      onClientDied     every death, including suicides and team kills
//   teamkills   onClientTeamKilled  credited to the killer
//   suicides    onClientSuicided
//   grabs       onFlagGrab       credited to the player who took the flag
//   caps        onFlagCap
//   returns     onFlagReturn     (an automatic return has no player and is skipped)
//
// Everyone already on the server is added, with zeros, when a match, mission or
// connection starts (and when this library loads), so a player who has not done
// anything yet still shows up, and so does one who was there before you joined.
//
// Your own stats work too: Stats::add("Ana", "headshots") creates "headshots".
// Stat names are one word of letters, digits and underscores, and ignore case.
// Player names ignore case and may contain spaces.
//
// Numbers start again on a new connection, a new match and a new mission. If you
// join a match that is already running, the numbers start from when you joined.
//
// Testing without a game: set $Stats::NameFn to the name of a function that turns
// a client id into a name, then call the GameEvents::fire... functions by hand.
// See stats_demo.cs.

// ------------------------------------------------------------
// Looking things up
// ------------------------------------------------------------

// the map holding one stat (created the first time it is needed)
function Stats::map(%stat)
{
    if (String::len($Stats::Map[%stat]) == 0) {
        $Stats::Map[%stat] = Map::create();
        if (String::len($Stats::Names) == 0) {
            $Stats::Names = %stat;
        }
        else {
            $Stats::Names = $Stats::Names @ " " @ %stat;
        }
    }
    return $Stats::Map[%stat];
}

// the map of every player seen so far (name, then the value we last sorted by)
function Stats::playerMap()
{
    if (String::len($Stats::Players) == 0) {
        $Stats::Players = Map::create();
    }
    return $Stats::Players;
}

function Stats::get(%name, %stat)
{
    return Map::getOr(Stats::map(%stat), %name, 0);
}

function Stats::players()
{
    return Map::size(Stats::playerMap());
}

// Put the players in order of one stat, highest first. Then read them with
// Stats::nameAt(0), Stats::nameAt(1) ... for Stats::players() positions.
function Stats::sort(%stat)
{
    %p = Stats::playerMap();
    %n = Map::size(%p);
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%p, %i);
        Map::set(%p, %name, Stats::get(%name, %stat));
    }
    Map::sortByValue(%p);
}

function Stats::nameAt(%i)
{
    return Map::keyAt(Stats::playerMap(), %i);
}

function Stats::valueAt(%stat, %i)
{
    return Stats::get(Stats::nameAt(%i), %stat);
}

// ------------------------------------------------------------
// Counting
// ------------------------------------------------------------

function Stats::add(%name, %stat, %by)
{
    if (String::len(%name) == 0) {
        return;
    }
    if (String::len(%by) == 0) {
        %by = 1;
    }
    Map::incr(Stats::playerMap(), %name, 0);     // make sure the player is listed
    Map::incr(Stats::map(%stat), %name, %by);
    Signal::emit("onStatChanged", %name, %stat);
}

function Stats::stats()
{
    return $Stats::Names;
}

function Stats::reset()
{
    Signal::emit("onStatsResetting");
    %n = Str::wordCount($Stats::Names);
    for (%i = 0; %i < %n; %i++) {
        Map::clear($Stats::Map[getWord($Stats::Names, %i)]);
    }
    Map::clear(Stats::playerMap());
    Signal::emit("onStatsReset");
}

// Add every player on the server right now, with zeros (nothing is counted).
// Uses Client::getFirst and Client::getNext; does nothing when they are not there.
function Stats::seed()
{
    if (!isFunction("Client::getFirst")) {
        return;
    }
    for (%cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl)) {
        %name = Stats::nameOf(%cl);
        if (String::len(%name) > 0) {
            Map::incr(Stats::playerMap(), %name, 0);
        }
    }
}

function Stats::dump()
{
    %p = Stats::playerMap();
    %n = Map::size(%p);
    echo("Stats (" @ %n @ " players)");
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%p, %i);
        %line = "  " @ %name @ ":";
        %k = Str::wordCount($Stats::Names);
        for (%j = 0; %j < %k; %j++) {
            %stat = getWord($Stats::Names, %j);
            %line = %line @ " " @ %stat @ "=" @ Stats::get(%name, %stat);
        }
        echo(%line);
    }
}

// ------------------------------------------------------------
// Listening to the game
// ------------------------------------------------------------

// client id to name. 0 and empty mean "nobody" (for example an automatic flag return).
function Stats::nameOf(%cl)
{
    if (String::len(%cl) == 0 || %cl == 0) {
        return "";
    }
    if (String::len($Stats::NameFn) > 0) {
        return Fn::call($Stats::NameFn, %cl);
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

    Obj::Event(%this, "onConnect", "StatsTracker::reset");
    Obj::Event(%this, "onMatchStart", "StatsTracker::reset");
    Obj::Event(%this, "onMissionChange", "StatsTracker::reset");
}

function StatsTracker::reset(%this)
{
    Stats::reset();
    Stats::seed();
}

function StatsTracker::onClientKilled(%this, %killer, %victim, %how)
{
    Stats::add(Stats::nameOf(%killer), "kills");
}

function StatsTracker::onClientDied(%this, %victim)
{
    Stats::add(Stats::nameOf(%victim), "deaths");
}

function StatsTracker::onClientTeamKilled(%this, %killer, %victim)
{
    Stats::add(Stats::nameOf(%killer), "teamkills");
}

function StatsTracker::onClientSuicided(%this, %victim)
{
    Stats::add(Stats::nameOf(%victim), "suicides");
}

// the flag events pass the flag's team first, then the player
function StatsTracker::onFlagGrab(%this, %flagTeam, %cl)
{
    Stats::add(Stats::nameOf(%cl), "grabs");
}

function StatsTracker::onFlagCap(%this, %flagTeam, %cl)
{
    Stats::add(Stats::nameOf(%cl), "caps");
}

function StatsTracker::onFlagReturn(%this, %flagTeam, %cl)
{
    Stats::add(Stats::nameOf(%cl), "returns");
}

// ------------------------------------------------------------
// Start-up (safe to run again)
// ------------------------------------------------------------
Signal::define("onStatChanged");
Signal::define("onStatsResetting");
Signal::define("onStatsReset");

Stats::map("kills");
Stats::map("deaths");
Stats::map("teamkills");
Stats::map("suicides");
Stats::map("grabs");
Stats::map("caps");
Stats::map("returns");
Stats::playerMap();
Stats::seed();

Obj::named("StatsTrackerApp", "StatsTracker");
