// layout.cs  -  part of std.hud: HudTabs and HudTab (a row of tabs) and HudSplit (two areas with a divider).
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudTabs: a row of tabs along the top of a panel; each tab is its own area
// ------------------------------------------------------------
//   %tabs  = Obj::named("MyTabs", "HudTabs", %panel, 14, 28);          // x and y of the tab row
//   %rules = HudTabs::add(%tabs, "Rules");                              // a tab: the first shows at once
//   %opts  = HudTabs::add(%tabs, "Options");
//   %label = Obj::named("RulesText", "HudLabel", %rules, 0, 0, 300, 14);    // on the Rules tab
//   %check = Obj::named("OptBtn", "HudButton", %opts, 0, 0, 200, 16);       // on the Options tab
//   HudTabs::select(%tabs, "Options");                                  // also what a click does
// A tab is used like a panel: pass it where a HudLabel, HudButton or HudLines asks for its
// panel. Its x and y count from the top left corner of the tab's own area, which starts 26
// pixels under the row and fills the rest of the panel. Switching hides one area and shows the
// other, so every control on a tab comes and goes together.
Class::create("HudTabs");

function HudTabs::init(%this, %panel, %x, %y)
{
    %key = Obj::newKey();                   // read first: the objects below use keys too
    if (String::len(%key) == 0) {
        %key = "HudKitTabs" @ %this;
    }
    Obj::set(%this, "key", %key);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "nextx", %x);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "cur", 0);
}

// the tab's number from its label or its number; 0 if there is none
function HudTabs::index(%this, %tab)
{
    %n = Obj::get(%this, "n");
    for (%i = 1; %i <= %n; %i++) {
        if (Str::eq(Obj::get(%this, "label" @ %i), %tab)) {
            return %i;
        }
    }
    if (%tab >= 1 && %tab <= %n) {
        return floor(%tab);
    }
    return 0;
}

// Returns the tab, to give to labels, buttons and lines as their panel.
function HudTabs::add(%this, %label)
{
    %found = HudTabs::index(%this, %label);
    if (%found > 0 && Str::eq(Obj::get(%this, "label" @ %found), %label)) {
        return Obj::get(%this, "tab" @ %found);     // running the script again adds nothing twice
    }
    %i = Obj::get(%this, "n") + 1;
    Obj::set(%this, "n", %i);
    Obj::set(%this, "label" @ %i, %label);
    %panel = Obj::get(%this, "panel");
    %x = Obj::get(%this, "nextx");
    %y = Obj::get(%this, "y");
    %w = Text::width(%label) + 28;
    if (%w < 70) {
        %w = 70;
    }
    %b = Obj::named(Obj::get(%this, "key") @ "H" @ %i, "HudBoxButton", %panel, %x, %y, %w, %label);
    HudBoxButton::onClick(%b, "HudTabs::pick", %this @ " " @ %i);
    Obj::set(%this, "btn" @ %i, %b);
    Obj::set(%this, "nextx", Obj::get(%this, "nextx") + %w + 4);
    %tab = Obj::named(Obj::get(%this, "key") @ "P" @ %i, "HudTab", %panel, Obj::get(%this, "y") + 26, %i);
    Obj::set(%this, "tab" @ %i, %tab);
    if (%i == 1) {
        Obj::set(%this, "cur", 1);
        $HudKit::Cur[Obj::get(%panel, "name")] = 1;
    }
    HudTabs::draw(%this);
    HudKit::applyPages(%panel);
    return %tab;
}

function HudTabs::pick(%arg, %label)
{
    HudTabs::select(getWord(%arg, 0), getWord(%arg, 1));
}

function HudTabs::draw(%this)
{
    %n = Obj::get(%this, "n");
    for (%i = 1; %i <= %n; %i++) {
        HudBoxButton::setOn(Obj::get(%this, "btn" @ %i), %i == Obj::get(%this, "cur"));
    }
}

