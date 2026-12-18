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
//
// The values are empty until the server sends them, the map and type are cleared
// when the mission changes, and everything is cleared when you leave the server.
//
// Match::clock() hooks the once-a-second time event the first time it is called,
// and not before, so nothing pays for the clock unless you use it. I do not know
// whether your game's clock counts up or down; it is shown as the game reports it.

Class::create("MatchInfo");

function MatchInfo::init(%this)
{
    Obj::Event(%this, "onMapLoaded");
    Obj::Event(%this, "onServerInfo");
    Obj::Event(%this, "onMissionChange");
    Obj::Event(%this, "onDisconnect");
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

function Match::clock()
{
    // start listening to the clock the first time anyone asks for it
    Obj::Event(Obj::find("MatchInfoApp"), "onUpdateTime");
    return $Match::Clock;
}

Obj::named("MatchInfoApp", "MatchInfo");
