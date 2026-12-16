// flaghud_example.cs  -  flag status on screen, done the way CtfHUD does it:
// ask the game where each flag is every time something changes.
//
//   exec("flaghud_example.cs");
//
// Row 1 is your team: its score and where YOUR flag is.
// Row 2 is the enemy team: its score and where THEIR flag is.
// A flag is "Home", "Dropped" (with its timer), or the name of whoever has it.
//
// It uses the same helper functions CtfHUD uses, which come from your setup,
// not from these libraries:
//   Team::Friendly()  Team::Enemy()  Team::Score(team)
//   Team::Flag::Location(team)  Team::Flag::Timer(team)
//
// Needs your HUD manager script (the one with Hud::New) to be loaded first.
// If you exec this while already in a game, also run:
//   HudPanel::attach(Obj::get($flaghud, "panel"));

exec("libs\\lib.cs");
import("std.class");
import("std.lifecycle");
import("std.events");
import("std.hud");

Class::create("FlagHud");
Class::use("FlagHud", "Lifecycle");
Class::use("FlagHud", "GameEvents");

// Obj::new("FlagHud", x, y)
function FlagHud::init(%this, %x, %y)
{
    %panel = Obj::new("HudPanel", %x, %y, 200, 44, 1);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "row0", Obj::new("HudLabel", %panel, 4, 2, 192, 20));
    Obj::set(%this, "row1", Obj::new("HudLabel", %panel, 4, 22, 192, 20));

    if (!isFunction("Team::Flag::Location")) {
        echo("FlagHud: the Team:: helper functions that CtfHUD uses are not loaded.");
    }
    FlagHud::draw(%this);
}

// ---- when to redraw ----
function FlagHud::onFlagUpdate(%this)         { FlagHud::draw(%this); }
function FlagHud::onFlagTimerUpdate(%this)    { FlagHud::draw(%this); }
function FlagHud::onPlayGui(%this)            { FlagHud::draw(%this); }
function FlagHud::onMatchStart(%this)         { FlagHud::draw(%this); }
function FlagHud::onMissionChange(%this)      { FlagHud::draw(%this); }
function FlagHud::onConnect(%this)            { FlagHud::draw(%this); }

// if you change teams, "friendly" and "enemy" swap
function FlagHud::onClientChangeTeam(%this, %cl, %team)
{
    if (%cl == getManagerId()) {
        FlagHud::draw(%this);
    }
}

// ---- drawing ----
function FlagHud::draw(%this)
{
    if (!isFunction("Team::Flag::Location")) {
        return;
    }
    FlagHud::drawRow(%this, 0, "Our flag", Team::Friendly());
    FlagHud::drawRow(%this, 1, "Enemy flag", Team::Enemy());
}

// %team is the team whose flag we are describing
function FlagHud::drawRow(%this, %slot, %title, %team)
{
    %score = Team::Score(%team);
    %loc = Team::Flag::Location(%team);

    %status = "";
    switch (%loc) {
        case "home":
            %status = HudText::color(3) @ "Home";
            break;
        case "field":
            %status = HudText::color(3) @ "Dropped-> " @ HudText::color(2) @ Team::Flag::Timer(%team);
            break;
        default:
            %status = HudText::color(2) @ HudText::escape(Client::GetName(%loc));
            break;
    }

    %text = HudText::color(3) @ %title @ " (" @ HudText::color(2) @ %score @ HudText::color(3) @ "): " @ %status;
    HudLabel::setText(Obj::get(%this, "row" @ %slot), %text);
}

$flaghud = Obj::new("FlagHud", 500, 60);
