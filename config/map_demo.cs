// map_demo.cs  -  try the map library.
//
//   exec("map_demo.cs");
//   MapDemo::run();
//
// Expected output is in the comments next to each line.

exec("libs\\lib.cs");
import("std.class");
import("std.map");

function MapDemo::show(%key, %value, %extra)
{
    echo(%extra @ %key @ " = " @ %value);
}

function MapDemo::run()
{
    echo("--- 1: case-insensitive keys and removal ---");
    %m = Map::create();
    Map::set(%m, "Zed", 5);
    echo(Map::get(%m, "zed"));              // 5
    Map::set(%m, "ZED", 9);
    echo(Map::size(%m));                    // 1
    echo(Map::has(%m, "Ana"));              // 0
    Map::remove(%m, "zed");
    echo(Map::size(%m));                    // 0
    echo(Map::getOr(%m, "Zed", "none"));    // none
    Map::destroy(%m);

    echo("--- 2: settings with defaults, keys with spaces ---");
    %cfg = Map::create();
    Map::set(%cfg, "hud scale", 2);
    Map::set(%cfg, "player name", "Zed [TR]");
    echo(Map::getOr(%cfg, "hud scale", 1));     // 2
    echo(Map::getOr(%cfg, "volume", 80));       // 80
    if (!Map::has(%cfg, "volume")) {
        Map::set(%cfg, "volume", 80);
    }
    echo(Map::size(%cfg));                      // 3
    echo(Map::get(%cfg, "PLAYER NAME"));        // Zed [TR]
    Map::destroy(%cfg);

    echo("--- 3: tally and each ---");
    %score = Map::create();
    Map::incr(%score, "Zed");
    Map::incr(%score, "Zed");
    Map::incr(%score, "Ana", 5);
    echo(Map::incr(%score, "zed"));             // 3  (incr returns the new value)
    Map::each(%score, "MapDemo::show", "  ");
    //   Zed = 3
    //   Ana = 5

    echo("--- 4: sort by value ---");
    Map::incr(%score, "Bob", 4);
    Map::sortByValue(%score);
    Map::each(%score, "MapDemo::show", "  ");
    //   Ana = 5
    //   Bob = 4
    //   Zed = 3
    Map::sortByValue(%score, 1);
    echo(Map::keyAt(%score, 0));                // Zed  (lowest first)
    Map::destroy(%score);

    echo("--- 5: fast mode ---");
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

    echo("--- 6: a class holding a map ---");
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
