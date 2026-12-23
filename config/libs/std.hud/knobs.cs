// knobs.cs  -  part of std.hud: HudPad (a two-way knob), HudDial (a round knob) and HudColor (a color picker).
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudPad: one knob that moves both ways and gives two numbers
// ------------------------------------------------------------
//   %p = Obj::named("Aim", "HudPad", %panel, 20, 40, 120, 120);       // x, y, width, height
//   HudPad::setRange(%p, "0 360", "0 100");                          // across, then up and down
//   HudPad::onChange(%p, "MyMod::aim", arg);                         // MyMod::aim(arg, x, y)
// Drag the knob, or click anywhere to jump there. The numbers show under the pad. Across goes
// from the left end to the right, up and down from the bottom to the top. With the keys, left and
// right move across and up and down move up and down (past the edge the panel picks the next item).
Class::create("HudPad");

function HudPad::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitPad" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    %nc = floor(%w / 12);                   // click cells, about 12 pixels each
    %nr = floor(%h / 12);
    Obj::set(%this, "name", %name);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    Obj::set(%this, "nc", %nc);
    Obj::set(%this, "nr", %nr);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        %edge = HudKit::edgeColor();
        HudKit::box(%pn, %name @ "A", %x, %y, %w, %h, "0.03 0.03 0.03", %edge);
        HudKit::box(%pn, %name @ "LH", %x + 1, %y, %w - 2, 1, "0.25 0.25 0.25", "");
        HudKit::box(%pn, %name @ "LV", %x, %y + 1, 1, %h - 2, "0.25 0.25 0.25", "");
        HudKit::box(%pn, %name @ "K", %x, %y, 9, 9, %edge, HudKit::knobColor());
        for (%j = 0; %j < %nr; %j++) {
            for (%i = 0; %i < %nc; %i++) {
                %b = newObject(%name @ "C" @ %i @ "_" @ %j, FearGui::FGUniversalButton, %x + floor(%i * %w / %nc), %y + floor(%j * %h / %nr), floor(%w / %nc) + 1, floor(%h / %nr) + 1);
                HudKit::addChild(%pn, %name @ "C" @ %i @ "_" @ %j);
                %b.active = "True";
                %b.consoleCommand = "HudPad::clickAt(" @ %this @ ", " @ %i @ ", " @ %j @ ");";
            }
        }
        newObject(%name @ "G", FearGui::HudCtrl, %x - 2, %y - 2, 13, 13);
        HudKit::addChild(%pn, %name @ "G");
    }
    Obj::set(%this, "text", Obj::named(%name @ "V", "HudLabel", %panel, %x, %y + %h + 2, %w, 16));
    if ($HudKit::PadIn[%this] != 1) {
        $HudKit::PadIn[%this] = 1;
        $HudKit::Pad[$HudKit::PadN + 0] = %this;
        $HudKit::PadN = $HudKit::PadN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    HudKit::keyItem(%panel, %this, "HudPad::step", "HudPad::mark", "HudPad::upDown");
    HudPad::setRange(%this, "0 100", "0 100");
}

// the two ranges, each "min max"; the knob moves to the middle. The keys move a tenth of each.
function HudPad::setRange(%this, %xr, %yr)
{
    Obj::set(%this, "xmin", getWord(%xr, 0));
    Obj::set(%this, "xmax", getWord(%xr, 1));
    Obj::set(%this, "ymin", getWord(%yr, 0));
    Obj::set(%this, "ymax", getWord(%yr, 1));
    Obj::set(%this, "xstep", (getWord(%xr, 1) - getWord(%xr, 0)) / 10);
    Obj::set(%this, "ystep", (getWord(%yr, 1) - getWord(%yr, 0)) / 10);
    Obj::set(%this, "whole", floor(getWord(%xr, 0)) == getWord(%xr, 0) && floor(getWord(%xr, 1)) == getWord(%xr, 1) && floor(getWord(%yr, 0)) == getWord(%yr, 0) && floor(getWord(%yr, 1)) == getWord(%yr, 1));
    HudPad::set(%this, (getWord(%xr, 0) + getWord(%xr, 1)) / 2, (getWord(%yr, 0) + getWord(%yr, 1)) / 2);
}

