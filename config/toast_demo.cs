// toast_demo.cs  -  short messages that stack and go away.
//
//   exec("toast_demo.cs");
//   ToastDemo::run();
//
// Needs your HUD manager script. Six messages are sent at once but there are only
// four lines, so the last two wait their turn:
//   0 s    Ana captured the flag, Zed took a kill, Bob was returned, Cat joined (4 lines)
//   2 s    "Ana captured the flag" ends, the others move up, "Wait for it" appears
//   3 s    "Zed took a kill" ends, "Last one" appears
// ... and the rest disappear as their time runs out (about 8 seconds in total).

import("std.toast");

function ToastDemo::run()
{
    Toast::clear();
    Toast::show("Ana captured the flag", 2, 3);
    Toast::show("Zed took a kill", 3);
    Toast::show("Bob was returned", 5);
    Toast::show("Cat joined", 6);
    Toast::show("Wait for it", 4);
    Toast::show("Last one", 3);
    echo(Toast::count());        // 4  (two more are waiting)
}
