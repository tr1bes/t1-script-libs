// selftest.cs  -  checks the libraries themselves, without a server.
//
//   exec("tests\\selftest.cs");
//   SelfTest::run();
//
// It tests std.list, std.map, std.set, std.queue, std.pile, std.textfit,
// std.hook, std.once, std.mock, std.trace, std.help, std.cycle, std.profiles and std.when. Nothing here touches the live game: stats, session, goals, phase and
// the HUD libraries are tried with their own demos instead, because they would
// reset or draw on the real game.
//
// A good run ends with:  Tests: 14 run, 14 passed, 0 failed
// Send me any FAIL lines.

import("std.test");
import("std.list");
import("std.map");
import("std.set");
import("std.queue");
import("std.pile");
import("std.textfit");
import("std.hook");
import("std.once");
import("std.mock");
import("std.trace");
import("std.help");
import("std.cycle");
import("std.profiles");
import("std.when");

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
    Pile::push(%s, "main");  Pile::push(%s, "options");  Pile::push(%s, "colors");
    Assert::equal(Pile::peek(%s), "colors", "peek is the top");
    Assert::equal(Pile::pop(%s), "colors", "last in, first out");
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
    Assert::equal(Hook::count(), $SelfTest::Hooks, "no hooks left");
}

// ---- std.once
function SelfTest::onceSay(%text)
{
    $SelfTest::OnceCount = $SelfTest::OnceCount + 1;
}

function SelfTest::once()
{
    $SelfTest::OnceCount = 0;
    Once::reset("map");
    Assert::equal(Once::map("selftest", "SelfTest::onceSay", "x"), 1, "first call runs");
    Assert::equal(Once::map("selftest", "SelfTest::onceSay", "x"), 0, "second call does not");
    Assert::equal($SelfTest::OnceCount, 1, "ran exactly once");
    Assert::equal(Once::done("map", "selftest"), 1, "done");
    Assert::equal(Once::match("selftest", "SelfTest::onceSay", "x"), 1, "other scope is separate");
    Once::forget("map", "selftest");
    Assert::equal(Once::done("map", "selftest"), 0, "forget");
    Once::reset("map");
    Once::reset("match");
}

// ---- std.mock and std.trace (they build hook functions from text)
function SelfTest::target(%a, %b)
{
    return %a + %b;
}

function SelfTest::fake(%a, %b)
{
    return 42;
}

function SelfTest::mock()
{
    Assert::equal(SelfTest::target(1, 2), 3, "target alone");
    Mock::returns("SelfTest::target", 7, "a b");
    Assert::equal(SelfTest::target(1, 2), 7, "mock returns a value");
    Assert::equal(Mock::calls("SelfTest::target"), 1, "call counted");
    Mock::with("SelfTest::target", "SelfTest::fake", "a b");
    Assert::equal(SelfTest::target(1, 2), 42, "mock with a function");
    Mock::restoreAll();
    Assert::equal(SelfTest::target(1, 2), 3, "restored");
}

function SelfTest::trace()
{
    Assert::equal(Trace::on("SelfTest::target", "a b"), 1, "trace turns on");
    Assert::equal(SelfTest::target(1, 2), 3, "result is not changed");
    Assert::equal(Trace::count("SelfTest::target"), 1, "call counted");
    Trace::off("SelfTest::target");
    Assert::equal(SelfTest::target(2, 2), 4, "works after trace off");
    Assert::equal(Hook::count(), $SelfTest::Hooks, "no hooks left");
}

// ---- std.help
function SelfTest::help()
{
    Assert::true(Help::count() > 100, "help has entries");
    Assert::equal(Help::fn("Pile::push"), 1, "finds a function");
    Assert::equal(Help::fn("No::suchFunction"), 0, "unknown function");
    Assert::true(Help::find("pile") > 0, "search finds something");
}

function SelfTest::cycle()
{
    Cycle::create("selftest", "a", "b", "c");
    Assert::equal(Cycle::count("selftest"), 3, "count");
    Assert::equal(Cycle::peek("selftest"), "a", "peek does not move on");
    Assert::equal(Cycle::next("selftest"), "a", "first");
    Assert::equal(Cycle::next("selftest"), "b", "second");
    Assert::equal(Cycle::next("selftest"), "c", "third");
    Assert::equal(Cycle::next("selftest"), "a", "starts over");
    Cycle::reset("selftest");
    Assert::equal(Cycle::next("selftest"), "a", "reset goes back to the first");

    // random: every round of three gives each item once, and a new round never starts with the last item
    %ok = 1;
    %last = "";
    for (%r = 0; %r < 40; %r++) {
        %x = Cycle::random("selftest");
        %y = Cycle::random("selftest");
        %z = Cycle::random("selftest");
        if (%x == %y || %x == %z || %y == %z) { %ok = 0; }
        if (%x == %last) { %ok = 0; }
        %last = %z;
    }
    Assert::true(%ok, "random uses every item before repeating");
    Assert::equal(Cycle::next("nothing"), "", "unknown cycle gives nothing");
    Cycle::clear("selftest");
    Assert::equal(Cycle::count("selftest"), 0, "clear");
}

