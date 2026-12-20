// when_demo.cs  -  "when this happens, do that". Takes about five seconds.
//
//   exec("demos\\when_demo.cs");
//   WhenDemo::run();
//
// No server needed: it fires the game's events by hand, as if you were client 7. The "run"
// action calls WhenDemo::say with the trigger's values, so you can see what each one gets.
// Toast needs the HUD manager (a line appears on screen); the sound is "crash".

import("std.when");

// To put the toast near the bottom of the screen, set these before the first toast
// (pixels from the top left; this example is for a 2560 x 1440 screen):
//   $Toast::Lines = 1;  $Toast::X = 1060;  $Toast::Y = 1240;

// turns a client number into a name, so no server is needed
function WhenDemo::name(%cl)
{
    if (%cl == 7) { return "Zed"; }
    if (%cl == 9) { return "Ana"; }
    return "Bob";
}

function WhenDemo::say(%a, %b, %c, %d)
{
    echo("run: [" @ %a @ "] [" @ %b @ "] [" @ %c @ "] [" @ %d @ "]");
}

function WhenDemo::tick()
{
    echo("tick");
}

function WhenDemo::run()
{
    $When::NameFn = "WhenDemo::name";
    $GameEvents::Me = 7;
    When::clear();

    // your kills and deaths
    When::onMyKill("run", "WhenDemo::say");
    When::onMyDeath("run", "WhenDemo::say");
    GameEvents::fireClientKilled(7, 9, "Disc");        // run: [Ana] [Disc] [] []
    GameEvents::fireClientKilled(9, 7, "Plasma");      // run: [Ana] [Plasma] [] []

    // text in a toast, and a sound
    When::onMyKill("toast", "{victim} down with the {weapon}");
    When::onMyKill("sound", "crash");
    GameEvents::fireClientKilled(7, 9, "Disc");        // run: [Ana] [Disc] [] []   a toast "Ana down with the Disc", and a crash
    echo(Toast::count());                              // 1

    // the same rule again is not added twice
    echo(When::onMyKill("run", "WhenDemo::say"));      // 0   (the rule number it already has)
    echo(When::count());                               // 4

    // flags: {player} and {team}
    When::onFlagCap("run", "WhenDemo::say");
    GameEvents::fireFlagCap(0, 9);                     // run: [Ana] [the name of team 0] [] []

    // server text, with your own {names}
    When::onMessage("{shooter} captured the flag", "run", "WhenDemo::say");
    Listen::feed("Zed captured the flag");             // run: [Zed] [] [] []

    // a variable changes
    $WhenDemo::Mode = "idle";
    When::onChange("$WhenDemo::Mode", "run", "WhenDemo::say");
    Schedule::Add("$WhenDemo::Mode = \"playing\";", 1);
    // after about 1.5 seconds:  run: [$WhenDemo::Mode] [idle] [playing] []

    // a repeating rule
    When::every(1, "run", "WhenDemo::tick");
    // tick   after 1, 2 and 3 seconds

    // switching rules off and on
    When::off(0);
    GameEvents::fireClientKilled(7, 9, "Disc");        // rule 0 is off, so its line is missing
    When::on(0);

    When::list();

    Schedule::Add("WhenDemo::done();", 3.5);
}

function WhenDemo::done()
{
    When::clear();
    echo(When::count());                               // 0
    $When::NameFn = "";
    $GameEvents::Me = "";
    echo("done");
}
