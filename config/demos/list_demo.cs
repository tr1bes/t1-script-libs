// list_demo.cs  -  sorting, joining and splitting lists.
//
//   exec("demos\\list_demo.cs");
//   ListDemo::run();

import("std.list");

function ListDemo::run()
{
    %l = List::create();
    List::add(%l, "banana");
    List::add(%l, "Apple");
    List::add(%l, "cherry");
    List::add(%l, "apple pie");

    List::sort(%l);
    echo(List::join(%l, ", "));        // Apple, apple pie, banana, cherry
    List::reverse(%l);
    echo(List::join(%l, ", "));        // cherry, banana, apple pie, Apple

    %n = List::create();
    List::add(%n, 10);  List::add(%n, 9);  List::add(%n, 100);  List::add(%n, 2);
    List::sortNum(%n);
    echo(List::join(%n));              // 100 10 9 2     (highest first)
    List::sortNum(%n, 1);
    echo(List::join(%n));              // 2 9 10 100     (lowest first)
    echo(List::sum(%n));               // 121
    echo(List::max(%n));               // 100
    echo(List::min(%n));               // 2

    %parts = List::split("red,green,blue", ",");
    echo(List::size(%parts));          // 3
    echo(List::get(%parts, 1));        // green

    List::destroy(%l);  List::destroy(%n);  List::destroy(%parts);
}
