// confirm.cs  -  a yes / no question on screen, built on std.menu.
//
//   import("std.confirm");
//
//   Confirm::ask("Reset all stats?", "MyMod::doReset", "MyMod::cancelled");
//   Confirm::ask("Delete goal?", "MyMod::delete", "", 3);   // arg 3, no "no" function
//
//   function MyMod::doReset(%arg)  { ... }
//
// The box has two items, Yes and No, and uses the same keys as any menu: up and
// down move, space picks, escape closes it. Escape closes the box without calling
// either function.
//
// The functions are called with the optional argument. The box closes first, so a
// function may ask another question.
//
// Where it appears: set $Confirm::X, $Confirm::Y and $Confirm::Width (defaults
// 200, 120 and 220) before you ask. Keep the question short; it is the box title.
// Needs your HUD manager script, like std.menu.

function Confirm::x()
{
    if (String::len($Confirm::X) > 0) {
        return $Confirm::X;
    }
    return 200;
}

function Confirm::y()
{
    if (String::len($Confirm::Y) > 0) {
        return $Confirm::Y;
    }
    return 120;
}

function Confirm::width()
{
    if (String::len($Confirm::Width) > 0) {
        return $Confirm::Width;
    }
    return 220;
}

function Confirm::ask(%text, %yesFn, %noFn, %arg)
{
    $Confirm::YesFn = %yesFn;
    $Confirm::NoFn = %noFn;
    $Confirm::Arg = %arg;
    %m = KeyMenu::create("ConfirmBox", %text, Confirm::x(), Confirm::y(), Confirm::width(), 2);
    KeyMenu::add(%m, "Yes", "Confirm::yes");
    KeyMenu::add(%m, "No", "Confirm::no");
    KeyMenu::open(%m);
    return %m;
}

// the menu has closed before these run, so they are free to ask again
function Confirm::yes(%arg, %label)
{
    %fn = $Confirm::YesFn;
    %a = $Confirm::Arg;
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %a);
    }
}

function Confirm::no(%arg, %label)
{
    %fn = $Confirm::NoFn;
    %a = $Confirm::Arg;
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %a);
    }
}