// set both numbers (kept in range). This does not call the onChange function.
function HudPad::set(%this, %vx, %vy)
{
    %xmin = Obj::get(%this, "xmin");
    %xmax = Obj::get(%this, "xmax");
    %ymin = Obj::get(%this, "ymin");
    %ymax = Obj::get(%this, "ymax");
    if (%vx < %xmin) { %vx = %xmin; }
    if (%vx > %xmax) { %vx = %xmax; }
    if (%vy < %ymin) { %vy = %ymin; }
    if (%vy > %ymax) { %vy = %ymax; }
    if (Obj::get(%this, "whole") == 1) {
        %vx = floor(%vx + 0.5);
        %vy = floor(%vy + 0.5);
    }
    Obj::set(%this, "vx", %vx);
    Obj::set(%this, "vy", %vy);
    HudPad::place(%this);
}

function HudPad::getX(%this)
{
    return Obj::get(%this, "vx");
}

function HudPad::getY(%this)
{
    return Obj::get(%this, "vy");
}

function HudPad::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudPad::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "vx"), Obj::get(%this, "vy"));
    }
}

// the knob, the two lines through it and the handle where the numbers say
function HudPad::place(%this)
{
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %fx = 0;
    %fy = 0;
    if (Obj::get(%this, "xmax") != Obj::get(%this, "xmin")) {
        %fx = (Obj::get(%this, "vx") - Obj::get(%this, "xmin")) / (Obj::get(%this, "xmax") - Obj::get(%this, "xmin"));
    }
    if (Obj::get(%this, "ymax") != Obj::get(%this, "ymin")) {
        %fy = (Obj::get(%this, "vy") - Obj::get(%this, "ymin")) / (Obj::get(%this, "ymax") - Obj::get(%this, "ymin"));
    }
    %px = floor(%fx * (Obj::get(%this, "w") - 9));
    %py = floor((1 - %fy) * (Obj::get(%this, "h") - 9));
    Control::getId(%name @ "K").position = (%x + %px) @ " " @ (%y + %py);
    Control::getId(%name @ "LH").position = (%x + 1) @ " " @ (%y + %py + 4);
    Control::getId(%name @ "LV").position = (%x + %px + 4) @ " " @ (%y + 1);
    if (Obj::get(%this, "drag") != 1) {
        Obj::set(%this, "grab", (%x + %px - 2) @ " " @ (%y + %py - 2));
        Control::getId(%name @ "G").position = (%x + %px - 2) @ " " @ (%y + %py - 2);
    }
    HudPad::draw(%this);
}

function HudPad::draw(%this)
{
    %color = "<f1>";
    if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    HudLabel::setText(Obj::get(%this, "text"), %color @ Obj::get(%this, "vx") @ ", " @ Obj::get(%this, "vy"));
}

function HudPad::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudPad::draw(%this);
}

// the handle was dragged to %pos: keep it inside the pad and set the numbers from it
function HudPad::dragged(%this, %pos)
{
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %h = Obj::get(%this, "h");
    %ox = Obj::get(%this, "vx");
    %oy = Obj::get(%this, "vy");
    %gx = getWord(%pos, 0);
    %gy = getWord(%pos, 1);
    if (%gx < %x - 2) { %gx = %x - 2; }
    if (%gx > %x + %w - 11) { %gx = %x + %w - 11; }
    if (%gy < %y - 2) { %gy = %y - 2; }
    if (%gy > %y + %h - 11) { %gy = %y + %h - 11; }
    if (%gx != getWord(%pos, 0) || %gy != getWord(%pos, 1)) {
        Control::getId(Obj::get(%this, "name") @ "G").position = %gx @ " " @ %gy;
    }
    Obj::set(%this, "grab", %gx @ " " @ %gy);
    %fx = (%gx + 2 - %x) / (%w - 9);
    %fy = 1 - (%gy + 2 - %y) / (%h - 9);
    Obj::set(%this, "drag", 1);
    HudPad::set(%this, Obj::get(%this, "xmin") + %fx * (Obj::get(%this, "xmax") - Obj::get(%this, "xmin")), Obj::get(%this, "ymin") + %fy * (Obj::get(%this, "ymax") - Obj::get(%this, "ymin")));
    Obj::set(%this, "drag", 0);
    HudKit::keyPick(%this);
    if (Obj::get(%this, "vx") != %ox || Obj::get(%this, "vy") != %oy) {
        HudPad::changed(%this);
    }
}

