// HealthHUD.acs.cs  -  shows a repair kit icon while you carry one, in place of the old
// HealthHUD.acs.cs. It updates when the game says an item came, went or was used, so
// nothing runs in between. Keep hkit.png where it was (modules/HealthHUD/hkit.png).
// Safe to run again.

import("std.class");
import("std.events");
import("std.item");
import("std.hud");

Class::create("HealthHUD");

function HealthHUD::init(%this)
{
    Obj::set(%this, "box", Obj::named("HealthHudBox", "HudBox", 0, 0, 67, 53, 1));
    Obj::Event(%this, "onItemReceived", "HealthHUD::update");
    Obj::Event(%this, "onItemDropped", "HealthHUD::update");
    Obj::Event(%this, "onItemUsed", "HealthHUD::update");
    Obj::Event(%this, "onPlayGui", "HealthHUD::update");
    HealthHUD::update(%this);
}

function HealthHUD::update(%this)
{
    if (Item::has("Repair Kit")) {
        HudBox::setText(Obj::get(%this, "box"), HudText::image("modules/HealthHUD/hkit.png", 16, 12));
    }
    else {
        HudBox::clear(Obj::get(%this, "box"));
    }
}

Obj::named("HealthHUDApp", "HealthHUD");
