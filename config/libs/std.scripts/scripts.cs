// scripts.cs  -  a script manager: switch your Modules scripts on or off.
//
//   import("std.scripts");        in autoexec.cs, BEFORE the Autoload("Modules/*.acs.cs") line
//   Scripts::openKey("f10");      a key that opens and closes the list (from any script)
//
// The list shows every Modules/*.acs.cs file. Up and down move, space (or a click) turns
// the script on or off, escape closes. Your choices are saved in scripts_off.cs in your config folder, so
// the game keeps them.
//
//   [x] Name     on
//   [ ] Name     off
//
// How it works: Autoload runs each file once and skips any file it has already run
// ($Autoload::ran["Modules/Name.acs.cs"]). When this library is imported it marks every
// script you turned off as already run, so Autoload skips it. That is why the import has
// to come before the Autoload line.
//
// Turning a script ON that was skipped at startup loads it right away. Turning a script
// OFF cannot unload it (the game cannot forget functions), so it stays until the next
// start; the list says "off at restart".
//
// Scripts::scan()           finds the files (called for you)
// Scripts::count()          how many            Scripts::name(i)   file name number i
// Scripts::isOff(name)      1 if saved as off   Scripts::setOff(name, 1 or 0)
// Scripts::open()  Scripts::close()  Scripts::flip()  Scripts::openKey("f10")
// $Scripts::Folder = "Modules";   $Scripts::Pattern = "*.acs.cs";   if yours differ

$Scripts::Version = "1.0.0";
$Scripts::Folder = "Modules";
$Scripts::Pattern = "*.acs.cs";
$Scripts::Open = 0;
$Scripts::OffFile = "config\\scripts_off.cs";

// load the saved list (the file is written by Scripts::save)
function Scripts::load()
{
    if (Lib::fileExists("scripts_off.cs")) {
        exec("scripts_off.cs");
    }
}

function Scripts::save()
{
    export("$Scripts::OffList", $Scripts::OffFile);
}

// ------------------------------------------------------------
// The saved list: file names separated by spaces
// ------------------------------------------------------------

function Scripts::isOff(%name)
{
    %n = Lib::wordCount($Scripts::OffList);
    for (%i = 0; %i < %n; %i++) {
        if (getWord($Scripts::OffList, %i) == %name) {
            return 1;
        }
    }
    return 0;
}

function Scripts::setOff(%name, %off)
{
    %new = "";
    %n = Lib::wordCount($Scripts::OffList);
    for (%i = 0; %i < %n; %i++) {
        %w = getWord($Scripts::OffList, %i);
        if (%w != %name) {
            %new = %new @ %w @ " ";
        }
    }
    if (%off == 1) {
        %new = %new @ %name @ " ";
    }
    $Scripts::OffList = %new;
    Scripts::save();
}

// ------------------------------------------------------------
// Skipping at startup
// ------------------------------------------------------------

function Scripts::skipOff()
{
    %n = Lib::wordCount($Scripts::OffList);
    for (%i = 0; %i < %n; %i++) {
        %w = getWord($Scripts::OffList, %i);
        $Autoload::ran[$Scripts::Folder @ "/" @ %w] = true;
        echo("scripts: skipping " @ $Scripts::Folder @ "/" @ %w);
    }
}

// ------------------------------------------------------------
// Finding the files
// ------------------------------------------------------------

function Scripts::scan()
{
    %wild = $Scripts::Folder @ "/" @ $Scripts::Pattern;
    %skip = String::len($Scripts::Folder) + 1;
    $Scripts::N = 0;
    %file = File::findFirst(%wild);
    while (%file != "") {
        %short = String::getSubStr(%file, %skip, String::len(%file) - %skip);
        // a name with a space cannot be kept in the saved list, so it is not offered
        if (Lib::wordCount(%short) == 1) {
            $Scripts::Name[$Scripts::N] = %short;
            $Scripts::N++;
        }
        %file = File::findNext(%wild);
    }
}

function Scripts::count()
{
    return $Scripts::N;
}

function Scripts::name(%i)
{
    return $Scripts::Name[%i];
}

// ------------------------------------------------------------
// The list on screen
// ------------------------------------------------------------

function Scripts::label(%i)
{
    %name = $Scripts::Name[%i];
    %file = $Scripts::Folder @ "/" @ %name;
    %loaded = $Autoload::ran[%file] == true;
    if (Scripts::isOff(%name)) {
        if (%loaded) {
            return "[ ] " @ %name @ "  (off at restart)";
        }
        return "[ ] " @ %name;
    }
    if (%loaded) {
        return "[x] " @ %name;
    }
    return "[x] " @ %name @ "  (loads at restart)";
}

function Scripts::build()
{
    Scripts::scan();
    if (String::len($Scripts::X) == 0) {
        $Scripts::X = 200;
    }
    if (String::len($Scripts::Y) == 0) {
        $Scripts::Y = 80;
    }
    %m = KeyMenu::create("ScriptsMenu", "Scripts", $Scripts::X, $Scripts::Y, 320, 12);
    for (%i = 0; %i < $Scripts::N; %i++) {
        KeyMenu::add(%m, Scripts::label(%i), "Scripts::pick", %i);
    }
    KeyMenu::keepOpen(%m, 1);
    $Scripts::Menu = %m;
    return %m;
}

// a pick: flip the script and redraw its row
function Scripts::pick(%i, %label)
{
    %name = $Scripts::Name[%i];
    %file = $Scripts::Folder @ "/" @ %name;
    if (Scripts::isOff(%name)) {
        Scripts::setOff(%name, 0);
        if ($Autoload::ran[%file] != true) {
            $Autoload::ran[%file] = true;     // so a later Autoload never runs it twice
            echo("scripts: loading " @ %file);
            exec(%file);
        }
    }
    else {
        Scripts::setOff(%name, 1);
    }
    Obj::set($Scripts::Menu, "label" @ %i, Scripts::label(%i));
    KeyMenu::draw($Scripts::Menu);
}

function Scripts::open()
{
    KeyMenu::open(Scripts::build());
    $Scripts::Open = 1;
}

function Scripts::close()
{
    KeyMenu::close();
    $Scripts::Open = 0;
}

function Scripts::flip()
{
    if (KeyMenu::isOpen()) {
        Scripts::close();
    }
    else {
        Scripts::open();
    }
}

function Scripts::openKey(%key)
{
    KeyMenu::bindKey(%key, "Scripts::flip();");
}

// importing this library is what makes Autoload skip the scripts you turned off
Scripts::load();
Scripts::skipOff();
