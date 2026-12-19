// scripts_demo.cs  -  the script manager. Run it in a game.
//
//   exec("scripts_demo.cs");
//   ScriptsDemo::run();
//
// A list of your Modules scripts opens. Up and down move, space or a click turns one on
// or off, escape closes it. F10 opens and closes it again. A script you turn off stays
// off from the next start, if autoexec.cs has  import("std.scripts");  above its
// Autoload("Modules/*.acs.cs") line. Run ScriptsDemo::show(); to see the saved list.

import("std.scripts");

function ScriptsDemo::run()
{
    Scripts::openKey("f10");
    Scripts::open();
}

function ScriptsDemo::show()
{
    echo("off list: [" @ $Scripts::OffList @ "]");
}