// a click on cell %i, %j: the numbers at the middle of that cell (the edge cells reach the ends)
function HudPad::clickAt(%this, %i, %j)
{
    %nc = Obj::get(%this, "nc");
    %nr = Obj::get(%this, "nr");
    %fx = (%i + 0.5) / %nc;
    %fy = 1 - (%j + 0.5) / %nr;
    if (%i == 0) { %fx = 0; }
    if (%i == %nc - 1) { %fx = 1; }
    if (%j == 0) { %fy = 1; }
    if (%j == %nr - 1) { %fy = 0; }
    HudPad::set(%this, Obj::get(%this, "xmin") + %fx * (Obj::get(%this, "xmax") - Obj::get(%this, "xmin")), Obj::get(%this, "ymin") + %fy * (Obj::get(%this, "ymax") - Obj::get(%this, "ymin")));
    HudKit::keyPick(%this);
    HudPad::changed(%this);
}

// left and right keys
function HudPad::step(%this, %dir)
{
    HudPad::set(%this, Obj::get(%this, "vx") + %dir * Obj::get(%this, "xstep"), Obj::get(%this, "vy"));
    HudPad::changed(%this);
}

// up and down keys: 0 at the top or bottom, so the panel picks the next item
function HudPad::upDown(%this, %dir)
{
    %vy = Obj::get(%this, "vy");
    if (%dir == 1 && %vy <= Obj::get(%this, "ymin")) {
        return 0;
    }
    if (%dir == -1 && %vy >= Obj::get(%this, "ymax")) {
        return 0;
    }
    HudPad::set(%this, Obj::get(%this, "vx"), %vy - %dir * Obj::get(%this, "ystep"));
    HudPad::changed(%this);
    return 1;
}

// ------------------------------------------------------------
// HudDial: a small round knob; drag up or right to turn it up
// ------------------------------------------------------------
//   %d = Obj::named("Vol", "HudDial", %panel, 20, 40, "0 100");      // x, y, "min max"
//   HudDial::setLabel(%d, "Volume");                                // a name under it
//   HudDial::onChange(%d, "MyMod::volume", arg);                    // MyMod::volume(arg, value)
// It is 44 pixels square: a ring of 11 dots lights up as it turns, with the number in the middle.
// Press on it and move the mouse up to turn it up, down to turn it down (100 pixels go from one end
// to the other). With the keys, left and right turn it by a tenth.
// The drag is an empty HudCtrl, as in HudSlider, but 100 pixels taller than the dial and inside an
// empty strip 100 pixels taller again, so the game keeps it in the strip and it always covers the
// dial; where it is in the strip is the value. The script never moves it while it may be held: a
// handle moved by the script while the button was down did not let go when the button came up away
// from it (checked in game). The strip reaches 100 pixels above and below the dial: a press there
// turns the dial too, unless another control made after the dial is on that spot.
Class::create("HudDial");

$HudDial::Dots = "9 31 5 25 4 17 7 11 13 6 20 4 27 6 33 11 36 17 35 25 31 31";

