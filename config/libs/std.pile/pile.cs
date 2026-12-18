// pile.cs  -  a pile (a stack): last in, first out.
//
//   import("std.pile");
//
//   %s = Pile::create();
//   Pile::push(%s, "main menu");
//   Pile::push(%s, "options");
//   Pile::peek(%s);        // "options"   (the top, left in place)
//   Pile::pop(%s);         // "options"
//   Pile::size(%s);        // 1
//   Pile::isEmpty(%s);     // 0
//   Pile::clear(%s);   Pile::destroy(%s);
//
// A typical use is "go back": push where you are before moving on, pop to return.
// An empty item looks the same as an empty pile when you pop, so use
// Pile::isEmpty or Pile::size to tell them apart.

$Pile::Next = $Pile::Next + 0;

function Pile::create()
{
    $Pile::Next++;
    %s = $Pile::Next;
    $Pile::Size[%s] = 0;
    return %s;
}

function Pile::push(%s, %item)
{
    %n = $Pile::Size[%s];
    $Pile::Item[%s @ "_" @ %n] = %item;
    $Pile::Size[%s] = %n + 1;
    return %n + 1;
}

function Pile::peek(%s)
{
    %n = $Pile::Size[%s];
    if (%n == 0) {
        return "";
    }
    %top = %n - 1;
    return $Pile::Item[%s @ "_" @ %top];
}

function Pile::pop(%s)
{
    %n = $Pile::Size[%s];
    if (%n == 0) {
        return "";
    }
    %top = %n - 1;
    %item = $Pile::Item[%s @ "_" @ %top];
    $Pile::Item[%s @ "_" @ %top] = "";
    $Pile::Size[%s] = %top;
    return %item;
}

function Pile::size(%s)
{
    return $Pile::Size[%s];
}

function Pile::isEmpty(%s)
{
    if ($Pile::Size[%s] == 0) {
        return 1;
    }
    return 0;
}

function Pile::clear(%s)
{
    while ($Pile::Size[%s] > 0) {
        Pile::pop(%s);
    }
}

function Pile::destroy(%s)
{
    Pile::clear(%s);
}
