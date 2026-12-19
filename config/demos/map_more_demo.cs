// map_more_demo.cs  -  two more things to try with maps. Start with map_demo.cs.
//
//   exec("demos\\map_more_demo.cs");
//   MapMoreDemo::run();
//
// Expected output is in the comments next to each line.

import("std.class");
import("std.map");

function MapMoreDemo::run()
{
    echo("--- 1: fast mode ---");
    %f = Map::createFast();
    Map::incr(%f, "Zed", 2);
    Map::incr(%f, "Ana");
    Map::incr(%f, "zed");
    echo(Map::get(%f, "ZED"));                  // 3
    Map::sortByValue(%f);
    echo(Map::keyAt(%f, 0) @ " " @ Map::get(%f, "Ana"));   // Zed 1
    Map::remove(%f, "Zed");
    echo(Map::has(%f, "zed") @ " " @ Map::size(%f));       // 0 1
    echo(Map::get(%f, "Ana"));                  // 1  (still found after the remove)
    Map::destroy(%f);

    echo("--- 2: a class holding a map ---");
    Class::create("Tally");
    %t = Obj::new("Tally");
    Obj::set(%t, "kills", Map::create());
    Map::incr(Obj::get(%t, "kills"), "Zed");
    Map::incr(Obj::get(%t, "kills"), "Zed");
    echo(Map::get(Obj::get(%t, "kills"), "Zed"));          // 2
    Map::destroy(Obj::get(%t, "kills"));
    Obj::destroy(%t);
    echo("done");
}
