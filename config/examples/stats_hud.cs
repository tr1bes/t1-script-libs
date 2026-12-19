// stats_hud.cs  -  a ranked kills/deaths panel (the short version).
//
//   exec("examples\\stats_hud.cs");
//
// Needs the libraries installed (lib.cs loaded from autoexec.cs, see the README)
// and your HUD manager script (the one with Hud::New).
// Players appear after their first kill or death. The panel appears straight
// away if the play screen is open, otherwise when it next opens.
// Safe to run again. examples\\stats_hud_full.cs adds resets, a test mode and more.

import("std.class");
import("std.events");
import("std.map");
import("std.hud");

Class::create("StatsHud");

function StatsHud::init(%this)
{
    Obj::set(%this, "kills", Map::create());
    Obj::set(%this, "deaths", Map::create());
    Obj::set(%this, "box", Obj::named("StatsHudBox", "HudBox", 420, 8, 240, 160));
    HudBox::setTitle(Obj::get(%this, "box"), "Kills / deaths");
    // a second column of text, so the numbers line up (spaces do not: the font is not fixed width)
    Obj::set(%this, "kd", Obj::named("StatsHudKD", "HudLabel", Obj::get(Obj::get(%this, "box"), "panel"), 170, 28, 56, 118));
    Obj::Event(%this, "onClientKilled");
    Obj::Event(%this, "onClientDied");
}

function StatsHud::onClientKilled(%this, %killer)
{
    Map::incr(Obj::get(%this, "kills"), Client::getName(%killer));
}

function StatsHud::onClientDied(%this, %victim)
{
    %name = Client::getName(%victim);
    Map::incr(Obj::get(%this, "kills"), %name, 0);     // list them even with no kills
    Map::incr(Obj::get(%this, "deaths"), %name);
    StatsHud::draw(%this);
}

function StatsHud::draw(%this)
{
    %kills = Obj::get(%this, "kills");
    %deaths = Obj::get(%this, "deaths");
    Map::sortByValue(%kills);

    %text = "";
    %kd = "";
    for (%i = 0; %i < Map::size(%kills) && %i < 8; %i++) {
        %name = Map::keyAt(%kills, %i);
        %text = %text @ HudText::escape(%name) @ "\n";
        %kd = %kd @ Map::valueAt(%kills, %i) @ "/" @ Map::getOr(%deaths, %name, 0) @ "\n";
    }
    HudBox::setText(Obj::get(%this, "box"), %text);
    HudLabel::setText(Obj::get(%this, "kd"), %kd);
}

// running the script again brings back a box you closed with the x
HudBox::show(Obj::get(Obj::named("StatsHudApp", "StatsHud"), "box"));
