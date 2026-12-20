// menu.cs  -  a list menu on screen that you move through with the keyboard.
//
//   import("std.menu");
//
//   $Main = KeyMenu::create("MyMenu", "My menu", 200, 100, 180, 6);
//   KeyMenu::add($Main, "Say hello", "MyMod::pick", "hi");
//   KeyMenu::add($Main, "Quit", "MyMod::pick", "quit");
//
//   function MyMod::pick(%arg, %label)
//   {
//       echo("picked " @ %label @ " (" @ %arg @ ")");
//   }
//
//   KeyMenu::open($Main);
//
// Keys, while a menu is open: up and down move, space picks, escape goes back.
// To open it from a key, no config.cs needed:
//   KeyMenu::openKey($Main, "m");       the key opens it, and closes it again
//
// KeyMenu::create(key, title, x, y, width, rows)   rows (how many items show at once)
//                                               defaults to 8; a longer menu scrolls.
//   Running your script again gives back the same menu, with its items cleared, so
//   you can simply add them again.
// KeyMenu::add(%menu, "label", "Function", arg)    the function gets (arg, label). The menu
//                                               closes first, so the function may open another.
// KeyMenu::addMenu(%menu, "label", %submenu)       picking it opens a sub-menu; escape comes back
// KeyMenu::keepOpen(%menu, 1)                      stay open after a pick (for toggles)
// KeyMenu::title(%menu, "text")   KeyMenu::clear(%menu)
// KeyMenu::open(%menu)  KeyMenu::close()  KeyMenu::back()  KeyMenu::toggle(%menu)
// KeyMenu::isOpen()     1 if any menu is open        KeyMenu::current()   the open menu
// KeyMenu::openKey(%menu, "m")   a key that toggles the menu (bound once, from your script)
// KeyMenu::bindKey("m", "Command();")   bind any key to a command, for the whole game
// KeyMenu::onDelete(%menu, "Function")             the delete key calls it for the chosen item, with (arg, label)
// KeyMenu::select(%menu, 3)                        move the choice to item 3
// KeyMenu::claim("Panel::close", "Panel::arrow")   for a panel that is not a menu: escape calls the first
//                                               function, and up, down, left, right call the second with
//                                               "up", "down", "left" or "right". KeyMenu::release("Panel::close") gives them back.
// KeyMenu::claimPanel("Panel::close", %panel)       the same for a HudPanel: the arrow keys pick and move its
//                                               HudSliders (and anything added with HudKit::keyItem)
// KeyMenu::setKey("Up", "up")    change a key: Up, Down, Left, Right, Select, Back or Delete
//
// Hand-driven (handy for testing): KeyMenu::keyUp(); KeyMenu::keyDown(); KeyMenu::keySelect();
//
// The mouse is turned on while a menu is open and off when the last one closes.
//
// How the keys work: like any T1 key bind, each key has a make (pressed) and a break
// (released) line. While a menu is open an action map with the four keys is pushed on
// top of your others (EditActionMap, PushActionMap, bindCommand), and popped when the
// last menu closes. The break lines do nothing. The other keys keep working.
// Enter ("return") did not work as the Select key, so space is the default; change it
// with KeyMenu::setKey("Select", "key") before the menu is opened. The menu needs your
// HUD manager script, like std.hud.

$KeyMenu::Version = "1.2.0";

Class::create("KeyMenu");

// Obj::named("MyMenu", "KeyMenu", x, y, width, rows)
function KeyMenu::init(%this, %x, %y, %w, %rows)
{
    %key = Obj::newKey();                   // read first: the objects below use keys too
    if (String::len(%key) == 0) {
        %key = "MenuBox" @ %this;
    }
    if (String::len(%rows) == 0) {
        %rows = 8;
    }
    %lh = $HudKit::lineHeight;
    %panel = Obj::named(%key @ "Panel", "HudPanel", %x, %y, %w, %rows * %lh + 28 + 14, 2);
    Obj::set(%this, "panel", %panel);
    HudPanel::onClose(%panel, "KeyMenu::panelClosed", %this);
    Obj::set(%this, "rows", %rows);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", 0);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "keep", 0);
    Obj::set(%this, "delfn", "");
    Obj::set(%this, "title", "");
    for (%r = 0; %r < %rows; %r++) {
        %ry = 28 + %r * %lh;
        %btn = Obj::named(%key @ "R" @ %r, "HudButton", %panel, 14, %ry, %w - 28, %lh);
        Obj::set(%this, "row" @ %r, %btn);
        HudButton::onClick(%btn, "KeyMenu::clickRow", %this @ " " @ %r);
        HudButton::align(%btn, "left");
    }
    HudPanel::hide(%panel);
}

