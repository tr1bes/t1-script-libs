// menu.cs  -  a list menu on screen that you move through with the keyboard.
//
//   import("std.menu");
//
//   $Main = Menu::create("MyMenu", "My menu", 200, 100, 180, 6);
//   Menu::add($Main, "Say hello", "MyMod::pick", "hi");
//   Menu::add($Main, "Quit", "MyMod::pick", "quit");
//
//   function MyMod::pick(%arg, %label)
//   {
//       echo("picked " @ %label @ " (" @ %arg @ ")");
//   }
//
//   Menu::open($Main);
//
// Keys, while a menu is open: up and down move, space picks, escape goes back.
// To open it from a key, no config.cs needed:
//   Menu::openKey($Main, "m");       the key opens it, and closes it again
//
// Menu::create(key, title, x, y, width, rows)   rows (how many items show at once)
//                                               defaults to 8; a longer menu scrolls.
//   Running your script again gives back the same menu, with its items cleared, so
//   you can simply add them again.
// Menu::add(%menu, "label", "Function", arg)    the function gets (arg, label). The menu
//                                               closes first, so the function may open another.
// Menu::addMenu(%menu, "label", %submenu)       picking it opens a sub-menu; escape comes back
// Menu::keepOpen(%menu, 1)                      stay open after a pick (for toggles)
// Menu::title(%menu, "text")   Menu::clear(%menu)
// Menu::open(%menu)  Menu::close()  Menu::back()  Menu::toggle(%menu)
// Menu::isOpen()     1 if any menu is open        Menu::current()   the open menu
// Menu::openKey(%menu, "m")   a key that toggles the menu (bound once, from your script)
// Menu::setKey("Up", "up")    change a key: Up, Down, Select or Back
//
// Hand-driven (handy for testing): Menu::keyUp(); Menu::keyDown(); Menu::keySelect();
//
// How the keys work: like any T1 key bind, each key has a make (pressed) and a break
// (released) line. While a menu is open an action map with the four keys is pushed on
// top of your others (EditActionMap, PushActionMap, bindCommand), and popped when the
// last menu closes. The break lines do nothing. The other keys keep working.
// Binds use the device in $Menu::Device ("keyboard0", the one your config.cs uses). Enter ("return") did not work as the Select key, so space is the default;
// change it with Menu::setKey("Select", "key") before the menu is opened. The menu needs your HUD manager script, like std.hud.

$Menu::Version = "1.0.6";

Class::create("Menu");

// Obj::named("MyMenu", "Menu", x, y, width, rows)
function Menu::init(%this, %x, %y, %w, %rows)
{
    %key = Obj::newKey();                   // read first: the objects below use keys too
    if (String::len(%key) == 0) {
        %key = "MenuBox" @ %this;
    }
    if (String::len(%rows) == 0) {
        %rows = 8;
    }
    %lh = $HudKit::lineHeight;
    %panel = Obj::named(%key @ "Panel", "HudPanel", %x, %y, %w, (%rows + 1) * %lh + 6, 1);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "rows", %rows);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", 0);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "keep", 0);
    Obj::set(%this, "title", "");
    Obj::set(%this, "titleLabel", Obj::named(%key @ "T", "HudLabel", %panel, 4, 3, %w - 8, %lh));
    for (%r = 0; %r < %rows; %r++) {
        %ry = 3 + (%r + 1) * %lh;
        Obj::set(%this, "row" @ %r, Obj::named(%key @ "R" @ %r, "HudLabel", %panel, 4, %ry, %w - 8, %lh));
    }
    HudPanel::hide(%panel);
}

function Menu::create(%key, %title, %x, %y, %w, %rows)
{
    %m = Obj::named(%key, "Menu", %x, %y, %w, %rows);
    Menu::clear(%m);
    Obj::set(%m, "title", %title);
    return %m;
}

function Menu::title(%m, %text)
{
    Obj::set(%m, "title", %text);
    Menu::draw(%m);
}

function Menu::clear(%m)
{
    %n = Obj::get(%m, "n");
    for (%i = 0; %i < %n; %i++) {
        Obj::set(%m, "label" @ %i, "");
        Obj::set(%m, "fn" @ %i, "");
        Obj::set(%m, "arg" @ %i, "");
        Obj::set(%m, "sub" @ %i, "");
    }
    Obj::set(%m, "n", 0);
    Obj::set(%m, "sel", 0);
    Obj::set(%m, "top", 0);
    Menu::draw(%m);
}

function Menu::keepOpen(%m, %on)
{
    Obj::set(%m, "keep", %on);
}

function Menu::add(%m, %label, %fn, %arg)
{
    %i = Obj::get(%m, "n");
    Obj::set(%m, "label" @ %i, %label);
    Obj::set(%m, "fn" @ %i, %fn);
    Obj::set(%m, "arg" @ %i, %arg);
    Obj::set(%m, "sub" @ %i, "");
    Obj::set(%m, "n", %i + 1);
    return %i;
}

