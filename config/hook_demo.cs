// hook_demo.cs  -  run your function before or after another one.
//
//   exec("hook_demo.cs");
//   HookDemo::run();
//
// The target doubles a number. The hooks all take the same parameter (%n).

import("std.hook");

function HookDemo::double(%n)
{
    return %n * 2;
}

function HookDemo::ten(%n)               // BEFORE: change what the target receives
{
    %n = 10;
}

function HookDemo::plusOne(%n)           // AFTER: change what the target returns
{
    return_chained %ret + 1;
}

function HookDemo::stop(%n)              // BEFORE: stop the call and answer for it
{
    halt "blocked";
}

function HookDemo::other(%n)
{
    return %n;
}

function HookDemo::run()
{
    echo(HookDemo::double(3));                       // 6

    Hook::before("HookDemo::double", "HookDemo::ten");
    echo(HookDemo::double(3));                       // 20   (the target got 10)

    Hook::after("HookDemo::double", "HookDemo::plusOne");
    echo(HookDemo::double(3));                       // 21   (20, plus one)
    Hook::list();
    // Hooks (2):
    //   before HookDemo::double: HookDemo::ten
    //   after HookDemo::double: HookDemo::plusOne

    echo(Hook::remove("HookDemo::ten"));             // 1
    echo(HookDemo::double(3));                       // 7    (6, plus one)

    Hook::before("HookDemo::double", "HookDemo::stop");
    echo(HookDemo::double(3));                       // blocked

    echo(Hook::removeAll("HookDemo::double"));       // 2
    echo(HookDemo::double(3));                       // 6    (back to normal)
    echo(Hook::count());                             // 0

    // the same function cannot hook two targets
    Hook::before("HookDemo::double", "HookDemo::ten");
    Hook::before("HookDemo::other", "HookDemo::ten");
    // Hook: 'HookDemo::ten' is already a before hook on 'HookDemo::double'. Hook::remove it first.
    Hook::clear();
}
