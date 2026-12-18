// selftest.cs  -  checks the libraries themselves, without a server.
//
//   exec("selftest.cs");
//   SelfTest::run();
//
// It tests std.list, std.map, std.set, std.queue, std.pile, std.textfit and
// std.hook. Nothing here touches the live game: stats, session, goals, phase and
// the HUD libraries are tried with their own demos instead, because they would
// reset or draw on the real game.
//
// A good run ends with:  Tests: 7 run, 7 passed, 0 failed
// Send me any FAIL lines.

import("std.test");
import("std.list");
import("std.map");
import("std.set");
import("std.queue");
import("std.pile");
import("std.textfit");
import("std.hook");

// ---- std.list
function SelfTest::list()
{
    %l = List::create();
    List::add(%l, "banana");  List::add(%l, "Apple");  List::add(%l, "cherry");  List::add(%l, "apple pie");
    Assert::equal(List::size(%l), 4, "size");
    List::sort(%l);
    Assert::exact(List::join(%l, ", "), "Apple, apple pie, banana, cherry", "sort ignores case, shorter first");
    List::reverse(%l);
    Assert::exact(List::join(%l, ", "), "cherry, banana, apple pie, Apple", "reverse");
    List::destroy(%l);

    %n = List::create();
    List::add(%n, 10);  List::add(%n, 9);  List::add(%n, 100);  List::add(%n, 2);
    List::sortNum(%n);
    Assert::equal(List::join(%n), "100 10 9 2", "sortNum highest first");
    List::sortNum(%n, 1);
    Assert::equal(List::join(%n), "2 9 10 100", "sortNum lowest first");
    Assert::equal(List::sum(%n), 121, "sum");
    Assert::equal(List::max(%n), 100, "max");
    Assert::equal(List::min(%n), 2, "min");
    List::destroy(%n);

    %p = List::split("red,green,blue", ",");
    Assert::equal(List::size(%p), 3, "split size");
    Assert::equal(List::get(%p, 1), "green", "split item");
    List::destroy(%p);
    %q = List::split("a,,b", ",");
    Assert::equal(List::size(%q), 3, "split keeps empty pieces");
    List::destroy(%q);
}

// ---- std.map
function SelfTest::map()
{
    %m = Map::create();
    Map::set(%m, "Ana", 3);
    Assert::equal(Map::get(%m, "ANA"), 3, "keys ignore case");
    Assert::equal(Map::incr(%m, "Zed", 5), 5, "incr starts at 0");
    Assert::equal(Map::incr(%m, "Zed"), 6, "incr by 1");
    Assert::equal(Map::size(%m), 2, "size");
    Assert::equal(Map::getOr(%m, "Bob", 0), 0, "getOr default");
    Assert::true(Map::has(%m, "zed"), "has");
    Map::sortByValue(%m);
    Assert::equal(Map::keyAt(%m, 0), "Zed", "sortByValue highest first");
    Assert::equal(Map::remove(%m, "Zed"), 1, "remove");
    Assert::false(Map::has(%m, "Zed"), "removed key is gone");
    Map::destroy(%m);
}

// ---- std.set
function SelfTest::set()
{
    %a = Set::create();
    Assert::equal(Set::add(%a, "Ana"), 1, "new value");
    Assert::equal(Set::add(%a, "ana"), 0, "duplicate ignoring case");
    Set::add(%a, "Zed");
    %b = Set::create();
    Set::add(%b, "Zed");  Set::add(%b, "Bob");
    %u = Set::union(%a, %b);
    %i = Set::intersect(%a, %b);
    %m = Set::minus(%a, %b);
    Assert::equal(Set::size(%u), 3, "union size");
    Assert::equal(Set::size(%i), 1, "intersect size");
    Assert::equal(Set::nameAt(%i, 0), "Zed", "intersect value");
    Assert::equal(Set::nameAt(%m, 0), "Ana", "minus value");
    Assert::equal(Set::remove(%a, "Ana"), 1, "remove");
    Assert::equal(Set::size(%a), 1, "size after remove");
    Set::destroy(%a);  Set::destroy(%b);  Set::destroy(%u);  Set::destroy(%i);  Set::destroy(%m);
}

