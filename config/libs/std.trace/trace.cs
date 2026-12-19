// trace.cs  -  print every call to a function, with its arguments and its result.
//
//   import("std.trace");
//
//   Trace::on("PlayerStats::get", "name stat");     // the target's parameter names
//   PlayerStats::get("Zed", "kills");
//       trace: -> PlayerStats::get(Zed, kills)
//       trace: <- PlayerStats::get(Zed, kills) = 5
//   Trace::off("PlayerStats::get");
//
// You give the names of the target's parameters (without the %), in order, because
// a hook must have the same parameters as the function it hooks (see std.hook).
// A function with no parameters needs none:   Trace::on("Match::map");
//
// Trace::off(target)        stop tracing one function
// Trace::offAll()           stop tracing everything
// Trace::count(target)      how many times it has been called while traced
// Trace::list()             print what is being traced
//
// How it works: Trace builds two small hook functions for the target from the
// parameter names (one runs before, one after) and attaches them with std.hook.
// If your game cannot define a function from text with eval, Trace says so and does
// nothing; tests\probe.cs checks this (section 12g).
//
// Built-in engine functions have no names for their parameters, so tracing one
// shows only what the game passes along; for those the arguments may be missing.
// Trace works best on your own functions and on the libraries.

function Trace::n()
{
    if (String::len($Trace::N) == 0) {
        return 0;
    }
    return $Trace::N;
}

function Trace::indexOf(%target)
{
    %n = Trace::n();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Trace::Target[%i], %target)) {
            return %i;
        }
    }
    return -1;
}

function Trace::isOn(%target)
{
    if (Trace::indexOf(%target) >= 0) {
        return 1;
    }
    return 0;
}

// "name stat"  ->  "%name, %stat"
function Trace::paramList(%names)
{
    %names = String::Replace(%names, "%", "");
    %out = "";
    %n = Str::wordCount(%names);
    for (%i = 0; %i < %n; %i++) {
        if (%i > 0) {
            %out = %out @ ", ";
        }
        %out = %out @ "%" @ getWord(%names, %i);
    }
    return %out;
}

// "name stat"  ->  %name @ ", " @ %stat    (code text that joins them for printing)
function Trace::shownList(%names)
{
    %names = String::Replace(%names, "%", "");
    %n = Str::wordCount(%names);
    if (%n == 0) {
        return "\"\"";
    }
    %out = "";
    for (%i = 0; %i < %n; %i++) {
        if (%i > 0) {
            %out = %out @ " @ \", \" @ ";
        }
        %out = %out @ "%" @ getWord(%names, %i);
    }
    return %out;
}

function Trace::on(%target, %names)
{
    if (Trace::isOn(%target)) {
        Trace::off(%target);
    }
    $Trace::NextId = $Trace::NextId + 1;
    %id = $Trace::NextId;
    %before = "Trace::b" @ %id;
    %after = "Trace::a" @ %id;
    %params = Trace::paramList(%names);
    %shown = Trace::shownList(%names);

    eval("function " @ %before @ "(" @ %params @ ") { Trace::enter(\"" @ %target @ "\", " @ %shown @ "); }");
    eval("function " @ %after @ "(" @ %params @ ") { Trace::leave(\"" @ %target @ "\", " @ %shown @ ", %ret); }");
    if (!isFunction(%before) || !isFunction(%after)) {
        echo("std.trace: this game could not define a function from text with eval, so tracing is not available.");
        return 0;
    }
    Hook::before(%target, %before);
    Hook::after(%target, %after);

    %i = Trace::n();
    $Trace::N = %i + 1;
    $Trace::Target[%i] = %target;
    $Trace::Before[%i] = %before;
    $Trace::After[%i] = %after;
    $Trace::Calls[%target] = 0;
    return 1;
}

function Trace::enter(%target, %args)
{
    $Trace::Calls[%target] = $Trace::Calls[%target] + 1;
    echo("trace: -> " @ %target @ "(" @ %args @ ")");
}

function Trace::leave(%target, %args, %ret)
{
    echo("trace: <- " @ %target @ "(" @ %args @ ") = " @ %ret);
}

function Trace::off(%target)
{
    %i = Trace::indexOf(%target);
    if (%i < 0) {
        return 0;
    }
    Hook::remove($Trace::Before[%i]);
    Hook::remove($Trace::After[%i]);
    %last = Trace::n() - 1;
    if (%i != %last) {
        $Trace::Target[%i] = $Trace::Target[%last];
        $Trace::Before[%i] = $Trace::Before[%last];
        $Trace::After[%i] = $Trace::After[%last];
    }
    $Trace::Target[%last] = "";
    $Trace::Before[%last] = "";
    $Trace::After[%last] = "";
    $Trace::N = %last;
    return 1;
}

function Trace::offAll()
{
    for (%i = Trace::n() - 1; %i >= 0; %i--) {
        Trace::off($Trace::Target[%i]);
    }
}

function Trace::count(%target)
{
    if (String::len($Trace::Calls[%target]) == 0) {
        return 0;
    }
    return $Trace::Calls[%target];
}

function Trace::list()
{
    %n = Trace::n();
    echo("Tracing " @ %n @ " function(s):");
    for (%i = 0; %i < %n; %i++) {
        echo("  " @ $Trace::Target[%i] @ "  (" @ Trace::count($Trace::Target[%i]) @ " calls)");
    }
}
