// help.cs  -  look up a library function from inside the game.
//
//   import("std.help");
//
//   Help::libs();                 list every library with a one-line title
//   Help::lib("std.menu");        list the functions in one library
//   Help::fn("KeyMenu::open");       what one function does, with an example
//   Help::find("cooldown");       every function whose name or description has that word
//
// The text comes from the same description the documentation uses (helpdata.cs is
// made when the documentation is built). Letter case is ignored.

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

// used by helpdata.cs
function Help::addLib(%id, %title)
{
    %i = Help::libCount();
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
        echo("Help: no library called '" @ %id @ "'. Help::libs() lists them.");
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
