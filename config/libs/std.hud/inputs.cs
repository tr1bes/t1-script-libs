// inputs.cs  -  part of std.hud: HudSlider, HudToggle, HudRadio, HudSegment and HudStepper.
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudSlider: a slider with its number shown
// ------------------------------------------------------------
Class::create("HudSlider");

// Obj::named("Key", "HudSlider", %panel, x, y, width, "min max"): a slider with its number shown to
// the right. Drag the knob, or click along it to jump there. In a panel opened with KeyMenu::claimPanel the arrow keys
// work too: up and down pick it, left and right move it by a tenth (HudSlider::setStep to change).
// %panel may be a tab. The range defaults to "0 100". HudSlider::set / get / step / onChange.
// It draws itself (a track, a bar and a knob in the panel's colors) instead of using the game's
// FGSlider. An active FGSlider takes the keyboard: the canvas moves focus to it on the first arrow
// key and then gives it every key. An inactive one is drawn greyed out and ignores the mouse.
// The knob is dragged by an empty HudCtrl on top of it, which the game lets you drag and which
// never takes the keyboard; HudSlider::tick reads where it went.
function HudSlider::init(%this, %panel, %x, %y, %w, %range)
{
    %min = 0;
    %max = 100;
    if (String::len(%range) > 0) {
        %min = getWord(%range, 0);
        %max = getWord(%range, 1);
    }
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitSlider" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    %n = floor(%w / 8);                     // click strips, 8 pixels each
    Obj::set(%this, "name", %name);
    Obj::set(%this, "min", %min);
    Obj::set(%this, "max", %max);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "n", %n);
    Obj::set(%this, "step", (%max - %min) / 10);
    Obj::set(%this, "whole", floor(%min) == %min && floor(%max) == %max);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        %edge = HudKit::edgeColor();
        HudKit::box(%pn, %name @ "T", %x, %y + 6, %w, 6, HudKit::fieldColor(), %edge);
        HudKit::box(%pn, %name @ "F", %x + 1, %y + 7, 1, 4, %edge, "");
        HudKit::box(%pn, %name @ "K", %x, %y + 1, 7, 16, %edge, HudKit::knobColor());
        for (%k = 0; %k < %n; %k++) {
            %b = newObject(%name @ "C" @ %k, FearGui::FGUniversalButton, %x + floor(%k * %w / %n), %y, floor(%w / %n) + 1, 18);
            HudKit::addChild(%pn, %name @ "C" @ %k);
            %b.active = "True";
            %b.consoleCommand = "HudSlider::clickAt(" @ %this @ ", " @ %k @ ");";
        }
        // the grab handle: an empty HudCtrl over the knob. The game lets you drag a HudCtrl and it
        // never takes the keyboard. Nothing may sit on top of it, or that gets the press instead.
        newObject(%name @ "G", FearGui::HudCtrl, %x - 2, %y, 11, 18);
        HudKit::addChild(%pn, %name @ "G");
    }
    if ($HudKit::SliderIn[%this] != 1) {
        $HudKit::SliderIn[%this] = 1;
        $HudKit::Slider[$HudKit::SliderN + 0] = %this;
        $HudKit::SliderN = $HudKit::SliderN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    Obj::set(%this, "text", Obj::named(%name @ "V", "HudLabel", %panel, %x + %w + 6, %y, 50, 16));
    HudKit::keyItem(%panel, %this, "HudSlider::step", "HudSlider::mark");
    HudSlider::set(%this, %min);
}

// set the value (kept between min and max) and show it
function HudSlider::set(%this, %v)
{
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    if (%v < %min) { %v = %min; }
    if (%v > %max) { %v = %max; }
    if (Obj::get(%this, "whole") == 1) { %v = floor(%v + 0.5); }
    Obj::set(%this, "v", %v);
    HudSlider::place(%this);
}

function HudSlider::get(%this)
{
    return Obj::get(%this, "v");
}

function HudSlider::setStep(%this, %step)
{
    Obj::set(%this, "step", %step);
}

// HudSlider::onChange(%s, "MyMod::changed", arg): MyMod::changed(arg, value) runs on every change
function HudSlider::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// move by one step: %dir is 1 or -1
function HudSlider::step(%this, %dir)
{
    HudSlider::set(%this, Obj::get(%this, "v") + %dir * Obj::get(%this, "step"));
    HudSlider::changed(%this);
}

