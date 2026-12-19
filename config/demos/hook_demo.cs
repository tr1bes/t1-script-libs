// hook_demo.cs  -  run your function before another one.
//
//   exec("demos\\hook_demo.cs");
//   HookDemo::run();
//
// The target doubles a number. A hook is your own function with the same parameter
// (%n) as the target. Two things a before hook can do:
//   %n = 10;           change what the target receives
//   halt "blocked";    stop the call and answer for it
// (Hook::after runs a function after the target. It is for more advanced uses and
// is described in the std.hook notes.)

import("std.hook");

function HookDemo::double(%n)
{
    return %n * 2;
}

function HookDemo::ten(%n)               // change what the target receives
{
    %n = 10;
}

function HookDemo::stop(%n)              // stop the call and answer for it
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
    Hook::list();
    // Hooks (1):
    //   before HookDemo::double: HookDemo::ten

    echo(Hook::remove("HookDemo::ten"));             // 1
    echo(HookDemo::double(3));                       // 6    (back to normal)

    Hook::before("HookDemo::double", "HookDemo::stop");
    echo(HookDemo::double(3));                       // blocked

    echo(Hook::removeAll("HookDemo::double"));       // 1
    echo(HookDemo::double(3));                       // 6
    echo(Hook::count());                             // 0

    // the same function cannot hook two targets
    Hook::before("HookDemo::double", "HookDemo::ten");
    Hook::before("HookDemo::other", "HookDemo::ten");
    // Hook: 'HookDemo::ten' is already a before hook on 'HookDemo::double'. Hook::remove it first.
    Hook::clear();
}
