// native.cs  -  part of std.hud: The game's own controls: HudBar, HudInput, HudSelect and HudList.
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// The game's own controls, wrapped: HudInput (a text box), HudSelect (a drop-down), HudList (a
// scrolling list) and HudBar (a progress bar). They draw and behave like the game's own menus.
// ------------------------------------------------------------

// ---- HudBar ----
//   %b = Obj::named("Fuel", "HudBar", %panel, 20, 40, 150, 12);          // x, y, width, height
//   HudBar::setRange(%b, "0 100");  HudBar::set(%b, 70);  HudBar::get(%b);
//   HudBar::setColor(%b, "#2c9912");                                      // the bar's color
//   HudBar::warn(%b, 0.3, "#e03020");                                     // below 30 percent, this color
// A bar that fills from the left over a dark track. The default range is 0 to 100.
Class::create("HudBar");

function HudBar::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitBar" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "min", 0);
    Obj::set(%this, "max", 100);
    Obj::set(%this, "v", 0);
    Obj::set(%this, "color", "");               // "" = the frame color, read each time (it follows the theme)
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        instant SimGui::ProgressCtrl %name {
            position = "0 0";
            extent = "100 12";
            fillColor = "0.172549 0.6 0.070588";
            active = "False";
            rangeLow = "0";
            rangeHigh = "100";
            increment = "1";
        };
        HudKit::addChild(Obj::get(%panel, "name"), %name);
        %o = Control::getId(%name);
        %o.position = %x @ " " @ %y;
        %o.extent = %w @ " " @ %h;
    }
    HudBar::set(%this, 0);
}

function HudBar::setRange(%this, %range)
{
    Obj::set(%this, "min", getWord(%range, 0));
    Obj::set(%this, "max", getWord(%range, 1));
    HudBar::set(%this, Obj::get(%this, "v"));
}

function HudBar::setColor(%this, %color)
{
    Obj::set(%this, "color", HudKit::color(%color));
    HudBar::set(%this, Obj::get(%this, "v"));
}

// below this fraction (0 to 1) of the range the bar uses another color
function HudBar::warn(%this, %fraction, %color)
{
    Obj::set(%this, "warnAt", %fraction);
    Obj::set(%this, "warnColor", HudKit::color(%color));
    HudBar::set(%this, Obj::get(%this, "v"));
}

function HudBar::set(%this, %v)
{
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    if (%v < %min) { %v = %min; }
    if (%v > %max) { %v = %max; }
    Obj::set(%this, "v", %v);
    %f = 0;
    if (%max != %min) {
        %f = (%v - %min) / (%max - %min);
    }
    %o = Control::getId(Obj::get(%this, "name"));
    if (%o == -1) {
        return;
    }
    Control::setValue(Obj::get(%this, "name"), %f);
    %c = Obj::get(%this, "color");
    if (String::len(%c) == 0) {
        %c = HudKit::tint(Obj::get(%this, "name"), "frame");
    }
    if (String::len(Obj::get(%this, "warnAt")) > 0 && %f < Obj::get(%this, "warnAt")) {
        %c = Obj::get(%this, "warnColor");
    }
    %o.fillColor = %c;
}

function HudBar::get(%this)
{
    return Obj::get(%this, "v");
}

// ---- HudInput ----
//   %t = Obj::named("Nick", "HudInput", %panel, 20, 40, 150);            // x, y, width
//   HudInput::set(%t, "hello");  HudInput::get(%t);
//   HudInput::onChange(%t, "MyMod::typed", arg);                         // MyMod::typed(arg, text) on every key
//   HudInput::onEnter(%t, "MyMod::done", arg);                           // MyMod::done(arg, text) on Enter
//   HudInput::setNumbers(%t, 1);  HudInput::setMax(%t, 12);              // digits only; at most 12 characters
// The game's own text box. Click it to type; Esc gives the keys back to the game (Enter does not).
// While it is active it takes every key, so your key binds do not see them.
Class::create("HudInput");