// the bar and the knob where the value says
function HudSlider::place(%this)
{
    %name = Obj::get(%this, "name");
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %f = 0;
    if (%max != %min) {
        %f = (Obj::get(%this, "v") - %min) / (%max - %min);
    }
    %px = floor(%f * (%w - 7));
    Control::getId(%name @ "F").extent = (%px + 2) @ " 4";
    Control::getId(%name @ "K").position = (%x + %px) @ " " @ (%y + 1);
    if (Obj::get(%this, "drag") != 1) {         // while dragged, the mouse places the handle
        Obj::set(%this, "grab", (%x + %px - 2) @ " " @ %y);
        Control::getId(%name @ "G").position = (%x + %px - 2) @ " " @ %y;
    }
    HudSlider::draw(%this);
}

function HudSlider::draw(%this)
{
    %color = "<f1>";
    if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    HudLabel::setText(Obj::get(%this, "text"), %color @ Obj::get(%this, "v"));
}

// the picked one has its number in the second color
function HudSlider::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudSlider::draw(%this);
}

// about 30 times a second: a grab handle that was dragged sets its slider. A drag needs the mouse
// cursor, so while it is off (in play) the pass over the sliders is skipped: with 40 or more
// sliders it stalled a frame on every tick.
function HudSlider::tick(%gen)
{
    if (%gen != $HudKit::TickGen) {             // HudSlider::rearm has started a newer one
        return;
    }
    if (!isCursorOn(MainWindow)) {
        schedule("HudSlider::tick(" @ $HudKit::TickGen @ ");", 0.03);
        return;
    }
    for (%i = 0; %i < $HudKit::SliderN; %i++) {
        %s = $HudKit::Slider[%i];
        %pos = Control::getPosition(Obj::get(%s, "name") @ "G");
        if (String::len(%pos) > 0 && %pos != Obj::get(%s, "grab")) {
            HudSlider::dragged(%s, %pos);
        }
    }
    for (%i = 0; %i < $HudKit::GridN; %i++) {   // the scroll bars of grids work the same way
        %g = $HudKit::Grid[%i];
        %pos = Control::getPosition(Obj::get(%g, "name") @ "G");
        if (String::len(%pos) > 0 && %pos != Obj::get(%g, "grab")) {
            HudGrid::dragged(%g, %pos);
        }
    }
    for (%i = 0; %i < $HudKit::PadN; %i++) {    // and the knobs of pads
        %g = $HudKit::Pad[%i];
        %pos = Control::getPosition(Obj::get(%g, "name") @ "G");
        if (String::len(%pos) > 0 && %pos != Obj::get(%g, "grab")) {
            HudPad::dragged(%g, %pos);
        }
    }
    for (%i = 0; %i < $HudKit::ColorN; %i++) {  // color pickers read both of their knobs
        HudColor::poll($HudKit::Color[%i]);
    }
    for (%i = 0; %i < $HudKit::DialN; %i++) {   // dials look at their handle themselves
        HudDial::poll($HudKit::Dial[%i]);
    }
    for (%i = 0; %i < $HudKit::SplitN; %i++) {  // the divider handles of splits
        %g = $HudKit::Split[%i];
        %pos = Control::getPosition(Obj::get(%g, "name") @ "G");
        if (String::len(%pos) > 0 && %pos != Obj::get(%g, "grab")) {
            HudSplit::dragged(%g, %pos);
        }
        else if (Obj::get(%g, "dirty") == 1) {
            HudSplit::settle(%g);
        }
    }
    for (%i = 0; %i < $HudKit::GripN; %i++) {   // and the grips of resizable panels
        %g = $HudKit::Grip[%i];
        %pos = Control::getPosition(Obj::get(%g, "name") @ "Grip");
        if (String::len(%pos) > 0 && %pos != Obj::get(%g, "grab")) {
            HudPanel::gripped(%g, %pos);
        }
    }
    schedule("HudSlider::tick(" @ $HudKit::TickGen @ ");", 0.03);
}