function Menu::addMenu(%m, %label, %sub)
{
    %i = Menu::add(%m, %label, "", "");
    Obj::set(%m, "sub" @ %i, %sub);
    return %i;
}

// ------------------------------------------------------------
// Drawing
// ------------------------------------------------------------

// keep the chosen item inside the visible rows
function Menu::scrollTo(%m)
{
    %sel = Obj::get(%m, "sel");
    %top = Obj::get(%m, "top");
    %rows = Obj::get(%m, "rows");
    if (%sel < %top) {
        %top = %sel;
    }
    if (%sel >= %top + %rows) {
        %top = %sel - %rows + 1;
    }
    Obj::set(%m, "top", %top);
}

function Menu::draw(%m)
{
    %rows = Obj::get(%m, "rows");
    %n = Obj::get(%m, "n");
    %top = Obj::get(%m, "top");
    %sel = Obj::get(%m, "sel");
    %w = Obj::get(%m, "w");

    %title = Obj::get(%m, "title");
    if (%n > %rows) {
        %title = %title @ "  " @ (%sel + 1) @ "/" @ %n;
    }
    HudLabel::setText(Obj::get(%m, "titleLabel"), HudText::color(2) @ HudText::escape(%title));

    for (%r = 0; %r < %rows; %r++) {
        %i = %top + %r;
        %line = "";
        if (%i < %n) {
            %text = HudText::escape(Text::fit(Obj::get(%m, "label" @ %i), %w - 40));
            if (String::len(Obj::get(%m, "sub" @ %i)) > 0) {
                %text = %text @ " >";
            }
            if (%i == %sel) {
                %line = HudText::color(2) @ "> " @ %text;
            }
            else {
                %line = HudText::color(1) @ "  " @ %text;
            }
        }
        HudLabel::setText(Obj::get(%m, "row" @ %r), %line);
    }
}

// ------------------------------------------------------------
// Opening and closing. Open menus form a pile, so Back returns to the one before.
// ------------------------------------------------------------

function Menu::stack()
{
    if (String::len($Menu::Stack) == 0) {
        $Menu::Stack = Pile::create();
    }
    return $Menu::Stack;
}

function Menu::current()
{
    return Pile::peek(Menu::stack());
}

function Menu::isOpen()
{
    if (Pile::isEmpty(Menu::stack())) {
        return 0;
    }
    return 1;
}

function Menu::open(%m)
{
    %st = Menu::stack();
    if (Pile::isEmpty(%st)) {
        Menu::keysOn();
    }
    else {
        HudPanel::hide(Obj::get(Pile::peek(%st), "panel"));
    }
    Pile::push(%st, %m);
    Obj::set(%m, "sel", 0);
    Obj::set(%m, "top", 0);
    HudPanel::show(Obj::get(%m, "panel"));
    Menu::draw(%m);
}

// close the open menu and show the one it was opened from, if any
function Menu::back()
{
    Menu::say("back");
    %st = Menu::stack();
    if (Pile::isEmpty(%st)) {
        return;
    }
    %m = Pile::pop(%st);
    HudPanel::hide(Obj::get(%m, "panel"));
    if (Pile::isEmpty(%st)) {
        Menu::keysOff();
    }
    else {
        %t = Pile::peek(%st);
        HudPanel::show(Obj::get(%t, "panel"));
        Menu::draw(%t);
    }
}

function Menu::close()
{
    while (Menu::isOpen()) {
        Menu::back();
    }
}

function Menu::toggle(%m)
{
    if (Menu::isOpen()) {
        Menu::close();
    }
    else {
        Menu::open(%m);
    }
}

// ------------------------------------------------------------
// Keys
// ------------------------------------------------------------

function Menu::setKey(%which, %key)
{
    $Menu::Key[%which] = %key;
}

function Menu::key(%which)
{
    %k = $Menu::Key[%which];
    if (String::len(%k) > 0) {
        return %k;
    }
    if (%which == "Up")     { return "up"; }
    if (%which == "Down")   { return "down"; }
    if (%which == "Select") { return "space"; }
    return "escape";
}

function Menu::device()
{
    if (String::len($Menu::Device) > 0) {
        return $Menu::Device;
    }
    return "keyboard0";
}

// set $Menu::Debug = 1; to see each key press arrive
function Menu::say(%what)
{
    if ($Menu::Debug == 1) {
        echo("menu: " @ %what @ " (open: " @ Menu::isOpen() @ ", current: " @ Menu::current() @ ")");
    }
}

function Menu::nothing()
{
    return 0;
}

