// quiet_demo.cs  -  keep a server's sound from playing.
//
//   exec("demos/quiet_demo.cs");
//   QuietDemo::run();

import("std.quiet");

function QuietDemo::run()
{
    Quiet::watch(1);                 // echo every sound tag the server sends
    Quiet::always("buysell");        // never hear the server's buy/sell sound
    Quiet::next("flag1");            // skip the next flag sound only
    Quiet::list();                   // quiet: always [buysell] next [flag1]
    Quiet::off("buysell");
    Quiet::list();                   // quiet: always [] next [flag1]
}
