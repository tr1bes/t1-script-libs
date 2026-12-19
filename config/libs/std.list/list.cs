// list.cs  -  simple lists.
//
//   %l = List::create();
//   List::add(%l, "a");
//   List::add(%l, "b");
//   echo(List::size(%l));            // 2
//   echo(List::get(%l, 1));          // b
//   List::removeAt(%l, 0);
//   List::each(%l, "MyMod::show");   // calls MyMod::show(%item, %index, %extra)
//   List::destroy(%l);
//
// Sorting and joining
//   List::sort(%l);                  text order, ignoring letter case
//   List::sortNum(%l);               numbers, highest first (List::sortNum(%l, 1) lowest first)
//   List::reverse(%l);
//   List::join(%l, ", ");            "Ana, Zed, Bob"   (the separator is optional, default a space)
//   %parts = List::split("a,b,c", ",");   a new list of 3 items
//   List::sum(%l)   List::max(%l)   List::min(%l)       numbers; max and min are "" for an empty list
//
// List::sort compares letters with ord() and String::toLower(); tests\probe.cs checks both.

function List::create()
{
    if (String::len($List::Next) == 0) {
        $List::Next = 0;
    }
    $List::Next++;
    %id = $List::Next;
    $List::Size[%id] = 0;
    return %id;
}

function List::size(%list)
{
    return $List::Size[%list];
}

function List::add(%list, %value)
{
    %n = $List::Size[%list];
    $List::Item[%list @ "_" @ %n] = %value;
    $List::Size[%list] = %n + 1;
    return %n;
}

function List::get(%list, %i)
{
    if (%i < 0 || %i >= $List::Size[%list]) {
        return "";
    }
    return $List::Item[%list @ "_" @ %i];
}

function List::set(%list, %i, %value)
{
    if (%i < 0 || %i >= $List::Size[%list]) {
        return 0;
    }
    $List::Item[%list @ "_" @ %i] = %value;
    return 1;
}

function List::removeAt(%list, %i)
{
    %n = $List::Size[%list];
    if (%i < 0 || %i >= %n) {
        return 0;
    }
    for (%j = %i; %j < %n - 1; %j++) {
        %next = %j + 1;
        $List::Item[%list @ "_" @ %j] = $List::Item[%list @ "_" @ %next];
    }
    %lastIndex = %n - 1;
    $List::Item[%list @ "_" @ %lastIndex] = "";
    $List::Size[%list] = %lastIndex;
    return 1;
}

// index of the first item equal to %value, or -1
function List::indexOf(%list, %value)
{
    %n = $List::Size[%list];
    for (%i = 0; %i < %n; %i++) {
        if ($List::Item[%list @ "_" @ %i] == %value) {
            return %i;
        }
    }
    return -1;
}

function List::clear(%list)
{
    %n = $List::Size[%list];
    for (%i = 0; %i < %n; %i++) {
        $List::Item[%list @ "_" @ %i] = "";
    }
    $List::Size[%list] = 0;
}

function List::destroy(%list)
{
    List::clear(%list);
    $List::Size[%list] = "";
}

// Call a function for every item:  Fn(%item, %index, %extra)
function List::each(%list, %fn, %extra)
{
    %n = $List::Size[%list];
    for (%i = 0; %i < %n; %i++) {
        Fn::call(%fn, List::get(%list, %i), %i, %extra);
    }
}

// ------------------------------------------------------------
// Sorting, joining, splitting, totals
// ------------------------------------------------------------

// 1 if text %a sorts before text %b, ignoring letter case
function List::textLess(%a, %b)
{
    %a = String::toLower(%a);
    %b = String::toLower(%b);
    for (%i = 0; %i < 256; %i++) {
        %ca = String::getSubStr(%a, %i, 1);
        %cb = String::getSubStr(%b, %i, 1);
        if (String::len(%ca) == 0) {
            if (String::len(%cb) == 0) {
                return 0;               // equal
            }
            return 1;                   // %a ran out first, so it is shorter
        }
        if (String::len(%cb) == 0) {
            return 0;
        }
        if (%ca != %cb) {
            if (ord(%ca) < ord(%cb)) {
                return 1;
            }
            return 0;
        }
    }
    return 0;
}

