// set.cs  -  a set: a bag of values with no duplicates.
//
//   import("std.set");
//
//   %seen = Set::create();
//   Set::add(%seen, "Ana");          // 1 (it was new)
//   Set::add(%seen, "ana");          // 0 (already there; letter case is ignored)
//   Set::has(%seen, "ANA");          // 1
//   Set::size(%seen);                // 1
//   Set::remove(%seen, "Ana");       // 1
//
//   %all  = Set::union(%a, %b);      // everything in either (a new set)
//   %both = Set::intersect(%a, %b);  // in both
//   %only = Set::minus(%a, %b);      // in a but not in b
//   %copy = Set::copy(%a);
//
//   Set::nameAt(%s, 0)               // read by position, in the order they were added
//   Set::each(%s, "MyMod::show");    // calls MyMod::show(%value, %position, %extra)
//   Set::clear(%s)   Set::destroy(%s)
//
// A set is a std.map underneath, so values can be any text, including spaces,
// and they keep the order they were added in.

function Set::create()
{
    return Map::create();
}

// 1 if the value was new, 0 if it was already in the set
function Set::add(%set, %value)
{
    if (Map::has(%set, %value)) {
        return 0;
    }
    Map::set(%set, %value, 1);
    return 1;
}

function Set::has(%set, %value)
{
    return Map::has(%set, %value);
}

// 1 if it was there, 0 if not
function Set::remove(%set, %value)
{
    return Map::remove(%set, %value);
}

function Set::size(%set)
{
    return Map::size(%set);
}

function Set::nameAt(%set, %i)
{
    return Map::keyAt(%set, %i);
}

function Set::each(%set, %fn, %extra)
{
    %n = Map::size(%set);
    for (%i = 0; %i < %n; %i++) {
        Fn::call(%fn, Map::keyAt(%set, %i), %i, %extra);
    }
}

function Set::copy(%set)
{
    %new = Set::create();
    %n = Map::size(%set);
    for (%i = 0; %i < %n; %i++) {
        Set::add(%new, Map::keyAt(%set, %i));
    }
    return %new;
}

function Set::union(%a, %b)
{
    %new = Set::copy(%a);
    %n = Map::size(%b);
    for (%i = 0; %i < %n; %i++) {
        Set::add(%new, Map::keyAt(%b, %i));
    }
    return %new;
}

function Set::intersect(%a, %b)
{
    %new = Set::create();
    %n = Map::size(%a);
    for (%i = 0; %i < %n; %i++) {
        %v = Map::keyAt(%a, %i);
        if (Map::has(%b, %v)) {
            Set::add(%new, %v);
        }
    }
    return %new;
}

function Set::minus(%a, %b)
{
    %new = Set::create();
    %n = Map::size(%a);
    for (%i = 0; %i < %n; %i++) {
        %v = Map::keyAt(%a, %i);
        if (!Map::has(%b, %v)) {
            Set::add(%new, %v);
        }
    }
    return %new;
}

function Set::clear(%set)
{
    Map::clear(%set);
}

function Set::destroy(%set)
{
    Map::destroy(%set);
}
