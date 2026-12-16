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