// one key: a make line that runs the command and a break line that does nothing
function Menu::bindOne(%key, %command)
{
    if ($Menu::Debug == 1) {
        echo("menu: bind " @ %key @ " -> " @ %command);
    }
    eval("bindCommand(" @ Menu::device() @ ", make, \"" @ %key @ "\", TO, \"" @ %command @ "\");");
    eval("bindCommand(" @ Menu::device() @ ", break, \"" @ %key @ "\", TO, \"Menu::nothing();\");");
}

// True when no key has been changed with Menu::setKey and the device is the default.
function Menu::defaultKeys()
{
    if (String::len($Menu::Key[Up]) > 0 || String::len($Menu::Key[Down]) > 0) {
        return 0;
    }
    if (String::len($Menu::Key[Select]) > 0 || String::len($Menu::Key[Back]) > 0) {
        return 0;
    }
    if (String::len($Menu::Device) > 0) {
        return 0;
    }
    return 1;
}

function Menu::keysOn()
{
    EditActionMap("stdMenuMap.sae");
    PushActionMap("stdMenuMap.sae");
    if (Menu::defaultKeys()) {
        // plain bindCommand lines, written out the same way as your config.cs
        if ($Menu::Debug == 1) {
            echo("menu: binding up down space escape");
        }
        bindCommand(keyboard0, make, "up", TO, "Menu::keyUp();");
        bindCommand(keyboard0, break, "up", TO, "Menu::nothing();");
        bindCommand(keyboard0, make, "down", TO, "Menu::keyDown();");
        bindCommand(keyboard0, break, "down", TO, "Menu::nothing();");
        bindCommand(keyboard0, make, "space", TO, "Menu::keySelect();");
        bindCommand(keyboard0, break, "space", TO, "Menu::nothing();");
        bindCommand(keyboard0, make, "escape", TO, "Menu::back();");
        bindCommand(keyboard0, break, "escape", TO, "Menu::nothing();");
    }
    else {
        Menu::bindOne(Menu::key("Up"), "Menu::keyUp();");
        Menu::bindOne(Menu::key("Down"), "Menu::keyDown();");
        Menu::bindOne(Menu::key("Select"), "Menu::keySelect();");
        Menu::bindOne(Menu::key("Back"), "Menu::back();");
    }
}

function Menu::keysOff()
{
    PopActionMap("stdMenuMap.sae");
}

// a key that opens the menu and closes it again; call it once from your script
function Menu::openKey(%m, %key)
{
    if (String::len($Menu::OpenPushed) == 0) {
        $Menu::OpenPushed = 1;
        EditActionMap("stdMenuOpen.sae");
        PushActionMap("stdMenuOpen.sae");
    }
    Menu::bindOne(%key, "Menu::toggle(" @ %m @ ");");
}

function Menu::keyUp()
{
    Menu::say("up");
    %m = Menu::current();
    if (String::len(%m) == 0) {
        return;
    }
    %n = Obj::get(%m, "n");
    if (%n == 0) {
        return;
    }
    %sel = Obj::get(%m, "sel") - 1;
    if (%sel < 0) {
        %sel = %n - 1;
    }
    Obj::set(%m, "sel", %sel);
    Menu::scrollTo(%m);
    Menu::draw(%m);
}

function Menu::keyDown()
{
    Menu::say("down");
    %m = Menu::current();
    if (String::len(%m) == 0) {
        return;
    }
    %n = Obj::get(%m, "n");
    if (%n == 0) {
        return;
    }
    %sel = Obj::get(%m, "sel") + 1;
    if (%sel >= %n) {
        %sel = 0;
    }
    Obj::set(%m, "sel", %sel);
    Menu::scrollTo(%m);
    Menu::draw(%m);
}

function Menu::keySelect()
{
    Menu::say("select");
    %m = Menu::current();
    if (String::len(%m) == 0) {
        return;
    }
    if (Obj::get(%m, "n") == 0) {
        return;
    }
    %sel = Obj::get(%m, "sel");
    %sub = Obj::get(%m, "sub" @ %sel);
    if (String::len(%sub) > 0) {
        Menu::open(%sub);
        return;
    }
    %fn = Obj::get(%m, "fn" @ %sel);
    %arg = Obj::get(%m, "arg" @ %sel);
    %label = Obj::get(%m, "label" @ %sel);
    if (Obj::get(%m, "keep") != 1) {
        Menu::close();
    }
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %arg, %label);
    }
}

function Menu::onDestroy(%this)
{
    Obj::destroy(Obj::get(%this, "titleLabel"));
    %rows = Obj::get(%this, "rows");
    for (%r = 0; %r < %rows; %r++) {
        Obj::destroy(Obj::get(%this, "row" @ %r));
    }
    Obj::destroy(Obj::get(%this, "panel"));
}
