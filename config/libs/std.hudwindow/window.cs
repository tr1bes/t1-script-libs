// window.cs  -  HudModal (a dialog over a dimmed screen) and HudDrawer (a panel that slides in from an edge).
//
//   import("std.hudwindow");
//
//   %m = Obj::named("Sure", "HudModal", 300, 140, "Delete this?");        // width, height, title
//   HudModal::setText(%m, "This cannot be undone.");
//   HudModal::addButton(%m, "Delete", "MyMod::delete", arg);              // MyMod::delete(arg)
//   HudModal::addButton(%m, "Cancel");                                    // just closes
//   HudModal::show(%m);                                                   // HudModal::hide(%m) closes it
//   HudModal::setDismiss(%m, 1);                                          // a click outside closes it too
//   HudModal::panel(%m);                                                  // the panel for your own controls
//   HudModal::onClose(%m, "MyMod::closed", arg);                          // the x in the corner
//
//   %d = Obj::named("Side", "HudDrawer", "right", 220);                   // an edge: left, right, top or bottom, and its size
//   HudDrawer::open(%d);  HudDrawer::close(%d);  HudDrawer::toggle(%d);
//   HudDrawer::panel(%d);                                                 // the panel for your controls
//   HudDrawer::isOpen(%d);
//
// A modal covers the whole screen with a dimmed panel that takes every click, so nothing under it can be
// clicked until it closes. Buttons are added from the right: the first one added is the right-most.
// A button runs its function after the modal has closed, so the function may open another one.
// A drawer slides in over the game from its edge and slides back out.

// ------------------------------------------------------------
// HudModal
// ------------------------------------------------------------
Class::create("HudModal");

function HudModal::init(%this, %w, %h, %title)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitModal" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "dismiss", 0);
    $HudKit::Layer[%name @ "Back"] = 1;            // the dark backdrop is not a HUD: std.hudmove leaves it out
    %back = Obj::named(%name @ "Back", "HudPanel", 0, 0, getWord(playGui.extent, 0), getWord(playGui.extent, 1), 1);
    %box = Obj::named(%name @ "Box", "HudPanel", 0, 0, %w, %h, 2);
    Obj::set(%this, "back", %back);
    Obj::set(%this, "box", %box);
    HudPanel::setTitle(%box, %title);
    HudPanel::onClose(%box, "HudModal::closed", %this);
    // a button over the whole backdrop takes the clicks (and closes the modal if that is turned on)
    %bn = Obj::get(%back, "name");
    if (HudKit::check() && $HudKit::LabelMade[%name @ "Catch"] != 1) {
        $HudKit::LabelMade[%name @ "Catch"] = 1;
        %b = newObject(%name @ "Catch", FearGui::FGUniversalButton, 0, 0, getWord(playGui.extent, 0), getWord(playGui.extent, 1));
        HudKit::addChild(%bn, %name @ "Catch");
        %b.active = "True";
        %b.consoleCommand = "HudModal::backClick(" @ %this @ ");";
    }
    Obj::set(%this, "text", Obj::named(%name @ "Text", "HudLabel", %box, 16, 34, %w - 32, %h - 84));
    HudPanel::hide(%back);
    HudPanel::hide(%box);
}

// the panel inside the dialog, for your own controls (content starts about 30 pixels down)
function HudModal::panel(%this)
{
    return Obj::get(%this, "box");
}

function HudModal::setText(%this, %text)
{
    HudLabel::setText(Obj::get(%this, "text"), "<f1>" @ HudText::escape(%text));
}

function HudModal::setTitle(%this, %title)
{
    HudPanel::setTitle(Obj::get(%this, "box"), %title);
}

function HudModal::setDismiss(%this, %on)
{
    Obj::set(%this, "dismiss", %on);
}

function HudModal::onClose(%this, %fn, %arg)
{
    Obj::set(%this, "closeFn", %fn);
    Obj::set(%this, "closeArg", %arg);
}

// a button at the bottom right; the first one added is the right-most. With no function it just closes.
function HudModal::addButton(%this, %label, %fn, %arg)
{
    %k = Obj::get(%this, "n");
    Obj::set(%this, "n", %k + 1);
    Obj::set(%this, "bf" @ %k, %fn);
    Obj::set(%this, "ba" @ %k, %arg);
    %x = Obj::get(%this, "w") - 16 - (%k + 1) * 76 + 6;
    %b = Obj::named(Obj::get(%this, "name") @ "Btn" @ %k, "HudBoxButton", Obj::get(%this, "box"), %x, Obj::get(%this, "h") - 34, 70, %label);
    HudBoxButton::onClick(%b, "HudModal::buttonClick", %this @ " " @ %k);
    if (%k == 0) {
        HudBoxButton::setOn(%b, 1);
    }
}

function HudModal::show(%this)
{
    %back = Obj::get(%this, "back");
    %box = Obj::get(%this, "box");
    HudPanel::fill(%back);
    %c = Control::getId(Obj::get(%back, "name") @ "Catch");
    %c.extent = getWord(playGui.extent, 0) @ " " @ getWord(playGui.extent, 1);
    HudPanel::attach(%back);                // back first, then the dialog, so the dialog is on top
    HudPanel::attach(%box);
    HudPanel::center(%box);
    HudPanel::show(%back);
    HudPanel::show(%box);
    cursorOn(MainWindow);
    Obj::set(%this, "open", 1);
}

