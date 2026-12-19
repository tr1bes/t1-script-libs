// KillNotify.acs.cs  -  a sound when you kill someone, another when you kill a teammate.
// In place of the old KillNotify.acs.cs. Safe to run again.

import("std.class");
import("std.events");

Class::create("KillNotify");

function KillNotify::init(%this)
{
    Obj::Event(%this, "onMyKill", "KillNotify::kill");
    Obj::Event(%this, "onMyTeamKill", "KillNotify::teamKill");
}

function KillNotify::kill(%this)     { localSound(whit); }
function KillNotify::teamKill(%this) { localSound(wbleep); }

Obj::named("KillNotifyApp", "KillNotify");