function KeyMenu::create(%key, %title, %x, %y, %w, %rows)
{
    %m = Obj::named(%key, "KeyMenu", %x, %y, %w, %rows);
    KeyMenu::clear(%m);
    Obj::set(%m, "title", %title);
    return %m;
}

function KeyMenu::title(%m, %text)
{
    Obj::set(%m, "title", %text);
    KeyMenu::draw(%m);
}

function KeyMenu::clear(%m)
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
    KeyMenu::draw(%m);
}

function KeyMenu::keepOpen(%m, %on)
{
    Obj::set(%m, "keep", %on);
}

// the delete key calls this function for the chosen item, with (arg, label)
function KeyMenu::onDelete(%m, %fn)
{
    Obj::set(%m, "delfn", %fn);
}

// move the choice to item number %i (it is kept inside the list and the visible rows)
function KeyMenu::select(%m, %i)
{
    %n = Obj::get(%m, "n");
    if (%i >= %n) {
        %i = %n - 1;
    }
    if (%i < 0) {
        %i = 0;
    }
    Obj::set(%m, "sel", %i);
    KeyMenu::scrollTo(%m);
    KeyMenu::draw(%m);
}

function KeyMenu::add(%m, %label, %fn, %arg)
{
    %i = Obj::get(%m, "n");
    Obj::set(%m, "label" @ %i, %label);
    Obj::set(%m, "fn" @ %i, %fn);
    Obj::set(%m, "arg" @ %i, %arg);
    Obj::set(%m, "sub" @ %i, "");
    Obj::set(%m, "n", %i + 1);
    return %i;
}

function KeyMenu::addMenu(%m, %label, %sub)
{
    %i = KeyMenu::add(%m, %label, "", "");
    Obj::set(%m, "sub" @ %i, %sub);
    return %i;
}

// ------------------------------------------------------------
// Drawing
// ------------------------------------------------------------

// keep the chosen item inside the visible rows
function KeyMenu::scrollTo(%m)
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

function KeyMenu::draw(%m)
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
    HudPanel::setTitle(Obj::get(%m, "panel"), %title);

    for (%r = 0; %r < %rows; %r++) {
        %i = %top + %r;
        %line = "";
        if (%i < %n) {
            %text = Text::fit(Obj::get(%m, "label" @ %i), %w - 50);
            if (String::len(Obj::get(%m, "sub" @ %i)) > 0) {
                %text = %text @ " >";
            }
            if (%i == %sel) {
                %line = "> " @ %text;
            }
            else {
                %line = "  " @ %text;
            }
        }
        HudButton::setLabel(Obj::get(%m, "row" @ %r), %line);
    }
}

// ------------------------------------------------------------
// Opening and closing. Open menus form a pile, so Back returns to the one before.
// ------------------------------------------------------------

function KeyMenu::stack()
{
    if (String::len($KeyMenu::Stack) == 0) {
        $KeyMenu::Stack = Pile::create();
    }
    return $KeyMenu::Stack;
}

function KeyMenu::current()
{
    return Pile::peek(KeyMenu::stack());
}

function KeyMenu::isOpen()
{
    if (Pile::isEmpty(KeyMenu::stack())) {
        return 0;
    }
    return 1;
}