// Leaving a game (EndGame in gui.cs) deletes the game's ConsoleScheduler and every scheduled call with it, so
// in the next game the tick would never run and nothing could be dragged. It is started again on every connect
// and when a hidden panel is shown. The generation number stops a copy that survived.
function HudSlider::rearm()
{
    if ($HudKit::SliderTick != 1) {             // no control needs it yet
        return;
    }
    $HudKit::TickGen++;
    schedule("HudSlider::tick(" @ $HudKit::TickGen @ ");", 0.03);
}

Event::Attach(eventConnected, "HudSlider::rearm();");

// the grab handle is at %pos ("x y"): the value at that spot. The handle is left where the mouse
// put it (moving it back would fight the mouse and judder), except that it is kept on the line.
function HudSlider::dragged(%this, %pos)
{
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    %old = Obj::get(%this, "v");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %gx = getWord(%pos, 0);
    if (%gx < %x - 2) { %gx = %x - 2; }
    if (%gx > %x + Obj::get(%this, "w") - 9) { %gx = %x + Obj::get(%this, "w") - 9; }
    if (%gx != getWord(%pos, 0) || getWord(%pos, 1) != %y) {
        Control::getId(Obj::get(%this, "name") @ "G").position = %gx @ " " @ %y;
    }
    Obj::set(%this, "grab", %gx @ " " @ %y);
    Obj::set(%this, "drag", 1);
    HudSlider::set(%this, %min + (%gx + 2 - %x) / (Obj::get(%this, "w") - 7) * (%max - %min));
    Obj::set(%this, "drag", 0);
    HudKit::keyPick(%this);
    if (Obj::get(%this, "v") != %old) {
        HudSlider::changed(%this);
    }
}

// a click on strip %k of %n: the value at the middle of that strip
function HudSlider::clickAt(%this, %k)
{
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    %n = Obj::get(%this, "n");
    %v = %min + (%k + 0.5) / %n * (%max - %min);
    if (%k == 0) { %v = %min; }
    if (%k == %n - 1) { %v = %max; }
    HudSlider::set(%this, %v);
    HudKit::keyPick(%this);
    HudSlider::changed(%this);
}

function HudSlider::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "v"));
    }
}

// ------------------------------------------------------------
// HudToggle: a slide switch with a label
// ------------------------------------------------------------
//   %t = Obj::named("SoundOn", "HudToggle", %panel, 20, 40, "Sound");
//   HudToggle::onChange(%t, "MyMod::sound", arg);       // MyMod::sound(arg, 1 or 0)
// A click on the switch or its label flips it, and the knob slides across. With the keys, left
// turns it off and right turns it on.
Class::create("HudToggle");

function HudToggle::init(%this, %panel, %x, %y, %label)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitToggle" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    Obj::set(%this, "name", %name);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "on", 0);
    Obj::set(%this, "label", %label);
    %lw = Text::width(%label) + 12;
    %ok = HudKit::check();
    if (%ok && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        HudKit::box(%pn, %name @ "T", %x, %y + 2, 28, 14, HudKit::fieldColor(), HudKit::edgeColor());
        HudKit::box(%pn, %name @ "K", %x + 2, %y + 4, 10, 10, "0.5 0.5 0.5", "");
    }
    Obj::set(%this, "text", Obj::named(%name @ "L", "HudLabel", %panel, %x + 34, %y, %lw, 16));
    if (%ok && $HudKit::LabelMade[%name @ "B"] != 1) {
        $HudKit::LabelMade[%name @ "B"] = 1;
        %b = newObject(%name @ "B", FearGui::FGUniversalButton, %x, %y, 34 + %lw, 18);
        HudKit::addChild(%pn, %name @ "B");
        %b.active = "True";
        %b.consoleCommand = "HudToggle::flip(" @ %this @ ");";
    }
    HudKit::keyItem(%panel, %this, "HudToggle::step", "HudToggle::mark");
    Obj::set(%this, "kx", %x + 2);
    HudToggle::slide(%this);
    HudToggle::draw(%this);
}

// 1 or 0. Setting it does not call the onChange function.
function HudToggle::set(%this, %on)
{
    if (%on != 1) {
        %on = 0;
    }
    Obj::set(%this, "on", %on);
    HudToggle::slide(%this);
}

function HudToggle::get(%this)
{
    return Obj::get(%this, "on");
}

// a click: flip it
function HudToggle::flip(%this)
{
    HudToggle::set(%this, 1 - Obj::get(%this, "on"));
    HudKit::keyPick(%this);
    HudToggle::changed(%this);
}

