// help.cs  -  look up a library function from inside the game.
//
//   import("std.help");
//
//   Help::libs();                 list every library with a one-line title
//   Help::lib("std.menu");        list the functions in one library
//   Help::fn("KeyMenu::open");       what one function does, with an example
//   Help::find("cooldown");       every function whose name or description has that word
//
// Each library folder holds its own help in helpdoc.cs, made from the documentation when
// it is built (tools/docs/build.py). When std.help loads it looks at every library folder
// it can find and runs that file. A library with no helpdoc.cs is listed as "(no help yet)".
// Letter case is ignored.

function Help::count()
{
    if (String::len($Help::N) == 0) {
        return 0;
    }
    return $Help::N;
}

function Help::libCount()
{
    if (String::len($Help::NL) == 0) {
        return 0;
    }
    return $Help::NL;
}

// used by the helpdoc.cs files
function Help::addLib(%id, %title)
{
    %i = Help::libCount();
    for (%k = 0; %k < %i; %k++) {
        if (Str::eq($Help::LibId[%k], %id)) {
            return;                       // a library with two sections is listed once
        }
    }
    $Help::LibId[%i] = %id;
    $Help::LibTitle[%i] = %title;
    $Help::NL = %i + 1;
}

function Help::add(%lib, %name, %sig, %text)
{
    %i = Help::count();
    $Help::Lib[%i] = %lib;
    $Help::Name[%i] = %name;
    $Help::Sig[%i] = %sig;
    $Help::Text[%i] = %text;
    $Help::Ex[%i] = 0;
    $Help::N = %i + 1;
}

// one line of the example for the function added last
function Help::line(%text)
{
    %i = Help::count() - 1;
    %k = $Help::Ex[%i];
    $Help::ExLine[%i @ "_" @ %k] = %text;
    $Help::Ex[%i] = %k + 1;
}

function Help::has(%haystack, %word)
{
    return String::findSubStr(String::tolower(%haystack), String::tolower(%word)) != -1;
}

function Help::libs()
{
    %n = Help::libCount();
    for (%i = 0; %i < %n; %i++) {
        echo($Help::LibId[%i] @ "   " @ $Help::LibTitle[%i]);
    }
    echo(%n @ " libraries. Help::lib(\"name\") lists the functions in one.");
}

function Help::lib(%id)
{
    %found = 0;
    %n = Help::count();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Help::Lib[%i], %id)) {
            if (%found == 0) {
                echo(%id);
            }
            %found++;
            echo("  " @ $Help::Sig[%i]);
        }
    }
    if (%found == 0) {
        if ($Help::NoHelp[%id] == 1) {
            echo("Help: " @ %id @ " has no help yet (it has no helpdoc.cs).");
        }
        else {
            echo("Help: no library called '" @ %id @ "'. Help::libs() lists them.");
        }
    }
    return %found;
}

function Help::show(%i)
{
    echo($Help::Sig[%i] @ "      [" @ $Help::Lib[%i] @ "]");
    echo("  " @ $Help::Text[%i]);
    %k = $Help::Ex[%i];
    if (%k > 0) {
        echo("  example:");
        for (%j = 0; %j < %k; %j++) {
            echo("    " @ $Help::ExLine[%i @ "_" @ %j]);
        }
    }
}

function Help::fn(%name)
{
    %n = Help::count();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Help::Name[%i], %name)) {
            Help::show(%i);
            return 1;
        }
    }
    echo("Help: no function called '" @ %name @ "'. Help::find(\"word\") searches by word.");
    return 0;
}

function Help::find(%word)
{
    %found = 0;
    %n = Help::count();
    for (%i = 0; %i < %n; %i++) {
        if (Help::has($Help::Name[%i], %word) || Help::has($Help::Text[%i], %word)) {
            echo($Help::Sig[%i] @ "      [" @ $Help::Lib[%i] @ "]");
            %found++;
        }
    }
    if (%found == 0) {
        echo("Help: nothing found for '" @ %word @ "'.");
    }
    return %found;
}

// ------------------------------------------------------------
// Loading each library's help
// ------------------------------------------------------------

// "libs/std.list/library.cs" -> "std.list"
function Help::idOf(%path, %root)
{
    %rest = String::getSubStr(%path, String::len(%root), 1000);
    %slash = String::findSubStr(%rest, "/");
    return String::getSubStr(%rest, 0, %slash);
}

function Help::loadLib(%root, %id)
{
    if ($Help::Loaded[%id] == 1) {
        return;
    }
    $Help::Loaded[%id] = 1;
    %rel = %root @ %id @ "/helpdoc.cs";
    if (Lib::fileExists(%rel)) {
        exec(%rel);
    }
    else {
        $Help::NoHelp[%id] = 1;
        Help::addLib(%id, %id @ " (no help yet)");
    }
}

// every folder with a library.cs in every library root, the way import looks for them
function Help::loadAll()
{
    %pattern = "";
    for (%r = 0; %r < $Lib::PathNum; %r++) {
        %root = Lib::slashes($Lib::PathDir[%r]);
        %f = File::findFirst(%root @ "*/library.cs");
        %guard = 0;
        while (%f != "" && %guard < 500) {
            Help::loadLib(%root, Help::idOf(%f, %root));
            %guard++;
            %f = File::findNext(%root @ "*/library.cs");
        }
    }
    // the import system's own help sits beside lib.cs
    if (Lib::fileExists("libs\\helpdoc.cs")) {
        exec("libs/helpdoc.cs");
    }
}

// A to Z, so the list does not depend on the order the folders were found in
function Help::sortLibs()
{
    %n = Help::libCount();
    %l = List::create();
    for (%i = 0; %i < %n; %i++) {
        List::add(%l, $Help::LibId[%i]);
    }
    List::sort(%l);
    for (%i = 0; %i < %n; %i++) {
        %id = List::get(%l, %i);
        for (%k = 0; %k < %n; %k++) {
            if (Str::eq($Help::LibId[%k], %id)) {
                $Help::SortTitle[%i] = $Help::LibTitle[%k];
            }
        }
        $Help::SortId[%i] = %id;
    }
    for (%i = 0; %i < %n; %i++) {
        $Help::LibId[%i] = $Help::SortId[%i];
        $Help::LibTitle[%i] = $Help::SortTitle[%i];
    }
    List::destroy(%l);
}

Help::loadAll();
Help::sortLibs();
