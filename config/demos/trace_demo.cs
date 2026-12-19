// trace_demo.cs  -  watch a function being called.
//
//   exec("demos\\trace_demo.cs");
//   TraceDemo::run();
//
// Prints:
//   trace: -> TraceDemo::add(2, 3)
//   trace: <- TraceDemo::add(2, 3) = 5
//   5
//   1                       (the call count)
// and after Trace::off the calls are quiet again.

import("std.trace");

function TraceDemo::add(%a, %b)
{
    return %a + %b;
}

function TraceDemo::run()
{
    Trace::on("TraceDemo::add", "a b");
    echo(TraceDemo::add(2, 3));
    echo(Trace::count("TraceDemo::add"));
    Trace::list();
    Trace::off("TraceDemo::add");
    echo(TraceDemo::add(4, 5));          // 9, with no trace lines
}
