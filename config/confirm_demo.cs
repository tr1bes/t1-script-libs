// confirm_demo.cs  -  a yes / no box. Needs your HUD manager script.
//
//   exec("confirm_demo.cs");
//   ConfirmDemo::run();
//
// A box appears. Up and down move, space picks, escape closes it. Picking Yes
// prints "yes, 7" and picking No prints "no, 7". You can also drive it by hand:
//   KeyMenu::keySelect();    picks Yes

import("std.confirm");

function ConfirmDemo::yes(%arg)
{
    echo("yes, " @ %arg);
}

function ConfirmDemo::no(%arg)
{
    echo("no, " @ %arg);
}

function ConfirmDemo::run()
{
    Confirm::ask("Reset all stats?", "ConfirmDemo::yes", "ConfirmDemo::no", 7);
}
