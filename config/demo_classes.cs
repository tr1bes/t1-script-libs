// demo_classes.cs  -  classes, inheritance, mixins and the matcher, loaded through import().
// Run:   exec("demo_classes.cs");   Demo::run();
// Everything prints with echo, so you can watch it work in the console.
// Adjust the exec paths if you keep these files in a subfolder.

exec("libs\\lib.cs");
import("std.class");
import("std.lifecycle");
import("std.matcher");

// ------------------------------------------------------------
// Plain classes and inheritance
// ------------------------------------------------------------
Class::create("Vehicle");

function Vehicle::init(%this, %name)
{
    Obj::set(%this, "name", %name);
    Obj::set(%this, "speed", 0);
}

function Vehicle::boost(%this, %amt)
{
    Obj::set(%this, "speed", Obj::get(%this, "speed") + %amt);
}

function Vehicle::describe(%this)
{
    return Obj::get(%this, "name") @ " @ " @ Obj::get(%this, "speed");
}

Class::extend("Hoverbike", "Vehicle");

// overrides boost, then calls the parent version
function Hoverbike::boost(%this, %amt)
{
    Obj::super("Hoverbike", %this, "boost", %amt * 2);
}

// ------------------------------------------------------------
// A mixin of your own
// ------------------------------------------------------------
Mixin::create("Logger");

function Logger::log(%this, %msg)
{
    echo("[" @ Obj::className(%this) @ "] " @ %msg);
}

Class::use("Hoverbike", "Logger");

// ------------------------------------------------------------
// A class driven by the Lifecycle and Matcher mixins
// ------------------------------------------------------------
Class::create("FlagWatch");
Class::use("FlagWatch", "Lifecycle");
Class::use("FlagWatch", "Matcher");

function FlagWatch::onConnect(%this)
{
    echo("FlagWatch: connected, resetting");
    FlagWatch::reset(%this);
}

function FlagWatch::onMapLoaded(%this)
{
    FlagWatch::reset(%this);
}

function FlagWatch::reset(%this)
{
    Obj::set(%this, "carrierRed", "");
    Obj::set(%this, "carrierBlue", "");
    FlagWatch::show(%this);
}

function FlagWatch::onTaken(%this, %player, %team)
{
    Obj::set(%this, "carrier" @ %team, %player);
    FlagWatch::show(%this);
}

function FlagWatch::onLost(%this, %player, %team)
{
    Obj::set(%this, "carrier" @ %team, "");
    FlagWatch::show(%this);
}

function FlagWatch::who(%this, %team)
{
    %w = Obj::get(%this, "carrier" @ %team);
    if (Str::isEmpty(%w)) {
        return "at base";
    }
    return %w;
}

function FlagWatch::show(%this)
{
    echo("  Red: " @ FlagWatch::who(%this, "Red") @ "   Blue: " @ FlagWatch::who(%this, "Blue"));
}

Matcher::add("FlagWatch", "{player} took the {team} flag",     "onTaken");
Matcher::add("FlagWatch", "{player} dropped the {team} flag",  "onLost");
Matcher::add("FlagWatch", "{player} captured the {team} flag", "onLost");

// ------------------------------------------------------------
// Run it
// ------------------------------------------------------------
function Demo::run()
{
    echo("--- inheritance ---");
    %b = Obj::new("Hoverbike", "Zed");
    Obj::send(%b, "boost", 5);
    echo(Obj::send(%b, "describe"));              // expect: Zed @ 10

    echo("--- mixin on a class ---");
    Obj::send(%b, "log", "hello from a mixin");   // expect: [Hoverbike] hello ...

    echo("--- lifecycle + matcher ---");
    %w = Obj::new("FlagWatch");
    Lifecycle::fireConnect();                     // expect: FlagWatch: connected ...
    Matcher::feed("Zed took the Red flag");       // expect: Red: Zed   Blue: at base
    Matcher::feed("Zed captured the Red flag");   // expect: both at base

    echo("--- cleanup ---");
    Obj::destroy(%b);
    Obj::destroy(%w);
    echo("instances left: " @ $Obj::Count);       // expect: 0
}
