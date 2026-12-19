// hook.cs  -  run your function before or after another function.
//
//   import("std.hook");
//
//   Hook::before("Target::function", "MyMod::myHook");   // runs first
//   Hook::after("Target::function", "MyMod::myHook2");   // runs afterwards
//   Hook::remove("MyMod::myHook");                       // take a hook off again
//   Hook::removeAll("Target::function");                 // every hook on one target
//   Hook::clear();                                       // every hook this library made
//   Hook::has("MyMod::myHook");   Hook::count();   Hook::list();
//
// This is the game's own function extending (the attach / detach you tested in
// attachtest.cs), with bookkeeping around it. YOUR hook function does the work,
// so write it the way that test does:
//
//   * Give it the SAME PARAMETERS as the function it hooks.
//   * A BEFORE hook can change what the target receives by changing the parameter:
//         function MyMod::loud(%msg) { %msg = "!! " @ %msg; }
//   * A BEFORE hook can stop the call, and make it return a value of your choice:
//         function MyMod::block(%msg) { halt "blocked"; }
//   * Functions marked noextend cannot be hooked.
//   * Advanced: an AFTER hook (Hook::after) runs once the target is done. Inside it,
//     %ret is the result, and the game's own  return_chained %ret + 1;  changes it.
//
// What Hook adds:
//   * It checks that your function exists, and says so if it does not.
//   * One function can hook one target (that is how attach works). Hooking again
//     with the same pair just attaches it afresh, so running your script again is
//     safe. Using the same function on a different target is refused with a message.
//   * It remembers every hook, so you can list and remove them by name.
//
// If a hook does not fit its target (different parameters, for example) the game
// prints its own error and does not attach it. Hook cannot see that error, so the
// hook still shows in Hook::list; Hook::remove clears it.
//
// A hook slows every call to its target a little, so hook rarely-called functions
// when you can.

function Hook::count()
{
    if (String::len($Hook::N) == 0) {
        return 0;
    }
    return $Hook::N;
}

function Hook::indexOf(%fn)
{
    %n = Hook::count();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Hook::Fn[%i], %fn)) {
            return %i;
        }
    }
    return -1;
}

function Hook::has(%fn)
{
    if (Hook::indexOf(%fn) >= 0) {
        return 1;
    }
    return 0;
}

function Hook::attach(%target, %fn, %when)
{
    if (!isFunction(%fn)) {
        echo("Hook: '" @ %fn @ "' is not a function. Define it first.");
        return 0;
    }
    if (!isFunction(%target)) {
        echo("Hook: note: '" @ %target @ "' is not a known function. Attaching anyway.");
    }

    %i = Hook::indexOf(%fn);
    if (%i >= 0) {
        if (!Str::eq($Hook::Target[%i], %target) || !Str::eq($Hook::When[%i], %when)) {
            echo("Hook: '" @ %fn @ "' is already a " @ $Hook::When[%i] @ " hook on '" @ $Hook::Target[%i] @ "'. Hook::remove it first.");
            return 0;
        }
        eval(%fn @ ".detach();");               // same hook again: attach it afresh
    }
    else {
        %i = Hook::count();
        $Hook::N = %i + 1;
        $Hook::Fn[%i] = %fn;
        $Hook::Target[%i] = %target;
        $Hook::When[%i] = %when;
    }
    eval(%fn @ ".attach(" @ %target @ ", " @ %when @ ");");
    return 1;
}

function Hook::before(%target, %fn)
{
    return Hook::attach(%target, %fn, "before");
}

function Hook::after(%target, %fn)
{
    return Hook::attach(%target, %fn, "after");
}

// take one hook off, by the name of the hook function. Gives 1, or 0 if it was not hooked.
function Hook::remove(%fn)
{
    %i = Hook::indexOf(%fn);
    if (%i < 0) {
        return 0;
    }
    eval(%fn @ ".detach();");
    %last = Hook::count() - 1;
    if (%i != %last) {
        $Hook::Fn[%i] = $Hook::Fn[%last];
        $Hook::Target[%i] = $Hook::Target[%last];
        $Hook::When[%i] = $Hook::When[%last];
    }
    $Hook::Fn[%last] = "";
    $Hook::Target[%last] = "";
    $Hook::When[%last] = "";
    $Hook::N = %last;
    return 1;
}

// take off every hook on one target. Gives how many were removed.
function Hook::removeAll(%target)
{
    %removed = 0;
    for (%i = Hook::count() - 1; %i >= 0; %i--) {
        if (Str::eq($Hook::Target[%i], %target)) {
            Hook::remove($Hook::Fn[%i]);
            %removed++;
        }
    }
    return %removed;
}

function Hook::clear()
{
    while (Hook::count() > 0) {
        Hook::remove($Hook::Fn[0]);
    }
}

function Hook::list()
{
    %n = Hook::count();
    echo("Hooks (" @ %n @ "):");
    for (%i = 0; %i < %n; %i++) {
        echo("  " @ $Hook::When[%i] @ " " @ $Hook::Target[%i] @ ": " @ $Hook::Fn[%i]);
    }
}