function HudDial::init(%this, %panel, %x, %y, %range)
{
    %min = 0;
    %max = 100;
    if (String::len(%range) > 0) {
        %min = getWord(%range, 0);
        %max = getWord(%range, 1);
    }
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitDial" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    Obj::set(%this, "name", %name);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "min", %min);
    Obj::set(%this, "max", %max);
    Obj::set(%this, "step", (%max - %min) / 10);
    Obj::set(%this, "whole", floor(%min) == %min && floor(%max) == %max);
    Obj::set(%this, "lit", -1);
    %ok = HudKit::check();
    if (%ok && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        HudKit::box(%pn, %name @ "B", %x, %y, 44, 44, "0.03 0.03 0.03", HudKit::edgeColor());
        for (%i = 0; %i < 11; %i++) {
            HudKit::box(%pn, %name @ "D" @ %i, %x + getWord($HudDial::Dots, %i * 2), %y + getWord($HudDial::Dots, %i * 2 + 1), 4, 4, "0.2 0.2 0.2", "");
        }
    }
    Obj::set(%this, "text", Obj::named(%name @ "V", "HudLabel", %panel, %x + 4, %y + 14, 40, 16));
    Obj::set(%this, "cap", Obj::named(%name @ "N", "HudLabel", %panel, %x - 20, %y + 46, 84, 16));
    if (%ok && $HudKit::LabelMade[%name @ "G"] != 1) {
        $HudKit::LabelMade[%name @ "G"] = 1;
        // the strip (it moves and hides with the panel), and the tall handle inside it
        newObject(%name @ "Z", SimGui::Control, %x, %y - 100, 44, 244);
        HudKit::addChild(%pn, %name @ "Z");
        newObject(%name @ "G", FearGui::HudCtrl, 0, 100, 44, 144);
        addToSet(Control::getId(%name @ "Z"), %name @ "G");
    }
    if ($HudKit::DialIn[%this] != 1) {
        $HudKit::DialIn[%this] = 1;
        $HudKit::Dial[$HudKit::DialN + 0] = %this;
        $HudKit::DialN = $HudKit::DialN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    HudKit::keyItem(%panel, %this, "HudDial::step", "HudDial::mark");
    HudDial::set(%this, %min);
}

// set the value (kept between min and max). This does not call the onChange function.
function HudDial::set(%this, %v)
{
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    if (%v < %min) { %v = %min; }
    if (%v > %max) { %v = %max; }
    %f = 0;
    if (%max != %min) {
        %f = (%v - %min) / (%max - %min);
    }
    if (Obj::get(%this, "whole") == 1) { %v = floor(%v + 0.5); }
    Obj::set(%this, "v", %v);
    if (Obj::get(%this, "drag") != 1) {     // while dragged, the mouse places the handle
        %gy = floor(100 - %f * 100 + 0.5);
        Obj::set(%this, "grab", "0 " @ %gy);
        Control::getId(Obj::get(%this, "name") @ "G").position = "0 " @ %gy;
    }
    HudDial::draw(%this);
}

function HudDial::get(%this)
{
    return Obj::get(%this, "v");
}

function HudDial::setStep(%this, %step)
{
    Obj::set(%this, "step", %step);
}

function HudDial::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudDial::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "v"));
    }
}

// a name under the dial, centered
function HudDial::setLabel(%this, %label)
{
    %l = Obj::get(%this, "cap");
    Control::getId(Obj::get(%l, "name")).position = (Obj::get(%this, "x") + floor((44 - Text::width(%label)) / 2)) @ " " @ (Obj::get(%this, "y") + 46);
    HudLabel::setText(%l, HudText::color(1) @ HudText::escape(%label));
}

// the lit dots and the number in the middle
function HudDial::draw(%this)
{
    %name = Obj::get(%this, "name");
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    %f = 0;
    if (%max != %min) {
        %f = (Obj::get(%this, "v") - %min) / (%max - %min);
    }
    %lit = floor(%f * 10 + 0.5);
    if (%lit != Obj::get(%this, "lit")) {
        Obj::set(%this, "lit", %lit);
        %on = HudKit::tint(%name, "frame");
        for (%i = 0; %i < 11; %i++) {
            %d = Control::getId(%name @ "D" @ %i);
            if (%i <= %lit) {
                %d.fillColor = %on;
            }
            else {
                %d.fillColor = "0.2 0.2 0.2";
            }
        }
    }
    %v = Obj::get(%this, "v");
    %color = "<f1>";
    if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    %l = Obj::get(%this, "text");
    Control::getId(Obj::get(%l, "name")).position = (Obj::get(%this, "x") + floor((44 - Text::width(%v)) / 2)) @ " " @ (Obj::get(%this, "y") + 14);
    HudLabel::setText(%l, %color @ %v);
}

function HudDial::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudDial::draw(%this);
}

function HudDial::step(%this, %dir)
{
    HudDial::set(%this, Obj::get(%this, "v") + %dir * Obj::get(%this, "step"));
    HudDial::changed(%this);
}

// each tick: a handle that moved sets the value from its height in the strip (top is the most).
// The game keeps it in the strip, so the script does not move it back.
function HudDial::poll(%this)
{
    %pos = Control::getPosition(Obj::get(%this, "name") @ "G");
    if (String::len(%pos) == 0 || %pos == Obj::get(%this, "grab")) {
        return;
    }
    Obj::set(%this, "grab", %pos);
    %old = Obj::get(%this, "v");
    %min = Obj::get(%this, "min");
    Obj::set(%this, "drag", 1);
    HudDial::set(%this, %min + (100 - getWord(%pos, 1)) / 100 * (Obj::get(%this, "max") - %min));
    Obj::set(%this, "drag", 0);
    HudKit::keyPick(%this);
    if (Obj::get(%this, "v") != %old) {
        HudDial::changed(%this);
    }
}