function KeyMenu::open(%m)
{
    KeyMenu::dropClaim();                 // a panel that claimed the keys (Scripts, Settings) closes first
    %st = KeyMenu::stack();
    if (!Pile::isEmpty(%st) && Pile::peek(%st) == %m) {
        Obj::set(%m, "sel", 0);       // already open (asked twice): just start again
        Obj::set(%m, "top", 0);
        KeyMenu::draw(%m);
        return;
    }
    if (Pile::isEmpty(%st)) {
        KeyMenu::keysOn();
    }
    else {
        HudPanel::hide(Obj::get(Pile::peek(%st), "panel"));
    }
    Pile::push(%st, %m);
    Obj::set(%m, "sel", 0);
    Obj::set(%m, "top", 0);
    HudPanel::expand(Obj::get(%m, "panel"));
    HudPanel::center(Obj::get(%m, "panel"));
    HudPanel::show(Obj::get(%m, "panel"));
    KeyMenu::draw(%m);
}

// close the open menu and show the one it was opened from, if any
function KeyMenu::back()
{
    KeyMenu::say("back");
    %st = KeyMenu::stack();
    if (Pile::isEmpty(%st)) {
        KeyMenu::dropClaim();             // escape closes the panel that claimed the keys, if any
        return;
    }
    %m = Pile::pop(%st);
    HudPanel::hide(Obj::get(%m, "panel"));
    if (Pile::isEmpty(%st)) {
        KeyMenu::keysOff();
    }
    else {
        %t = Pile::peek(%st);
        HudPanel::center(Obj::get(%t, "panel"));
        HudPanel::show(Obj::get(%t, "panel"));
        KeyMenu::draw(%t);
    }
}

function KeyMenu::close()
{
    while (KeyMenu::isOpen()) {
        KeyMenu::back();
    }
}

function KeyMenu::toggle(%m)
{
    if (KeyMenu::isOpen()) {
        KeyMenu::close();
    }
    else {
        KeyMenu::open(%m);
    }
}

// ------------------------------------------------------------
// One panel at a time. A panel that is not a menu (Scripts, Settings) calls
// KeyMenu::claim("MyPanel::close") when it opens and KeyMenu::release("MyPanel::close")
// when it closes. Claiming closes whatever else was open, so the mouse and the keys never
// belong to a panel that is hidden, and escape closes the claimed panel.
// ------------------------------------------------------------

function KeyMenu::dropClaim()
{
    %old = $KeyMenu::Claimed;
    if (String::len(%old) > 0) {
        Fn::call(%old);                   // its close calls KeyMenu::release
    }
}

function KeyMenu::claim(%closeFn, %arrowFn)
{
    if (!Str::eq($KeyMenu::Claimed, %closeFn)) {
        KeyMenu::dropClaim();
    }
    $KeyMenu::ArrowFn = %arrowFn;
    $KeyMenu::ArrowPanel = "";
    KeyMenu::close();                     // menus that are open
    $KeyMenu::Claimed = %closeFn;
    KeyMenu::keysOn();                    // escape (the Back key) now closes the panel
    cursorOn(MainWindow);
}

function KeyMenu::release(%closeFn)
{
    if (!Str::eq($KeyMenu::Claimed, %closeFn)) {
        return;
    }
    $KeyMenu::Claimed = "";
    $KeyMenu::ArrowFn = "";
    $KeyMenu::ArrowPanel = "";
    if (!KeyMenu::isOpen()) {
        KeyMenu::keysOff();
    }
}

// ------------------------------------------------------------
// Keys
// ------------------------------------------------------------

function KeyMenu::setKey(%which, %key)
{
    $KeyMenu::Key[%which] = %key;
}

function KeyMenu::key(%which)
{
    %k = $KeyMenu::Key[%which];
    if (String::len(%k) > 0) {
        return %k;
    }
    if (%which == "Up")     { return "up"; }
    if (%which == "Down")   { return "down"; }
    if (%which == "Left")   { return "left"; }
    if (%which == "Right")  { return "right"; }
    if (%which == "Select") { return "space"; }
    if (%which == "Delete") { return "delete"; }
    return "escape";
}

