// graph.cs  -  part of std.hud: HudGraph (a scrolling bar graph) and HudClickMap (click a spot, get its cell).
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudGraph: a bar graph that scrolls left as numbers are added
// ------------------------------------------------------------
//   %g = Obj::named("Fps", "HudGraph", %panel, 20, 40, 190, 80);      // x, y, width, height
//   HudGraph::setLabel(%g, "FPS");
//   HudGraph::add(%g, 515);                                          // the newest bar, at the right
// One bar every 3 pixels. Without a range the top is the biggest number showing; HudGraph::setRange
// fixes it. The label, the newest number and the top show in the corner.
Class::create("HudGraph");

function HudGraph::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitGraph" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    %n = floor((%w - 4) / 3);
    Obj::set(%this, "name", %name);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    Obj::set(%this, "n", %n);
    Obj::set(%this, "count", 0);
    Obj::set(%this, "head", 0);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        %edge = HudKit::edgeColor();
        HudKit::box(%pn, %name @ "B", %x, %y, %w, %h, "0.03 0.03 0.03", %edge);
        for (%i = 0; %i < %n; %i++) {
            HudKit::box(%pn, %name @ "V" @ %i, %x + 2 + %i * 3, %y + %h - 2, 2, 0, %edge, "");
        }
    }
    Obj::set(%this, "text", Obj::named(%name @ "L", "HudLabel", %panel, %x + 4, %y + 2, %w - 8, 16));
}

// the newest number
function HudGraph::add(%this, %v)
{
    %n = Obj::get(%this, "n");
    %count = Obj::get(%this, "count");
    %head = Obj::get(%this, "head");
    if (%count < %n) {
        $HudGraph::V[%this @ "_" @ ((%head + %count) % %n)] = %v;
        Obj::set(%this, "count", %count + 1);
    }
    else {
        $HudGraph::V[%this @ "_" @ %head] = %v;
        Obj::set(%this, "head", (%head + 1) % %n);
    }
    Obj::set(%this, "last", %v);
    HudGraph::draw(%this);
}

// "min max" for the bottom and top, or "" to fit the biggest number showing
function HudGraph::setRange(%this, %range)
{
    Obj::set(%this, "range", %range);
    HudGraph::draw(%this);
}

function HudGraph::setLabel(%this, %label)
{
    Obj::set(%this, "label", %label);
    HudGraph::draw(%this);
}

// no bars
function HudGraph::clear(%this)
{
    Obj::set(%this, "count", 0);
    Obj::set(%this, "head", 0);
    Obj::set(%this, "last", "");
    HudGraph::draw(%this);
}

function HudGraph::draw(%this)
{
    %name = Obj::get(%this, "name");
    %n = Obj::get(%this, "n");
    %count = Obj::get(%this, "count");
    %head = Obj::get(%this, "head");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %room = Obj::get(%this, "h") - 4;
    %range = Obj::get(%this, "range");
    %min = 0;
    %max = 0;
    if (String::len(%range) > 0) {
        %min = getWord(%range, 0);
        %max = getWord(%range, 1);
    }
    else {
        for (%i = 0; %i < %count; %i++) {
            %v = $HudGraph::V[%this @ "_" @ ((%head + %i) % %n)];
            if (%v > %max) { %max = %v; }
        }
    }
    if (%max <= %min) {
        %max = %min + 1;
    }
    for (%b = 0; %b < %n; %b++) {
        %bh = 0;
        %i = %b - (%n - %count);            // the newest bar is at the right
        if (%i >= 0) {
            %v = $HudGraph::V[%this @ "_" @ ((%head + %i) % %n)];
            %bh = floor((%v - %min) / (%max - %min) * %room + 0.5);
            if (%bh < 0) { %bh = 0; }
            if (%bh > %room) { %bh = %room; }
        }
        %was = $HudGraph::H[%this @ "_" @ %b];
        if (String::len(%was) == 0 || %was != %bh) {
            $HudGraph::H[%this @ "_" @ %b] = %bh;
            %o = Control::getId(%name @ "V" @ %b);
            %o.position = (%x + 2 + %b * 3) @ " " @ (%y + 2 + %room - %bh);
            %o.extent = "2 " @ %bh;
        }
    }
    %t = Obj::get(%this, "label");
    if (String::len(Obj::get(%this, "last")) > 0) {
        %t = %t @ " " @ Obj::get(%this, "last") @ "   top " @ %max;
    }
    HudLabel::setText(Obj::get(%this, "text"), HudText::color(1) @ HudText::escape(%t));
}

// ------------------------------------------------------------
// HudClickMap: click a spot and get its cell
// ------------------------------------------------------------
//   %m = Obj::named("Map", "HudClickMap", %panel, 20, 40, 192, 128);  // x, y, width, height
//   HudClickMap::setCells(%m, 12, 8);                                // across, down (16 pixels each by default)
//   HudClickMap::setImage(%m, "IDBMP_SOMETHING");                    // a picture under it (or a plain grid)
//   HudClickMap::onClick(%m, "MyMod::spot", arg);                    // MyMod::spot(arg, column, row)
// Call setCells and setImage right after making it: it is built a moment later. A marker shows the
// last cell picked. With the keys, the arrows move the marker (past the top or bottom row the
// panel picks the next item).
Class::create("HudClickMap");

function HudClickMap::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitMap" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    Obj::set(%this, "cols", floor(%w / 16));
    Obj::set(%this, "rows", floor(%h / 16));
    Obj::set(%this, "c", -1);
    Obj::set(%this, "r", -1);
    schedule("HudClickMap::build(" @ %this @ ");", 0.1);
    HudKit::keyItem(%panel, %this, "HudClickMap::step", "HudClickMap::keyMark", "HudClickMap::upDown");
}