// ------------------------------------------------------------
// HudColor: pick a color from a plane of shades and a strip of hues
// ------------------------------------------------------------
//   %c = Obj::named("Tint", "HudColor", %panel, 20, 40);               // x, y
//   HudColor::set(%c, "#f08020");                                      // hex or "r g b" (0 to 1)
//   HudColor::onChange(%c, "MyMod::tint", arg);                        // MyMod::tint(arg, "r g b", "f08020")
//   HudColor::get(%c);  HudColor::hex(%c);
// The plane (120 x 96, in 10 x 8 cells) goes from white at the left to the full color at the right
// and from the color at the top to black at the bottom; the strip under it (120 wide, 24 cells)
// picks the hue. A swatch and the hex color are at the right. Drag a knob, or click a cell. With
// the keys, left and right change the hue and up and down the brightness.
// The cells are painted boxes with a button over each one, and the knobs are empty HudCtrls as in
// HudPad and HudSlider: HudSlider::tick reads where they went. About 210 controls in all.
Class::create("HudColor");

function HudColor::init(%this, %panel, %x, %y)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitColor" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    Obj::set(%this, "name", %name);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "h", 30);
    Obj::set(%this, "s", 1);
    Obj::set(%this, "v", 1);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        %edge = HudKit::edgeColor();
        HudKit::box(%pn, %name @ "Fr", %x - 1, %y - 1, 122, 98, "0 0 0", %edge);
        for (%j = 0; %j < 8; %j++) {
            for (%i = 0; %i < 10; %i++) {
                HudKit::box(%pn, %name @ "P" @ %i @ "_" @ %j, %x + %i * 12, %y + %j * 12, 12, 12, "0 0 0", "");
            }
        }
        for (%k = 0; %k < 24; %k++) {
            HudKit::box(%pn, %name @ "U" @ %k, %x + %k * 5, %y + 102, 5, 12, HudColor::rgb(%k * 15 + 7, 1, 1), "");
        }
        HudKit::box(%pn, %name @ "S", %x + 130, %y, 40, 40, "0 0 0", %edge);
        for (%j = 0; %j < 8; %j++) {
            for (%i = 0; %i < 10; %i++) {
                %b = newObject(%name @ "Q" @ %i @ "_" @ %j, FearGui::FGUniversalButton, %x + %i * 12, %y + %j * 12, 12, 12);
                HudKit::addChild(%pn, %name @ "Q" @ %i @ "_" @ %j);
                %b.active = "True";
                %b.consoleCommand = "HudColor::clickAt(" @ %this @ ", " @ %i @ ", " @ %j @ ");";
            }
        }
        for (%k = 0; %k < 24; %k++) {
            %b = newObject(%name @ "W" @ %k, FearGui::FGUniversalButton, %x + %k * 5, %y + 102, 5, 12);
            HudKit::addChild(%pn, %name @ "W" @ %k);
            %b.active = "True";
            %b.consoleCommand = "HudColor::hueAt(" @ %this @ ", " @ %k @ ");";
        }
        HudKit::box(%pn, %name @ "K", %x, %y, 9, 9, "0 0 0", "1 1 1");
        HudKit::box(%pn, %name @ "M", %x, %y + 100, 4, 16, "0 0 0", "1 1 1");
        newObject(%name @ "G", FearGui::HudCtrl, %x - 2, %y - 2, 13, 13);
        HudKit::addChild(%pn, %name @ "G");
        newObject(%name @ "H", FearGui::HudCtrl, %x - 2, %y + 100, 8, 16);
        HudKit::addChild(%pn, %name @ "H");
    }
    Obj::set(%this, "text", Obj::named(%name @ "V", "HudLabel", %panel, %x + 130, %y + 44, 70, 16));
    if ($HudKit::ColorIn[%this] != 1) {
        $HudKit::ColorIn[%this] = 1;
        $HudKit::Color[$HudKit::ColorN + 0] = %this;
        $HudKit::ColorN = $HudKit::ColorN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    HudKit::keyItem(%panel, %this, "HudColor::step", "HudColor::mark", "HudColor::upDown");
    Obj::set(%this, "paintedH", -1);
    HudColor::refresh(%this);
}

