// mock.cs  -  stand in for a function while you test, then put it back.
//
//   import("std.mock");
//
//   Mock::returns("Client::getTeam", 1, "cl");     // it now answers 1 without running
//   echo(Client::getTeam(5));                      // 1
//   echo(Mock::calls("Client::getTeam"));          // 1   (how many times it was called)
//   Mock::restore("Client::getTeam");              // the real function again
//
//   Mock::with("PlayerStats::get", "MyTest::fakeGet", "name stat");   // answer from your own function
//   function MyTest::fakeGet(%name, %stat) { return 99; }
//
// The last text is the target's parameter names (no %), in order, because a hook
// must have the same parameters as the function it hooks (see std.hook).
//
// Mock::restoreAll()   put everything back; call it at the end of a test
//   Test::teardown("mysuite", "Mock::restoreAll");
// Mock::calls(target)  how many times the stand-in was called
// Mock::list()         print what is mocked
//
// How it works: a mock is a "before" hook that stops the call and answers for it
// (halt). Like std.trace, it builds that hook from the parameter names with eval; if
// your game cannot define a function from text, Mock says so and does nothing.
// A mock does not touch the real function, so restoring is always safe.

function Mock::n()
{
    if (String::len($Mock::N) == 0) {
        return 0;
    }
    return $Mock::N;
}

function Mock::indexOf(%target)
{
    %n = Mock::n();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Mock::Target[%i], %target)) {
            return %i;
        }
    }
    return -1;
}

function Mock::isOn(%target)
{
    if (Mock::indexOf(%target) >= 0) {
        return 1;
    }
    return 0;
}

function Mock::paramList(%names)
{
    %names = String::Replace(%names, "%", "");
    %out = "";
    %n = Str::wordCount(%names);
    for (%i = 0; %i < %n; %i++) {
        if (%i > 0) {
            %out = %out @ ", ";
        }
        %out = %out @ "%" @ getWord(%names, %i);
    }
    return %out;
}

// ", %name, %stat"  for passing the arguments on (empty when there are none)
function Mock::argList(%names)
{
    %names = String::Replace(%names, "%", "");
    %out = "";
    %n = Str::wordCount(%names);
    for (%i = 0; %i < %n; %i++) {
        %out = %out @ ", %" @ getWord(%names, %i);
    }
    return %out;
}

function Mock::start(%target, %names)
{
    if (Mock::isOn(%target)) {
        Mock::restore(%target);
    }
    $Mock::NextId = $Mock::NextId + 1;
    %hook = "Mock::h" @ $Mock::NextId;
    eval("function " @ %hook @ "(" @ Mock::paramList(%names) @ ") { %r = Mock::answer(\"" @ %target @ "\"" @ Mock::argList(%names) @ "); halt %r; }");
    if (!isFunction(%hook)) {
        echo("std.mock: this game could not define a function from text with eval, so mocking is not available.");
        return 0;
    }
    Hook::before(%target, %hook);
    %i = Mock::n();
    $Mock::N = %i + 1;
    $Mock::Target[%i] = %target;
    $Mock::Hook[%i] = %hook;
    $Mock::Calls[%target] = 0;
    return 1;
}

function Mock::returns(%target, %value, %names)
{
    if (!Mock::start(%target, %names)) {
        return 0;
    }
    $Mock::Fn[%target] = "";
    $Mock::Value[%target] = %value;
    return 1;
}

function Mock::with(%target, %fn, %names)
{
    if (!Mock::start(%target, %names)) {
        return 0;
    }
    $Mock::Fn[%target] = %fn;
    $Mock::Value[%target] = "";
    return 1;
}

// runs when a mocked function is called: counts the call and gives the answer
function Mock::answer(%target, %a0, %a1, %a2, %a3, %a4)
{
    $Mock::Calls[%target] = $Mock::Calls[%target] + 1;
    %fn = $Mock::Fn[%target];
    if (String::len(%fn) > 0) {
        return Fn::call(%fn, %a0, %a1, %a2, %a3, %a4);
    }
    return $Mock::Value[%target];
}

function Mock::calls(%target)
{
    if (String::len($Mock::Calls[%target]) == 0) {
        return 0;
    }
    return $Mock::Calls[%target];
}

function Mock::restore(%target)
{
    %i = Mock::indexOf(%target);
    if (%i < 0) {
        return 0;
    }
    Hook::remove($Mock::Hook[%i]);
    %last = Mock::n() - 1;
    if (%i != %last) {
        $Mock::Target[%i] = $Mock::Target[%last];
        $Mock::Hook[%i] = $Mock::Hook[%last];
    }
    $Mock::Target[%last] = "";
    $Mock::Hook[%last] = "";
    $Mock::N = %last;
    $Mock::Fn[%target] = "";
    $Mock::Value[%target] = "";
    return 1;
}

function Mock::restoreAll()
{
    for (%i = Mock::n() - 1; %i >= 0; %i--) {
        Mock::restore($Mock::Target[%i]);
    }
}

function Mock::list()
{
    %n = Mock::n();
    echo("Mocked " @ %n @ " function(s):");
    for (%i = 0; %i < %n; %i++) {
        %t = $Mock::Target[%i];
        if (String::len($Mock::Fn[%t]) > 0) {
            echo("  " @ %t @ "  answers from " @ $Mock::Fn[%t] @ "  (" @ Mock::calls(%t) @ " calls)");
        }
        else {
            echo("  " @ %t @ "  returns [" @ $Mock::Value[%t] @ "]  (" @ Mock::calls(%t) @ " calls)");
        }
    }
}