function HudInput::init(%this, %panel, %x, %y, %w)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitInput" @ %this;
    }
    Obj::set(%this, "name", %name);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        instant FearGui::TestEdit %name {
            position = "0 0";
            extent = "100 19";
            consoleVariable = "";
            consoleCommand = "";
            altConsoleCommand = "";
            active = "True";
            opaque = "True";
            fillColor = "0.06 0.06 0.06";
            border = "True";
            borderColor = "0.17 0.6 0.07";
            fontNameTag = "IDFNT_10_STANDARD";
            fontNameTagHL = "IDFNT_10_SELECTED";
            fontNameTagDisabled = "IDFNT_10_DISABLED";
            text = "";
            align = "left";
            numbersOnly = "False";
            maxStrLen = "255";
        };
        HudKit::addChild(Obj::get(%panel, "name"), %name);
        %o = Control::getId(%name);
        %o.position = %x @ " " @ %y;
        %o.extent = %w @ " 19";
        %o.borderColor = HudKit::edgeColor();
        %o.selectBorderColor = HudKit::edgeColor();
        %o.ghostBorderColor = HudKit::edgeColor();
        %o.selectFillColor = HudKit::fieldColor();
        %o.ghostFillColor = HudKit::fieldColor();
        HudKit::own(%o, %name);
        // the game draws a green line under the text that no color setting changes: cover it with the
        // fill color, and redraw the bottom edge in the frame color
        HudKit::box(Obj::get(%panel, "name"), %name @ "Cov", %x + 1, %y + 15, %w - 2, 3, HudKit::fieldColor(), "");
        HudKit::box(Obj::get(%panel, "name"), %name @ "Edge", %x, %y + 18, %w, 1, HudKit::edgeColor(), "");
        %o.consoleCommand = "HudInput::keyed(" @ %this @ ");";
        %o.altConsoleCommand = "HudInput::entered(" @ %this @ ");";
        HudInput::set(%this, "");
    }
}

function HudInput::get(%this)
{
    return Control::getValue(Obj::get(%this, "name"));
}

// show this text (this does not call the onChange function)
function HudInput::set(%this, %text)
{
    Control::setValue(Obj::get(%this, "name"), %text);
    Obj::set(%this, "last", %text);
}

function HudInput::setNumbers(%this, %on)
{
    %v = "False";
    if (%on == 1) { %v = "True"; }
    Control::getId(Obj::get(%this, "name")).numbersOnly = %v;
}

function HudInput::setMax(%this, %n)
{
    Control::getId(Obj::get(%this, "name")).maxStrLen = %n;
}

function HudInput::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudInput::onEnter(%this, %fn, %arg)
{
    Obj::set(%this, "efn", %fn);
    Obj::set(%this, "earg", %arg);
}

// the game runs this for every key press and release: act only when the text is different
function HudInput::keyed(%this)
{
    Obj::set(%this, "keys", Obj::get(%this, "keys") + 1);
    %t = HudInput::get(%this);
    if (%t != Obj::get(%this, "last") || String::len(%t) != String::len(Obj::get(%this, "last"))) {
        Obj::set(%this, "last", %t);
        %fn = Obj::get(%this, "fn");
        if (String::len(%fn) > 0) {
            Fn::call(%fn, Obj::get(%this, "arg"), %t);
        }
    }
}

// The game also runs this when the box is clicked, but a click does not run keyed, so an Enter is
// a call that comes after a key event since the last one.
function HudInput::entered(%this)
{
    %k = Obj::get(%this, "keys") + 0;
    if (%k == Obj::get(%this, "keysAtEnter") + 0) {
        return;
    }
    Obj::set(%this, "keysAtEnter", %k);
    %fn = Obj::get(%this, "efn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "earg"), HudInput::get(%this));
    }
}

// ---- HudSelect ----
//   %s = Obj::named("Mode", "HudSelect", %panel, 20, 40, 200, "Mode");   // x, y, width, title shown before the choice
//   HudSelect::add(%s, "Day");  HudSelect::add(%s, "Night");  HudSelect::add(%s, "Auto");
//   HudSelect::set(%s, "Night");  HudSelect::get(%s);  HudSelect::getIndex(%s);
//   HudSelect::clear(%s);                                                 // take every choice away (to fill it again)
//   HudSelect::set(%s, -1);                                               // nothing chosen: the box shows only the title
//   HudSelect::setEmpty(%s, "none");                                      // ...or this text when nothing is chosen
//   HudSelect::onChange(%s, "MyMod::mode", arg);                          // MyMod::mode(arg, text, index)
// A drop-down drawn in your colors: a box showing the choice, and a list that opens under it when you
// click the box (click it again to close). The choices stay in the order you add them; the index counts
// from 0 in that order. The list is its own small panel, so it opens over whatever is below the
// select and is not cut off at the edge of your panel. Add all the choices before the first click.
// With the keys, left and right move to the previous and next choice.
Class::create("HudSelect");