// ---- std.queue and std.pile
function SelfTest::queue()
{
    %q = Queue::create();
    Queue::push(%q, "one");  Queue::push(%q, "two");  Queue::push(%q, "three");
    Assert::equal(Queue::size(%q), 3, "size");
    Assert::equal(Queue::peek(%q), "one", "peek");
    Assert::equal(Queue::pop(%q), "one", "first in, first out");
    Assert::equal(Queue::pop(%q), "two", "second");
    Assert::equal(Queue::pop(%q), "three", "third");
    Assert::true(Queue::isEmpty(%q), "empty at the end");
    Assert::equal(Queue::pop(%q), "", "pop of empty");
    Queue::destroy(%q);
}

function SelfTest::pile()
{
    %s = Pile::create();
    Pile::push(%s, "main");  Pile::push(%s, "options");  Pile::push(%s, "colours");
    Assert::equal(Pile::peek(%s), "colours", "peek is the top");
    Assert::equal(Pile::pop(%s), "colours", "last in, first out");
    Assert::equal(Pile::pop(%s), "options", "second");
    Assert::equal(Pile::size(%s), 1, "size");
    Assert::equal(Pile::pop(%s), "main", "third");
    Assert::true(Pile::isEmpty(%s), "empty at the end");
    Pile::destroy(%s);
}

// ---- std.textfit
function SelfTest::textfit()
{
    %long = "[TR] A very long player name";
    Assert::greater(Text::width("abc"), 0, "width is more than 0");
    Assert::greater(Text::width(%long), Text::width("abc"), "longer text is wider");
    %cut = Text::fit(%long, 90);
    Assert::true(Text::width(%cut) <= 90, "fit stays inside 90 pixels");
    Assert::contains(%cut, "...", "fit adds an ending");
    Assert::exact(Text::fit("Ana", 90), "Ana", "text that fits is unchanged");
    %lines = List::split(Text::wrap("one two three four five six seven eight nine ten", 80), "\n");
    Assert::greater(List::size(%lines), 1, "wrap makes more than one line");
    %ok = 1;
    for (%i = 0; %i < List::size(%lines); %i++) {
        if (Text::width(List::get(%lines, %i)) > 80) {
            %ok = 0;
        }
    }
    Assert::true(%ok, "no wrapped line is wider than 80");
    List::destroy(%lines);
}

// ---- std.hook
function SelfTest::hookTarget(%n)
{
    return %n * 2;
}

function SelfTest::hookTen(%n)
{
    %n = 10;
}

function SelfTest::hookPlusOne(%n)
{
    return_chained %ret + 1;
}

function SelfTest::hookStop(%n)
{
    halt "blocked";
}

function SelfTest::hook()
{
    Assert::equal(SelfTest::hookTarget(3), 6, "target alone");
    Hook::before("SelfTest::hookTarget", "SelfTest::hookTen");
    Assert::equal(SelfTest::hookTarget(3), 20, "before hook changes the argument");
    Hook::after("SelfTest::hookTarget", "SelfTest::hookPlusOne");
    Assert::equal(SelfTest::hookTarget(3), 21, "after hook changes the result");
    Hook::remove("SelfTest::hookTen");
    Assert::equal(SelfTest::hookTarget(3), 7, "remove takes one hook off");
    Hook::before("SelfTest::hookTarget", "SelfTest::hookStop");
    Assert::equal(SelfTest::hookTarget(3), "blocked", "halt stops the call");
    Assert::equal(Hook::removeAll("SelfTest::hookTarget"), 2, "removeAll count");
    Assert::equal(SelfTest::hookTarget(3), 6, "target works again");
    Assert::equal(Hook::count(), 0, "no hooks left");
}

function SelfTest::run()
{
    Test::clear();
    Test::add("libs", "std.list", "SelfTest::list");
    Test::add("libs", "std.map", "SelfTest::map");
    Test::add("libs", "std.set", "SelfTest::set");
    Test::add("libs", "std.queue", "SelfTest::queue");
    Test::add("libs", "std.pile", "SelfTest::pile");
    Test::add("libs", "std.textfit", "SelfTest::textfit");
    Test::add("libs", "std.hook", "SelfTest::hook");
    return Test::run();
}
