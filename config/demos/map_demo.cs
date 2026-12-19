// map_demo.cs  -  try the map library.
//
//   exec("demos\\map_demo.cs");
//   MapDemo::run();
//
// Expected output is in the comments next to each line.
// More (fast mode, a map inside a class): map_more_demo.cs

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

    echo("done");
}
