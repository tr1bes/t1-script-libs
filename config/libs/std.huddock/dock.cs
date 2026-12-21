// dock.cs  -  HudDock: panels that sit against the edges of the screen (or of an area) and share it.
//
//   import("std.huddock");
//   %d = Obj::named("Main", "HudDock", 0, 0, 0, 0);             // x, y, width, height of the area (0 0 0 0: the whole screen)
//   HudDock::add(%d, %players, "left", 200);                    // a panel on the left edge, 200 wide
//   HudDock::add(%d, %log, "bottom", 120);                      // one along the bottom, 120 high
//   HudDock::add(%d, %map, "center", 0);                        // the rest of the area
//   HudDock::allowSnap(%d, %tools);                             // a floating panel that docks when you drop it near an edge
//   HudDock::setSize(%d, %players, 240);                        // a new width (left, right) or height (top, bottom)
//   HudDock::undock(%d, %players);  HudDock::isDocked(%d, %players);  HudDock::layout(%d);
//
// The edges are "left", "right", "top", "bottom" and "center". Top and bottom panels run the full width of the
// area; left and right panels fill what is between them; the center panel gets what is left. Several panels on
// one edge sit side by side (left to right, or top to bottom) in the order they were added, and only one
// center panel is used. Panels are resized with HudPanel::setSize, so give each a titled frame (shaded 2) and
// HudPanel::onResize if what is inside should follow.
// Moving a docked panel more than 30 pixels from its place undocks it, and a panel that allowSnap knows about
// docks to the nearest edge when you leave it within 20 pixels of one (change that with HudDock::setSnap).
// The check runs every quarter of a second while the mouse cursor is on.

Class::create("HudDock");

function HudDock::init(%this, %x, %y, %w, %h)
{
    if (%w <= 0) { %w = getWord(playGui.extent, 0); }
    if (%h <= 0) { %h = getWord(playGui.extent, 1); }
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "snap", 20);
    if ($HudDock::In[%this] != 1) {
        $HudDock::In[%this] = 1;
        $HudDock::D[$HudDock::N + 0] = %this;
        $HudDock::N = $HudDock::N + 1;
    }
    if ($HudDock::Ticking != 1) {
        $HudDock::Ticking = 1;
        schedule("HudDock::tick();", 0.25);
    }
}

// the entry number of a panel, or -1
function HudDock::find(%this, %panel)
{
    for (%i = 0; %i < Obj::get(%this, "n"); %i++) {
        if (Obj::get(%this, "p" @ %i) == %panel) {
            return %i;
        }
    }
    return -1;
}

function HudDock::entry(%this, %panel)
{
    %i = HudDock::find(%this, %panel);
    if (%i == -1) {
        %i = Obj::get(%this, "n");
        Obj::set(%this, "n", %i + 1);
        Obj::set(%this, "p" @ %i, %panel);
        Obj::set(%this, "dk" @ %i, 0);
        Obj::set(%this, "still" @ %i, 0);
    }
    return %i;
}

// dock a panel on an edge ("left", "right", "top", "bottom" or "center"). The size is its width for left
// and right, its height for top and bottom; the center ignores it.
function HudDock::add(%this, %panel, %edge, %size)
{
    %i = HudDock::entry(%this, %panel);
    Obj::set(%this, "e" @ %i, %edge);
    Obj::set(%this, "s" @ %i, %size);
    Obj::set(%this, "dk" @ %i, 1);
    HudDock::layout(%this);
}

// a floating panel that docks itself when it is left near an edge
function HudDock::allowSnap(%this, %panel)
{
    HudDock::entry(%this, %panel);
}

function HudDock::setSnap(%this, %pixels)
{
    Obj::set(%this, "snap", %pixels);
}

function HudDock::setSize(%this, %panel, %size)
{
    %i = HudDock::find(%this, %panel);
    if (%i >= 0) {
        Obj::set(%this, "s" @ %i, %size);
        HudDock::layout(%this);
    }
}

function HudDock::isDocked(%this, %panel)
{
    %i = HudDock::find(%this, %panel);
    return %i >= 0 && Obj::get(%this, "dk" @ %i) == 1;
}

// leave the dock: the panel stays where it is, free to move
function HudDock::undock(%this, %panel)
{
    %i = HudDock::find(%this, %panel);
    if (%i >= 0) {
        Obj::set(%this, "dk" @ %i, 0);
        HudDock::layout(%this);
    }
}

