// timer_demo.cs  -  try the timer library.
//
//   exec("timer_demo.cs");
//   TimerDemo::run();
//
// Expected output over about 6 seconds:
//   Timer demo started
//   tick 1            (after 1s)
//   hello Zed         (after 2s, from Timer::after)
//   tick 2            (after 2s; may print before or after hello)
//   tick 3            (after 3s; the repeating timer cancels itself)
//   Cooldown: first try = 1, second try = 0
//   Cooldown: ready again after 4.5s = 1 (after 4.5s)

exec("libs\\lib.cs");
import("std.class");
import("std.timer");

Class::create("TimerDemo");

function TimerDemo::init(%this)
{
    Obj::set(%this, "ticks", 0);
}

function TimerDemo::onTick(%this)
{
    %n = Obj::get(%this, "ticks") + 1;
    Obj::set(%this, "ticks", %n);
    echo("tick " @ %n);
    if (%n >= 3) {
        Timer::cancelAll(%this);
    }
}

function TimerDemo::onHello(%this, %who)
{
    echo("hello " @ %who);
}

function TimerDemo::run()
{
    %d = Obj::new("TimerDemo");
    echo("Timer demo started");
    Timer::every(%d, "onTick", 1);
    Timer::after(%d, "onHello", 2, "Zed");

    echo("Cooldown: first try = " @ Cooldown::try(%d, "x", 4)
         @ ", second try = " @ Cooldown::try(%d, "x", 4));
    schedule("TimerDemo::report(" @ %d @ ");", 4.5);
}

function TimerDemo::report(%d)
{
    echo("Cooldown: ready again after 4.5s = " @ Cooldown::ready(%d, "x"));
}
