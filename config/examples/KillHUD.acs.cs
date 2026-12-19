// KillHUD.acs.cs  -  a small feed of the last five kills, in place of the old killhud.acs.cs.
//
//   Disc = [DISC], blaster = [BLASTER] and so on; your team's names use font 0, the other
//   team's use font 1, and the weapon uses font 2. Safe to run again.

import("std.class");
import("std.events");
import("std.hud");

Class::create("KillHUD");

function KillHUD::init(%this)
{
    %panel = Obj::named("KillHudPanel", "HudPanel", 330, 100, 350, 72, 1);
    Obj::set(%this, "lines", Obj::named("KillHudLines", "HudLines", %panel, 6, 2, 338, 5));
    Obj::Event(%this, "onClientKilled", "KillHUD::killed");
    Obj::Event(%this, "onClientTeamKilled", "KillHUD::teamKilled");
    Obj::Event(%this, "onClientSuicided", "KillHUD::suicided");
    Obj::Event(%this, "onConnectionAccepted", "KillHUD::clear");
    Obj::Event(%this, "onMissionChange", "KillHUD::clear");
}

// a player's name, in the team's color
function KillHUD::who(%cl)
{
    %font = 1;
    if (Client::getTeam(%cl) == Team::Friendly()) {
        %font = 0;
    }
    return HudText::color(%font) @ HudText::escape(Client::getName(%cl));
}

function KillHUD::killed(%this, %killer, %victim, %damageType)
{
    %weapon = String::toUpper(%damageType);
    if (%weapon == "EXPLOSIVE") {
        %weapon = "EXPLO";
    }
    %weapon = "[" @ %weapon @ "]";
    if (%killer == %victim || String::len(Client::getName(%killer)) == 0) {
        KillHUD::add(%this, KillHUD::who(%victim) @ HudText::color(1) @ " : " @ %weapon);
        return;
    }
    KillHUD::add(%this, KillHUD::who(%killer) @ " " @ HudText::color(2) @ %weapon @ " " @ KillHUD::who(%victim));
}

function KillHUD::teamKilled(%this, %killer, %victim)
{
    KillHUD::add(%this, KillHUD::who(%killer) @ " " @ HudText::color(2) @ "[TEAMKILLED] " @ KillHUD::who(%victim));
}

function KillHUD::suicided(%this, %victim)
{
    KillHUD::add(%this, KillHUD::who(%victim) @ HudText::color(1) @ " : [SUICIDE]");
}

function KillHUD::add(%this, %line)
{
    HudLines::push(Obj::get(%this, "lines"), %line);
}

function KillHUD::clear(%this)
{
    HudLines::clear(Obj::get(%this, "lines"));
}

Obj::named("KillHUDApp", "KillHUD");
