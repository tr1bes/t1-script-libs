// scripts_demo.cs  -  the script manager. Run it in a game.
//
//   exec("demos\\scripts_demo.cs");
//   ScriptsDemo::run();
//
// A window of your Modules scripts opens, sorted A to Z in two columns. Click one to turn
// it on or off. F10 opens and closes it again. A script you turn off stays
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
