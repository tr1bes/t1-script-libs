// match.cs  -  where you are: the server, the mod, the map and the mission type.
//
//   import("std.match");
//
//   Match::map()        the mission name
//   Match::type()       the mission type, for example CTF
//   Match::server()     the server's host name
//   Match::mod()        the server's mod
//   Match::version()    the server's version
//   Match::info()       the server's info text
//   Match::clock()      the game clock as "mm:ss", "" until the first second ticks
//   Match::carrier(%flagTeam)   the name of the player carrying that team's flag right now, or ""
//   Match::lastCarrier(%flagTeam)   the same, but a dropped flag still names who dropped it
//
// The values are empty until the server sends them, the map and type are cleared
// when the mission changes, and everything is cleared when you leave the server.
//
// Match::clock() hooks the once-a-second time event the first time it is called,
// and not before, so nothing pays for the clock unless you use it. I do not know
// whether your game's clock counts up or down; it is shown as the game reports it.
//
// Match::carrier(Team::Friendly()) is the enemy who has YOUR flag. The number is the
// team whose FLAG it is, like the first argument of the game's flag events. A player is
// the carrier from the moment they grab or pick up the flag until they drop it or it is
// returned or captured. Match::lastCarrier keeps the name after a drop, until the flag is
// returned, captured or taken again. Use it when a kill and the drop can arrive in either
// order. Both are cleared when the mission changes and when you leave the server.
// To try it without a server, set $Match::NameFn to a function that turns a client id
// into a name, then call the GameEvents::fire... functions by hand.

Class::create("MatchInfo");

function MatchInfo::init(%this)
{
    Obj::Event(%this, "onMapLoaded");
    Obj::Event(%this, "onServerInfo");
    Obj::Event(%this, "onMissionChange");
    Obj::Event(%this, "onDisconnect");
    Obj::Event(%this, "onFlagGrab", "MatchInfo::flagTaken");
    Obj::Event(%this, "onFlagPickup", "MatchInfo::flagTaken");
    Obj::Event(%this, "onFlagDrop", "MatchInfo::flagDropped");
    Obj::Event(%this, "onFlagReturn", "MatchInfo::flagHome");
    Obj::Event(%this, "onFlagStandoffReturn", "MatchInfo::flagHome");
    Obj::Event(%this, "onFlagCap", "MatchInfo::flagHome");
}

function MatchInfo::onMapLoaded(%this, %name, %type)
{
    $Match::Map = %name;
    $Match::Type = %type;
}

function MatchInfo::onServerInfo(%this, %version, %hostname, %mod, %info, %favKey)
{
    $Match::Version = %version;
    $Match::Server = %hostname;
    $Match::Mod = %mod;
    $Match::Info = %info;
}

function MatchInfo::onMissionChange(%this, %next)
{
    $Match::Map = "";
    $Match::Type = "";
    $Match::Clock = "";
    Match::clearCarriers();
}

function MatchInfo::onDisconnect(%this)
{
    $Match::Map = "";
    $Match::Type = "";
    $Match::Server = "";
    $Match::Mod = "";
    $Match::Version = "";
    $Match::Info = "";
    $Match::Clock = "";
    Match::clearCarriers();
}

function MatchInfo::flagTaken(%this, %flagTeam, %cl)
{
    $Match::Carrier[%flagTeam] = Match::nameOf(%cl);
    $Match::Last[%flagTeam] = $Match::Carrier[%flagTeam];
}

function MatchInfo::flagDropped(%this, %flagTeam, %cl)
{
    $Match::Carrier[%flagTeam] = "";
}

function MatchInfo::flagHome(%this, %flagTeam, %cl)
{
    $Match::Carrier[%flagTeam] = "";
    $Match::Last[%flagTeam] = "";
}

function MatchInfo::onUpdateTime(%this, %min, %sec)
{
    if (String::len(%sec) < 2) {
        %sec = "0" @ %sec;
    }
    $Match::Clock = %min @ ":" @ %sec;
}

function Match::map()     { return $Match::Map; }
function Match::type()    { return $Match::Type; }
function Match::server()  { return $Match::Server; }
function Match::mod()     { return $Match::Mod; }
function Match::version() { return $Match::Version; }
function Match::info()    { return $Match::Info; }

function Match::carrier(%flagTeam)
{
    return $Match::Carrier[%flagTeam];
}

function Match::lastCarrier(%flagTeam)
{
    return $Match::Last[%flagTeam];
}

function Match::clearCarriers()
{
    $Match::Carrier[0] = "";
    $Match::Carrier[1] = "";
    $Match::Last[0] = "";
    $Match::Last[1] = "";
}

// client id to name (set $Match::NameFn to test without a game)
function Match::nameOf(%cl)
{
    if (String::len($Match::NameFn) > 0) {
        return Fn::call($Match::NameFn, %cl);
    }
    return Client::getName(%cl);
}

function Match::clock()
{
    // start listening to the clock the first time anyone asks for it
    Obj::Event(Obj::find("MatchInfoApp"), "onUpdateTime");
    return $Match::Clock;
}

Obj::named("MatchInfoApp", "MatchInfo");
