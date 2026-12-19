// scripts.cs  -  a script manager: switch your Modules scripts on or off.
//
//   import("std.scripts");        in autoexec.cs, BEFORE the Autoload("Modules/*.acs.cs") line
//   Scripts::openKey("f10");      a key that opens and closes the list (from any script)
//
// The window lists every Modules/*.acs.cs file, sorted A to Z, in two columns. Click a
// script to turn it on or off. Use the arrows at the bottom for more than one page, the
// x on the title tab to close it, and the title to minimize it. Your choices are saved in
// scripts_off.cs in your config folder, so the game keeps them. The mouse is turned on
// while the window is open (set $Scripts::Cursor = 0 to leave that to you).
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
// Finding the files, sorted A to Z (case does not matter)
// ------------------------------------------------------------

$Scripts::Rank = "0123456789._- aAbBcCdDeEfFgGhHiIjJkKlLmMnNoOpPqQrRsStTuUvVwWxXyYzZ";

function Scripts::rank(%ch)
{
    %p = String::findSubStr($Scripts::Rank, %ch);
    if (%p < 0) {
        return 999;
    }
    if (%p < 14) {
        return %p;
    }
    return 14 + floor((%p - 14) / 2);        // a and A share a place
}

// 1 if name a comes after name b
function Scripts::after(%a, %b)
{
    %la = String::len(%a);
    %lb = String::len(%b);
    %n = %la;
    if (%lb < %n) {
        %n = %lb;
    }
    for (%i = 0; %i < %n; %i++) {
        %ra = Scripts::rank(String::getSubStr(%a, %i, 1));
        %rb = Scripts::rank(String::getSubStr(%b, %i, 1));
        if (%ra != %rb) {
            return %ra > %rb;
        }
    }
    return %la > %lb;
}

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
    // insertion sort
    for (%i = 1; %i < $Scripts::N; %i++) {
        %v = $Scripts::Name[%i];
        %j = %i - 1;
        while (%j >= 0 && Scripts::after($Scripts::Name[%j], %v)) {
            $Scripts::Name[%j + 1] = $Scripts::Name[%j];
            %j--;
        }
        $Scripts::Name[%j + 1] = %v;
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
// The window: two columns, filled down the first and then the second
// ------------------------------------------------------------

$Scripts::RowsPerCol = 16;
$Scripts::ColWidth = 270;
$Scripts::PerPage = 32;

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

// the window is built once; Scripts::draw fills it for the current page
function Scripts::panel()
{
    %w = 2 * $Scripts::ColWidth + 28;
    %lh = 16;
    %h = 28 + $Scripts::RowsPerCol * %lh + 30;
    if (String::len($Scripts::X) == 0) {
        $Scripts::X = 40;
    }
    if (String::len($Scripts::Y) == 0) {
        $Scripts::Y = 60;
    }
    %p = Obj::named("ScriptsPanel", "HudPanel", $Scripts::X, $Scripts::Y, %w, %h, 2);
    HudPanel::setTitle(%p, "Scripts: click to turn on or off");
    HudPanel::onClose(%p, "Scripts::close", "");
    if ($Scripts::Built != 1) {
        $Scripts::Built = 1;
        for (%s = 0; %s < $Scripts::PerPage; %s++) {
            %col = floor(%s / $Scripts::RowsPerCol);
            %row = %s - %col * $Scripts::RowsPerCol;
            %b = Obj::named("ScriptsR" @ %s, "HudButton", %p, 14 + %col * $Scripts::ColWidth, 28 + %row * %lh, $Scripts::ColWidth - 6, %lh);
            HudButton::onClick(%b, "Scripts::pick", %s);
        }
        %fy = 28 + $Scripts::RowsPerCol * %lh + 6;
        %prev = Obj::named("ScriptsPrev", "HudButton", %p, 14, %fy, 90, 18);
        HudButton::setLabel(%prev, "<< previous");
        HudButton::onClick(%prev, "Scripts::turn", -1);
        %info = Obj::named("ScriptsInfo", "HudButton", %p, %w / 2 - 80, %fy, 160, 18);
        HudButton::align(%info, "center");
        %next = Obj::named("ScriptsNext", "HudButton", %p, %w - 104, %fy, 90, 18);
        HudButton::align(%next, "right");
        HudButton::setLabel(%next, "next >>");
        HudButton::onClick(%next, "Scripts::turn", 1);
    }
    return %p;
}

function Scripts::pages()
{
    %n = floor(($Scripts::N + $Scripts::PerPage - 1) / $Scripts::PerPage);
    if (%n < 1) {
        %n = 1;
    }
    return %n;
}

function Scripts::draw()
{
    for (%s = 0; %s < $Scripts::PerPage; %s++) {
        %i = $Scripts::Page * $Scripts::PerPage + %s;
        %line = "";
        if (%i < $Scripts::N) {
            %line = Text::fit(Scripts::label(%i), $Scripts::ColWidth - 14);
        }
        HudButton::setLabel(Obj::named("ScriptsR" @ %s), %line);
    }
    %info = Obj::named("ScriptsInfo");
    if (Scripts::pages() > 1) {
        HudButton::setLabel(%info, "page " @ ($Scripts::Page + 1) @ " of " @ Scripts::pages());
    }
    else {
        HudButton::setLabel(%info, $Scripts::N @ " scripts");
    }
}

function Scripts::turn(%by, %label)
{
    %p = $Scripts::Page + %by;
    if (%p < 0 || %p >= Scripts::pages()) {
        return;
    }
    $Scripts::Page = %p;
    Scripts::draw();
}

// a click on a row: flip the script and redraw
function Scripts::pick(%slot, %label)
{
    %i = $Scripts::Page * $Scripts::PerPage + %slot;
    if (%i >= $Scripts::N) {
        return;
    }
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
    Scripts::draw();
}

function Scripts::open()
{
    Scripts::scan();
    $Scripts::Page = 0;
    %p = Scripts::panel();
    Scripts::draw();
    HudPanel::expand(%p);
    HudPanel::show(%p);
    if ($Scripts::Cursor != 0) {
        cursorOn(MainWindow);              // the list is clicked, so the mouse must be on
    }
    $Scripts::Open = 1;
}

function Scripts::close()
{
    HudPanel::hide(Scripts::panel());
    if ($Scripts::Cursor != 0) {
        cursorOff(MainWindow);
    }
    $Scripts::Open = 0;
}

function Scripts::flip()
{
    if ($Scripts::Open == 1) {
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