// left (-1) turns it off, right (1) on
function HudToggle::step(%this, %dir)
{
    %on = 0;
    if (%dir == 1) {
        %on = 1;
    }
    if (%on != Obj::get(%this, "on")) {
        HudToggle::set(%this, %on);
        HudToggle::changed(%this);
    }
}

function HudToggle::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudToggle::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "on"));
    }
}

// colors at once, then the knob 4 pixels at a time toward its side
function HudToggle::slide(%this)
{
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %goal = %x + 2;
    %t = Control::getId(%name @ "T");
    %k = Control::getId(%name @ "K");
    if (Obj::get(%this, "on") == 1) {
        %goal = %x + 16;
        %t.fillColor = HudKit::tint(%name @ "T", "on");
        %k.fillColor = HudKit::tint(%name @ "K", "knob");
    }
    else {
        %t.fillColor = HudKit::tint(%name @ "T", "field");
        %k.fillColor = "0.5 0.5 0.5";
    }
    %kx = Obj::get(%this, "kx");
    if (%kx < %goal) {
        %kx = %kx + 4;
        if (%kx > %goal) { %kx = %goal; }
    }
    if (%kx > %goal) {
        %kx = %kx - 4;
        if (%kx < %goal) { %kx = %goal; }
    }
    Obj::set(%this, "kx", %kx);
    %k.position = %kx @ " " @ (Obj::get(%this, "y") + 4);
    if (%kx != %goal) {
        schedule("HudToggle::slide(" @ %this @ ");", 0.03);
    }
}

function HudToggle::draw(%this)
{
    %color = "<f1>";
    if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    HudLabel::setText(Obj::get(%this, "text"), %color @ HudText::escape(Obj::get(%this, "label")));
}

// picked by the keys: the label in the second color
function HudToggle::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudToggle::draw(%this);
}

// ------------------------------------------------------------
// HudRadio: pick one of a few choices
// ------------------------------------------------------------
//   %r = Obj::named("Color", "HudRadio", %panel, 20, 40, 120);       // x, y, width
//   HudRadio::add(%r, "Red");  HudRadio::add(%r, "Green");          // one line each, 18 pixels apart
//   HudRadio::onChange(%r, "MyMod::color", arg);                    // MyMod::color(arg, number, label)
// The first choice added is chosen until another is. Click a line to choose it; with the keys, up
// and down (or left and right) move the choice.
Class::create("HudRadio");

function HudRadio::init(%this, %panel, %x, %y, %w)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitRadio" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    HudKit::keyItem(%panel, %this, "HudRadio::step", "HudRadio::mark", "HudRadio::upDown");
}

// a choice at the bottom; returns its number (0 for the first). A label that is there already is not added again.
function HudRadio::add(%this, %label)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        if ($HudRadio::Label[%this @ "_" @ %i] == %label) {
            return %i;
        }
    }
    %i = %n;
    Obj::set(%this, "n", %n + 1);
    $HudRadio::Label[%this @ "_" @ %i] = %label;
    %name = Obj::get(%this, "name");
    %panel = Obj::get(%this, "panel");
    %pn = Obj::get(%panel, "name");
    %x = Obj::get(%this, "x");
    %ly = Obj::get(%this, "y") + %i * 18;
    %w = Obj::get(%this, "w");
    %ok = HudKit::check();
    if (%ok && $HudKit::LabelMade[%name @ "D" @ %i] != 1) {
        $HudKit::LabelMade[%name @ "D" @ %i] = 1;
        HudKit::box(%pn, %name @ "D" @ %i, %x, %ly + 3, 11, 11, HudKit::fieldColor(), HudKit::edgeColor());
    }
    $HudRadio::Text[%this @ "_" @ %i] = Obj::named(%name @ "L" @ %i, "HudLabel", %panel, %x + 17, %ly, %w - 17, 16);
    if (%ok && $HudKit::LabelMade[%name @ "B" @ %i] != 1) {
        $HudKit::LabelMade[%name @ "B" @ %i] = 1;
        %b = newObject(%name @ "B" @ %i, FearGui::FGUniversalButton, %x, %ly, %w, 18);
        HudKit::addChild(%pn, %name @ "B" @ %i);
        %b.active = "True";
        %b.consoleCommand = "HudRadio::clickAt(" @ %this @ ", " @ %i @ ");";
    }
    if (Obj::get(%this, "sel") == -1) {
        Obj::set(%this, "sel", 0);
    }
    HudRadio::drawLine(%this, %i);
    return %i;
}

