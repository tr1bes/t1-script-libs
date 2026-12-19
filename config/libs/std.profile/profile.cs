// profile.cs  -  named sets of variable values, and switching between them.
//
//   import("std.profile");
//
//   Profile::set("sniper", "$pref::Sens", 0.3);          // a profile is a list of variable = value
//   Profile::set("sniper", "$pref::Zoom", "True");
//   Profile::set("close", "$pref::Sens", 1.0);
//   Profile::set("close", "$pref::Zoom", "False");
//
//   Profile::apply("sniper");                    // sets every variable in it; returns how many
//   Profile::byMap("Raindance", "sniper");       // applied by itself whenever that map loads
//
//   Profile::capture("mine", "$pref::Sens $pref::Zoom");   // a profile from the values right now
//   Profile::current()        the one applied last ("" if none)
//   Profile::exists("sniper") 1 or 0
//   Profile::list()           prints every profile and map rule
//   Profile::remove("sniper") forget a profile (and the map rules that use it)
//   Profile::noMap("Raindance")   remove a map rule
//
// A profile only sets the variables you put in it, so profiles can overlap. Use $pref::
// variables (see std.settings) to have the values remembered between games. Values are
// text or numbers and must not contain a double quote. Names, variables and map names
// are not case sensitive. Define your profiles in a script that runs at every start:
// the definitions are not saved, only the values the variables end up with.

function Profile::count()
{
    return $Profile::N + 0;
}

function Profile::index(%name)
{
    for (%i = 0; %i < $Profile::N; %i++) {
        if (Str::eq($Profile::Name[%i], %name)) {
            return %i;
        }
    }
    return -1;
}

function Profile::exists(%name)
{
    if (Profile::index(%name) == -1) {
        return 0;
    }
    return 1;
}

function Profile::current()
{
    return $Profile::Current;
}

function Profile::read(%var)
{
    eval("$Profile::Tmp = " @ %var @ ";");
    return $Profile::Tmp;
}

function Profile::write(%var, %value)
{
    eval(%var @ " = \"" @ %value @ "\";");
}

// the profile's slot number, made if it is new
function Profile::slot(%name)
{
    %i = Profile::index(%name);
    if (%i == -1) {
        %i = Profile::count();
        $Profile::Name[%i] = %name;
        $Profile::VarN[%i] = 0;
        $Profile::N = %i + 1;
    }
    return %i;
}

function Profile::set(%name, %var, %value)
{
    %i = Profile::slot(%name);
    for (%j = 0; %j < $Profile::VarN[%i]; %j++) {
        if (Str::eq($Profile::Var[%i @ "_" @ %j], %var)) {
            $Profile::Val[%i @ "_" @ %j] = %value;
            return %j;
        }
    }
    %j = $Profile::VarN[%i];
    $Profile::Var[%i @ "_" @ %j] = %var;
    $Profile::Val[%i @ "_" @ %j] = %value;
    $Profile::VarN[%i] = %j + 1;
    return %j;
}

// a profile made from what the variables hold right now. %vars is a list of names
// separated by spaces.
function Profile::capture(%name, %vars)
{
    %n = Str::wordCount(%vars);
    for (%k = 0; %k < %n; %k++) {
        %v = getWord(%vars, %k);
        Profile::set(%name, %v, Profile::read(%v));
    }
    return %n;
}

function Profile::apply(%name)
{
    %i = Profile::index(%name);
    if (%i == -1) {
        echo("Profile: no profile called '" @ %name @ "'");
        return 0;
    }
    for (%j = 0; %j < $Profile::VarN[%i]; %j++) {
        Profile::write($Profile::Var[%i @ "_" @ %j], $Profile::Val[%i @ "_" @ %j]);
    }
    $Profile::Current = $Profile::Name[%i];
    return $Profile::VarN[%i];
}

function Profile::remove(%name)
{
    %i = Profile::index(%name);
    if (%i == -1) {
        return 0;
    }
    // move the last profile into this slot
    %last = Profile::count() - 1;
    if (%i != %last) {
        $Profile::Name[%i] = $Profile::Name[%last];
        $Profile::VarN[%i] = $Profile::VarN[%last];
        for (%j = 0; %j < $Profile::VarN[%i]; %j++) {
            $Profile::Var[%i @ "_" @ %j] = $Profile::Var[%last @ "_" @ %j];
            $Profile::Val[%i @ "_" @ %j] = $Profile::Val[%last @ "_" @ %j];
        }
    }
    $Profile::N = %last;
    // the map rules that used it
    for (%m = $Profile::MapN - 1; %m >= 0; %m--) {
        if (Str::eq($Profile::MapProfile[%m], %name)) {
            Profile::dropRule(%m);
        }
    }
    if (Str::eq($Profile::Current, %name)) {
        $Profile::Current = "";
    }
    return 1;
}

// ------------------------------------------------------------
// By map
// ------------------------------------------------------------

function Profile::rule(%map)
{
    for (%m = 0; %m < $Profile::MapN; %m++) {
        if (Str::eq($Profile::MapName[%m], %map)) {
            return %m;
        }
    }
    return -1;
}

function Profile::byMap(%map, %name)
{
    %m = Profile::rule(%map);
    if (%m == -1) {
        %m = $Profile::MapN + 0;
        $Profile::MapN = %m + 1;
        $Profile::MapName[%m] = %map;
    }
    $Profile::MapProfile[%m] = %name;
    return %m;
}

function Profile::dropRule(%m)
{
    %last = $Profile::MapN - 1;
    $Profile::MapName[%m] = $Profile::MapName[%last];
    $Profile::MapProfile[%m] = $Profile::MapProfile[%last];
    $Profile::MapN = %last;
}

function Profile::noMap(%map)
{
    %m = Profile::rule(%map);
    if (%m == -1) {
        return 0;
    }
    Profile::dropRule(%m);
    return 1;
}

// the profile set for a map, or ""
function Profile::forMap(%map)
{
    %m = Profile::rule(%map);
    if (%m == -1) {
        return "";
    }
    return $Profile::MapProfile[%m];
}

function Profile::list()
{
    echo("Profiles (" @ Profile::count() @ "):");
    for (%i = 0; %i < Profile::count(); %i++) {
        %line = "  " @ $Profile::Name[%i] @ ":";
        for (%j = 0; %j < $Profile::VarN[%i]; %j++) {
            %line = %line @ " " @ $Profile::Var[%i @ "_" @ %j] @ "=" @ $Profile::Val[%i @ "_" @ %j];
        }
        echo(%line);
    }
    for (%m = 0; %m < $Profile::MapN; %m++) {
        echo("  map " @ $Profile::MapName[%m] @ " -> " @ $Profile::MapProfile[%m]);
    }
    echo("  current: [" @ $Profile::Current @ "]");
}

// ------------------------------------------------------------
// A map loads
// ------------------------------------------------------------

Class::create("ProfileTracker");

function ProfileTracker::init(%this)
{
    Obj::Event(%this, "onMapLoaded");
}

function ProfileTracker::onMapLoaded(%this, %name, %type)
{
    %p = Profile::forMap(%name);
    if (String::len(%p) > 0) {
        Profile::apply(%p);
    }
}

Obj::named("ProfileApp", "ProfileTracker");
