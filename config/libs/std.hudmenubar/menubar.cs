// menubar.cs  -  HudMenuBar: a row of menu names; click one and its items drop down, with submenus.
//
//   import("std.hudmenubar");
//   %m = Obj::named("Bar", "HudMenuBar", %panel, 14, 30);                  // x, y of the bar
//   HudMenuBar::add(%m, "File/Open", "MyMod::open");                       // MyMod::open(arg)
//   HudMenuBar::add(%m, "File/Recent/Map one", "MyMod::recent", "one");    // a submenu: File, Recent, Map one
//   HudMenuBar::add(%m, "Edit/Undo", "MyMod::undo");
//   HudMenuBar::close(%m);                                                 // close whatever is open
//
// The path in HudMenuBar::add is the menu name, then the item, then (for a submenu) its item, up to three
// names separated by "/". An item that has items under it opens them to the side when you click it; any other
// item runs its function (called as Function(arg)) and closes the menus. A click anywhere else closes them too.
// There is no hover: click a name to open its menu, and click it again (or anywhere else) to close it.
// Add all the items before the first click.

Class::create("HudMenuBar");

function HudMenuBar::init(%this, %panel, %x, %y)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitMenuBar" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "next", %x);                    // where the next menu name goes
    Obj::set(%this, "n", 0);                        // the number of items made; they are numbered from 1
    Obj::set(%this, "open", 0);                     // how many menus are open, one inside the next
    $HudMenuBar::KidN[%this @ "_r"] = 0;
    $HudKit::Layer[%name @ "Catch"] = 1;           // not a HUD: std.hudmove leaves it out
    %catch = Obj::named(%name @ "Catch", "HudPanel", 0, 0, 100, 100, 0);
    Obj::set(%this, "catch", %catch);
    if (HudKit::check() && $HudKit::LabelMade[%name @ "CatchBtn"] != 1) {
        $HudKit::LabelMade[%name @ "CatchBtn"] = 1;
        %b = newObject(%name @ "CatchBtn", FearGui::FGUniversalButton, 0, 0, getWord(playGui.extent, 0), getWord(playGui.extent, 1));
        HudKit::addChild(Obj::get(%catch, "name"), %name @ "CatchBtn");
        %b.active = "True";
        %b.consoleCommand = "HudMenuBar::close(" @ %this @ ");";
    }
    HudPanel::hide(%catch);
}

// the %i-th name of a path like "File/Recent/Map" (from 0), or ""
function HudMenuBar::part(%path, %i)
{
    %cur = %path;
    for (%k = 0; %k < %i; %k++) {
        %slash = String::findSubStr(%cur, "/");
        if (%slash == -1) {
            return "";
        }
        %cur = String::getSubStr(%cur, %slash + 1, String::len(%cur));
    }
    %slash = String::findSubStr(%cur, "/");
    if (%slash == -1) {
        return %cur;
    }
    return String::getSubStr(%cur, 0, %slash);
}

// an item, from its path. It runs %fn(%arg) when clicked.
function HudMenuBar::add(%this, %path, %fn, %arg)
{
    %parent = "r";
    %node = 0;
    for (%d = 0; %d < 3; %d++) {
        %part = HudMenuBar::part(%path, %d);
        if (String::len(%part) > 0) {
            %node = HudMenuBar::child(%this, %parent, %part, %d);
            %parent = %node;
        }
    }
    if (%node > 0) {
        $HudMenuBar::Fn[%this @ "_" @ %node] = %fn;
        $HudMenuBar::Arg[%this @ "_" @ %node] = %arg;
    }
}

// the item named %part under %parent, made if it is not there yet
function HudMenuBar::child(%this, %parent, %part, %d)
{
    %kids = $HudMenuBar::KidN[%this @ "_" @ %parent] + 0;
    for (%i = 0; %i < %kids; %i++) {
        %kid = $HudMenuBar::Kid[%this @ "_" @ %parent @ "_" @ %i];
        if ($HudMenuBar::Txt[%this @ "_" @ %kid] == %part) {
            return %kid;
        }
    }
    %node = Obj::get(%this, "n") + 1;
    Obj::set(%this, "n", %node);
    $HudMenuBar::Txt[%this @ "_" @ %node] = %part;
    $HudMenuBar::Dep[%this @ "_" @ %node] = %d;
    $HudMenuBar::KidN[%this @ "_" @ %node] = 0;
    $HudMenuBar::Kid[%this @ "_" @ %parent @ "_" @ %kids] = %node;
    $HudMenuBar::KidN[%this @ "_" @ %parent] = %kids + 1;
    if (%d == 0) {
        HudMenuBar::makeHead(%this, %node, %part);
    }
    return %node;
}

// the button for a menu's name
function HudMenuBar::makeHead(%this, %node, %text)
{
    %w = Text::width(%text) + 20;
    %x = Obj::get(%this, "next");
    $HudMenuBar::HX[%this @ "_" @ %node] = %x;
    %b = Obj::named(Obj::get(%this, "name") @ "H" @ %node, "HudBoxButton", Obj::get(%this, "panel"), %x, Obj::get(%this, "y"), %w, %text);
    HudBoxButton::onClick(%b, "HudMenuBar::headClick", %this @ " " @ %node);
    Obj::set(%this, "next", %x + %w + 2);
}