// set $KeyMenu::Debug = 1; to see each key press arrive
function KeyMenu::say(%what)
{
    if ($KeyMenu::Debug == 1) {
        echo("menu: " @ %what @ " (open: " @ KeyMenu::isOpen() @ ", current: " @ KeyMenu::current() @ ")");
    }
}

function KeyMenu::nothing()
{
    return 0;
}

// one key: a make line that runs the command and a break line that does nothing
function KeyMenu::bindOne(%key, %command)
{
    if ($KeyMenu::Debug == 1) {
        echo("menu: bind " @ %key @ " -> " @ %command);
    }
    bindCommand(keyboard0, make, %key, TO, %command);
    bindCommand(keyboard0, break, %key, TO, "KeyMenu::nothing();");
}

function KeyMenu::keysOn()
{
    if ($KeyMenu::KeysOn == 1) {
        return;                    # already on: never push the map twice
    }
    $KeyMenu::KeysOn = 1;
    cursorOn(MainWindow);              // the panels are clicked too, so the mouse is on while a menu is open
    EditActionMap("stdMenuMap.sae");
    PushActionMap("stdMenuMap.sae");
    KeyMenu::bindOne(KeyMenu::key("Up"), "KeyMenu::keyUp();");
    KeyMenu::bindOne(KeyMenu::key("Down"), "KeyMenu::keyDown();");
    KeyMenu::bindOne(KeyMenu::key("Left"), "KeyMenu::keyLeft();");
    KeyMenu::bindOne(KeyMenu::key("Right"), "KeyMenu::keyRight();");
    KeyMenu::bindOne(KeyMenu::key("Select"), "KeyMenu::keySelect();");
    KeyMenu::bindOne(KeyMenu::key("Back"), "KeyMenu::back();");
    KeyMenu::bindOne(KeyMenu::key("Delete"), "KeyMenu::keyDelete();");
}

function KeyMenu::keysOff()
{
    if ($KeyMenu::KeysOn != 1) {
        return;
    }
    $KeyMenu::KeysOn = 0;
    PopActionMap("stdMenuMap.sae");
    cursorOff(MainWindow);
}

// bind a key to any command, for the whole game (not just while a menu is open)
function KeyMenu::bindKey(%key, %command)
{
    EditActionMap("stdMenuOpen.sae");       // every time: opening a menu edits another map
    if (String::len($KeyMenu::OpenPushed) == 0) {
        $KeyMenu::OpenPushed = 1;
        PushActionMap("stdMenuOpen.sae");
    }
    KeyMenu::bindOne(%key, %command);
    KeyMenu::remember(%key, %command);
}

// the keys are kept so they can be bound again (see KeyMenu::rebind)
function KeyMenu::remember(%key, %command)
{
    for (%i = 0; %i < $KeyMenu::OpenN; %i++) {
        if (Str::eq($KeyMenu::OpenKey[%i], %key)) {
            $KeyMenu::OpenCmd[%i] = %command;
            return;
        }
    }
    $KeyMenu::OpenKey[$KeyMenu::OpenN + 0] = %key;
    $KeyMenu::OpenCmd[$KeyMenu::OpenN + 0] = %command;
    $KeyMenu::OpenN = $KeyMenu::OpenN + 1;
}

// The game drops keys that were bound while scripts were loading when a mission starts, so every
// key from KeyMenu::bindKey is bound again at each match start.
function KeyMenu::rebind()
{
    if ($KeyMenu::OpenN > 0) {
        EditActionMap("stdMenuOpen.sae");
        PushActionMap("stdMenuOpen.sae");
        for (%i = 0; %i < $KeyMenu::OpenN; %i++) {
            KeyMenu::bindOne($KeyMenu::OpenKey[%i], $KeyMenu::OpenCmd[%i]);
        }
    }
}

Event::Attach(eventMatchStarted, "KeyMenu::rebind();");

// a key that opens the menu and closes it again; call it once from your script
function KeyMenu::openKey(%m, %key)
{
    KeyMenu::bindKey(%key, "KeyMenu::toggle(" @ %m @ ");");
}

