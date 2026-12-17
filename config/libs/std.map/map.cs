// map.cs  -  key/value maps for Tribes 1 script.
//
//   %m = Map::create();            safe mode: keys are compared one by one
//   %m = Map::createFast();        fast mode: keys are glued onto a variable name
//
//   Map::set(%m, "Zed", 5);        store (replaces an existing key)
//   Map::get(%m, "zed");           5        (case is ignored)
//   Map::getOr(%m, "Bob", 0);      0        (fallback when the key is missing)
//   Map::has(%m, "Zed");           1 or 0
//   Map::remove(%m, "Zed");        1 if it was there
//   Map::incr(%m, "Zed");          add 1 (or Map::incr(%m, "Zed", 5)); returns the new value
//   Map::size(%m);
//   Map::keyAt(%m, 0);             key number 0 (use with Map::size to loop)
//   Map::valueAt(%m, 0);
//   Map::each(%m, "MyMod::show", "extra");   calls MyMod::show(key, value, extra)
//   Map::sortByValue(%m);          reorder keys from highest value to lowest
//   Map::sortByValue(%m, 1);       ... or lowest to highest
//   Map::clear(%m);  Map::destroy(%m);  Map::dump(%m);
//
// Safe mode works with any key: spaces, brackets, anything. It is slower as the
// map grows, which is fine for a few dozen entries.
//
// Fast mode looks a key up straight away, but the key becomes part of a
// variable name, so use letters, digits and underscores only (player names with
// spaces or brackets can break it). Use it for hot code such as a HUD redraw.
//
// Both modes ignore letter case ("Zed" and "zed" are one key). Safe mode does it
// with String::ICompare; fast mode relies on T1 global names ignoring case.
//
// Order: keys are kept in the order they were added. Map::remove moves the last
// key into the gap, so do not depend on order after a remove. Map::sortByValue
// sets the order.
//
// Do not add or remove keys from inside a Map::each callback.

function Map::make(%mode)
{
    if (String::len($Map::Next) == 0) {
        $Map::Next = 0;
    }
    $Map::Next++;
    %m = $Map::Next;
    $Map::Mode[%m] = %mode;
    $Map::Size[%m] = 0;
    return %m;
}

function Map::create()
{
    return Map::make(0);
}

function Map::createFast()
{
    return Map::make(1);
}

function Map::size(%m)
{
    return $Map::Size[%m];
}

// Slot number of a key, or -1.
function Map::indexOf(%m, %key)
{
    if ($Map::Mode[%m] == 1) {
        %v = $Map::Idx[%m @ "_" @ %key];
        if (String::len(%v) == 0) {
            return -1;
        }
        return %v - 1;
    }

    %n = $Map::Size[%m];
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Map::Key[%m @ "_" @ %i], %key)) {
            return %i;
        }
    }
    return -1;
}

function Map::has(%m, %key)
{
    if (Map::indexOf(%m, %key) >= 0) {
        return 1;
    }
    return 0;
}

function Map::get(%m, %key)
{
    %i = Map::indexOf(%m, %key);
    if (%i < 0) {
        return "";
    }
    return $Map::Val[%m @ "_" @ %i];
}

function Map::getOr(%m, %key, %default)
{
    %i = Map::indexOf(%m, %key);
    if (%i < 0) {
        return %default;
    }
    return $Map::Val[%m @ "_" @ %i];
}

function Map::set(%m, %key, %value)
{
    %i = Map::indexOf(%m, %key);
    if (%i < 0) {
        %i = $Map::Size[%m];
        $Map::Key[%m @ "_" @ %i] = %key;
        $Map::Size[%m] = %i + 1;
        if ($Map::Mode[%m] == 1) {
            $Map::Idx[%m @ "_" @ %key] = %i + 1;
        }
    }
    $Map::Val[%m @ "_" @ %i] = %value;
    return %value;
}

// Adds %by (default 1) to the value, starting from 0. Returns the new value.
function Map::incr(%m, %key, %by)
{
    if (String::len(%by) == 0) {
        %by = 1;
    }
    %i = Map::indexOf(%m, %key);
    if (%i < 0) {
        return Map::set(%m, %key, %by);
    }
    %new = $Map::Val[%m @ "_" @ %i] + %by;
    $Map::Val[%m @ "_" @ %i] = %new;
    return %new;
}