// choose by number. This does not call the onChange function.
function HudRadio::set(%this, %i)
{
    %old = Obj::get(%this, "sel");
    Obj::set(%this, "sel", %i);
    HudRadio::drawLine(%this, %old);
    HudRadio::drawLine(%this, %i);
}

// the chosen number, and the chosen label
function HudRadio::get(%this)
{
    return Obj::get(%this, "sel");
}

function HudRadio::getLabel(%this)
{
    return $HudRadio::Label[%this @ "_" @ Obj::get(%this, "sel")];
}

function HudRadio::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudRadio::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "sel"), HudRadio::getLabel(%this));
    }
}

function HudRadio::clickAt(%this, %i)
{
    HudRadio::set(%this, %i);
    HudKit::keyPick(%this);
    HudRadio::changed(%this);
}

// up and down: the choice before or after; 0 past the ends, so the panel picks the next item
function HudRadio::upDown(%this, %dir)
{
    %i = Obj::get(%this, "sel") + %dir;
    if (%i < 0 || %i >= Obj::get(%this, "n")) {
        return 0;
    }
    HudRadio::set(%this, %i);
    HudRadio::changed(%this);
    return 1;
}

function HudRadio::step(%this, %dir)
{
    HudRadio::upDown(%this, %dir);
}

// one line: its box filled when it is the choice, and its label in the second color when the
// group is picked by the keys
function HudRadio::drawLine(%this, %i)
{
    if (%i < 0 || %i >= Obj::get(%this, "n")) {
        return;
    }
    %d = Control::getId(Obj::get(%this, "name") @ "D" @ %i);
    %color = "<f1>";
    if (%i == Obj::get(%this, "sel")) {
        %d.fillColor = HudKit::tint(Obj::get(%this, "name"), "frame");
        if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    }
    else {
        %d.fillColor = HudKit::tint(Obj::get(%this, "name"), "field");
    }
    HudLabel::setText($HudRadio::Text[%this @ "_" @ %i], %color @ HudText::escape($HudRadio::Label[%this @ "_" @ %i]));
}

function HudRadio::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudRadio::drawLine(%this, Obj::get(%this, "sel"));
}

// ------------------------------------------------------------
// HudSegment: a row of joined buttons, one of them chosen
// ------------------------------------------------------------
//   %s = Obj::named("View", "HudSegment", %panel, 20, 40, 60);      // x, y, width of each button
//   HudSegment::add(%s, "Day");  HudSegment::add(%s, "Night");  HudSegment::add(%s, "Auto");
//   HudSegment::onChange(%s, "MyMod::view", arg);                   // MyMod::view(arg, number, label)
// The first button added is chosen until another is. The chosen one is filled in the "on" color. With
// the keys, left and right move the choice.
Class::create("HudSegment");

function HudSegment::init(%this, %panel, %x, %y, %w)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitSegment" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    HudKit::keyItem(%panel, %this, "HudSegment::step", "HudSegment::mark");
}

function HudSegment::add(%this, %label)
{
    %n = Obj::get(%this, "n");
    %w = Obj::get(%this, "w");
    %b = Obj::named(Obj::get(%this, "name") @ "S" @ %n, "HudBoxButton", Obj::get(%this, "panel"), Obj::get(%this, "x") + %n * (%w - 1), Obj::get(%this, "y"), %w, %label);
    HudBoxButton::onClick(%b, "HudSegment::clickAt", %this @ " " @ %n);
    Obj::set(%this, "b" @ %n, %b);
    Obj::set(%this, "l" @ %n, %label);
    Obj::set(%this, "n", %n + 1);
    if (%n == 0) {
        Obj::set(%this, "sel", 0);
    }
    HudSegment::draw(%this);
}

function HudSegment::get(%this)
{
    return Obj::get(%this, "sel");
}

function HudSegment::getLabel(%this)
{
    return Obj::get(%this, "l" @ Obj::get(%this, "sel"));
}

