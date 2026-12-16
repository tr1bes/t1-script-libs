// import_demo.cs  -  a mod that uses libraries instead of copying code.
// Put it in the config folder. From the console:
//     exec("import_demo.cs");   ImportDemo::run();

exec("libs\\lib.cs");

import("std.class");
import("std.lifecycle");
import("std.list");

// a class that keeps a list of recent chat lines
Class::create("ChatLog");
Class::use("ChatLog", "Lifecycle");

function ChatLog::init(%this, %max)
{
    Obj::set(%this, "max", %max);
    Obj::set(%this, "lines", List::create());
}

function ChatLog::onConnect(%this)
{
    List::clear(Obj::get(%this, "lines"));
    echo("ChatLog: cleared for the new server");
}

function ChatLog::add(%this, %line)
{
    %lines = Obj::get(%this, "lines");
    List::add(%lines, %line);
    while (List::size(%lines) > Obj::get(%this, "max")) {
        List::removeAt(%lines, 0);
    }
}

function ChatLog::print(%this)
{
    List::each(Obj::get(%this, "lines"), "ChatLog::printLine");
}

function ChatLog::printLine(%line, %index)
{
    echo("  " @ (%index + 1) @ ". " @ %line);
}

function ImportDemo::run()
{
    Library::list();                       // expect: std.class, std.lifecycle, std.list

    %log = Obj::new("ChatLog", 3);
    Obj::send(%log, "add", "one");
    Obj::send(%log, "add", "two");
    Obj::send(%log, "add", "three");
    Obj::send(%log, "add", "four");        // pushes "one" out
    echo("--- last 3 lines ---");
    Obj::send(%log, "print");              // expect: 1. two  2. three  3. four

    Lifecycle::fireConnect();              // expect: ChatLog: cleared ...
    echo("lines after connect: " @ List::size(Obj::get(%log, "lines")));   // expect: 0

    Obj::destroy(%log);
}
