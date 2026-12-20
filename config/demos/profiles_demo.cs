// profiles_demo.cs  -  switch between named sets of settings.
//
//   exec("demos\\profiles_demo.cs");
//   ProfilesDemo::run();

import("std.profiles");

function ProfilesDemo::show(%label)
{
    echo(%label @ ": sens=" @ $ProfilesDemo::Sens @ " zoom=" @ $ProfilesDemo::Zoom @ " hud=" @ $ProfilesDemo::Hud);
}

function ProfilesDemo::run()
{
    $ProfilesDemo::Sens = 1;
    $ProfilesDemo::Zoom = "False";
    $ProfilesDemo::Hud = "full";

    Profiles::set("sniper", "$ProfilesDemo::Sens", 0.3);
    Profiles::set("sniper", "$ProfilesDemo::Zoom", "True");
    Profiles::set("close", "$ProfilesDemo::Sens", 1.5);        // "close" leaves zoom alone
    Profiles::set("hudoff", "$ProfilesDemo::Hud", "none");

    echo(Profiles::apply("sniper"));      // 2   (variables set)
    ProfilesDemo::show("sniper");         // sniper: sens=0.3 zoom=True hud=full
    Profiles::apply("close");
    ProfilesDemo::show("close");          // close: sens=1.5 zoom=True hud=full
    echo(Profiles::current());            // close

    // a profile made from the values right now
    Profiles::capture("mine", "$ProfilesDemo::Sens $ProfilesDemo::Hud");
    Profiles::apply("hudoff");
    ProfilesDemo::show("hudoff");         // hudoff: sens=1.5 zoom=True hud=none
    Profiles::apply("mine");
    ProfilesDemo::show("mine");           // mine: sens=1.5 zoom=True hud=full

    // a profile that is applied by itself when a map loads
    Profiles::byMap("Raindance", "sniper");
    GameEvents::fireMapLoaded(7, "Raindance", "CTF");
    ProfilesDemo::show("Raindance");      // Raindance: sens=0.3 zoom=True hud=full
    echo(Profiles::current());            // sniper
    Profiles::list();

    echo(Profiles::apply("nope"));        // Profile: no profile called 'nope'   then 0
    Profiles::remove("sniper");           // its map rule goes too
    echo(Profiles::exists("sniper"));     // 0
    Profiles::remove("close");
    Profiles::remove("hudoff");
    Profiles::remove("mine");
}
