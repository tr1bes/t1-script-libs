// probe.cs  -  run this FIRST. It checks the engine behavior the class
// runtime depends on and prints PASS, FAIL or INFO for each item.
//
// From the console:   exec("tests\\probe.cs");   Probe::run();
//
// A missing function shows up as a console error on that line; that is a
// useful answer too. Send me the output and I will adjust the runtime.

function Probe::check(%name, %ok)
{
    if (%ok) {
        echo("PASS  " @ %name);
    }
    else {
        echo("FAIL  " @ %name);
    }
}

function Probe::two(%a, %b)
{
    return %a + %b;
}

function Probe::first(%a, %b)
{
    return %a;
}

function Probe::run()
{
    echo("---- probe start ----");

    // 1. string equality with ==
    Probe::check("== on equal strings", "abc" == "abc");
    Probe::check("!= on different strings", "abc" != "abd");
    if ("Red" == "red") {
        echo("INFO  == is case-insensitive on this build");
    }
    else {
        echo("INFO  == is case-SENSITIVE on this build");
    }

    // 2. String::ICompare return value (Str::eq depends on it)
    Probe::check("String::ICompare equal is 0", String::ICompare("Red", "red") == 0);
    Probe::check("String::ICompare different is not 0", String::ICompare("Red", "Blue") != 0);

    // 3. String::len, getSubStr (start, length)
    Probe::check("String::len", String::len("abcd") == 4);
    Probe::check("String::len of empty", String::len("") == 0);
    Probe::check("String::getSubStr(str, start, length)", String::getSubStr("{abc", 0, 1) == "{");

    // 4. getWord, including running off the end
    Probe::check("getWord", getWord("a b c", 1) == "b");
    echo("INFO  getWord past the end returns '" @ getWord("a b", 5) @ "' (1.40 gives -1; the runtime does not rely on it)");

    // 5. string-keyed arrays
    %key = "abc" @ "_" @ "def";
    $Probe::arr[%key] = 5;
    $Probe::arr["other"] = 7;
    Probe::check("string-keyed array", $Probe::arr[%key] == 5 && $Probe::arr["other"] == 7);

    // 6. ++, += and && ||
    %n = 1;
    %n++;
    %n += 3;
    Probe::check("++ and +=", %n == 5);
    Probe::check("&& || !", (%n > 1 && %n < 9) || !(%n > 0));

    // 7. eval can assign a function result to a global
    $Probe::g0 = 1;
    $Probe::g1 = 2;
    $Probe::r = "";
    eval("$Probe::r = Probe::two($Probe::g0,$Probe::g1);");
    Probe::check("eval assigns a function result", $Probe::r == 3);

    // 8. a function name built at run time
    %name = "Probe" @ "::" @ "two";
    $Probe::r = "";
    eval("$Probe::r = " @ %name @ "(10,20);");
    Probe::check("call by built name", $Probe::r == 30);

    // 9. fewer arguments than parameters
    $Probe::r = "";
    eval("$Probe::r = Probe::first(7);");
    Probe::check("missing arguments are allowed", $Probe::r == 7);

    // 10. more arguments than parameters (informational)
    $Probe::r = "";
    eval("$Probe::r = Probe::first(8,9,10,11);");
    if ($Probe::r == 8) {
        echo("INFO  extra arguments are ignored");
    }
    else {
        echo("INFO  extra arguments are NOT ignored (the runtime trims them anyway)");
    }

    // 11. isFunction (method lookup depends on it)
    Probe::check("isFunction finds a real function", isFunction("Probe::two") == 1);
    Probe::check("isFunction rejects a missing one", isFunction("Probe::doesNotExist") != 1);

    // 12. String::findSubStr (the import system's version check uses it)
    Probe::check("String::findSubStr finds", String::findSubStr("1.2.3", ".") == 1);
    Probe::check("String::findSubStr gives -1 when absent", String::findSubStr("123", ".") == -1);

    // 12b. the other String functions (from the 1.40 test files). std.matcher uses
    // String::starts; the rest are here so a run shows which ones your build has.
    Probe::check("String::starts true", String::starts("abcdefghi", "abcd") == 1);
    Probe::check("String::starts false", String::starts("abcdefghi", "bcd") != 1);
    Probe::check("String::ends true", String::ends("abcdefghi", "fghi") == 1);
    Probe::check("String::ends false", String::ends("abcdefghi", "abcd") != 1);
    Probe::check("String::left", String::left("abcdefghi", 3) == "abc");
    Probe::check("String::right", String::right("abcdefghi", 3) == "ghi");
    Probe::check("String::trim", String::trim("   a b   ") == "a b");
    Probe::check("String::replace", String::replace("a b c", " ", "::") == "a::b::c");
    Probe::check("String::char", String::char("aBc", 1) == "B");
    Probe::check("String::empty on spaces", String::empty("     ") == 1);
    Probe::check("String::empty on nothing", String::empty("") == 1);
    echo("INFO  String::empty(\"0\") gives [" @ String::empty("0") @ "]  (it must NOT be 1 before it can replace String::len(x) == 0)");

    // 12c. what std.list sorting and std.textfit rely on
    Probe::check("ord(a) is 97", ord("a") == 97);
    Probe::check("chr(97) is a", chr("97") == "a");
    Probe::check("String::tolower", String::tolower("AbC") == "abc");
    Probe::check("Font width is more than 0", Font::getStringPixelWidth("sf_orange214_10.pft", "abc") > 0);
    Probe::check("Longer text is wider", Font::getStringPixelWidth("sf_orange214_10.pft", "abcdef") > Font::getStringPixelWidth("sf_orange214_10.pft", "abc"));

    // 12d. things the Collector script uses (std.stats, std.phase)
    Probe::check("getSimTime gives a number", getSimTime() >= 0);
    echo("INFO  getSimTime() = " @ getSimTime() @ "  (check this against a stopwatch: Phase::since() assumes seconds)");
    if (isFunction("Client::getFirst")) {
        echo("PASS  Client::getFirst exists, first client is [" @ Client::getFirst() @ "]  (-1 means nobody)");
    }
    else {
        echo("INFO  Client::getFirst not found (std.stats then cannot seed players already on the server)");
    }
    Probe::check("^ is exclusive or", (1 ^ 1) == 0 && (0 ^ 1) == 1);

    // 12e. what std.menu and std.roster rely on. INFO only: a built-in may not show
    // up in isFunction even when it works.
    echo("INFO  isFunction: NewActionMap=" @ isFunction("NewActionMap") @ " PushActionMap=" @ isFunction("PushActionMap") @ " PopActionMap=" @ isFunction("PopActionMap") @ " bindCommand=" @ isFunction("bindCommand"));
    echo("INFO  isFunction: Client::getName=" @ isFunction("Client::getName") @ " Client::getTeam=" @ isFunction("Client::getTeam") @ " Client::getNext=" @ isFunction("Client::getNext"));

    // 12f. names the libraries define. If one of these is already a function BEFORE
    // you import the libraries, another script of yours uses the same name and the
    // two would overwrite each other (T1 ignores letter case).
    %clash = "";
    %names = "KeyMenu::open KeyMenu::add Roster::count Text::width Match::map Set::add Phase::now Hook::before Test::run Assert::equal Queue::push Pile::push Goal::add Toast::show Session::get PlayerStats::get List::add Map::get Signal::emit Timer::after Watch::var Scoreboard::create Library::list Obj::new Class::create";
    %nn = Str::wordCount(%names);
    for (%i = 0; %i < %nn; %i++) {
        if (isFunction(getWord(%names, %i))) {
            %clash = %clash @ " " @ getWord(%names, %i);
        }
    }
    if (String::len(%clash) == 0) {
        echo("PASS  none of the library function names are already in use");
    }
    else {
        echo("INFO  already defined:" @ %clash @ "  (fine if the libraries are loaded already; otherwise another script uses these names)");
    }

    // 12g. what std.trace and std.mock rely on: defining a function from text
    eval("function Probe::madeFromText(%x) { return %x + 1; }");
    if (isFunction("Probe::madeFromText") && Probe::madeFromText(1) == 2) {
        echo("PASS  eval can define a function (std.trace and std.mock can build their hooks)");
    }
    else {
        echo("FAIL  eval cannot define a function from text (std.trace and std.mock will not work)");
    }

    // 13. isFile path style used by the import system
    if (isFile("config\\libs\\lib.cs")) {
        echo("PASS  isFile sees config\\libs\\lib.cs");
    }
    else {
        echo("INFO  config\\libs\\lib.cs not found (fine if the import system is not installed yet)");
    }

    echo("---- probe finished ----");
}
