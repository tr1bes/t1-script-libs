// test.cs  -  checks (Assert::) and named tests (Test::) for your scripts.
//
//   import("std.test");
//
// Checks. Each one says what it expects, and prints a line only when it fails:
//
//   Assert::equal(%actual, %expected, "label");      same value (ignores letter case)
//   Assert::exact(%actual, %expected, "label");      same text, letter case included
//   Assert::notEqual(%actual, %other, "label");
//   Assert::true(%value, "label");                   anything but "" and 0
//   Assert::false(%value, "label");                  "" or 0
//   Assert::greater(%a, %b, "label");   Assert::less(%a, %b, "label");
//   Assert::near(%a, %b, %tolerance, "label");       numbers within a tolerance
//   Assert::contains(%text, %part, "label");
//   Assert::fail("label");                           a check that always fails
//   Assert::report();   Assert::reset();             totals so far / start again
//
// Equality ignores letter case because == does on this build (tests\probe.cs shows it).
// Use Assert::exact when case matters.
//
// Tests. A test is a function that makes checks. Give it a suite and a name:
//
//   function MyMod::testAdd()
//   {
//       Assert::equal(MyMod::add(2, 3), 5, "2 + 3");
//   }
//   Test::add("MyMod", "adding", "MyMod::testAdd");
//
//   Test::run();             run every test, then print a summary
//   Test::run("MyMod");      run one suite
//   Test::setup("MyMod", "MyMod::before");       run before each test in the suite
//   Test::teardown("MyMod", "MyMod::after");     run after each test in the suite
//   Test::verbose(1);        also print every check that passes
//   Test::list();   Test::count();   Test::clear();
//
// Test::run gives back how many tests failed, so  if (Test::run() == 0) { ... }.
// Registering a test with the same suite and name again replaces it, which makes
// it safe to run your script again. A failing check prints a line such as
//   FAIL  [MyMod/adding] 2 + 3: expected [5] got [6]
// and the test goes on. Tests run one after another and should not add or remove
// tests while running. T1 cannot catch a script error, so a test that causes one
// stops the run where it happened.

function Assert::count()
{
    return $Test::Pass + $Test::Fail;
}

function Assert::reset()
{
    $Test::Pass = 0;
    $Test::Fail = 0;
}

function Assert::record(%ok, %label, %detail)
{
    if (%ok) {
        $Test::Pass = $Test::Pass + 1;
        if ($Test::Verbose == 1) {
            echo("  ok    " @ %label);
        }
        return 1;
    }
    $Test::Fail = $Test::Fail + 1;
    $Test::TestFail = $Test::TestFail + 1;
    %where = "";
    if (String::len($Test::Current) > 0) {
        %where = "[" @ $Test::Current @ "] ";
    }
    echo("FAIL  " @ %where @ %label @ %detail);
    return 0;
}

function Assert::equal(%actual, %expected, %label)
{
    return Assert::record(%actual == %expected, %label, ": expected [" @ %expected @ "] got [" @ %actual @ "]");
}

function Assert::notEqual(%actual, %other, %label)
{
    return Assert::record(%actual != %other, %label, ": expected something other than [" @ %other @ "]");
}

// same text including letter case
function Assert::exact(%actual, %expected, %label)
{
    %ok = 1;
    %n = String::len(%actual);
    if (%n != String::len(%expected)) {
        %ok = 0;
    }
    else {
        for (%i = 0; %i < %n; %i++) {
            if (ord(String::getSubStr(%actual, %i, 1)) != ord(String::getSubStr(%expected, %i, 1))) {
                %ok = 0;
                %i = %n;
            }
        }
    }
    return Assert::record(%ok, %label, ": expected exactly [" @ %expected @ "] got [" @ %actual @ "]");
}

function Assert::isTrue(%value)
{
    if (String::len(%value) == 0) {
        return 0;
    }
    if (%value == "0") {
        return 0;
    }
    return 1;
}

function Assert::true(%value, %label)
{
    return Assert::record(Assert::isTrue(%value), %label, ": expected true, got [" @ %value @ "]");
}