// put every docked panel in its place
function HudDock::layout(%this)
{
    %X = Obj::get(%this, "x");
    %Y = Obj::get(%this, "y");
    %W = Obj::get(%this, "w");
    %H = Obj::get(%this, "h");
    %n = Obj::get(%this, "n");
    %top = %Y;
    %bottom = %Y + %H;
    for (%i = 0; %i < %n; %i++) {                       // top and bottom panels take the full width first
        if (Obj::get(%this, "dk" @ %i) == 1) {
            %e = Obj::get(%this, "e" @ %i);
            %s = Obj::get(%this, "s" @ %i);
            if (%e == "top") {
                HudDock::put(%this, %i, %X, %top, %W, %s);
                %top = %top + %s;
            }
            if (%e == "bottom") {
                HudDock::put(%this, %i, %X, %bottom - %s, %W, %s);
                %bottom = %bottom - %s;
            }
        }
    }
    %left = %X;
    %right = %X + %W;
    for (%i = 0; %i < %n; %i++) {                       // then left and right, between them
        if (Obj::get(%this, "dk" @ %i) == 1) {
            %e = Obj::get(%this, "e" @ %i);
            %s = Obj::get(%this, "s" @ %i);
            if (%e == "left") {
                HudDock::put(%this, %i, %left, %top, %s, %bottom - %top);
                %left = %left + %s;
            }
            if (%e == "right") {
                HudDock::put(%this, %i, %right - %s, %top, %s, %bottom - %top);
                %right = %right - %s;
            }
        }
    }
    for (%i = 0; %i < %n; %i++) {                       // the center gets the rest
        if (Obj::get(%this, "dk" @ %i) == 1 && Obj::get(%this, "e" @ %i) == "center") {
            HudDock::put(%this, %i, %left, %top, %right - %left, %bottom - %top);
        }
    }
}

// size and place one entry; remember where, so a drag away from it can be noticed
function HudDock::put(%this, %i, %x, %y, %w, %h)
{
    %panel = Obj::get(%this, "p" @ %i);
    HudPanel::setSize(%panel, %w, %h);
    Control::getId(Obj::get(%panel, "name")).position = %x @ " " @ %y;
    Obj::set(%this, "sx" @ %i, %x);
    Obj::set(%this, "sy" @ %i, %y);
    Obj::set(%this, "last" @ %i, %x @ " " @ %y);
    Obj::set(%this, "still" @ %i, 0);
}

function HudDock::tick()
{
    if (isCursorOn(MainWindow)) {
        for (%d = 0; %d < $HudDock::N; %d++) {
            HudDock::check($HudDock::D[%d]);
        }
    }
    schedule("HudDock::tick();", 0.25);
}

// look at each panel: one that has stopped moving is docked or undocked if it was dragged
function HudDock::check(%this)
{
    %relayout = 0;
    for (%i = 0; %i < Obj::get(%this, "n"); %i++) {
        %panel = Obj::get(%this, "p" @ %i);
        %pos = Control::getPosition(Obj::get(%panel, "name"));
        if (String::len(%pos) > 0) {
            if (%pos != Obj::get(%this, "last" @ %i)) {
                Obj::set(%this, "last" @ %i, %pos);
                Obj::set(%this, "still" @ %i, 0);
            }
            else if (Obj::get(%this, "still" @ %i) < 2) {
                Obj::set(%this, "still" @ %i, Obj::get(%this, "still" @ %i) + 1);
                if (Obj::get(%this, "still" @ %i) == 2) {
                    %relayout = %relayout + HudDock::settled(%this, %i, %pos);
                }
            }
        }
    }
    if (%relayout > 0) {
        HudDock::layout(%this);
    }
}

// the panel has stopped: 1 if it changed state (so the dock must be laid out again)
function HudDock::settled(%this, %i, %pos)
{
    %panel = Obj::get(%this, "p" @ %i);
    %px = getWord(%pos, 0);
    %py = getWord(%pos, 1);
    if (Obj::get(%this, "dk" @ %i) == 1) {
        %dx = %px - Obj::get(%this, "sx" @ %i);
        %dy = %py - Obj::get(%this, "sy" @ %i);
        if (%dx < 0) { %dx = 0 - %dx; }
        if (%dy < 0) { %dy = 0 - %dy; }
        if (%dx > 30 || %dy > 30) {
            Obj::set(%this, "dk" @ %i, 0);
            return 1;
        }
        return 0;
    }
    %w = Obj::get(%panel, "w");
    %h = Obj::get(%panel, "h");
    %X = Obj::get(%this, "x");
    %Y = Obj::get(%this, "y");
    %dl = %px - %X;
    %dr = %X + Obj::get(%this, "w") - (%px + %w);
    %dt = %py - %Y;
    %db = %Y + Obj::get(%this, "h") - (%py + %h);
    %best = Obj::get(%this, "snap");
    %edge = "";
    if (%dl <= %best) { %best = %dl; %edge = "left"; }
    if (%dr < %best) { %best = %dr; %edge = "right"; }
    if (%dt < %best) { %best = %dt; %edge = "top"; }
    if (%db < %best) { %best = %db; %edge = "bottom"; }
    if (String::len(%edge) == 0) {
        return 0;
    }
    Obj::set(%this, "e" @ %i, %edge);
    if (%edge == "left" || %edge == "right") {
        Obj::set(%this, "s" @ %i, %w);
    }
    else {
        Obj::set(%this, "s" @ %i, %h);
    }
    Obj::set(%this, "dk" @ %i, 1);
    return 1;
}
