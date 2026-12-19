// cycle.cs  -  step through a list of things, one at a time, and start over at the end.
//
//   import("std.cycle");
//
//   Cycle::add("tips", "Press F10 for scripts");
//   Cycle::add("tips", "Press F9 for settings");
//   Cycle::add("tips", "Say !cmds for commands");
//
//   Cycle::next("tips")      the first, then the second, then the third, then the first again
//   Cycle::random("tips")    a random one; none repeats until every one has been used
//   Cycle::peek("tips")      the one next() would give, without moving on
//
//   Cycle::count("tips")     how many items
//   Cycle::reset("tips")     next() starts from the first again, random() forgets what it used
//   Cycle::clear("tips")     remove every item
//
// Cycle::create("tips", "one", "two", "three") adds up to eight items in one call.
// A name is any text of your choice. Items are text and may contain spaces.
// Asking an empty or unknown cycle gives "" (nothing).

function Cycle::count(%name)
{
    return $Cycle::N[%name] + 0;
}

function Cycle::add(%name, %item)
{
    %n = Cycle::count(%name);
    $Cycle::Item[%name @ "_" @ %n] = %item;
    $Cycle::N[%name] = %n + 1;
    return %n + 1;
}

function Cycle::create(%name, %a, %b, %c, %d, %e, %f, %g, %h)
{
    Cycle::clear(%name);
    if (%a != "") { Cycle::add(%name, %a); }
    if (%b != "") { Cycle::add(%name, %b); }
    if (%c != "") { Cycle::add(%name, %c); }
    if (%d != "") { Cycle::add(%name, %d); }
    if (%e != "") { Cycle::add(%name, %e); }
    if (%f != "") { Cycle::add(%name, %f); }
    if (%g != "") { Cycle::add(%name, %g); }
    if (%h != "") { Cycle::add(%name, %h); }
    return Cycle::count(%name);
}

function Cycle::get(%name, %i)
{
    return $Cycle::Item[%name @ "_" @ %i];
}

function Cycle::peek(%name)
{
    if (Cycle::count(%name) == 0) {
        return "";
    }
    return Cycle::get(%name, $Cycle::Pos[%name] + 0);
}

function Cycle::next(%name)
{
    %n = Cycle::count(%name);
    if (%n == 0) {
        return "";
    }
    %p = $Cycle::Pos[%name] + 0;
    %item = Cycle::get(%name, %p);
    $Cycle::Pos[%name] = (%p + 1) % %n;
    return %item;
}

// a random whole number from 0 to %n - 1
function Cycle::pick(%n)
{
    %r = floor(getRandom() * %n);
    if (%r >= %n) {
        %r = %n - 1;
    }
    return %r;
}

function Cycle::random(%name)
{
    %n = Cycle::count(%name);
    if (%n == 0) {
        return "";
    }
    %gen = $Cycle::Gen[%name] + 0;
    // every item used: start a new round
    if ($Cycle::UsedN[%name] >= %n) {
        %gen = %gen + 1;
        $Cycle::Gen[%name] = %gen;
        $Cycle::UsedN[%name] = 0;
    }
    // the first one of a round is never the last one of the round before
    %skip = -1;
    if ($Cycle::UsedN[%name] == 0 && %n > 1 && $Cycle::Last[%name] != "") {
        %skip = $Cycle::Last[%name];
    }
    %left = %n - $Cycle::UsedN[%name];
    if (%skip >= 0) {
        %left = %left - 1;
    }
    %k = Cycle::pick(%left);
    for (%i = 0; %i < %n; %i++) {
        if ($Cycle::Seen[%name @ "_" @ %i] != %gen + 1 && %i != %skip) {
            if (%k == 0) {
                $Cycle::Seen[%name @ "_" @ %i] = %gen + 1;
                $Cycle::UsedN[%name] = $Cycle::UsedN[%name] + 1;
                $Cycle::Last[%name] = %i;
                return Cycle::get(%name, %i);
            }
            %k = %k - 1;
        }
    }
    return "";
}

function Cycle::reset(%name)
{
    $Cycle::Pos[%name] = 0;
    $Cycle::Gen[%name] = $Cycle::Gen[%name] + 1;     // a new round: nothing counts as used
    $Cycle::UsedN[%name] = 0;
    $Cycle::Last[%name] = "";
}

function Cycle::clear(%name)
{
    Cycle::reset(%name);
    $Cycle::N[%name] = 0;
}