function HudTabs::select(%this, %tab)
{
    %i = HudTabs::index(%this, %tab);
    if (%i == 0) {
        return;
    }
    %panel = Obj::get(%this, "panel");
    Obj::set(%this, "cur", %i);
    $HudKit::Cur[Obj::get(%panel, "name")] = %i;
    HudTabs::draw(%this);
    HudKit::applyPages(%panel);
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "label" @ %i));
    }
}

// the label of the tab that shows now
function HudTabs::current(%this)
{
    return Obj::get(%this, "label" @ Obj::get(%this, "cur"));
}

// called with (arg, label) each time the tab changes
function HudTabs::onSelect(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudTabs::onDestroy(%this)
{
    Obj::set(%this, "fn", "");
}

// One tab's area: a plain container in the panel (SimGui::Control, like a game's own screens
// use). Labels, buttons and lines made with the tab as their panel are put inside it.
Class::create("HudTab");

// Obj::named("Key", "HudTab", panel, y, number)
function HudTab::init(%this, %panel, %y, %number)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitTab" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    $HudKit::IsTab[%name] = 1;
    $HudKit::PageOf[%name] = %number;
    if (!HudKit::check()) {
        return;
    }
    if ($HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        %h = Obj::get(%panel, "h") - %y;
        if (%h < 10) {
            %h = 10;
        }
        newObject(%name, SimGui::Control, 0, %y, Obj::get(%panel, "w"), %h);
        HudKit::addChild(Obj::get(%panel, "name"), %name);
    }
}

// 1 if this page (a tab's area) is the one showing, or the control is not a page at all
function HudKit::onPage(%panelName, %kid)
{
    if ($HudKit::Folded[%kid] == 1) {
        return 0;                           // a closed accordion section
    }
    %p = $HudKit::PageOf[%kid];
    if (String::len(%p) == 0) {
        return 1;
    }
    if (%p == $HudKit::Cur[%panelName]) {
        return 1;
    }
    return 0;
}

function HudKit::applyPages(%panel)
{
    if (Obj::get(%panel, "collapsed") == 1) {
        return;                             // a minimized panel shows none; expand applies it
    }
    %name = Obj::get(%panel, "name");
    %n = $HudKit::KidCount[%name];
    for (%i = 0; %i < %n; %i++) {
        %kid = $HudKit::Kid[%name @ "_" @ %i];
        Control::SetVisible(%kid, HudKit::onPage(%name, %kid));
    }
}

// ------------------------------------------------------------
// HudSplit: two areas with a divider you can drag
// ------------------------------------------------------------
//   %s = Obj::named("Split", "HudSplit", %panel, 10, 30, "400 200", "side");   // x, y, "width height"
//   %left  = HudSplit::pane(%s, 1);      // use these as the panel for labels, buttons, grids...
//   %right = HudSplit::pane(%s, 2);      // their x and y count from the pane's own top left corner
//   HudSplit::onResize(%s, "MyMod::fit", arg);   // MyMod::fit(arg, firstSize, secondSize)
// "side" puts the panes left and right with an upright divider; "stack" puts them top and bottom.
// Drag the divider (6 pixels), or use the left and right keys when it is picked. The first pane is
// 120 pixels wide (or high) to begin with: HudSplit::setSize(%s, 200) changes that and
// HudSplit::setMin(%s, 60, 60) sets the smallest size of each pane. What is in a pane does not stretch
// by itself: your onResize function sets the sizes it wants (HudLabel::setSize).
Class::create("HudSplit");

