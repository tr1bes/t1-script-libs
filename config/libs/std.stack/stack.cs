// stack.cs  -  a pile: last in, first out.
//
//   import("std.stack");
//
//   %s = Stack::create();
//   Stack::push(%s, "main menu");
//   Stack::push(%s, "options");
//   Stack::peek(%s);        // "options"   (the top, left in place)
//   Stack::pop(%s);         // "options"
//   Stack::size(%s);        // 1
//   Stack::isEmpty(%s);     // 0
//   Stack::clear(%s);   Stack::destroy(%s);
//
// A typical use is "go back": push where you are before moving on, pop to return.
// An empty item looks the same as an empty stack when you pop, so use
// Stack::isEmpty or Stack::size to tell them apart.

$Stack::Next = $Stack::Next + 0;

function Stack::create()
{
    $Stack::Next++;
    %s = $Stack::Next;
    $Stack::Size[%s] = 0;
    return %s;
}

function Stack::push(%s, %item)
{
    %n = $Stack::Size[%s];
    $Stack::Item[%s @ "_" @ %n] = %item;
    $Stack::Size[%s] = %n + 1;
    return %n + 1;
}

function Stack::peek(%s)
{
    %n = $Stack::Size[%s];
    if (%n == 0) {
        return "";
    }
    %top = %n - 1;
    return $Stack::Item[%s @ "_" @ %top];
}

function Stack::pop(%s)
{
    %n = $Stack::Size[%s];
    if (%n == 0) {
        return "";
    }
    %top = %n - 1;
    %item = $Stack::Item[%s @ "_" @ %top];
    $Stack::Item[%s @ "_" @ %top] = "";
    $Stack::Size[%s] = %top;
    return %item;
}

function Stack::size(%s)
{
    return $Stack::Size[%s];
}

function Stack::isEmpty(%s)
{
    if ($Stack::Size[%s] == 0) {
        return 1;
    }
    return 0;
}

function Stack::clear(%s)
{
    while ($Stack::Size[%s] > 0) {
        Stack::pop(%s);
    }
}

function Stack::destroy(%s)
{
    Stack::clear(%s);
}