function HudSelect::init(%this, %panel, %x, %y, %w, %title)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitSelect" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "title", %title);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    Obj::set(%this, "open", 0);
    Obj::set(%this, "box", Obj::named(%name @ "Box", "HudBoxButton", %panel, %x, %y, %w, ""));
    HudBoxButton::onClick(Obj::get(%this, "box"), "HudSelect::toggle", %this);
    // the arrow cell at the right edge: a box in the "on" color with a small triangle; its own button
    // on top (the cell is added after the box button, so it would otherwise swallow the click)
    %pn = Obj::get(%panel, "name");
    %cx = %x + %w - 18;
    HudKit::box(%pn, %name @ "Cell", %cx, %y, 18, 20, HudKit::onColor(), HudKit::edgeColor());
    for (%i = 0; %i < 5; %i++) {
        HudKit::box(%pn, %name @ "Tri" @ %i, %cx + 5 + %i, %y + 7 + %i, 9 - %i * 2, 1, "1 1 1", "");
    }
    %b = Obj::named(%name @ "Arrow", "HudButton", %panel, %cx + 1, %y + 1, 16, 18);
    HudButton::onClick(%b, "HudSelect::toggle", %this);
    HudKit::keyItem(%panel, %this, "HudSelect::step", "HudSelect::mark");
    HudSelect::draw(%this);
}

function HudSelect::add(%this, %text)
{
    %n = Obj::get(%this, "n");
    Obj::set(%this, "t" @ %n, %text);
    Obj::set(%this, "n", %n + 1);
    if (%n == 0) {
        Obj::set(%this, "sel", 0);
    }
    HudSelect::draw(%this);
}

function HudSelect::getIndex(%this)
{
    return Obj::get(%this, "sel");
}

function HudSelect::get(%this)
{
    if (Obj::get(%this, "sel") < 0) {
        return "";
    }
    return Obj::get(%this, "t" @ Obj::get(%this, "sel"));
}

// the text the box shows when nothing is chosen
function HudSelect::setEmpty(%this, %text)
{
    Obj::set(%this, "empty", %text);
    HudSelect::draw(%this);
}

// how many choices there are
function HudSelect::count(%this)
{
    return Obj::get(%this, "n");
}

// choose by text or by index, or -1 for nothing chosen (this does not call the onChange function)
function HudSelect::set(%this, %which)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        if (Obj::get(%this, "t" @ %i) == %which) {
            %which = %i;
        }
    }
    if (%which >= -1 && %which < %n) {
        Obj::set(%this, "sel", %which);
    }
    HudSelect::draw(%this);
}

// take every choice away, so it can be filled again (the list is made anew at the next click)
function HudSelect::clear(%this)
{
    HudSelect::close(%this);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    Obj::set(%this, "built", -1);
    HudSelect::draw(%this);
}

function HudSelect::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// the box shows "Title: choice", with the arrow cell at its right
function HudSelect::draw(%this)
{
    %text = HudSelect::get(%this);
    if (Obj::get(%this, "sel") < 0) {
        %text = Obj::get(%this, "empty");
    }
    if (String::len(Obj::get(%this, "title")) > 0) {
        %text = Obj::get(%this, "title") @ ": " @ %text;
    }
    %room = Obj::get(%this, "w") - 30;
    HudBoxButton::setLabel(Obj::get(%this, "box"), Text::fit(%text, %room, "..."));
}

function HudSelect::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), HudSelect::get(%this), HudSelect::getIndex(%this));
    }
}

// left (-1) and right (1) keys: the previous or next choice
function HudSelect::step(%this, %dir)
{
    %i = Obj::get(%this, "sel") + %dir;
    if (%i >= 0 && %i < Obj::get(%this, "n")) {
        Obj::set(%this, "sel", %i);
        HudSelect::draw(%this);
        HudSelect::changed(%this);
    }
}

function HudSelect::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
}

function HudSelect::toggle(%this)
{
    if (Obj::get(%this, "open") == 1) {
        HudSelect::close(%this);
    }
    else {
        HudSelect::open(%this);
    }
}