// left and right: for a panel's own function (see KeyMenu::claim); a menu does not use them
function KeyMenu::keyLeft()
{
    KeyMenu::arrow("left");
}

function KeyMenu::keyRight()
{
    KeyMenu::arrow("right");
}

function KeyMenu::arrow(%dir)
{
    if (KeyMenu::isOpen()) {
        return;
    }
    if (String::len($KeyMenu::ArrowPanel) > 0) {
        HudPanel::arrow($KeyMenu::ArrowPanel, %dir);
        return;
    }
    if (String::len($KeyMenu::ArrowFn) > 0) {
        Fn::call($KeyMenu::ArrowFn, %dir);
    }
}

// KeyMenu::claim for a HudPanel whose sliders (and other key items) the arrow keys should work:
// up and down pick one, left and right change it, escape calls %closeFn
function KeyMenu::claimPanel(%closeFn, %panel)
{
    KeyMenu::claim(%closeFn, "");
    $KeyMenu::ArrowPanel = %panel;
    HudPanel::arrow(%panel, "");          // mark the first one
}

function KeyMenu::keyUp()
{
    KeyMenu::say("up");
    %m = KeyMenu::current();
    if (String::len(%m) == 0) {
        KeyMenu::arrow("up");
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
    KeyMenu::scrollTo(%m);
    KeyMenu::draw(%m);
}

function KeyMenu::keyDown()
{
    KeyMenu::say("down");
    %m = KeyMenu::current();
    if (String::len(%m) == 0) {
        KeyMenu::arrow("down");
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
    KeyMenu::scrollTo(%m);
    KeyMenu::draw(%m);
}

function KeyMenu::keySelect()
{
    KeyMenu::say("select");
    %m = KeyMenu::current();
    if (String::len(%m) == 0) {
        return;
    }
    if (Obj::get(%m, "n") == 0) {
        return;
    }
    %sel = Obj::get(%m, "sel");
    %sub = Obj::get(%m, "sub" @ %sel);
    if (String::len(%sub) > 0) {
        KeyMenu::open(%sub);
        return;
    }
    %fn = Obj::get(%m, "fn" @ %sel);
    %arg = Obj::get(%m, "arg" @ %sel);
    %label = Obj::get(%m, "label" @ %sel);
    if (Obj::get(%m, "keep") != 1) {
        KeyMenu::close();
    }
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %arg, %label);
    }
}

function KeyMenu::keyDelete()
{
    KeyMenu::say("delete");
    %m = KeyMenu::current();
    if (String::len(%m) == 0) {
        return;
    }
    %fn = Obj::get(%m, "delfn");
    if (String::len(%fn) == 0 || Obj::get(%m, "n") == 0) {
        return;
    }
    %sel = Obj::get(%m, "sel");
    Fn::call(%fn, Obj::get(%m, "arg" @ %sel), Obj::get(%m, "label" @ %sel));
}

function KeyMenu::onDestroy(%this)
{
    %rows = Obj::get(%this, "rows");
    for (%r = 0; %r < %rows; %r++) {
        Obj::destroy(Obj::get(%this, "row" @ %r));
    }
    Obj::destroy(Obj::get(%this, "panel"));
}

// a mouse click on a row (arg is "menu row"): choose that row, as if Select was pressed
function KeyMenu::clickRow(%arg)
{
    %m = getWord(%arg, 0);
    %r = getWord(%arg, 1);
    if (%m != KeyMenu::current()) {
        return;
    }
    %i = Obj::get(%m, "top") + %r;
    if (%i >= Obj::get(%m, "n")) {
        return;
    }
    Obj::set(%m, "sel", %i);
    KeyMenu::keySelect();
}

// Escape hatch if keys ever seem stuck: close every menu and give the keys back.
function KeyMenu::reset()
{
    $KeyMenu::Stack = "";
    KeyMenu::keysOff();
}

// the x on a menu's title tab: close the menu the same way Back does
function KeyMenu::panelClosed(%m)
{
    if (KeyMenu::current() == %m) {
        KeyMenu::back();
    }
}

