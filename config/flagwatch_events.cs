// flagwatch_events.cs  -  prints flag status to the console whenever it
// changes, using the same method as CtfHUD: ask the game.
//
// From the console:   exec("flagwatch_events.cs");
// Then join a game and play.
//
// Uses these helper functions from your setup (the ones CtfHUD uses):
//   Team::Friendly()  Team::Enemy()  Team::Score(team)
//   Team::Flag::Location(team)  Team::Flag::Timer(team)

exec("libs\\lib.cs");
import("std.class");
import("std.events");

Class::create("FlagWatch");
Class::use("FlagWatch", "GameEvents");

function FlagWatch::onFlagUpdate(%this)
{
    FlagWatch::show(%this);
}

function FlagWatch::where(%this, %team)
{
    %loc = Team::Flag::Location(%team);
    if (%loc == "home") {
        return "home";
    }
    if (%loc == "field") {
        return "dropped (" @ Team::Flag::Timer(%team) @ ")";
    }
    return "carried by " @ Client::GetName(%loc);
}

function FlagWatch::show(%this)
{
    if (!isFunction("Team::Flag::Location")) {
        echo("FlagWatch: the Team:: helper functions that CtfHUD uses are not loaded.");
        return;
    }
    echo("Our flag:   " @ FlagWatch::where(%this, Team::Friendly()));
    echo("Enemy flag: " @ FlagWatch::where(%this, Team::Enemy()));
}

$watch = Obj::new("FlagWatch");
