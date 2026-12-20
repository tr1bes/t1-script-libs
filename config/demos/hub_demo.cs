// hub_demo.cs  -  one list for all your panels.
//
//   exec("demos\hub_demo.cs");
//   HubDemo::run();
//
// Opens the list on screen. Up and down choose, space opens a panel, escape closes. It adds
// one panel of its own ("Say hello"); Scripts, Settings and When rules show too if loaded.
// It also binds F7 to open and close the list. Needs the HUD manager.

import("std.hub");
import("std.scripts");
import("std.when");

function HubDemo::hello()
{
    echo("hello from the hub");
}

function HubDemo::run()
{
    Hub::add("Say hello", "HubDemo::hello");
    Hub::openKey("F7");
    Hub::open();
}
