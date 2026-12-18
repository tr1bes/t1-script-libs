// once.cs  -  run something only one time per map, per match, or per game session.
//
//   import("std.once");
//
//   Once::map("welcome", "MyMod::welcome");              // runs the first time only
//   Once::map("welcome", "MyMod::welcome");              // does nothing this time
//   Once::match("announce", "MyMod::say", "good luck");  // one optional argument
//   Once::session("tip", "MyMod::showTip");              // until you quit the game
//
//   Once::done("map", "welcome")     1 if it already ran in this map
//   Once::forget("map", "welcome")   let it run again
//
// Each call returns 1 if the function ran and 0 if it had run already.
// The function is called with the argument you gave (Fn::call), so it is written
// like any other function:   function MyMod::say(%text)
//
// "map" starts fresh when you leave the map (onMissionChange) or disconnect.
// "match" starts fresh when a match starts (onMatchStart) and when you leave the map.
// "session" is never cleared.
//
// Keys are text of your choice. The same key can be used in different scopes.

function Once::scopeOk(%scope)
{
    if (%scope == "map" || %scope == "match" || %scope == "session") {
        return 1;
    }
    echo("std.once: unknown scope '" @ %scope @ "' (use map, match or session)");
    return 0;
}

function Once::done(%scope, %key)
{
    return $Once::Seen[%scope @ "_" @ %key] == $Once::Gen[%scope] + 1;
}

function Once::forget(%scope, %key)
{
    $Once::Seen[%scope @ "_" @ %key] = "";
}

function Once::run(%scope, %key, %fn, %arg)
{
    if (!Once::scopeOk(%scope)) {
        return 0;
    }
    if (Once::done(%scope, %key)) {
        return 0;
    }
    // marked before the call, so a function that calls Once::run again is safe
    $Once::Seen[%scope @ "_" @ %key] = $Once::Gen[%scope] + 1;
    Fn::call(%fn, %arg);
    return 1;
}

function Once::map(%key, %fn, %arg)
{
    return Once::run("map", %key, %fn, %arg);
}

function Once::match(%key, %fn, %arg)
{
    return Once::run("match", %key, %fn, %arg);
}

function Once::session(%key, %fn, %arg)
{
    return Once::run("session", %key, %fn, %arg);
}

// everything in a scope may run again. This is a counter, so nothing is walked.
function Once::reset(%scope)
{
    $Once::Gen[%scope] = $Once::Gen[%scope] + 1;
}

// ------------------------------------------------------------
// Starting fresh
// ------------------------------------------------------------

Class::create("OnceTracker");

function OnceTracker::init(%this)
{
    Obj::Event(%this, "onMissionChange");
    Obj::Event(%this, "onDisconnect");
    Obj::Event(%this, "onMatchStart");
}

function OnceTracker::onMissionChange(%this, %next)
{
    Once::reset("map");
    Once::reset("match");
}

function OnceTracker::onDisconnect(%this)
{
    Once::reset("map");
    Once::reset("match");
}

function OnceTracker::onMatchStart(%this)
{
    Once::reset("match");
}

Obj::named("OnceApp", "OnceTracker");
