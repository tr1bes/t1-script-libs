// cycle_demo.cs  -  step through a list, in order or at random.
//
//   exec("demos\\cycle_demo.cs");
//   CycleDemo::run();

import("std.cycle");

function CycleDemo::run()
{
    Cycle::add("tips", "Press F10 for scripts");
    Cycle::add("tips", "Press F9 for settings");
    Cycle::add("tips", "Say !cmds for commands");
    echo(Cycle::count("tips"));          // 3
    echo(Cycle::peek("tips"));           // Press F10 for scripts   (not used up)
    echo(Cycle::next("tips"));           // Press F10 for scripts
    echo(Cycle::next("tips"));           // Press F9 for settings
    echo(Cycle::next("tips"));           // Say !cmds for commands
    echo(Cycle::next("tips"));           // Press F10 for scripts   (back to the start)

    // random: all three come out, in any order, before any comes out again
    Cycle::reset("tips");
    echo(Cycle::random("tips") @ " | " @ Cycle::random("tips") @ " | " @ Cycle::random("tips"));

    // one call adds up to eight items
    Cycle::create("colors", "red", "green", "blue");
    echo(Cycle::next("colors") @ " " @ Cycle::next("colors") @ " " @ Cycle::next("colors") @ " " @ Cycle::next("colors"));   // red green blue red

    echo("[" @ Cycle::next("nothing") @ "]");    // []   (no such cycle)
    Cycle::clear("tips");
    Cycle::clear("colors");
}
