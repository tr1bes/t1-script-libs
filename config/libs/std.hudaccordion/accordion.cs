// accordion.cs  -  HudAccordion: stacked sections, each with a header you click to open or close it.
//
//   import("std.hudaccordion");
//   %a = Obj::named("Opts", "HudAccordion", %panel, 14, 34, 250);        // x, y, width
//   %video = HudAccordion::add(%a, "Video", 60);                          // title, height of the content
//   %sound = HudAccordion::add(%a, "Sound", 40);
//   Obj::named("Fov", "HudSlider", %video, 0, 0, 200, "60 120");          // %video is used like a panel
//   HudAccordion::open(%a, "Video");  HudAccordion::close(%a, "Video");  HudAccordion::toggle(%a, "Video");
//   HudAccordion::setSingle(%a, 1);                                       // opening one closes the others
//   HudAccordion::onToggle(%a, "MyMod::folded", arg);                     // MyMod::folded(arg, title, 1 or 0)
//
// Each section's content is its own area: pass %video where a control asks for its panel, and its
// x and y count from the top left corner of that area (under the header). When a section closes, the
// ones below it move up; when it opens they move down. All sections start closed. Sections are
// cut at the bottom of the panel, so leave room for the open ones.

Class::create("HudAccordion");

function HudAccordion::init(%this, %panel, %x, %y, %w)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitAcc" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "single", 0);
}

// a section. Returns its content area, to use as the panel of the controls inside it.
function HudAccordion::add(%this, %title, %h)
{
    %i = Obj::get(%this, "n");
    %name = Obj::get(%this, "name");
    %panel = Obj::get(%this, "panel");
    %pn = Obj::get(%panel, "name");
    %w = Obj::get(%this, "w");
    Obj::set(%this, "n", %i + 1);
    Obj::set(%this, "t" @ %i, %title);
    Obj::set(%this, "h" @ %i, %h);
    Obj::set(%this, "open" @ %i, 0);
    if (HudKit::check() && $HudKit::LabelMade[%name @ "S" @ %i] != 1) {
        $HudKit::LabelMade[%name @ "S" @ %i] = 1;
        HudKit::box(%pn, %name @ "B" @ %i, Obj::get(%this, "x"), Obj::get(%this, "y"), %w, 20, "0 0 0", HudKit::edgeColor());
    }
    %lab = Obj::named(%name @ "T" @ %i, "HudLabel", %panel, Obj::get(%this, "x") + 6, Obj::get(%this, "y") + 2, %w - 12, 16);
    Obj::set(%this, "lab" @ %i, %lab);
    %sec = Obj::named(%name @ "C" @ %i, "HudSection", %panel, Obj::get(%this, "x"), Obj::get(%this, "y"), %w, %h);
    Obj::set(%this, "sec" @ %i, %sec);
    if (HudKit::check() && $HudKit::LabelMade[%name @ "K" @ %i] != 1) {
        $HudKit::LabelMade[%name @ "K" @ %i] = 1;
        %b = newObject(%name @ "K" @ %i, FearGui::FGUniversalButton, Obj::get(%this, "x"), Obj::get(%this, "y"), %w, 20);
        HudKit::addChild(%pn, %name @ "K" @ %i);
        %b.active = "True";
        %b.consoleCommand = "HudAccordion::toggle(" @ %this @ ", " @ %i @ ");";
    }
    HudAccordion::layout(%this);
    return %sec;
}

// a section's number from its title or its number; -1 if there is none
function HudAccordion::index(%this, %which)
{
    for (%i = 0; %i < Obj::get(%this, "n"); %i++) {
        if (Obj::get(%this, "t" @ %i) == %which) {
            return %i;
        }
    }
    if (%which >= 0 && %which < Obj::get(%this, "n")) {
        return %which + 0;
    }
    return -1;
}

function HudAccordion::isOpen(%this, %which)
{
    %i = HudAccordion::index(%this, %which);
    if (%i < 0) {
        return 0;
    }
    return Obj::get(%this, "open" @ %i);
}

