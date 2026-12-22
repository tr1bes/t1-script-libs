// watch.cs  -  call a function when a variable changes.
//
//   import("std.watch");
//
//   function MyMod::changed(%name, %old, %new)
//   {
//       echo(%name @ " went from " @ %old @ " to " @ %new);
//   }
//
//   Watch::var("$MyMod::mode", "MyMod::changed");          // checks once a second
//   Watch::var("$pref::playerName", "MyMod::changed", 0.25);
//
//   Watch::stop("$MyMod::mode");     // stop watching one variable
//   Watch::stopAll();
//   Watch::count();                  // how many are being watched
//   Watch::list();                   // print them
//
// How it works: a timer reads the variable every so often and calls your function
// only when the value differs from the last time. A change that comes and goes
// between two checks is missed, and every watch costs a little time, so keep it
// to a handful of variables. The shortest time between checks is 0.1 seconds.
// Watching the same variable with the same function twice does nothing, so it is
// safe to run your script again.
//
// The variable name is text starting with $, such as "$MyMod::mode".

Class::create("WatchEntry");

function WatchEntry::init(%this, %name, %fn, %seconds)
{
    Obj::set(%this, "name", %name);
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "old", Watch::read(%name));
    Obj::set(%this, "timer", Timer::every(%this, "check", %seconds));
}

function WatchEntry::check(%this)
{
    %name = Obj::get(%this, "name");
    %new = Watch::read(%name);
    %old = Obj::get(%this, "old");
    if (%new != %old) {
        Obj::set(%this, "old", %new);
        Fn::call(Obj::get(%this, "fn"), %name, %old, %new);
    }
}

function WatchEntry::onDestroy(%this)
{
    Timer::cancel(Obj::get(%this, "timer"));
}

// the value of a variable given by name
function Watch::read(%name)
{
    return *%name;          // *%name is the variable %name names (no eval)
}

// the id of the watch for this variable (and function, if given), or ""
function Watch::find(%name, %fn)
{
    %n = Str::wordCount($Watch::Ids);
    for (%i = 0; %i < %n; %i++) {
        %id = getWord($Watch::Ids, %i);
        if (Str::eq(Obj::get(%id, "name"), %name)) {
            if (Str::isEmpty(%fn) || Str::eq(Obj::get(%id, "fn"), %fn)) {
                return %id;
            }
        }
    }
    return "";
}

function Watch::var(%name, %fn, %seconds)
{
    if (String::getSubStr(%name, 0, 1) != "$") {
        echo("Watch::var: '" @ %name @ "' is not a variable name (it should start with $)");
        return "";
    }
    if (String::len(%seconds) == 0) {
        %seconds = 1;
    }
    %have = Watch::find(%name, %fn);
    if (!Str::isEmpty(%have)) {
        return %have;
    }
    %id = Obj::new("WatchEntry", %name, %fn, %seconds);
    if (Str::isEmpty($Watch::Ids)) {
        $Watch::Ids = %id;
    }
    else {
        $Watch::Ids = $Watch::Ids @ " " @ %id;
    }
    return %id;
}

// Stop every watch on this variable.
function Watch::stop(%name)
{
    %n = Str::wordCount($Watch::Ids);
    %keep = "";
    for (%i = 0; %i < %n; %i++) {
        %id = getWord($Watch::Ids, %i);
        if (Str::eq(Obj::get(%id, "name"), %name)) {
            Obj::destroy(%id);
        }
        else if (Str::isEmpty(%keep)) {
            %keep = %id;
        }
        else {
            %keep = %keep @ " " @ %id;
        }
    }
    $Watch::Ids = %keep;
}

function Watch::stopAll()
{
    %n = Str::wordCount($Watch::Ids);
    for (%i = 0; %i < %n; %i++) {
        Obj::destroy(getWord($Watch::Ids, %i));
    }
    $Watch::Ids = "";
}

function Watch::count()
{
    return Str::wordCount($Watch::Ids);
}

function Watch::list()
{
    %n = Str::wordCount($Watch::Ids);
    echo("Watching " @ %n @ " variable(s):");
    for (%i = 0; %i < %n; %i++) {
        %id = getWord($Watch::Ids, %i);
        echo("  " @ Obj::get(%id, "name") @ " -> " @ Obj::get(%id, "fn") @ "  (now: " @ Obj::get(%id, "old") @ ")");
    }
}