// the list: a panel with a header-less grid, made the first time (and again if choices were added)
function HudSelect::open(%this)
{
    %n = Obj::get(%this, "n");
    if (%n < 1) {
        return;
    }
    %rows = %n;
    if (%rows > 8) { %rows = 8; }
    %w = Obj::get(%this, "w");
    %h = %rows * 16 + 8;
    if (Obj::get(%this, "built") != %n) {
        Obj::set(%this, "built", %n);
        Obj::set(%this, "gen", Obj::get(%this, "gen") + 1);
        %pn = Obj::get(%this, "name") @ "Pop" @ Obj::get(%this, "gen");
        $HudKit::Layer[%pn] = 1;                    // a pop-up, not a HUD: std.hudmove leaves it out
        %pop = Obj::named(%pn, "HudPanel", 0, 0, %w, %h, 1);
        %g = Obj::named(%pn @ "Grid", "HudGrid", %pop, 2, -19, %w - 4, %rows);
        Obj::set(%g, "noHead", 1);
        HudGrid::addColumn(%g, "", %w - 4 - 11, "left");
        HudGrid::setSortable(%g, 0);
        for (%i = 0; %i < %n; %i++) {
            HudGrid::addRow(%g, Obj::get(%this, "t" @ %i));
        }
        HudGrid::onSelect(%g, "HudSelect::picked", %this);
        Obj::set(%this, "pop", %pop);
        Obj::set(%this, "grid", %g);
    }
    %pop = Obj::get(%this, "pop");
    // where the box is on the screen: add up the positions of its panel and of the containers it sits in
    // (a drop-down in a HudSection inside a panel)
    %bx = Obj::get(%this, "x");
    %by = Obj::get(%this, "y");
    %o = Obj::get(%this, "panel");
    for (%k = 0; %k < 6 && String::len(Obj::get(%o, "name")) > 0; %k++) {
        %pp = Control::getPosition(Obj::get(%o, "name"));
        %bx = %bx + getWord(%pp, 0);
        %by = %by + getWord(%pp, 1);
        %o = Obj::get(%o, "panel");
    }
    %ax = %bx;
    %ay = %by + 20;
    if (%ay + %h > getWord(playGui.extent, 1)) {
        %ay = %by - %h;
    }
    Control::getId(Obj::get(%pop, "name")).position = %ax @ " " @ %ay;
    HudGrid::select(Obj::get(%this, "grid"), Obj::get(%this, "sel"));
    HudPanel::show(%pop);
    Obj::set(%this, "open", 1);
}

function HudSelect::close(%this)
{
    if (Obj::get(%this, "pop") != "") {
        HudPanel::hide(Obj::get(%this, "pop"));
    }
    Obj::set(%this, "open", 0);
}

// a row of the list was clicked
function HudSelect::picked(%this, %row)
{
    Obj::set(%this, "sel", %row);
    HudSelect::draw(%this);
    HudSelect::close(%this);
    HudSelect::changed(%this);
}

// ---- HudList ----
//   %l = Obj::named("Players", "HudList", %panel, 20, 40, 200, 90);      // x, y, width, height
//   HudList::add(%l, "Ana");  HudList::add(%l, "Bo");  HudList::clear(%l);
//   HudList::get(%l);  HudList::getIndex(%l);  HudList::select(%l, 2);   // the chosen line
//   HudList::onPick(%l, "MyMod::picked", arg);                           // MyMod::picked(arg, text, index)
// A scrolling list of lines in your colors: click a line to choose it, drag the scroll bar or click along
// it. It is a HudGrid with one column and no header, so it takes the same keys (up and down, page).
Class::create("HudList");

function HudList::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitList" @ %this;
    }
    %rows = floor((%h - 4) / 16);
    if (%rows < 1) { %rows = 1; }
    Obj::set(%this, "name", %name);
    %g = Obj::named(%name @ "Grid", "HudGrid", %panel, %x, %y - 21, %w, %rows);
    Obj::set(%g, "noHead", 1);
    HudGrid::addColumn(%g, "", %w - 11, "left");
    HudGrid::setSortable(%g, 0);
    HudGrid::onSelect(%g, "HudList::picked", %this);
    Obj::set(%this, "grid", %g);
}

function HudList::add(%this, %text)
{
    HudGrid::addRow(Obj::get(%this, "grid"), %text);
}

function HudList::clear(%this)
{
    HudGrid::clear(Obj::get(%this, "grid"));
}

function HudList::count(%this)
{
    return HudGrid::count(Obj::get(%this, "grid"));
}

// the number of the chosen line (the first is 0), or -1
function HudList::getIndex(%this)
{
    return HudGrid::selected(Obj::get(%this, "grid"));
}

function HudList::get(%this)
{
    %i = HudList::getIndex(%this);
    if (%i < 0) {
        return "";
    }
    return HudGrid::getCell(Obj::get(%this, "grid"), %i, 0);
}

function HudList::select(%this, %i)
{
    HudGrid::select(Obj::get(%this, "grid"), %i);
}

function HudList::onPick(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudList::picked(%this, %row)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), HudList::get(%this), %row);
    }
}