function HudSplit::init(%this, %panel, %x, %y, %size, %mode)
{
    %w = getWord(%size, 0);
    %h = getWord(%size, 1);
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitSplit" @ %this;
    }
    if (%mode != "stack") {
        %mode = "side";
    }
    %pn = Obj::get(%panel, "name");
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "mode", %mode);
    Obj::set(%this, "min1", 40);
    Obj::set(%this, "min2", 40);
    Obj::set(%this, "step", 20);
    if (%mode == "side") {
        Obj::set(%this, "size", 120);
    }
    else {
        Obj::set(%this, "size", 60);
    }
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        HudKit::box(%pn, %name @ "D", %x, %y, 6, 6, HudKit::fieldColor(), HudKit::edgeColor());
        HudKit::box(%pn, %name @ "M", %x, %y, 2, 2, HudKit::edgeColor(), "");
        newObject(%name @ "G", FearGui::HudCtrl, %x, %y, 6, 6);
        HudKit::addChild(%pn, %name @ "G");
    }
    // the two areas are tabs with no page number: always showing (a split inside a tab hides with it)
    %top = %panel;
    if ($HudKit::IsTab[%pn] == 1) {
        %top = Obj::get(%panel, "panel");
    }
    %a = Obj::named(%name @ "A", "HudTab", %panel, %y, "");
    %b = Obj::named(%name @ "B", "HudTab", %panel, %y, "");
    Obj::set(%a, "panel", %top);
    Obj::set(%b, "panel", %top);
    $HudKit::PageOf[Obj::get(%a, "name")] = $HudKit::PageOf[%pn];
    $HudKit::PageOf[Obj::get(%b, "name")] = $HudKit::PageOf[%pn];
    Obj::set(%this, "a", %a);
    Obj::set(%this, "b", %b);
    if ($HudKit::SplitIn[%this] != 1) {
        $HudKit::SplitIn[%this] = 1;
        $HudKit::Split[$HudKit::SplitN + 0] = %this;
        $HudKit::SplitN = $HudKit::SplitN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    HudKit::keyItem(%panel, %this, "HudSplit::step", "HudSplit::mark");
    HudSplit::setBounds(%this, %x, %y, %w, %h);
}

// the area (1 or 2): give it to labels, buttons and the other controls as their panel
function HudSplit::pane(%this, %n)
{
    if (%n == 2) {
        return Obj::get(%this, "b");
    }
    return Obj::get(%this, "a");
}

// where the split is and how big (a panel's onResize function can call this)
function HudSplit::setBounds(%this, %x, %y, %w, %h)
{
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    HudSplit::setSize(%this, Obj::get(%this, "size"));
}

// the first area's width (or height) in pixels, kept between the two smallest sizes
function HudSplit::setSize(%this, %size)
{
    %total = Obj::get(%this, "w");
    if (Obj::get(%this, "mode") == "stack") {
        %total = Obj::get(%this, "h");
    }
    %size = floor(%size);
    if (%size > %total - 6 - Obj::get(%this, "min2")) { %size = %total - 6 - Obj::get(%this, "min2"); }
    if (%size < Obj::get(%this, "min1")) { %size = Obj::get(%this, "min1"); }
    %old = Obj::get(%this, "size");
    Obj::set(%this, "size", %size);
    HudSplit::place(%this);
    if (%size != %old || Obj::get(%this, "placed") != 1) {
        Obj::set(%this, "placed", 1);
        HudSplit::changed(%this);
    }
}

function HudSplit::getSize(%this)
{
    return Obj::get(%this, "size");
}

// the smallest size of each area
function HudSplit::setMin(%this, %min1, %min2)
{
    Obj::set(%this, "min1", %min1);
    Obj::set(%this, "min2", %min2);
    HudSplit::setSize(%this, Obj::get(%this, "size"));
}

function HudSplit::onResize(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudSplit::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        %total = Obj::get(%this, "w");
        if (Obj::get(%this, "mode") == "stack") {
            %total = Obj::get(%this, "h");
        }
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "size"), %total - 6 - Obj::get(%this, "size"));
    }
}

