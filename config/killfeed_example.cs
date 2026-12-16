// killfeed_example.cs  -  a kill feed that fades, built from the game's events.
//
//   exec("killfeed_example.cs");
//
// Needs your HUD manager script (the one with Hud::New) to be loaded first.
// If you exec this while already in a game, also run:
//   HudPanel::attach(Obj::get($killfeed, "panel"));

exec("libs\\lib.cs");
import("std.class");
import("std.lifecycle");
import("std.events");
import("std.hud");

Class::create("KillFeed");
Class::use("KillFeed", "Lifecycle");
Class::use("KillFeed", "GameEvents");

// Obj::new("KillFeed", x, y)
function KillFeed::init(%this, %x, %y)
{
    Obj::set(%this, "fade", 8);                       // seconds a line stays up
    %panel = Obj::new("HudPanel", %x, %y, 260, 86, 0);   // text only, no background
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "lines", Obj::new("HudLines", %panel, 2, 2, 256, 6));
}

function KillFeed::onMissionChange(%this)
{
    HudLines::clear(Obj::get(%this, "lines"));
}

function KillFeed::onClientKilled(%this, %killer, %victim, %damageType)
{
    %text = HudText::color(2) @ HudText::escape(Client::getName(%killer))
          @ HudText::color(3) @ " killed "
          @ HudText::color(2) @ HudText::escape(Client::getName(%victim));
    HudLines::pushFading(Obj::get(%this, "lines"), %text, Obj::get(%this, "fade"));
}

function KillFeed::onClientTeamKilled(%this, %killer, %victim, %damageType)
{
    %text = HudText::color(2) @ HudText::escape(Client::getName(%killer))
          @ HudText::color(3) @ " team-killed "
          @ HudText::color(2) @ HudText::escape(Client::getName(%victim));
    HudLines::pushFading(Obj::get(%this, "lines"), %text, Obj::get(%this, "fade"));
}

function KillFeed::onClientSuicided(%this, %victim, %damageType)
{
    %text = HudText::color(2) @ HudText::escape(Client::getName(%victim))
          @ HudText::color(3) @ " died";
    HudLines::pushFading(Obj::get(%this, "lines"), %text, Obj::get(%this, "fade"));
}

$killfeed = Obj::new("KillFeed", 10, 120);