function HudAccordion::open(%this, %which)
{
    HudAccordion::setOpen(%this, HudAccordion::index(%this, %which), 1);
}

function HudAccordion::close(%this, %which)
{
    HudAccordion::setOpen(%this, HudAccordion::index(%this, %which), 0);
}

function HudAccordion::toggle(%this, %which)
{
    %i = HudAccordion::index(%this, %which);
    if (%i >= 0) {
        HudAccordion::setOpen(%this, %i, 1 - Obj::get(%this, "open" @ %i));
    }
}

// with 1, opening a section closes the others
function HudAccordion::setSingle(%this, %on)
{
    Obj::set(%this, "single", %on);
}

function HudAccordion::onToggle(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudAccordion::setOpen(%this, %i, %open)
{
    if (%i < 0 || Obj::get(%this, "open" @ %i) == %open) {
        return;
    }
    if (%open == 1 && Obj::get(%this, "single") == 1) {
        for (%j = 0; %j < Obj::get(%this, "n"); %j++) {
            if (%j != %i && Obj::get(%this, "open" @ %j) == 1) {
                Obj::set(%this, "open" @ %j, 0);
                HudAccordion::told(%this, %j);
            }
        }
    }
    Obj::set(%this, "open" @ %i, %open);
    HudAccordion::layout(%this);
    HudAccordion::told(%this, %i);
}

function HudAccordion::told(%this, %i)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "t" @ %i), Obj::get(%this, "open" @ %i));
    }
}

// put every header and content area in its place: down the panel, an open section's content under its header
function HudAccordion::layout(%this)
{
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %w = Obj::get(%this, "w");
    %cy = Obj::get(%this, "y");
    for (%i = 0; %i < Obj::get(%this, "n"); %i++) {
        %open = Obj::get(%this, "open" @ %i);
        %b = Control::getId(%name @ "B" @ %i);
        %b.position = %x @ " " @ %cy;
        if (%open == 1) {
            %b.fillColor = HudKit::tint(%name @ "B" @ %i, "on");
        }
        else {
            %b.fillColor = "0 0 0";
        }
        Control::getId(Obj::get(Obj::get(%this, "lab" @ %i), "name")).position = (%x + 6) @ " " @ (%cy + 2);
        Control::getId(%name @ "K" @ %i).position = %x @ " " @ %cy;
        %mark = "+ ";
        if (%open == 1) {
            %mark = "- ";
        }
        HudLabel::setText(Obj::get(%this, "lab" @ %i), "<f1>" @ HudText::escape(Text::fit(%mark @ Obj::get(%this, "t" @ %i), %w - 14, "...")));
        %cy = %cy + 22;
        HudSection::place(Obj::get(%this, "sec" @ %i), %x, %cy, %open);
        if (%open == 1) {
            %cy = %cy + Obj::get(%this, "h" @ %i) + 4;
        }
    }
}

// ------------------------------------------------------------
// HudSection: one content area, like a tab's, that the accordion moves and hides
// ------------------------------------------------------------
Class::create("HudSection");

function HudSection::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitSection" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    $HudKit::IsTab[%name] = 1;
    if (!HudKit::check()) {
        return;
    }
    if ($HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        newObject(%name, SimGui::Control, %x, %y, %w, %h);
        HudKit::addChild(Obj::get(%panel, "name"), %name);
    }
    HudSection::place(%this, %x, %y, 0);
}

// move it to x, y and show it, or hide it. (The panel's tabs and minimize leave a hidden section hidden.)
function HudSection::place(%this, %x, %y, %open)
{
    %name = Obj::get(%this, "name");
    Control::getId(%name).position = %x @ " " @ %y;
    if (%open == 1) {
        $HudKit::Folded[%name] = 0;
        Control::SetVisible(%name, true);
    }
    else {
        $HudKit::Folded[%name] = 1;
        Control::SetVisible(%name, false);
    }
}
