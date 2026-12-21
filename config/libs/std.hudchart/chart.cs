// chart.cs  -  HudChart: a line chart with a left axis, grid lines and a legend.
//
//   import("std.hudchart");
//   %c = Obj::named("Fps", "HudChart", %panel, 20, 40, 260, 140);        // x, y, width, height
//   HudChart::addSeries(%c, "Ping", "#e08030");                           // name, color (hex or "r g b")
//   HudChart::addSeries(%c, "Fps");                                       // no color: the next one in the set
//   HudChart::add(%c, "Ping", 42);                                        // one number to one line (name or number)
//   HudChart::push(%c, "42 61");                                          // one number for every line, in the order added
//   HudChart::setRange(%c, "0 100");                                      // bottom and top; "" fits the data
//   HudChart::setXAxis(%c, "60 s ago", "now");                            // the two captions under the plot
//   HudChart::clear(%c);
//
// Each number moves the lines one step left; the newest is at the right. The left axis shows the bottom,
// the middle and the top of the range, with grid lines between. Without a range the bottom is 0 and the
// top is the biggest number showing, rounded up to 1, 2 or 5 times a power of ten. The legend sits under
// the chart: click a name to hide or show its line. Make every line before the first number.
// The lines are drawn as steps (a flat piece per number with a riser to the next one), 4 pixels
// apart; HudChart::setStep(%c, 3) changes that before the first line is added.

Class::create("HudChart");

function HudChart::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitChart" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    Obj::set(%this, "step", 4);
    Obj::set(%this, "ns", 0);
    Obj::set(%this, "lx", %x + 34);                 // where the next legend entry goes
    %px = %x + 34;
    %py = %y + 4;
    %pw = %w - 38;
    %ph = %h - 36;
    Obj::set(%this, "px", %px);
    Obj::set(%this, "py", %py);
    Obj::set(%this, "pw", %pw);
    Obj::set(%this, "ph", %ph);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        HudKit::box(%pn, %name @ "P", %px, %py, %pw, %ph, "0.03 0.03 0.03", HudKit::edgeColor());
        for (%i = 1; %i <= 3; %i++) {
            HudKit::box(%pn, %name @ "G" @ %i, %px + 1, %py + floor(%ph * %i / 4), %pw - 2, 1, "0.14 0.14 0.14", "");
        }
    }
    // the axis numbers: top, middle and bottom
    for (%i = 0; %i <= 2; %i++) {
        Obj::set(%this, "y" @ %i, Obj::named(%name @ "Y" @ %i, "HudLabel", %panel, %x + 1, %py + floor(%ph * %i / 2) - 8, 33, 16));
    }
    Obj::set(%this, "xl", Obj::named(%name @ "XL", "HudLabel", %panel, %px, %py + %ph + 1, floor(%pw / 2), 16));
    Obj::set(%this, "xr", Obj::named(%name @ "XR", "HudLabel", %panel, %px + floor(%pw / 2), %py + %ph + 1, floor(%pw / 2), 16));
    HudChart::axis(%this);
}

// the distance between numbers, in pixels. Call it before the first line is added.
function HudChart::setStep(%this, %px)
{
    if (Obj::get(%this, "ns") == 0 && %px >= 2) {
        Obj::set(%this, "step", %px);
    }
}

// "0 100" for the bottom and top, or "" to fit the data
function HudChart::setRange(%this, %range)
{
    Obj::set(%this, "range", %range);
    HudChart::draw(%this);
}

// the two captions under the plot, at its left and right ends
function HudChart::setXAxis(%this, %left, %right)
{
    HudLabel::setText(Obj::get(%this, "xl"), "<f1>" @ HudText::escape(%left));
    %rw = Text::width(%right);
    HudLabel::setSize(Obj::get(%this, "xr"), floor(Obj::get(%this, "pw") / 2), 16);
    Obj::set(%this, "xrText", %right);
    %lx = Obj::get(%this, "px") + Obj::get(%this, "pw") - %rw - 4;
    Control::getId(Obj::get(Obj::get(%this, "xr"), "name")).position = %lx @ " " @ (Obj::get(%this, "py") + Obj::get(%this, "ph") + 1);
    HudLabel::setText(Obj::get(%this, "xr"), "<f1>" @ HudText::escape(%right));
}