// hue 0 to 360, saturation and value 0 to 1: the color as "r g b"
function HudColor::rgb(%h, %s, %v)
{
    %h = %h / 60;
    %i = floor(%h);
    %f = %h - %i;
    if (%i > 5) { %i = 0; }
    %p = %v * (1 - %s);
    %q = %v * (1 - %s * %f);
    %t = %v * (1 - %s * (1 - %f));
    if (%i == 0) { return %v @ " " @ %t @ " " @ %p; }
    if (%i == 1) { return %q @ " " @ %v @ " " @ %p; }
    if (%i == 2) { return %p @ " " @ %v @ " " @ %t; }
    if (%i == 3) { return %p @ " " @ %q @ " " @ %v; }
    if (%i == 4) { return %t @ " " @ %p @ " " @ %v; }
    return %v @ " " @ %p @ " " @ %q;
}

// the color as "r g b" and as hex
function HudColor::get(%this)
{
    return HudColor::rgb(Obj::get(%this, "h"), Obj::get(%this, "s"), Obj::get(%this, "v"));
}

function HudColor::hex(%this)
{
    return HudKit::hex(HudColor::get(%this));
}

// pick a color: hex ("#f08020") or "r g b". This does not call the onChange function.
function HudColor::set(%this, %in)
{
    %rgb = HudKit::color(%in);
    %r = getWord(%rgb, 0);
    %g = getWord(%rgb, 1);
    %b = getWord(%rgb, 2);
    %mx = %r;
    if (%g > %mx) { %mx = %g; }
    if (%b > %mx) { %mx = %b; }
    %mn = %r;
    if (%g < %mn) { %mn = %g; }
    if (%b < %mn) { %mn = %b; }
    %d = %mx - %mn;
    %h = 0;
    if (%d > 0) {
        if (%mx == %r) { %h = 60 * ((%g - %b) / %d); }
        else if (%mx == %g) { %h = 60 * ((%b - %r) / %d + 2); }
        else { %h = 60 * ((%r - %g) / %d + 4); }
        if (%h < 0) { %h = %h + 360; }
    }
    %s = 0;
    if (%mx > 0) { %s = %d / %mx; }
    if (%d == 0) { %h = Obj::get(%this, "h"); }       // a grey keeps the hue it had
    Obj::set(%this, "h", %h);
    Obj::set(%this, "s", %s);
    Obj::set(%this, "v", %mx);
    HudColor::refresh(%this);
}

function HudColor::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudColor::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), HudColor::get(%this), HudColor::hex(%this));
    }
}

// everything for the hue, saturation and value now: the plane (when the hue changed), the knobs,
// the swatch and the hex text
function HudColor::refresh(%this)
{
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %h = Obj::get(%this, "h");
    if (%h != Obj::get(%this, "paintedH")) {
        Obj::set(%this, "paintedH", %h);
        for (%j = 0; %j < 8; %j++) {
            for (%i = 0; %i < 10; %i++) {
                Control::getId(%name @ "P" @ %i @ "_" @ %j).fillColor = HudColor::rgb(%h, %i / 9, 1 - %j / 7);
            }
        }
    }
    %px = floor(Obj::get(%this, "s") * 111);
    %py = floor((1 - Obj::get(%this, "v")) * 87);
    %hx = floor(%h / 360 * 116);
    Control::getId(%name @ "K").position = (%x + %px) @ " " @ (%y + %py);
    Control::getId(%name @ "M").position = (%x + %hx) @ " " @ (%y + 100);
    Control::getId(%name @ "S").fillColor = HudColor::get(%this);
    if (Obj::get(%this, "drag") != 1) {         // while dragged, the mouse places the handles
        Obj::set(%this, "grab", (%x + %px - 2) @ " " @ (%y + %py - 2));
        Control::getId(%name @ "G").position = (%x + %px - 2) @ " " @ (%y + %py - 2);
        Obj::set(%this, "hgrab", (%x + %hx - 2) @ " " @ (%y + 100));
        Control::getId(%name @ "H").position = (%x + %hx - 2) @ " " @ (%y + 100);
    }
    HudColor::draw(%this);
}

function HudColor::draw(%this)
{
    %color = "<f1>";
    if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    HudLabel::setText(Obj::get(%this, "text"), %color @ "#" @ HudColor::hex(%this));
}

