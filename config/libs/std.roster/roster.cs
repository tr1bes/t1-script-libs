// roster.cs  -  who is on the server, and which team they are on.
//
//   import("std.roster");
//
//   Roster::count()            8
//   Roster::has("Zed")         1
//   Roster::team("Zed")        1        ("" if that player is not here)
//   Roster::nameAt(0)          the name at a position, counted from 0
//
// By client id (the number the game gives each player):
//   Roster::name(%cl)          the player's name ("" if that id is not in the roster)
//   Roster::teamOfClient(%cl)  their team ("" if not here)
//   Roster::hasClient(%cl)     1 or 0
//   Roster::clientOf("Zed")    the client id for a name (-1 if not here)
//   Roster::ids()              a map of client id -> name, if you want to walk it
//   Roster::teamAt(0)          the team of the player at that position
//   %names = Roster::onTeam(1);   a new list of the names on team 1
//   %all   = Roster::all();       a new list of every name
//   (a list comes from std.list: List::size, List::get, List::destroy when done)
//   Roster::refresh()          read everyone again from the game
//   Roster::dump()             print the roster
//
// Names ignore letter case. The roster is read from the game when this library
// loads and when you connect or a map or match starts (Client::getFirst and
// Client::getNext), then kept up to date from onClientJoin, onClientDrop and
// onClientChangeTeam.
//
// Listen for changes with the signal onRosterChanged(%name, %what, %team):
//   %what is "join", "drop" or "team" (and "refresh" with no name, after a full re-read)
//
//   Obj::Event(%this, "onRosterChanged");
//
// To try it without a server, set $Roster::NameFn and $Roster::TeamFn to functions
// that turn a client id into a name and a team, and fire events by hand, as
// demos\roster_demo.cs does.

function Roster::map()
{
    if (String::len($Roster::Map) == 0) {
        $Roster::Map = Map::create();
    }
    return $Roster::Map;
}

// client id -> name, rebuilt by Roster::refresh and kept up to date by the events
function Roster::ids()
{
    if (String::len($Roster::Ids) == 0) {
        $Roster::Ids = Map::create();
    }
    return $Roster::Ids;
}

function Roster::name(%cl)
{
    return Map::get(Roster::ids(), %cl);
}

function Roster::hasClient(%cl)
{
    return Map::has(Roster::ids(), %cl);
}

function Roster::teamOfClient(%cl)
{
    %name = Roster::name(%cl);
    if (String::len(%name) == 0) {
        return "";
    }
    return Roster::team(%name);
}

function Roster::clientOf(%name)
{
    %n = Map::size(Roster::ids());
    for (%i = 0; %i < %n; %i++) {
        if (Map::valueAt(Roster::ids(), %i) == %name) {
            return Map::keyAt(Roster::ids(), %i);
        }
    }
    return -1;
}

function Roster::nameOf(%cl)
{
    if (String::len(%cl) == 0 || %cl == -1) {
        return "";
    }
    if (String::len($Roster::NameFn) > 0) {
        return Fn::call($Roster::NameFn, %cl);
    }
    return Client::getName(%cl);
}

function Roster::teamOf(%cl)
{
    if (String::len($Roster::TeamFn) > 0) {
        return Fn::call($Roster::TeamFn, %cl);
    }
    return Client::getTeam(%cl);
}

function Roster::count()
{
    return Map::size(Roster::map());
}

function Roster::has(%name)
{
    return Map::has(Roster::map(), %name);
}

function Roster::team(%name)
{
    return Map::get(Roster::map(), %name);
}

function Roster::nameAt(%i)
{
    return Map::keyAt(Roster::map(), %i);
}

function Roster::teamAt(%i)
{
    return Map::valueAt(Roster::map(), %i);
}

function Roster::all()
{
    %list = List::create();
    %n = Roster::count();
    for (%i = 0; %i < %n; %i++) {
        List::add(%list, Roster::nameAt(%i));
    }
    return %list;
}

function Roster::onTeam(%team)
{
    %list = List::create();
    %n = Roster::count();
    for (%i = 0; %i < %n; %i++) {
        if (Roster::teamAt(%i) == %team) {
            List::add(%list, Roster::nameAt(%i));
        }
    }
    return %list;
}

function Roster::clear()
{
    Map::clear(Roster::map());
    Map::clear(Roster::ids());
}

// read everyone from the game again
function Roster::refresh()
{
    Roster::clear();
    if (isFunction("Client::getFirst")) {
        for (%cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl)) {
            %name = Roster::nameOf(%cl);
            if (String::len(%name) > 0) {
                Map::set(Roster::ids(), %cl, %name);
                Map::set(Roster::map(), %name, Roster::teamOf(%cl));
            }
        }
    }
    Signal::emit("onRosterChanged", "", "refresh", "");
}

function Roster::dump()
{
    %n = Roster::count();
    echo("Roster (" @ %n @ " players):");
    for (%i = 0; %i < %n; %i++) {
        echo("  " @ Roster::nameAt(%i) @ "  team " @ Roster::teamAt(%i));
    }
}

// ------------------------------------------------------------
// Keeping it up to date
// ------------------------------------------------------------

Class::create("RosterTracker");

function RosterTracker::init(%this)
{
    Obj::Event(%this, "onClientJoin");
    Obj::Event(%this, "onClientDrop");
    Obj::Event(%this, "onClientChangeTeam");
    Obj::Event(%this, "onConnect", "RosterTracker::refresh");
    Obj::Event(%this, "onMapLoaded", "RosterTracker::refresh");
    Obj::Event(%this, "onMatchStart", "RosterTracker::refresh");
}

function RosterTracker::refresh(%this)
{
    Roster::refresh();
}

function RosterTracker::onClientJoin(%this, %cl)
{
    %name = Roster::nameOf(%cl);
    if (String::len(%name) == 0) {
        return;
    }
    Map::set(Roster::ids(), %cl, %name);
    %team = Roster::teamOf(%cl);
    Map::set(Roster::map(), %name, %team);
    Signal::emit("onRosterChanged", %name, "join", %team);
}

function RosterTracker::onClientDrop(%this, %cl)
{
    // the name remembered at join is used first: ids are reused after a player leaves
    %name = Roster::name(%cl);
    if (String::len(%name) == 0) {
        %name = Roster::nameOf(%cl);
    }
    Map::remove(Roster::ids(), %cl);
    if (String::len(%name) == 0) {
        return;
    }
    Map::remove(Roster::map(), %name);
    Signal::emit("onRosterChanged", %name, "drop", "");
}

function RosterTracker::onClientChangeTeam(%this, %cl, %newTeam)
{
    %name = Roster::name(%cl);
    if (String::len(%name) == 0) {
        %name = Roster::nameOf(%cl);
    }
    if (String::len(%name) == 0) {
        return;
    }
    Map::set(Roster::ids(), %cl, %name);
    Map::set(Roster::map(), %name, %newTeam);
    Signal::emit("onRosterChanged", %name, "team", %newTeam);
}

Signal::define("onRosterChanged");
Roster::refresh();
Obj::named("RosterApp", "RosterTracker");