function Map::remove(%m, %key)
{
    %i = Map::indexOf(%m, %key);
    if (%i < 0) {
        return 0;
    }

    %last = $Map::Size[%m] - 1;
    %removed = $Map::Key[%m @ "_" @ %i];

    if ($Map::Mode[%m] == 1) {
        $Map::Idx[%m @ "_" @ %removed] = "";
    }

    if (%i != %last) {
        // move the last entry into the gap
        %lk = $Map::Key[%m @ "_" @ %last];
        $Map::Key[%m @ "_" @ %i] = %lk;
        $Map::Val[%m @ "_" @ %i] = $Map::Val[%m @ "_" @ %last];
        if ($Map::Mode[%m] == 1) {
            $Map::Idx[%m @ "_" @ %lk] = %i + 1;
        }
    }

    $Map::Key[%m @ "_" @ %last] = "";
    $Map::Val[%m @ "_" @ %last] = "";
    $Map::Size[%m] = %last;
    return 1;
}

function Map::keyAt(%m, %i)
{
    if (%i < 0 || %i >= $Map::Size[%m]) {
        return "";
    }
    return $Map::Key[%m @ "_" @ %i];
}

function Map::valueAt(%m, %i)
{
    if (%i < 0 || %i >= $Map::Size[%m]) {
        return "";
    }
    return $Map::Val[%m @ "_" @ %i];
}

function Map::clear(%m)
{
    %n = $Map::Size[%m];
    for (%i = 0; %i < %n; %i++) {
        if ($Map::Mode[%m] == 1) {
            $Map::Idx[%m @ "_" @ $Map::Key[%m @ "_" @ %i]] = "";
        }
        $Map::Key[%m @ "_" @ %i] = "";
        $Map::Val[%m @ "_" @ %i] = "";
    }
    $Map::Size[%m] = 0;
}

function Map::destroy(%m)
{
    Map::clear(%m);
    $Map::Size[%m] = "";
    $Map::Mode[%m] = "";
}

// Calls  Fn(key, value, extra)  for every entry, in order.
function Map::each(%m, %fn, %extra)
{
    %n = $Map::Size[%m];
    for (%i = 0; %i < %n; %i++) {
        Fn::call(%fn, $Map::Key[%m @ "_" @ %i], $Map::Val[%m @ "_" @ %i], %extra);
    }
}

// Swap two slots (used by the sort).
function Map::swap(%m, %a, %b)
{
    %ka = $Map::Key[%m @ "_" @ %a];
    %va = $Map::Val[%m @ "_" @ %a];
    %kb = $Map::Key[%m @ "_" @ %b];
    %vb = $Map::Val[%m @ "_" @ %b];

    $Map::Key[%m @ "_" @ %a] = %kb;
    $Map::Val[%m @ "_" @ %a] = %vb;
    $Map::Key[%m @ "_" @ %b] = %ka;
    $Map::Val[%m @ "_" @ %b] = %va;

    if ($Map::Mode[%m] == 1) {
        $Map::Idx[%m @ "_" @ %kb] = %a + 1;
        $Map::Idx[%m @ "_" @ %ka] = %b + 1;
    }
}

// Reorders the keys by value (numbers). Highest first, or lowest first
// when %ascending is 1.
function Map::sortByValue(%m, %ascending)
{
    %n = $Map::Size[%m];
    for (%i = 0; %i < %n - 1; %i++) {
        for (%j = %i + 1; %j < %n; %j++) {
            %vi = $Map::Val[%m @ "_" @ %i];
            %vj = $Map::Val[%m @ "_" @ %j];
            if (%ascending == 1) {
                if (%vj < %vi) {
                    Map::swap(%m, %i, %j);
                }
            }
            else {
                if (%vj > %vi) {
                    Map::swap(%m, %i, %j);
                }
            }
        }
    }
}

// Prints every entry (handy for checking things).
function Map::dump(%m)
{
    %n = $Map::Size[%m];
    echo("Map " @ %m @ " (" @ %n @ " entries)");
    for (%i = 0; %i < %n; %i++) {
        echo("  " @ $Map::Key[%m @ "_" @ %i] @ " = " @ $Map::Val[%m @ "_" @ %i]);
    }
}