// the two areas, the divider and its handle where the size says
function HudSplit::place(%this)
{
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %h = Obj::get(%this, "h");
    %s = Obj::get(%this, "size");
    %a = Control::getId(Obj::get(Obj::get(%this, "a"), "name"));
    %b = Control::getId(Obj::get(Obj::get(%this, "b"), "name"));
    %d = Control::getId(%name @ "D");
    %m = Control::getId(%name @ "M");
    %g = Control::getId(%name @ "G");
    if (Obj::get(%this, "mode") == "side") {
        %a.position = %x @ " " @ %y;
        %a.extent = %s @ " " @ %h;
        %b.position = (%x + %s + 6) @ " " @ %y;
        %b.extent = (%w - %s - 6) @ " " @ %h;
        %d.position = (%x + %s) @ " " @ %y;
        %d.extent = "6 " @ %h;
        %m.position = (%x + %s + 2) @ " " @ (%y + floor(%h / 2) - 7);
        %m.extent = "2 14";
        %gp = (%x + %s) @ " " @ %y;
        %ge = "6 " @ %h;
    }
    else {
        %a.position = %x @ " " @ %y;
        %a.extent = %w @ " " @ %s;
        %b.position = %x @ " " @ (%y + %s + 6);
        %b.extent = %w @ " " @ (%h - %s - 6);
        %d.position = %x @ " " @ (%y + %s);
        %d.extent = %w @ " 6";
        %m.position = (%x + floor(%w / 2) - 7) @ " " @ (%y + %s + 2);
        %m.extent = "14 2";
        %gp = %x @ " " @ (%y + %s);
        %ge = %w @ " 6";
    }
    if (Obj::get(%this, "ge") != %ge) {         // set only when it changed (setting it every time broke the drag)
        Obj::set(%this, "ge", %ge);
        %g.extent = %ge;
    }
    if (Obj::get(%this, "drag") != 1) {         // while dragged, the mouse places the handle
        %g.position = %gp;
        Obj::set(%this, "grab", %gp);
    }
}

// the handle was dragged to %pos: keep it on its line and between the two smallest sizes, and set the size
function HudSplit::dragged(%this, %pos)
{
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %gx = getWord(%pos, 0);
    %gy = getWord(%pos, 1);
    if (Obj::get(%this, "mode") == "side") {
        %gy = %y;
        %size = %gx - %x;
    }
    else {
        %gx = %x;
        %size = %gy - %y;
    }
    %total = Obj::get(%this, "w");
    if (Obj::get(%this, "mode") == "stack") {
        %total = Obj::get(%this, "h");
    }
    if (%size < Obj::get(%this, "min1")) { %size = Obj::get(%this, "min1"); }
    if (%size > %total - 6 - Obj::get(%this, "min2")) { %size = %total - 6 - Obj::get(%this, "min2"); }
    if (Obj::get(%this, "mode") == "side") { %gx = %x + %size; } else { %gy = %y + %size; }
    if (%gx @ " " @ %gy != %pos) {
        Control::getId(Obj::get(%this, "name") @ "G").position = %gx @ " " @ %gy;
        Obj::set(%this, "dirty", 1);            // the mouse is off the handle: see HudSplit::settle
    }
    Obj::set(%this, "idle", 0);
    Obj::set(%this, "grab", %gx @ " " @ %gy);
    Obj::set(%this, "drag", 1);
    HudSplit::setSize(%this, %size);
    Obj::set(%this, "drag", 0);
    HudKit::keyPick(%this);
}

// a handle that was pulled back by the script while the mouse was past its limit does not catch the
// next press (checked in game); once it has been still for 8 ticks it is put in place again
function HudSplit::settle(%this)
{
    %idle = Obj::get(%this, "idle") + 1;
    Obj::set(%this, "idle", %idle);
    if (%idle < 8) {
        return;
    }
    Obj::set(%this, "dirty", 0);
    Obj::set(%this, "idle", 0);
    %g = Control::getId(Obj::get(%this, "name") @ "G");
    %pos = Obj::get(%this, "grab");
    %g.position = (getWord(%pos, 0) + 1) @ " " @ getWord(%pos, 1);
    %g.position = %pos;
}

// left and right keys: the divider moves a step
function HudSplit::step(%this, %dir)
{
    HudSplit::setSize(%this, Obj::get(%this, "size") + %dir * Obj::get(%this, "step"));
}

// picked by the keys: the divider's middle mark is white
function HudSplit::mark(%this, %on)
{
    %m = Control::getId(Obj::get(%this, "name") @ "M");
    if (%on == 1) {
        %m.fillColor = HudKit::tint(Obj::get(%this, "name") @ "M", "knob");
    }
    else {
        %m.fillColor = HudKit::tint(Obj::get(%this, "name") @ "M", "frame");
    }
}
