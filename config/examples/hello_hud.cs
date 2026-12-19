// hello_hud.cs  -  the smallest HUD: a box that shows who killed whom.
//
//   exec("examples\\hello_hud.cs");
//
// Needs the libraries installed (lib.cs loaded from autoexec.cs, see the README)
// and your HUD manager script (the one with Hud::New).
// The box appears straight away if the play screen is open, otherwise when it
// next opens. Safe to run again.

import("std.hud");
import("std.events");

$HelloHud = Obj::named("HelloHud", "HudBox", 400, 8, 260, 80);
HudBox::show($HelloHud);        // running the script again brings back a box you closed with the x
HudBox::setTitle($HelloHud, "Last kill");
Obj::Event($HelloHud, "onClientKilled", "HelloHud::kill");

function HelloHud::kill(%this, %killer, %victim)
{
    HudBox::setText(%this, Client::getName(%killer) @ " killed " @ Client::getName(%victim));
}