// a line. Returns its number (0 for the first).
function HudChart::addSeries(%this, %title, %color)
{
    %s = Obj::get(%this, "ns");
    if (%s >= 6) {
        return -1;
    }
    Obj::set(%this, "ns", %s + 1);
    %color = HudKit::color(%color);
    if (String::len(%color) == 0) {
        %color = HudChart::defaultColor(%s);
    }
    %name = Obj::get(%this, "name");
    %pn = Obj::get(Obj::get(%this, "panel"), "name");
    %step = Obj::get(%this, "step");
    %pts = floor((Obj::get(%this, "pw") - 4) / %step);
    Obj::set(%this, "pts", %pts);
    Obj::set(%this, "t" @ %s, %title);
    Obj::set(%this, "c" @ %s, %color);
    Obj::set(%this, "cnt" @ %s, 0);
    Obj::set(%this, "on" @ %s, 1);
    if (HudKit::check() && $HudKit::LabelMade[%name @ "S" @ %s] != 1) {
        $HudKit::LabelMade[%name @ "S" @ %s] = 1;
        for (%i = 0; %i < %pts; %i++) {
            HudKit::box(%pn, %name @ "H" @ %s @ "_" @ %i, Obj::get(%this, "px"), Obj::get(%this, "py"), 0, 0, %color, "");
            HudKit::box(%pn, %name @ "R" @ %s @ "_" @ %i, Obj::get(%this, "px"), Obj::get(%this, "py"), 0, 0, %color, "");
        }
        // the legend entry: a swatch, the name, and a button over both to hide the line
        %lx = Obj::get(%this, "lx");
        %ly = Obj::get(%this, "y") + Obj::get(%this, "h") - 16;
        %tw = Text::width(%title) + 6;
        HudKit::box(%pn, %name @ "W" @ %s, %lx, %ly + 4, 8, 8, %color, "");
        Obj::set(%this, "lab" @ %s, Obj::named(%name @ "T" @ %s, "HudLabel", Obj::get(%this, "panel"), %lx + 12, %ly, %tw, 16));
        HudLabel::setText(Obj::get(%this, "lab" @ %s), "<f1>" @ HudText::escape(%title));
        %b = newObject(%name @ "K" @ %s, FearGui::FGUniversalButton, %lx, %ly, 12 + %tw, 16);
        HudKit::addChild(%pn, %name @ "K" @ %s);
        %b.active = "True";
        %b.consoleCommand = "HudChart::flip(" @ %this @ ", " @ %s @ ");";
        Obj::set(%this, "lx", %lx + 20 + %tw);
    }
    return %s;
}

function HudChart::defaultColor(%s)
{
    if (%s == 0) { return HudKit::edgeColor(); }
    if (%s == 1) { return "0.2 0.7 1"; }
    if (%s == 2) { return "0.95 0.8 0.2"; }
    if (%s == 3) { return "0.9 0.3 0.6"; }
    if (%s == 4) { return "0.5 0.85 0.4"; }
    return "0.7 0.5 1";
}

// a click on a legend entry: hide or show that line
function HudChart::flip(%this, %s)
{
    Obj::set(%this, "on" @ %s, 1 - Obj::get(%this, "on" @ %s));
    %c = Control::getId(Obj::get(%this, "name") @ "W" @ %s);
    if (Obj::get(%this, "on" @ %s) == 1) {
        %c.fillColor = Obj::get(%this, "c" @ %s);
        HudLabel::setText(Obj::get(%this, "lab" @ %s), "<f1>" @ HudText::escape(Obj::get(%this, "t" @ %s)));
    }
    else {
        %c.fillColor = "0.2 0.2 0.2";
        HudLabel::setText(Obj::get(%this, "lab" @ %s), "<f0>" @ HudText::escape(Obj::get(%this, "t" @ %s)));
    }
    HudChart::draw(%this);
}

// the line's number from a name or a number
function HudChart::seriesOf(%this, %which)
{
    for (%s = 0; %s < Obj::get(%this, "ns"); %s++) {
        if (Obj::get(%this, "t" @ %s) == %which) {
            return %s;
        }
    }
    if (%which >= 0 && %which < Obj::get(%this, "ns")) {
        return %which + 0;
    }
    return -1;
}

// one number for one line: it goes on the right and the line moves left
function HudChart::add(%this, %which, %v)
{
    %s = HudChart::seriesOf(%this, %which);
    if (%s < 0) {
        return;
    }
    HudChart::put(%this, %s, %v);
    HudChart::draw(%this);
}

// one number for every line, in the order the lines were added: "42 61 30"
function HudChart::push(%this, %values)
{
    for (%s = 0; %s < Obj::get(%this, "ns"); %s++) {
        HudChart::put(%this, %s, getWord(%values, %s));
    }
    HudChart::draw(%this);
}

function HudChart::put(%this, %s, %v)
{
    %cnt = Obj::get(%this, "cnt" @ %s);
    %pts = Obj::get(%this, "pts");
    %k = %this @ "_" @ %s @ "_";
    if (%cnt >= %pts) {
        for (%i = 1; %i < %pts; %i++) {
            $HudChart::V[%k @ (%i - 1)] = $HudChart::V[%k @ %i];
        }
        %cnt = %pts - 1;
    }
    $HudChart::V[%k @ %cnt] = %v;
    Obj::set(%this, "cnt" @ %s, %cnt + 1);
}

