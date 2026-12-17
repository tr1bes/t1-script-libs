// hello_hud.cs  -  the smallest HUD: a box that shows who killed whom.
//
//   exec("examples\\hello_hud.cs");
//
// Needs your HUD manager script (the one with Hud::New) to be loaded.
// Running it in a game already? Also run  HudBox::attach($HelloHud);  or just
// reopen the play screen. Safe to run again.

exec("libs\\lib.cs");
import("std.hud");
import("std.events");

$HelloHud = Obj::named("HelloHud", "HudBox", 440, 8, 200, 40);
Obj::Event($HelloHud, "onClientKilled", "HelloHud::kill");

function HelloHud::kill(%this, %killer, %victim)
{
    HudBox::setText(%this, Client::getName(%killer) @ " killed " @ Client::getName(%victim));
}
