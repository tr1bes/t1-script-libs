// layout.cs  -  place HUD controls in a column, a row, or rows that wrap, without counting pixels.
//
//   %s = Obj::named("MyColumn", "HudStack", 10, 30, "down");      // where it starts, and which way
//   %pos = HudStack::next(%s, 150, 18);                          // room for a 150 x 18 control: "x y"
//   Obj::named("MyVolume", "HudSlider", %panel, getWord(%pos, 0), getWord(%pos, 1), 150, "0 100");
//
// A HudStack only works out positions. It makes nothing and draws nothing, so it works with every
// control (std.hud's sliders, toggles, buttons, grids, labels) and inside panels, tabs and splits.
// Ask it for the room each control needs, in the order you want them, and put the control at the
// position it gives you.
//
//   "down"    one under the other
//   "across"  side by side
//   "flow"    side by side, and on to the next row when the width runs out:
//             Obj::named("MyFlow", "HudStack", 10, 30, "flow", 300)    (the 300 is the width)
//
//   HudStack::next(%s, width, height)   the "x y" for the next control, then moves on
//   HudStack::x(%s)  HudStack::y(%s)    the x or y that next gave last (no getWord needed)
//   HudStack::setGap(%s, pixels)        space between controls (6 to begin with)
//   HudStack::skip(%s, pixels)          extra space before the next control
//   HudStack::wrap(%s)                  start the next row (across and flow) or column (down)
//   HudStack::size(%s)                  "width height" of everything placed so far
//   HudStack::reset(%s)                 back to the start: call it first in a script that runs again

Class::create("HudStack");

function HudStack::init(%this, %x, %y, %mode, %width)
{
    if (%mode != "across" && %mode != "flow") {
        %mode = "down";
    }
    Obj::set(%this, "ox", %x);
    Obj::set(%this, "oy", %y);
    Obj::set(%this, "mode", %mode);
    Obj::set(%this, "width", %width);
    Obj::set(%this, "gap", 6);
    HudStack::reset(%this);
}

function HudStack::reset(%this)
{
    Obj::set(%this, "cx", Obj::get(%this, "ox"));
    Obj::set(%this, "cy", Obj::get(%this, "oy"));
    Obj::set(%this, "rowH", 0);             // the tallest control on this row
    Obj::set(%this, "colW", 0);             // the widest control in this column
    Obj::set(%this, "maxX", Obj::get(%this, "ox"));
    Obj::set(%this, "maxY", Obj::get(%this, "oy"));
    Obj::set(%this, "lx", Obj::get(%this, "ox"));
    Obj::set(%this, "ly", Obj::get(%this, "oy"));
}

function HudStack::setGap(%this, %pixels)
{
    Obj::set(%this, "gap", %pixels);
}

// room for a control %w wide and %h high: its "x y", and the stack moves past it
function HudStack::next(%this, %w, %h)
{
    %mode = Obj::get(%this, "mode");
    %gap = Obj::get(%this, "gap");
    if (%mode == "flow") {
        // a row that has something on it and no room left goes on to the next row
        %fits = Obj::get(%this, "cx") + %w <= Obj::get(%this, "ox") + Obj::get(%this, "width");
        if (Obj::get(%this, "cx") > Obj::get(%this, "ox") && !%fits) {
            HudStack::wrap(%this);
        }
    }
    %x = Obj::get(%this, "cx");
    %y = Obj::get(%this, "cy");
    Obj::set(%this, "lx", %x);
    Obj::set(%this, "ly", %y);
    if (%x + %w > Obj::get(%this, "maxX")) {
        Obj::set(%this, "maxX", %x + %w);
    }
    if (%y + %h > Obj::get(%this, "maxY")) {
        Obj::set(%this, "maxY", %y + %h);
    }
    if (%mode == "down") {
        Obj::set(%this, "cy", %y + %h + %gap);
        if (%w > Obj::get(%this, "colW")) {
            Obj::set(%this, "colW", %w);
        }
    }
    else {
        Obj::set(%this, "cx", %x + %w + %gap);
        if (%h > Obj::get(%this, "rowH")) {
            Obj::set(%this, "rowH", %h);
        }
    }
    return %x @ " " @ %y;
}

// the x and the y that next gave last
function HudStack::x(%this)
{
    return Obj::get(%this, "lx");
}

function HudStack::y(%this)
{
    return Obj::get(%this, "ly");
}

// extra space before the next control, in the direction the stack is going
function HudStack::skip(%this, %pixels)
{
    if (Obj::get(%this, "mode") == "down") {
        Obj::set(%this, "cy", Obj::get(%this, "cy") + %pixels);
    }
    else {
        Obj::set(%this, "cx", Obj::get(%this, "cx") + %pixels);
    }
}

// the next row (across and flow), or the next column (down)
function HudStack::wrap(%this)
{
    %gap = Obj::get(%this, "gap");
    if (Obj::get(%this, "mode") == "down") {
        Obj::set(%this, "cx", Obj::get(%this, "cx") + Obj::get(%this, "colW") + %gap);
        Obj::set(%this, "cy", Obj::get(%this, "oy"));
        Obj::set(%this, "colW", 0);
    }
    else {
        Obj::set(%this, "cy", Obj::get(%this, "cy") + Obj::get(%this, "rowH") + %gap);
        Obj::set(%this, "cx", Obj::get(%this, "ox"));
        Obj::set(%this, "rowH", 0);
    }
}

// "width height" of everything placed so far: use it to size a panel around the controls
function HudStack::size(%this)
{
    return (Obj::get(%this, "maxX") - Obj::get(%this, "ox")) @ " " @ (Obj::get(%this, "maxY") - Obj::get(%this, "oy"));
}