function HudClickMap::setCells(%this, %cols, %rows)
{
    if (Obj::get(%this, "built") != 1) {
        Obj::set(%this, "cols", %cols);
        Obj::set(%this, "rows", %rows);
    }
}

function HudClickMap::setImage(%this, %tag)
{
    Obj::set(%this, "image", %tag);
}

// the box, the picture or grid lines, the marker, then a button on each cell
function HudClickMap::build(%this)
{
    if (Obj::get(%this, "built") == 1 || !HudKit::check()) {
        return;
    }
    Obj::set(%this, "built", 1);
    %name = Obj::get(%this, "name");
    %pn = Obj::get(Obj::get(%this, "panel"), "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %h = Obj::get(%this, "h");
    %cols = Obj::get(%this, "cols");
    %rows = Obj::get(%this, "rows");
    %image = Obj::get(%this, "image");
    if ($HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        %edge = HudKit::edgeColor();
        HudKit::box(%pn, %name @ "A", %x, %y, %w, %h, "0.03 0.03 0.03", %edge);
        if (String::len(%image) > 0) {
            HudKit::picture(%pn, %name @ "I", %image);
            %p = Control::getId(%name @ "I");
            %p.position = (%x + 1) @ " " @ (%y + 1);
            %p.extent = (%w - 2) @ " " @ (%h - 2);
            HudKit::alpha(%name @ "I", 1);
        }
        else {
            for (%i = 1; %i < %cols; %i++) {
                HudKit::box(%pn, %name @ "LV" @ %i, %x + floor(%i * %w / %cols), %y + 1, 1, %h - 2, "0.16 0.16 0.16", "");
            }
            for (%j = 1; %j < %rows; %j++) {
                HudKit::box(%pn, %name @ "LH" @ %j, %x + 1, %y + floor(%j * %h / %rows), %w - 2, 1, "0.16 0.16 0.16", "");
            }
        }
        HudKit::box(%pn, %name @ "M", %x, %y, 0, 0, %edge, HudKit::knobColor());
        for (%j = 0; %j < %rows; %j++) {
            for (%i = 0; %i < %cols; %i++) {
                %b = newObject(%name @ "C" @ %i @ "_" @ %j, FearGui::FGUniversalButton, %x + floor(%i * %w / %cols), %y + floor(%j * %h / %rows), floor(%w / %cols) + 1, floor(%h / %rows) + 1);
                HudKit::addChild(%pn, %name @ "C" @ %i @ "_" @ %j);
                %b.active = "True";
                %b.consoleCommand = "HudClickMap::clickAt(" @ %this @ ", " @ %i @ ", " @ %j @ ");";
            }
        }
    }
    HudClickMap::pick(%this, Obj::get(%this, "c"), Obj::get(%this, "r"));
}

// put the marker on a cell (-1 -1 for none). This does not call the onClick function.
function HudClickMap::pick(%this, %c, %r)
{
    Obj::set(%this, "c", %c);
    Obj::set(%this, "r", %r);
    if (Obj::get(%this, "built") != 1) {
        return;
    }
    %m = Control::getId(Obj::get(%this, "name") @ "M");
    if (%c < 0 || %r < 0) {
        %m.extent = "0 0";
        return;
    }
    %cx = Obj::get(%this, "x") + floor((%c + 0.5) * Obj::get(%this, "w") / Obj::get(%this, "cols"));
    %cy = Obj::get(%this, "y") + floor((%r + 0.5) * Obj::get(%this, "h") / Obj::get(%this, "rows"));
    %m.position = (%cx - 4) @ " " @ (%cy - 4);
    %m.extent = "8 8";
}

// "column row" of the marked cell, or "-1 -1"
function HudClickMap::picked(%this)
{
    return Obj::get(%this, "c") @ " " @ Obj::get(%this, "r");
}

function HudClickMap::onClick(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudClickMap::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "c"), Obj::get(%this, "r"));
    }
}

function HudClickMap::clickAt(%this, %c, %r)
{
    HudClickMap::pick(%this, %c, %r);
    HudKit::keyPick(%this);
    HudClickMap::changed(%this);
}

// left and right keys: the next cell across
function HudClickMap::step(%this, %dir)
{
    %c = Obj::get(%this, "c") + %dir;
    %r = Obj::get(%this, "r");
    if (%r < 0) {
        %c = 0;
        %r = 0;
    }
    if (%c < 0) { %c = 0; }
    if (%c >= Obj::get(%this, "cols")) { %c = Obj::get(%this, "cols") - 1; }
    HudClickMap::pick(%this, %c, %r);
    HudClickMap::changed(%this);
}

// up and down keys: the next row; 0 past the top or bottom row, so the panel picks the next item
function HudClickMap::upDown(%this, %dir)
{
    %c = Obj::get(%this, "c");
    %r = Obj::get(%this, "r") + %dir;
    if (Obj::get(%this, "r") < 0) {
        %c = 0;
        %r = 0;
    }
    if (%r < 0 || %r >= Obj::get(%this, "rows")) {
        return 0;
    }
    HudClickMap::pick(%this, %c, %r);
    HudClickMap::changed(%this);
    return 1;
}

// picked by the keys: nothing extra is drawn, the marker shows where the keys are
function HudClickMap::keyMark(%this, %on)
{
    Obj::set(%this, "mark", %on);
}
