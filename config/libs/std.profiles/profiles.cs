// profiles.cs  -  named sets of variable values, and switching between them.
//
//   import("std.profiles");
//
//   Profiles::set("sniper", "$pref::Sens", 0.3);          // a profile is a list of variable = value
//   Profiles::set("sniper", "$pref::Zoom", "True");
//   Profiles::set("close", "$pref::Sens", 1.0);
//   Profiles::set("close", "$pref::Zoom", "False");
//
//   Profiles::apply("sniper");                    // sets every variable in it; returns how many
//   Profiles::byMap("Raindance", "sniper");       // applied by itself whenever that map loads
//
//   Profiles::capture("mine", "$pref::Sens $pref::Zoom");   // a profile from the values right now
//   Profiles::current()        the one applied last ("" if none)
//   Profiles::exists("sniper") 1 or 0
//   Profiles::list()           prints every profile and map rule
//   Profiles::remove("sniper") forget a profile (and the map rules that use it)
//   Profiles::noMap("Raindance")   remove a map rule
//
// A profile only sets the variables you put in it, so profiles can overlap. Use $pref::
// variables (see std.settings) to have the values remembered between games. Values are
// text or numbers and must not contain a double quote. Names, variables and map names
// are not case sensitive. Define your profiles in a script that runs at every start:
// the definitions are not saved, only the values the variables end up with.

function Profiles::count()
{
    return $Profiles::N + 0;
}

function Profiles::index(%name)
{
    for (%i = 0; %i < $Profiles::N; %i++) {
        if (Str::eq($Profiles::Name[%i], %name)) {
            return %i;
        }
    }
    return -1;
}

function Profiles::exists(%name)
{
    if (Profiles::index(%name) == -1) {
        return 0;
    }
    return 1;
}

function Profiles::current()
{
    return $Profiles::Current;
}

function Profiles::read(%var)
{
    eval("$Profiles::Tmp = " @ %var @ ";");
    return $Profiles::Tmp;
}

function Profiles::write(%var, %value)
{
    eval(%var @ " = \"" @ %value @ "\";");
}

// the profile's slot number, made if it is new
function Profiles::slot(%name)
{
    %i = Profiles::index(%name);
    if (%i == -1) {
        %i = Profiles::count();
        $Profiles::Name[%i] = %name;
        $Profiles::VarN[%i] = 0;
        $Profiles::N = %i + 1;
    }
    return %i;
}

function Profiles::set(%name, %var, %value)
{
    %i = Profiles::slot(%name);
    for (%j = 0; %j < $Profiles::VarN[%i]; %j++) {
        if (Str::eq($Profiles::Var[%i @ "_" @ %j], %var)) {
            $Profiles::Val[%i @ "_" @ %j] = %value;
            return %j;
        }
    }
    %j = $Profiles::VarN[%i];
    $Profiles::Var[%i @ "_" @ %j] = %var;
    $Profiles::Val[%i @ "_" @ %j] = %value;
    $Profiles::VarN[%i] = %j + 1;
    return %j;
}

// a profile made from what the variables hold right now. %vars is a list of names
// separated by spaces.
function Profiles::capture(%name, %vars)
{
    %n = Str::wordCount(%vars);
    for (%k = 0; %k < %n; %k++) {
        %v = getWord(%vars, %k);
        Profiles::set(%name, %v, Profiles::read(%v));
    }
    return %n;
}

function Profiles::apply(%name)
{
    %i = Profiles::index(%name);
    if (%i == -1) {
        echo("Profiles: no profile called '" @ %name @ "'");
        return 0;
    }
    for (%j = 0; %j < $Profiles::VarN[%i]; %j++) {
        Profiles::write($Profiles::Var[%i @ "_" @ %j], $Profiles::Val[%i @ "_" @ %j]);
    }
    $Profiles::Current = $Profiles::Name[%i];
    return $Profiles::VarN[%i];
}

function Profiles::remove(%name)
{
    %i = Profiles::index(%name);
    if (%i == -1) {
        return 0;
    }
    // move the last profile into this slot
    %last = Profiles::count() - 1;
    if (%i != %last) {
        $Profiles::Name[%i] = $Profiles::Name[%last];
        $Profiles::VarN[%i] = $Profiles::VarN[%last];
        for (%j = 0; %j < $Profiles::VarN[%i]; %j++) {
            $Profiles::Var[%i @ "_" @ %j] = $Profiles::Var[%last @ "_" @ %j];
            $Profiles::Val[%i @ "_" @ %j] = $Profiles::Val[%last @ "_" @ %j];
        }
    }
    $Profiles::N = %last;
    // the map rules that used it
    for (%m = $Profiles::MapN - 1; %m >= 0; %m--) {
        if (Str::eq($Profiles::MapProfile[%m], %name)) {
            Profiles::dropRule(%m);
        }
    }
    if (Str::eq($Profiles::Current, %name)) {
        $Profiles::Current = "";
    }
    return 1;
}

// ------------------------------------------------------------
// By map
// ------------------------------------------------------------

function Profiles::rule(%map)
{
    for (%m = 0; %m < $Profiles::MapN; %m++) {
        if (Str::eq($Profiles::MapName[%m], %map)) {
            return %m;
        }
    }
    return -1;
}

function Profiles::byMap(%map, %name)
{
    %m = Profiles::rule(%map);
    if (%m == -1) {
        %m = $Profiles::MapN + 0;
        $Profiles::MapN = %m + 1;
        $Profiles::MapName[%m] = %map;
    }
    $Profiles::MapProfile[%m] = %name;
    return %m;
}

function Profiles::dropRule(%m)
{
    %last = $Profiles::MapN - 1;
    $Profiles::MapName[%m] = $Profiles::MapName[%last];
    $Profiles::MapProfile[%m] = $Profiles::MapProfile[%last];
    $Profiles::MapN = %last;
}

function Profiles::noMap(%map)
{
    %m = Profiles::rule(%map);
    if (%m == -1) {
        return 0;
    }
    Profiles::dropRule(%m);
    return 1;
}

// the profile set for a map, or ""
function Profiles::forMap(%map)
{
    %m = Profiles::rule(%map);
    if (%m == -1) {
        return "";
    }
    return $Profiles::MapProfile[%m];
}

function Profiles::list()
{
    echo("Profiles (" @ Profiles::count() @ "):");
    for (%i = 0; %i < Profiles::count(); %i++) {
        %line = "  " @ $Profiles::Name[%i] @ ":";
        for (%j = 0; %j < $Profiles::VarN[%i]; %j++) {
            %line = %line @ " " @ $Profiles::Var[%i @ "_" @ %j] @ "=" @ $Profiles::Val[%i @ "_" @ %j];
        }
        echo(%line);
    }
    for (%m = 0; %m < $Profiles::MapN; %m++) {
        echo("  map " @ $Profiles::MapName[%m] @ " -> " @ $Profiles::MapProfile[%m]);
    }
    echo("  current: [" @ $Profiles::Current @ "]");
}

// ------------------------------------------------------------
// A map loads
// ------------------------------------------------------------

Class::create("ProfilesTracker");

function ProfilesTracker::init(%this)
{
    Obj::Event(%this, "onMapLoaded");
}

function ProfilesTracker::onMapLoaded(%this, %name, %type)
{
    %p = Profiles::forMap(%name);
    if (String::len(%p) > 0) {
        Profiles::apply(%p);
    }
}

Obj::named("ProfilesApp", "ProfilesTracker");