function SelfTest::profile()
{
    $SelfTest::PSens = 1;
    $SelfTest::PZoom = "False";
    Profiles::set("stSniper", "$SelfTest::PSens", 0.3);
    Profiles::set("stSniper", "$SelfTest::PZoom", "True");
    Profiles::set("stSniper", "$SelfTest::PSens", 0.4);      // same variable again: replaced, not added
    Assert::true(Profiles::exists("stSniper"), "exists");
    Assert::equal(Profiles::apply("stSniper"), 2, "apply gives the number of variables");
    Assert::equal($SelfTest::PSens, 0.4, "number set");
    Assert::equal($SelfTest::PZoom, "True", "text set");
    Assert::equal(Profiles::current(), "stSniper", "current");
    $SelfTest::PSens = 7;
    Profiles::capture("stNow", "$SelfTest::PSens $SelfTest::PZoom");
    $SelfTest::PSens = 9;
    Profiles::apply("stNow");
    Assert::equal($SelfTest::PSens, 7, "capture keeps the value from then");
    Profiles::byMap("SelfTestMap", "stSniper");
    ProfilesTracker::onMapLoaded(0, "selftestmap", "CTF");     // the handler the game event calls
    Assert::equal(Profiles::current(), "stSniper", "a map rule applies its profile (case does not matter)");
    Assert::equal($SelfTest::PSens, 0.4, "map rule set the values");
    Assert::equal(Profiles::apply("noSuchProfile"), 0, "unknown profile gives 0");
    Profiles::remove("stSniper");
    Profiles::remove("stNow");
    Assert::equal(Profiles::forMap("SelfTestMap"), "", "removing a profile removes its map rule");
    Assert::equal(Profiles::count(), $SelfTest::Profiles, "no profiles left");
}

function SelfTest::whenName(%cl)
{
    return "P" @ %cl;
}

function SelfTest::whenSay(%a, %b, %c, %d)
{
    $SelfTest::WhenOut = $SelfTest::WhenOut @ "[" @ %a @ "|" @ %b @ "]";
}

function SelfTest::when()
{
    $SelfTest::WhenOut = "";
    $When::NameFn = "SelfTest::whenName";
    $GameEvents::Me = 7;
    %base = When::count();
    %a = When::onMyKill("run", "SelfTest::whenSay");
    Assert::equal(When::onMyKill("run", "SelfTest::whenSay"), %a, "the same rule is not added twice");
    Assert::equal(When::count(), %base + 1, "count");
    Assert::equal(When::onMyKill("bogus", "x"), -1, "unknown action is refused");

    // the handler the game event calls, without touching other scripts
    WhenTracker::onMyKill(0, 9, "Disc");
    Assert::equal($SelfTest::WhenOut, "[P9|Disc]", "run gets the values in order");
    When::off(%a);
    WhenTracker::onMyKill(0, 9, "Disc");
    Assert::equal($SelfTest::WhenOut, "[P9|Disc]", "a rule that is off does nothing");
    When::on(%a);
    WhenTracker::onMyKill(0, 3, "Mine");
    Assert::equal($SelfTest::WhenOut, "[P9|Disc][P3|Mine]", "on again");

    $When::Name[0] = "who";  $When::Val[0] = "Ana";  $When::Name[1] = "n";  $When::Val[1] = "{who}";
    Assert::exact(When::fill("{who} said {n} to {who}"), "Ana said {who} to Ana", "fill replaces every name once");

    $SelfTest::WhenOut = "";
    When::onMessage("{who} took the {what}", "run", "SelfTest::whenSay");
    Listen::feed("Zed took the flag");
    Assert::equal($SelfTest::WhenOut, "[Zed|flag]", "message captures");

    When::remove(%a);
    Assert::equal(When::count(), %base + 1, "remove");
    When::clear();
    Assert::equal(When::count(), 0, "clear");
    $When::NameFn = "";
    $GameEvents::Me = "";
}

function SelfTest::run()
{
    $SelfTest::Hooks = Hook::count();            // hooks other scripts already made are not ours to count
    $SelfTest::Profiles = Profiles::count();
    Test::clear();
    Test::add("libs", "std.list", "SelfTest::list");
    Test::add("libs", "std.map", "SelfTest::map");
    Test::add("libs", "std.set", "SelfTest::set");
    Test::add("libs", "std.queue", "SelfTest::queue");
    Test::add("libs", "std.pile", "SelfTest::pile");
    Test::add("libs", "std.textfit", "SelfTest::textfit");
    Test::add("libs", "std.hook", "SelfTest::hook");
    Test::add("libs", "std.once", "SelfTest::once");
    Test::add("libs", "std.mock", "SelfTest::mock");
    Test::add("libs", "std.trace", "SelfTest::trace");
    Test::add("libs", "std.help", "SelfTest::help");
    Test::add("libs", "std.cycle", "SelfTest::cycle");
    Test::add("libs", "std.profiles", "SelfTest::profile");
    Test::add("libs", "std.when", "SelfTest::when");
    return Test::run();
}
