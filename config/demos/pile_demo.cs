// pile_demo.cs  -  a pile: last in, first out.
//
//   exec("demos\\pile_demo.cs");
//   PileDemo::run();

import("std.pile");

function PileDemo::run()
{
    %s = Pile::create();
    Pile::push(%s, "main menu");
    Pile::push(%s, "options");
    Pile::push(%s, "colors");
    echo(Pile::size(%s));         // 3
    echo(Pile::peek(%s));         // colors
    echo(Pile::pop(%s));          // colors
    echo(Pile::pop(%s));          // options
    echo(Pile::size(%s));         // 1
    echo(Pile::pop(%s));          // main menu
    echo(Pile::isEmpty(%s));      // 1
    echo("[" @ Pile::pop(%s) @ "]");   // []   (popping an empty pile gives nothing)
    Pile::destroy(%s);
}