function HudColor::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudColor::draw(%this);
}

// about 30 times a second (HudSlider::tick): a knob that was dragged sets the color
function HudColor::poll(%this)
{
    %name = Obj::get(%this, "name");
    %pos = Control::getPosition(%name @ "G");
    if (String::len(%pos) > 0 && %pos != Obj::get(%this, "grab")) {
        HudColor::dragged(%this, %pos);
    }
    %pos = Control::getPosition(%name @ "H");
    if (String::len(%pos) > 0 && %pos != Obj::get(%this, "hgrab")) {
        HudColor::hueDragged(%this, %pos);
    }
}

// the plane's knob is at %pos: saturation from across, value from up and down
function HudColor::dragged(%this, %pos)
{
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %old = HudColor::get(%this);
    %gx = getWord(%pos, 0);
    %gy = getWord(%pos, 1);
    if (%gx < %x - 2) { %gx = %x - 2; }
    if (%gx > %x + 109) { %gx = %x + 109; }
    if (%gy < %y - 2) { %gy = %y - 2; }
    if (%gy > %y + 85) { %gy = %y + 85; }
    if (%gx != getWord(%pos, 0) || %gy != getWord(%pos, 1)) {
        Control::getId(Obj::get(%this, "name") @ "G").position = %gx @ " " @ %gy;
    }
    Obj::set(%this, "grab", %gx @ " " @ %gy);
    Obj::set(%this, "s", (%gx + 2 - %x) / 111);
    Obj::set(%this, "v", 1 - (%gy + 2 - %y) / 87);
    Obj::set(%this, "drag", 1);
    HudColor::refresh(%this);
    Obj::set(%this, "drag", 0);
    HudKit::keyPick(%this);
    if (HudColor::get(%this) != %old) {
        HudColor::changed(%this);
    }
}

// the strip's knob is at %pos: the hue from across
function HudColor::hueDragged(%this, %pos)
{
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %old = HudColor::get(%this);
    %gx = getWord(%pos, 0);
    if (%gx < %x - 2) { %gx = %x - 2; }
    if (%gx > %x + 114) { %gx = %x + 114; }
    if (%gx != getWord(%pos, 0) || getWord(%pos, 1) != %y + 100) {
        Control::getId(Obj::get(%this, "name") @ "H").position = %gx @ " " @ (%y + 100);
    }
    Obj::set(%this, "hgrab", %gx @ " " @ (%y + 100));
    Obj::set(%this, "h", (%gx + 2 - %x) / 116 * 360);
    Obj::set(%this, "drag", 1);
    HudColor::refresh(%this);
    Obj::set(%this, "drag", 0);
    HudKit::keyPick(%this);
    if (HudColor::get(%this) != %old) {
        HudColor::changed(%this);
    }
}

// a click on plane cell %i, %j (the edge cells reach the ends)
function HudColor::clickAt(%this, %i, %j)
{
    Obj::set(%this, "s", %i / 9);
    Obj::set(%this, "v", 1 - %j / 7);
    HudColor::refresh(%this);
    HudKit::keyPick(%this);
    HudColor::changed(%this);
}

// a click on hue cell %k
function HudColor::hueAt(%this, %k)
{
    Obj::set(%this, "h", %k * 15 + 7);
    HudColor::refresh(%this);
    HudKit::keyPick(%this);
    HudColor::changed(%this);
}

// left and right: the hue, 10 degrees
function HudColor::step(%this, %dir)
{
    %h = Obj::get(%this, "h") + %dir * 10;
    if (%h < 0) { %h = %h + 360; }
    if (%h > 360) { %h = %h - 360; }
    Obj::set(%this, "h", %h);
    HudColor::refresh(%this);
    HudColor::changed(%this);
}

// up and down: the brightness, a tenth; 0 at the top or bottom so the panel picks the next item
function HudColor::upDown(%this, %dir)
{
    %v = Obj::get(%this, "v");
    if (%dir == 1 && %v <= 0) {
        return 0;
    }
    if (%dir == -1 && %v >= 1) {
        return 0;
    }
    %v = %v - %dir * 0.1;
    if (%v < 0) { %v = 0; }
    if (%v > 1) { %v = 1; }
    Obj::set(%this, "v", %v);
    HudColor::refresh(%this);
    HudColor::changed(%this);
    return 1;
}
