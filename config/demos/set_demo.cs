// set_demo.cs  -  sets: a bag with no duplicates.
//
//   exec("demos\\set_demo.cs");
//   SetDemo::run();

import("std.set");
import("std.list");

function SetDemo::show(%value, %i, %extra)
{
    echo("  " @ %i @ ": " @ %value);
}

function SetDemo::run()
{
    %a = Set::create();
    echo(Set::add(%a, "Ana"));         // 1  (new)
    echo(Set::add(%a, "Zed"));         // 1
    echo(Set::add(%a, "ana"));         // 0  (already there, case ignored)
    echo(Set::size(%a));               // 2
    echo(Set::has(%a, "ZED"));         // 1

    %b = Set::create();
    Set::add(%b, "Zed");  Set::add(%b, "Bob");

    %u = Set::union(%a, %b);
    echo("union " @ Set::size(%u));            // union 3
    %i = Set::intersect(%a, %b);
    echo("both " @ Set::nameAt(%i, 0));        // both Zed
    %m = Set::minus(%a, %b);
    echo("only in a " @ Set::nameAt(%m, 0));   // only in a Ana

    Set::each(%u, "SetDemo::show");
    //   0: Ana
    //   1: Zed
    //   2: Bob

    echo(Set::remove(%a, "Ana"));      // 1
    echo(Set::size(%a));               // 1

    Set::destroy(%a);  Set::destroy(%b);  Set::destroy(%u);  Set::destroy(%i);  Set::destroy(%m);
}