function HudMenuBar::headClick(%arg, %label)
{
    %this = getWord(%arg, 0);
    %node = getWord(%arg, 1);
    if (Obj::get(%this, "open") > 0 && $HudMenuBar::Stack[%this @ "_0"] == %node) {
        HudMenuBar::close(%this);
        return;
    }
    HudMenuBar::closeFrom(%this, 0);
    %pp = Control::getPosition(Obj::get(Obj::get(%this, "panel"), "name"));
    HudMenuBar::showNode(%this, %node, getWord(%pp, 0) + $HudMenuBar::HX[%this @ "_" @ %node], getWord(%pp, 1) + Obj::get(%this, "y") + 20);
}

// open the menu of a node at the screen spot %ax, %ay
function HudMenuBar::showNode(%this, %node, %ax, %ay)
{
    %name = Obj::get(%this, "name");
    %kids = $HudMenuBar::KidN[%this @ "_" @ %node] + 0;
    if (%kids < 1) {
        return;
    }
    %rows = %kids;
    if (%rows > 12) { %rows = 12; }
    %w = 90;
    for (%i = 0; %i < %kids; %i++) {
        %t = Text::width($HudMenuBar::Txt[%this @ "_" @ $HudMenuBar::Kid[%this @ "_" @ %node @ "_" @ %i]]) + 40;
        if (%t > %w) { %w = %t; }
    }
    %h = %rows * 16 + 8;
    if ($HudMenuBar::Built[%this @ "_" @ %node] != %kids) {
        $HudMenuBar::Built[%this @ "_" @ %node] = %kids;
        $HudMenuBar::Gen = $HudMenuBar::Gen + 1;
        %pn = %name @ "Pop" @ %node @ "g" @ $HudMenuBar::Gen;
        $HudKit::Layer[%pn] = 1;
        %pop = Obj::named(%pn, "HudPanel", 0, 0, %w, %h, 1);
        %g = Obj::named(%pn @ "Grid", "HudGrid", %pop, 2, -19, %w - 4, %rows);
        Obj::set(%g, "noHead", 1);
        Obj::set(%g, "body", HudKit::surfaceColor());      // a lighter body than the black boxes around it
        HudGrid::addColumn(%g, "", %w - 4 - 11, "left");
        HudGrid::setSortable(%g, 0);
        for (%i = 0; %i < %kids; %i++) {
            %kid = $HudMenuBar::Kid[%this @ "_" @ %node @ "_" @ %i];
            %t = $HudMenuBar::Txt[%this @ "_" @ %kid];
            if ($HudMenuBar::KidN[%this @ "_" @ %kid] > 0) {
                %t = Text::fit(%t, %w - 4 - 11 - 24, "...") @ "  >";
            }
            HudGrid::addRow(%g, %t);
        }
        HudGrid::onClickRow(%g, "HudMenuBar::rowClick", %this @ " " @ %node);
        $HudMenuBar::Pop[%this @ "_" @ %node] = %pop;
    }
    %pop = $HudMenuBar::Pop[%this @ "_" @ %node];
    $HudMenuBar::PX[%this @ "_" @ %node] = %ax;
    $HudMenuBar::PY[%this @ "_" @ %node] = %ay;
    $HudMenuBar::PW[%this @ "_" @ %node] = %w;
    if (Obj::get(%this, "open") == 0) {
        %c = Obj::get(%this, "catch");
        HudPanel::fill(%c);
        Control::getId(%name @ "CatchBtn").extent = getWord(playGui.extent, 0) @ " " @ getWord(playGui.extent, 1);
        HudPanel::attach(%c);
        HudPanel::show(%c);
        cursorOn(MainWindow);
    }
    Control::getId(Obj::get(%pop, "name")).position = %ax @ " " @ %ay;
    HudPanel::attach(%pop);                 // on top of the click catcher and of the menu it came from
    HudPanel::show(%pop);
    %depth = $HudMenuBar::Dep[%this @ "_" @ %node];
    $HudMenuBar::Stack[%this @ "_" @ %depth] = %node;
    Obj::set(%this, "open", %depth + 1);
}

// close the menus at this depth and deeper (0 closes them all, and the click catcher)
function HudMenuBar::closeFrom(%this, %depth)
{
    for (%d = %depth; %d < Obj::get(%this, "open"); %d++) {
        HudPanel::hide($HudMenuBar::Pop[%this @ "_" @ $HudMenuBar::Stack[%this @ "_" @ %d]]);
    }
    if (%depth < Obj::get(%this, "open")) {
        Obj::set(%this, "open", %depth);
    }
    if (%depth == 0) {
        HudPanel::hide(Obj::get(%this, "catch"));
    }
}

function HudMenuBar::close(%this)
{
    HudMenuBar::closeFrom(%this, 0);
}

// a row of the menu of node %node was clicked
function HudMenuBar::rowClick(%arg, %row)
{
    %this = getWord(%arg, 0);
    %node = getWord(%arg, 1);
    %kid = $HudMenuBar::Kid[%this @ "_" @ %node @ "_" @ %row];
    %depth = $HudMenuBar::Dep[%this @ "_" @ %node];
    if ($HudMenuBar::KidN[%this @ "_" @ %kid] > 0) {
        HudMenuBar::closeFrom(%this, %depth + 1);
        HudMenuBar::showNode(%this, %kid, $HudMenuBar::PX[%this @ "_" @ %node] + $HudMenuBar::PW[%this @ "_" @ %node] - 2, $HudMenuBar::PY[%this @ "_" @ %node] + 2 + %row * 16);
        return;
    }
    %fn = $HudMenuBar::Fn[%this @ "_" @ %kid];
    %a = $HudMenuBar::Arg[%this @ "_" @ %kid];
    HudMenuBar::close(%this);
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %a);
    }
}