function Assert::false(%value, %label)
{
    return Assert::record(!Assert::isTrue(%value), %label, ": expected false, got [" @ %value @ "]");
}

function Assert::greater(%a, %b, %label)
{
    return Assert::record(%a > %b, %label, ": expected [" @ %a @ "] to be greater than [" @ %b @ "]");
}

function Assert::less(%a, %b, %label)
{
    return Assert::record(%a < %b, %label, ": expected [" @ %a @ "] to be less than [" @ %b @ "]");
}

function Assert::near(%a, %b, %tolerance, %label)
{
    return Assert::record(abs(%a - %b) <= %tolerance, %label, ": expected [" @ %a @ "] within " @ %tolerance @ " of [" @ %b @ "]");
}

function Assert::contains(%text, %part, %label)
{
    return Assert::record(String::findSubStr(%text, %part) >= 0, %label, ": expected [" @ %text @ "] to contain [" @ %part @ "]");
}

function Assert::fail(%label)
{
    return Assert::record(0, %label, "");
}

function Assert::report()
{
    echo("Checks: " @ Assert::count() @ ", passed " @ ($Test::Pass + 0) @ ", failed " @ ($Test::Fail + 0));
}

// ------------------------------------------------------------
// Tests
// ------------------------------------------------------------

function Test::count()
{
    if (String::len($Test::N) == 0) {
        return 0;
    }
    return $Test::N;
}

function Test::verbose(%on)
{
    $Test::Verbose = %on;
}

function Test::indexOf(%suite, %name)
{
    %n = Test::count();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Test::Suite[%i], %suite)) {
            if (Str::eq($Test::Name[%i], %name)) {
                return %i;
            }
        }
    }
    return -1;
}

// register a test (the same suite and name again replaces it)
function Test::add(%suite, %name, %fn)
{
    %i = Test::indexOf(%suite, %name);
    if (%i < 0) {
        %i = Test::count();
        $Test::N = %i + 1;
        $Test::Suite[%i] = %suite;
        $Test::Name[%i] = %name;
    }
    $Test::Fn[%i] = %fn;
    return %i;
}

function Test::setup(%suite, %fn)
{
    $Test::Setup[%suite] = %fn;
}

function Test::teardown(%suite, %fn)
{
    $Test::Teardown[%suite] = %fn;
}

function Test::clear()
{
    %n = Test::count();
    for (%i = 0; %i < %n; %i++) {
        $Test::Suite[%i] = "";
        $Test::Name[%i] = "";
        $Test::Fn[%i] = "";
    }
    $Test::N = 0;
}

function Test::list()
{
    %n = Test::count();
    echo("Tests (" @ %n @ "):");
    for (%i = 0; %i < %n; %i++) {
        echo("  " @ $Test::Suite[%i] @ "/" @ $Test::Name[%i] @ " -> " @ $Test::Fn[%i]);
    }
}

// run the tests (one suite, or all). Gives how many tests failed.
function Test::run(%suite)
{
    Assert::reset();
    %n = Test::count();
    %ran = 0;
    %failed = 0;
    for (%i = 0; %i < %n; %i++) {
        %s = $Test::Suite[%i];
        if (String::len(%suite) == 0 || Str::eq(%s, %suite)) {
            $Test::Current = %s @ "/" @ $Test::Name[%i];
            $Test::TestFail = 0;
            if (String::len($Test::Setup[%s]) > 0) {
                Fn::call($Test::Setup[%s]);
            }
            Fn::call($Test::Fn[%i]);
            if (String::len($Test::Teardown[%s]) > 0) {
                Fn::call($Test::Teardown[%s]);
            }
            %ran++;
            if ($Test::TestFail > 0) {
                %failed++;
            }
        }
    }
    $Test::Current = "";
    echo("Tests: " @ %ran @ " run, " @ (%ran - %failed) @ " passed, " @ %failed @ " failed  (" @ Assert::count() @ " checks, " @ $Test::Fail @ " failed)");
    return %failed;
}