// choose by number or label (this does not call the onChange function)
function HudSegment::set(%this, %which)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        if (Obj::get(%this, "l" @ %i) == %which) {
            %which = %i;
        }
    }
    if (%which >= 0 && %which < %n) {
        Obj::set(%this, "sel", %which);
    }
    HudSegment::draw(%this);
}

function HudSegment::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudSegment::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "sel"), HudSegment::getLabel(%this));
    }
}

// a click on a button: %where is "<this> <number>"
function HudSegment::clickAt(%where, %label)
{
    %this = getWord(%where, 0);
    Obj::set(%this, "sel", getWord(%where, 1));
    HudSegment::draw(%this);
    HudKit::keyPick(%this);
    HudSegment::changed(%this);
}

function HudSegment::step(%this, %dir)
{
    %i = Obj::get(%this, "sel") + %dir;
    if (%i >= 0 && %i < Obj::get(%this, "n")) {
        Obj::set(%this, "sel", %i);
        HudSegment::draw(%this);
        HudSegment::changed(%this);
    }
}

function HudSegment::draw(%this)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        %on = 0;
        if (%i == Obj::get(%this, "sel")) {
            %on = 1;
        }
        HudBoxButton::setOn(Obj::get(%this, "b" @ %i), %on);
    }
}

function HudSegment::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
}

// ------------------------------------------------------------
// HudStepper: a number with a minus button and a plus button
// ------------------------------------------------------------
//   %s = Obj::named("Count", "HudStepper", %panel, 20, 40, 100);    // x, y, width
//   HudStepper::setRange(%s, 0, 10, 1);                              // smallest, largest, step
//   HudStepper::onChange(%s, "MyMod::count", arg);                   // MyMod::count(arg, value)
// Click - or + to change the value by one step; it stops at the ends of the range. With the keys, left
// and right do the same. HudStepper::set(%s, 5) and HudStepper::get(%s) read and write it.
Class::create("HudStepper");

function HudStepper::init(%this, %panel, %x, %y, %w)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitStepper" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "min", 0);
    Obj::set(%this, "max", 100);
    Obj::set(%this, "step", 1);
    Obj::set(%this, "value", 0);
    %m = Obj::named(%name @ "M", "HudBoxButton", %panel, %x, %y, 20, "-");
    %v = Obj::named(%name @ "V", "HudBoxButton", %panel, %x + 19, %y, %w - 38, "0");
    %p = Obj::named(%name @ "P", "HudBoxButton", %panel, %x + %w - 20, %y, 20, "+");
    HudBoxButton::setOn(%m, 1);
    HudBoxButton::setOn(%p, 1);
    HudBoxButton::onClick(%m, "HudStepper::clicked", %this @ " -1");
    HudBoxButton::onClick(%p, "HudStepper::clicked", %this @ " 1");
    Obj::set(%this, "vbox", %v);
    HudKit::keyItem(%panel, %this, "HudStepper::step", "HudStepper::mark");
}

function HudStepper::setRange(%this, %min, %max, %step)
{
    Obj::set(%this, "min", %min);
    Obj::set(%this, "max", %max);
    if (%step > 0) {
        Obj::set(%this, "step", %step);
    }
    HudStepper::set(%this, Obj::get(%this, "value"));
}

function HudStepper::get(%this)
{
    return Obj::get(%this, "value");
}

// keeps the value inside the range (this does not call the onChange function)
function HudStepper::set(%this, %value)
{
    if (%value < Obj::get(%this, "min")) { %value = Obj::get(%this, "min"); }
    if (%value > Obj::get(%this, "max")) { %value = Obj::get(%this, "max"); }
    Obj::set(%this, "value", %value);
    HudBoxButton::setLabel(Obj::get(%this, "vbox"), %value);
}

function HudStepper::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudStepper::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "value"));
    }
}

// a click on - or +: %where is "<this> <-1 or 1>"
function HudStepper::clicked(%where, %label)
{
    %this = getWord(%where, 0);
    HudKit::keyPick(%this);
    HudStepper::step(%this, getWord(%where, 1));
}

function HudStepper::step(%this, %dir)
{
    %old = Obj::get(%this, "value");
    HudStepper::set(%this, %old + %dir * Obj::get(%this, "step"));
    if (Obj::get(%this, "value") != %old) {
        HudStepper::changed(%this);
    }
}

function HudStepper::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
}