function HudModal::hide(%this)
{
    HudPanel::hide(Obj::get(%this, "back"));
    HudPanel::hide(Obj::get(%this, "box"));
    Obj::set(%this, "open", 0);
}

function HudModal::isOpen(%this)
{
    return Obj::get(%this, "open") == 1;
}

// a click on the dimmed screen
function HudModal::backClick(%this)
{
    if (Obj::get(%this, "dismiss") == 1) {
        HudModal::closed(%this);
    }
}

// the x in the corner (the panel hides itself), or a click outside: close both and tell the script
function HudModal::closed(%this)
{
    HudModal::hide(%this);
    %fn = Obj::get(%this, "closeFn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "closeArg"));
    }
}

// a button: %where is "<this> <number>"
function HudModal::buttonClick(%where, %label)
{
    %this = getWord(%where, 0);
    %k = getWord(%where, 1);
    %fn = Obj::get(%this, "bf" @ %k);
    %arg = Obj::get(%this, "ba" @ %k);
    HudModal::hide(%this);
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %arg);
    }
}

// ------------------------------------------------------------
// HudDrawer
// ------------------------------------------------------------
Class::create("HudDrawer");

function HudDrawer::init(%this, %edge, %size)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitDrawer" @ %this;
    }
    %sw = getWord(playGui.extent, 0);
    %sh = getWord(playGui.extent, 1);
    %w = %size;
    %h = %sh;
    if (%edge == "top" || %edge == "bottom") {
        %w = %sw;
        %h = %size;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "edge", %edge);
    Obj::set(%this, "size", %size);
    Obj::set(%this, "gen", 0);
    Obj::set(%this, "open", 0);
    %p = Obj::named(%name @ "Panel", "HudPanel", 0, 0, %w, %h, 2);
    Obj::set(%this, "panel", %p);
    HudPanel::onClose(%p, "HudDrawer::xClicked", %this);
    HudDrawer::put(%this, HudDrawer::offAt(%this));
    HudPanel::hide(%p);
}

function HudDrawer::panel(%this)
{
    return Obj::get(%this, "panel");
}

function HudDrawer::isOpen(%this)
{
    return Obj::get(%this, "open") == 1;
}

// where the drawer's edge is along its axis when it is shut (just off the screen) and when it is open
function HudDrawer::offAt(%this)
{
    %e = Obj::get(%this, "edge");
    if (%e == "right") { return getWord(playGui.extent, 0); }
    if (%e == "bottom") { return getWord(playGui.extent, 1); }
    return 0 - Obj::get(%this, "size");
}

function HudDrawer::openAt(%this)
{
    %e = Obj::get(%this, "edge");
    if (%e == "right") { return getWord(playGui.extent, 0) - Obj::get(%this, "size"); }
    if (%e == "bottom") { return getWord(playGui.extent, 1) - Obj::get(%this, "size"); }
    return 0;
}

// move it to %p along its axis
function HudDrawer::put(%this, %p)
{
    Obj::set(%this, "at", %p);
    %c = Control::getId(Obj::get(Obj::get(%this, "panel"), "name"));
    if (Obj::get(%this, "edge") == "left" || Obj::get(%this, "edge") == "right") {
        %c.position = %p @ " 0";
    }
    else {
        %c.position = "0 " @ %p;
    }
}

function HudDrawer::open(%this)
{
    %p = Obj::get(%this, "panel");
    if (Obj::get(%this, "open") != 1) {
        HudDrawer::put(%this, HudDrawer::offAt(%this));
    }
    HudPanel::attach(%p);
    HudPanel::show(%p);
    Obj::set(%this, "open", 1);
    cursorOn(MainWindow);
    HudDrawer::go(%this, HudDrawer::openAt(%this));
}

function HudDrawer::close(%this)
{
    Obj::set(%this, "open", 0);
    HudDrawer::go(%this, HudDrawer::offAt(%this));
}

function HudDrawer::toggle(%this)
{
    if (Obj::get(%this, "open") == 1) {
        HudDrawer::close(%this);
    }
    else {
        HudDrawer::open(%this);
    }
}

// the x in the corner: slide out instead of just vanishing
function HudDrawer::xClicked(%this)
{
    HudPanel::show(Obj::get(%this, "panel"));
    HudDrawer::close(%this);
}

function HudDrawer::go(%this, %goal)
{
    %g = Obj::get(%this, "gen") + 1;
    Obj::set(%this, "gen", %g);
    Obj::set(%this, "goal", %goal);
    HudDrawer::slide(%this, %g);
}

// a third of the way to the goal each step, at least 6 pixels: fast, then settling
function HudDrawer::slide(%this, %g)
{
    if (%g != Obj::get(%this, "gen")) {
        return;
    }
    %at = Obj::get(%this, "at");
    %goal = Obj::get(%this, "goal");
    %d = %goal - %at;
    %step = floor(abs(%d) / 3);
    if (%step < 6) { %step = 6; }
    if (%d > 0) {
        %at = %at + %step;
        if (%at > %goal) { %at = %goal; }
    }
    else {
        %at = %at - %step;
        if (%at < %goal) { %at = %goal; }
    }
    HudDrawer::put(%this, %at);
    if (%at != %goal) {
        schedule("HudDrawer::slide(" @ %this @ ", " @ %g @ ");", 0.03);
    }
    else if (Obj::get(%this, "open") != 1) {
        HudPanel::hide(Obj::get(%this, "panel"));
    }
}