// forget every number (the lines stay)
function HudChart::clear(%this)
{
    for (%s = 0; %s < Obj::get(%this, "ns"); %s++) {
        Obj::set(%this, "cnt" @ %s, 0);
    }
    HudChart::draw(%this);
}

// 1, 2 or 5 times a power of ten that is at least %v
function HudChart::niceTop(%v)
{
    if (%v <= 0) {
        return 1;
    }
    %e = 1;
    while (%e * 10 <= %v) {
        %e = %e * 10;
    }
    while (%e > %v) {
        %e = %e / 10;
    }
    if (%e >= %v) { return %e; }
    if (%e * 2 >= %v) { return %e * 2; }
    if (%e * 5 >= %v) { return %e * 5; }
    return %e * 10;
}

function HudChart::fmt(%v)
{
    if (%v >= 100 || %v <= -100) {
        return floor(%v + 0.5);
    }
    return floor(%v * 10 + 0.5) / 10;
}

// the axis numbers for the current range
function HudChart::axis(%this)
{
    %min = Obj::get(%this, "lo");
    %max = Obj::get(%this, "hi");
    if (String::len(%max) == 0) {
        %min = 0;
        %max = 1;
    }
    HudLabel::setText(Obj::get(%this, "y0"), "<f1>" @ HudChart::fmt(%max));
    HudLabel::setText(Obj::get(%this, "y1"), "<f1>" @ HudChart::fmt((%min + %max) / 2));
    HudLabel::setText(Obj::get(%this, "y2"), "<f1>" @ HudChart::fmt(%min));
}

function HudChart::draw(%this)
{
    %name = Obj::get(%this, "name");
    %pts = Obj::get(%this, "pts");
    %step = Obj::get(%this, "step");
    %px = Obj::get(%this, "px");
    %py = Obj::get(%this, "py");
    %ph = Obj::get(%this, "ph");
    %range = Obj::get(%this, "range");
    %min = 0;
    %max = 0;
    if (String::len(%range) > 0) {
        %min = getWord(%range, 0);
        %max = getWord(%range, 1);
    }
    else {
        for (%s = 0; %s < Obj::get(%this, "ns"); %s++) {
            if (Obj::get(%this, "on" @ %s) == 1) {
                for (%i = 0; %i < Obj::get(%this, "cnt" @ %s); %i++) {
                    %v = $HudChart::V[%this @ "_" @ %s @ "_" @ %i];
                    if (%v > %max) { %max = %v; }
                }
            }
        }
        %max = HudChart::niceTop(%max);
    }
    if (%max <= %min) {
        %max = %min + 1;
    }
    Obj::set(%this, "lo", %min);
    Obj::set(%this, "hi", %max);
    HudChart::axis(%this);
    %room = %ph - 4;
    for (%s = 0; %s < Obj::get(%this, "ns"); %s++) {
        %cnt = Obj::get(%this, "cnt" @ %s);
        %on = Obj::get(%this, "on" @ %s);
        %k = %this @ "_" @ %s @ "_";
        for (%i = 0; %i < %pts; %i++) {
            %slot = %i - (%pts - %cnt);              // the newest number is at the right
            %h = Control::getId(%name @ "H" @ %s @ "_" @ %i);
            %r = Control::getId(%name @ "R" @ %s @ "_" @ %i);
            if (%slot < 0 || %on != 1) {
                %h.extent = "0 0";
                %r.extent = "0 0";
            }
            else {
                %yy = HudChart::yOf(%py, %ph, %room, %min, %max, $HudChart::V[%k @ %slot]);
                %x0 = %px + 2 + %i * %step;
                %h.position = %x0 @ " " @ %yy;
                %h.extent = %step @ " 2";
                if (%slot < %cnt - 1) {
                    %y2 = HudChart::yOf(%py, %ph, %room, %min, %max, $HudChart::V[%k @ (%slot + 1)]);
                    %top = %yy;
                    %len = %y2 - %yy;
                    if (%y2 < %yy) {
                        %top = %y2;
                        %len = %yy - %y2;
                    }
                    %r.position = (%x0 + %step) @ " " @ %top;
                    %r.extent = "2 " @ (%len + 2);
                }
                else {
                    %r.extent = "0 0";
                }
            }
        }
    }
}

// the screen y of a value, kept inside the plot
function HudChart::yOf(%py, %ph, %room, %min, %max, %v)
{
    %f = (%v - %min) / (%max - %min);
    if (%f < 0) { %f = 0; }
    if (%f > 1) { %f = 1; }
    return %py + 2 + %room - floor(%f * %room + 0.5);
}
