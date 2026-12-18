// session.cs  -  totals across matches.
//
//   import("std.session");
//
// std.stats starts again every match. This keeps running totals, so you can ask
// about the whole time the game has been open. Each total includes the match in
// progress.
//
//   Session::get("Ana", "kills")                 41 over every match so far
//   Session::getOn("Iceland", "Ana", "kills")    just on one map
//   Session::matches()                           how many finished matches are counted
//   Session::players()                           how many players have been seen
//   Session::sort("kills")                       order the players, highest first ...
//   Session::nameAt(0)                           ... then read them by position
//   Session::valueAt("kills", 0)
//   Session::reset()                             start the session again
//   Session::dump()                              print the totals
//
// How it works: just before std.stats clears itself it announces onStatsResetting,
// and this adds the numbers to the totals first. That means a PlayerStats::reset() you
// call by hand counts too. A finished match is one where something was counted
// (players who only sat there, with every number at 0, do not make a match).
// The map name is the last one the server told us about (the map-loaded event),
// so a finished match is filed under the map it was played on. If no map is known
// the totals go under "unknown". Totals last until the game closes.

function Session::map(%stat)
{
    if (String::len($Session::Map[%stat]) == 0) {
        $Session::Map[%stat] = Map::create();
    }
    return $Session::Map[%stat];
}

// totals per map: one map per stat, keyed "mapname|player"
function Session::mapMap(%stat)
{
    if (String::len($Session::MapMap[%stat]) == 0) {
        $Session::MapMap[%stat] = Map::create();
    }
    return $Session::MapMap[%stat];
}

function Session::playerMap()
{
    if (String::len($Session::Players) == 0) {
        $Session::Players = Map::create();
    }
    return $Session::Players;
}

// every stat name seen so far, as one text with spaces
function Session::noteStat(%stat)
{
    if (String::len($Session::Stats) == 0) {
        $Session::Stats = %stat;
        return;
    }
    %n = Str::wordCount($Session::Stats);
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq(getWord($Session::Stats, %i), %stat)) {
            return;
        }
    }
    $Session::Stats = $Session::Stats @ " " @ %stat;
}

function Session::currentMap()
{
    %m = $Session::LastMap;
    if (String::len(%m) == 0) {
        return "unknown";
    }
    return %m;
}

// totals from finished matches, plus the match in progress
function Session::get(%name, %stat)
{
    return Map::getOr(Session::map(%stat), %name, 0) + PlayerStats::get(%name, %stat);
}

function Session::getOn(%mapName, %name, %stat)
{
    %total = Map::getOr(Session::mapMap(%stat), %mapName @ "|" @ %name, 0);
    if (Str::eq(%mapName, Session::currentMap())) {
        %total = %total + PlayerStats::get(%name, %stat);
    }
    return %total;
}

function Session::matches()
{
    if (String::len($Session::Matches) == 0) {
        return 0;
    }
    return $Session::Matches;
}

function Session::players()
{
    Session::syncPlayers();
    return Map::size(Session::playerMap());
}

// make sure every player in the current match is in the session's list
function Session::syncPlayers()
{
    %p = Session::playerMap();
    %n = PlayerStats::players();
    for (%i = 0; %i < %n; %i++) {
        Map::incr(%p, PlayerStats::nameAt(%i), 0);
    }
}

function Session::sort(%stat)
{
    Session::syncPlayers();
    %p = Session::playerMap();
    %n = Map::size(%p);
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%p, %i);
        Map::set(%p, %name, Session::get(%name, %stat));
    }
    Map::sortByValue(%p);
}

function Session::nameAt(%i)
{
    return Map::keyAt(Session::playerMap(), %i);
}

function Session::valueAt(%stat, %i)
{
    return Session::get(Session::nameAt(%i), %stat);
}

function Session::reset()
{
    %n = Str::wordCount($Session::Stats);
    for (%i = 0; %i < %n; %i++) {
        %stat = getWord($Session::Stats, %i);
        Map::clear(Session::map(%stat));
        Map::clear(Session::mapMap(%stat));
    }
    Map::clear(Session::playerMap());
    $Session::Matches = 0;
}

function Session::dump()
{
    Session::syncPlayers();
    %p = Session::playerMap();
    %n = Map::size(%p);
    echo("Session (" @ %n @ " players, " @ Session::matches() @ " finished matches)");
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%p, %i);
        %line = "  " @ %name @ ":";
        %k = Str::wordCount(PlayerStats::stats());
        for (%j = 0; %j < %k; %j++) {
            %stat = getWord(PlayerStats::stats(), %j);
            %line = %line @ " " @ %stat @ "=" @ Session::get(%name, %stat);
        }
        echo(%line);
    }
}

// ------------------------------------------------------------
// Adding a finished match to the totals
// ------------------------------------------------------------

Class::create("SessionTracker");

function SessionTracker::init(%this)
{
    Obj::Event(%this, "onStatsResetting");
    Obj::Event(%this, "onMapLoaded");
}

// remember the map. It is kept after the mission changes, so the match that just
// ended is still filed under its own map when std.stats resets.
function SessionTracker::onMapLoaded(%this, %name, %type)
{
    $Session::LastMap = %name;
}

function SessionTracker::onStatsResetting(%this)
{
    %count = PlayerStats::players();
    %where = Session::currentMap();
    %stats = PlayerStats::stats();
    %ns = Str::wordCount(%stats);
    %any = 0;
    for (%i = 0; %i < %count; %i++) {
        %name = PlayerStats::nameAt(%i);
        Map::incr(Session::playerMap(), %name, 0);
        for (%j = 0; %j < %ns; %j++) {
            %stat = getWord(%stats, %j);
            Session::noteStat(%stat);
            %v = PlayerStats::get(%name, %stat);
            if (%v != 0) {
                %any = 1;
                Map::incr(Session::map(%stat), %name, %v);
                Map::incr(Session::mapMap(%stat), %where @ "|" @ %name, %v);
            }
        }
    }
    if (%any == 1) {
        if (String::len($Session::Matches) == 0) {
            $Session::Matches = 0;
        }
        $Session::Matches++;
    }
}

Obj::named("SessionTrackerApp", "SessionTracker");
