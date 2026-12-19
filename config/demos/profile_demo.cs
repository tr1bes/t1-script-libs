// profile_demo.cs  -  switch between named sets of settings.
//
//   exec("demos\\profile_demo.cs");
//   ProfileDemo::run();

import("std.profile");

function ProfileDemo::show(%label)
{
    echo(%label @ ": sens=" @ $ProfileDemo::Sens @ " zoom=" @ $ProfileDemo::Zoom @ " hud=" @ $ProfileDemo::Hud);
}

function ProfileDemo::run()
{
    $ProfileDemo::Sens = 1;
    $ProfileDemo::Zoom = "False";
    $ProfileDemo::Hud = "full";

    Profile::set("sniper", "$ProfileDemo::Sens", 0.3);
    Profile::set("sniper", "$ProfileDemo::Zoom", "True");
    Profile::set("close", "$ProfileDemo::Sens", 1.5);        // "close" leaves zoom alone
    Profile::set("hudoff", "$ProfileDemo::Hud", "none");

    echo(Profile::apply("sniper"));      // 2   (variables set)
    ProfileDemo::show("sniper");         // sniper: sens=0.3 zoom=True hud=full
    Profile::apply("close");
    ProfileDemo::show("close");          // close: sens=1.5 zoom=True hud=full
    echo(Profile::current());            // close

    // a profile made from the values right now
    Profile::capture("mine", "$ProfileDemo::Sens $ProfileDemo::Hud");
    Profile::apply("hudoff");
    ProfileDemo::show("hudoff");         // hudoff: sens=1.5 zoom=True hud=none
    Profile::apply("mine");
    ProfileDemo::show("mine");           // mine: sens=1.5 zoom=True hud=full

    // a profile that is applied by itself when a map loads
    Profile::byMap("Raindance", "sniper");
    GameEvents::fireMapLoaded(7, "Raindance", "CTF");
    ProfileDemo::show("Raindance");      // Raindance: sens=0.3 zoom=True hud=full
    echo(Profile::current());            // sniper
    Profile::list();

    echo(Profile::apply("nope"));        // Profile: no profile called 'nope'   then 0
    Profile::remove("sniper");           // its map rule goes too
    echo(Profile::exists("sniper"));     // 0
    Profile::remove("close");
    Profile::remove("hudoff");
    Profile::remove("mine");
}