// mode 0: text order. mode 1: numbers, highest first. mode 2: numbers, lowest first.
function List::goesBefore(%a, %b, %mode)
{
    if (%mode == 1) {
        if (%a > %b) { return 1; }
        return 0;
    }
    if (%mode == 2) {
        if (%a < %b) { return 1; }
        return 0;
    }
    return List::textLess(%a, %b);
}

// insertion sort. It keeps equal items in their old order.
function List::sortMode(%list, %mode)
{
    %n = $List::Size[%list];
    for (%i = 1; %i < %n; %i++) {
        %key = $List::Item[%list @ "_" @ %i];
        %j = %i - 1;
        %go = 1;
        while (%go == 1) {
            if (%j < 0) {
                %go = 0;
            }
            else {
                %cur = $List::Item[%list @ "_" @ %j];
                if (List::goesBefore(%key, %cur, %mode) == 1) {
                    %k = %j + 1;
                    $List::Item[%list @ "_" @ %k] = %cur;
                    %j--;
                }
                else {
                    %go = 0;
                }
            }
        }
        %k = %j + 1;
        $List::Item[%list @ "_" @ %k] = %key;
    }
}

function List::sort(%list)
{
    List::sortMode(%list, 0);
}

// highest first, or lowest first if %ascending is 1
function List::sortNum(%list, %ascending)
{
    if (%ascending == 1) {
        List::sortMode(%list, 2);
    }
    else {
        List::sortMode(%list, 1);
    }
}

function List::reverse(%list)
{
    %n = $List::Size[%list];
    %half = floor(%n / 2);
    for (%i = 0; %i < %half; %i++) {
        %j = %n - 1 - %i;
        %tmp = $List::Item[%list @ "_" @ %i];
        $List::Item[%list @ "_" @ %i] = $List::Item[%list @ "_" @ %j];
        $List::Item[%list @ "_" @ %j] = %tmp;
    }
}

function List::join(%list, %sep)
{
    if (String::len(%sep) == 0) {
        %sep = " ";
    }
    %n = $List::Size[%list];
    %out = "";
    for (%i = 0; %i < %n; %i++) {
        if (%i > 0) {
            %out = %out @ %sep;
        }
        %out = %out @ $List::Item[%list @ "_" @ %i];
    }
    return %out;
}

// a new list of the pieces of %text between %sep ("a,,b" gives a, nothing, b)
function List::split(%text, %sep)
{
    %list = List::create();
    if (String::len(%text) == 0) {
        return %list;
    }
    if (String::len(%sep) == 0) {
        %sep = " ";
    }
    %seplen = String::len(%sep);
    for (%guard = 0; %guard < 1000; %guard++) {
        %pos = String::findSubStr(%text, %sep);
        if (%pos < 0) {
            List::add(%list, %text);
            return %list;
        }
        List::add(%list, String::getSubStr(%text, 0, %pos));
        %text = String::getSubStr(%text, %pos + %seplen, 99999);
    }
    return %list;
}

function List::sum(%list)
{
    %n = $List::Size[%list];
    %total = 0;
    for (%i = 0; %i < %n; %i++) {
        %total = %total + $List::Item[%list @ "_" @ %i];
    }
    return %total;
}

function List::max(%list)
{
    %n = $List::Size[%list];
    if (%n == 0) {
        return "";
    }
    %best = $List::Item[%list @ "_0"];
    for (%i = 1; %i < %n; %i++) {
        %v = $List::Item[%list @ "_" @ %i];
        if (%v > %best) {
            %best = %v;
        }
    }
    return %best;
}

function List::min(%list)
{
    %n = $List::Size[%list];
    if (%n == 0) {
        return "";
    }
    %best = $List::Item[%list @ "_0"];
    for (%i = 1; %i < %n; %i++) {
        %v = $List::Item[%list @ "_" @ %i];
        if (%v < %best) {
            %best = %v;
        }
    }
    return %best;
}
