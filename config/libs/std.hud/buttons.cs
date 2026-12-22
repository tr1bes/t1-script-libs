// buttons.cs  -  part of std.hud: HudButton (a label that can be clicked) and HudBoxButton (a box with centered text).
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudButton: a label that can be clicked
// ------------------------------------------------------------
// Built from two stock controls: a text label, and over it an unskinned
// FGUniversalButton that runs the click command (the game's own screens use this type
// for every button; a menu item control only highlights and never runs a command).
// The label goes UNDER the button: a label on top would swallow the click. The button
// is see-through, so the text shows. It needs the mouse on the screen (cursorOn).
Class::create("HudButton");

// Obj::named("Key", "HudButton", panel, x, y, width, height)
// then HudButton::setLabel(%b, "Label") and HudButton::onClick(%b, "Function", arg).
// A click calls Function(arg, label).
function HudButton::init(%this, %panel, %x, %y, %w, %h)
{
    %panelName = Obj::get(%panel, "name");
    %name = Obj::newKey();                  // set when made with Obj::named
    if (String::len(%name) == 0) {
        %n = $HudKit::LabelCount[%panelName];
        $HudKit::LabelCount[%panelName] = %n + 1;
        %name = %panelName @ "B" @ %n;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "text", %name @ "T");
    Obj::set(%this, "align", "left");

    if (!HudKit::check()) {
        return;
    }
    // create the GUI controls only once: the label first, then the button over it
    if ($HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        newObject(%name @ "T", FearGuiFormattedText, %x + 2, %y + 2, %w - 4, %h - 2);
        HudKit::addChild(%panelName, %name @ "T");
        %b = newObject(%name, FearGui::FGUniversalButton, %x, %y, %w, %h);
        HudKit::addChild(%panelName, %name);
        %b.active = "True";
        %b.selectBorderColor = "1 1 1";
        %b.consoleCommand = "HudButton::click(" @ %this @ ");";
    }
    HudButton::setLabel(%this, "");
}

// The text. Plain text: no color tags.
function HudButton::setLabel(%this, %label)
{
    Obj::set(%this, "label", %label);
    %tag = "";
    %where = Obj::get(%this, "align");
    if (%where == "center") {
        %tag = "<jc>";
    }
    if (%where == "right") {
        %tag = "<jr>";
    }
    Control::SetValue(Obj::get(%this, "text"), %tag @ HudText::color(1) @ HudText::escape(%label));
}

function HudButton::getLabel(%this)
{
    return Obj::get(%this, "label");
}

// Change what a click does.
function HudButton::onClick(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// "left" (the default), "center" or "right"
function HudButton::align(%this, %where)
{
    Obj::set(%this, "align", %where);
    HudButton::setLabel(%this, Obj::get(%this, "label"));
}

// Called by the game when the button is clicked.
function HudButton::click(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "label"));
    }
}

function HudButton::onDestroy(%this)
{
    HudButton::setLabel(%this, "");
    Obj::set(%this, "fn", "");
}


// ------------------------------------------------------------
// HudBoxButton: a clickable box with a border and centered text (the look of a tab)
// ------------------------------------------------------------
//   %b = Obj::named("YesBtn", "HudBoxButton", %panel, x, y, width, "Yes");
//   HudBoxButton::onClick(%b, "MyMod::yes", arg);       // MyMod::yes(arg, label)
//   HudBoxButton::setOn(%b, 1);                         // 1 fills it green, 0 black again
//   HudBoxButton::setLabel(%b, "Yes!");
// The border is the panel's frame color. The box is 20 pixels high. Like HudButton, it needs
// the mouse on. It is made of a bordered box, the text, and an empty HudButton on top that
// catches the click.
Class::create("HudBoxButton");

function HudBoxButton::init(%this, %panel, %x, %y, %w, %label)
{
    %key = Obj::newKey();                   // read first: the objects below use keys too
    if (String::len(%key) == 0) {
        %key = "HudKitBoxButton" @ %this;
    }
    %pn = Obj::get(%panel, "name");
    Obj::set(%this, "key", %key);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "box", %key @ "Box");
    if (HudKit::check() && $HudKit::LabelMade[%key @ "Box"] != 1) {
        $HudKit::LabelMade[%key @ "Box"] = 1;
        %o = newObject(%key @ "Box", FearGui::FGControl, %x, %y, %w, 20);
        HudKit::addChild(%pn, %key @ "Box");
        %o.border = "True";
        %o.opaque = "True";
        %o.fillColor = "0 0 0";
        %c = $HudKit::TabColor[%pn];
        if (String::len(%c) == 0) {
            %c = HudKit::color($HudKit::FrameColor);
        }
        if (String::len(%c) == 0) {
            %c = "0.172549 0.6 0.070588";
        }
        %o.borderColor = %c;
    }
    // the text is its own label at an exact spot (the center tag does not center in a small
    // label); the button goes on top of it, with no text, so a click anywhere on the box is caught
    %t = Obj::named(%key @ "Text", "HudLabel", %panel, %x + 2, %y + 1, %w - 4, 16);
    Obj::set(%this, "text", %t);
    %b = Obj::named(%key @ "Click", "HudButton", %panel, %x + 1, %y + 1, %w - 2, 18);
    HudButton::onClick(%b, "HudBoxButton::click", %this);
    Obj::set(%this, "button", %b);
    HudBoxButton::setLabel(%this, %label);
}

// the label, centered in the box
function HudBoxButton::setLabel(%this, %label)
{
    Obj::set(%this, "label", %label);
    %tw = Text::width(%label);
    %l = Control::getId(Obj::get(Obj::get(%this, "text"), "name"));
    %l.position = (Obj::get(%this, "x") + floor((Obj::get(%this, "w") - %tw) / 2)) @ " " @ (Obj::get(%this, "y") + 1);
    HudLabel::setText(Obj::get(%this, "text"), HudText::color(1) @ HudText::escape(%label));
}

// move the button sideways and change its width (the y stays)
function HudBoxButton::resize(%this, %x, %w)
{
    %y = Obj::get(%this, "y");
    Obj::set(%this, "x", %x);
    Obj::set(%this, "w", %w);
    %o = Control::getId(Obj::get(%this, "box"));
    %o.position = %x @ " " @ %y;
    %o.extent = %w @ " 20";
    %c = Control::getId(Obj::get(Obj::get(%this, "button"), "name"));
    %c.position = (%x + 1) @ " " @ (%y + 1);
    %c.extent = (%w - 2) @ " 18";
    HudLabel::setSize(Obj::get(%this, "text"), %w - 4, 16);
    HudBoxButton::setLabel(%this, Obj::get(%this, "label"));
}

function HudBoxButton::getLabel(%this)
{
    return Obj::get(%this, "label");
}

// 1 fills the box green (the one that is chosen), 0 makes it black
// the color of edges, bars and knobs: $HudKit::FrameColor, or green
function HudKit::edgeColor()
{
    %c = HudKit::color($HudKit::FrameColor);
    if (String::len(%c) == 0) {
        return "0.172549 0.6 0.070588";
    }
    return %c;
}

// a filled box with an edge (no edge when %edge is "")
function HudKit::box(%panelName, %name, %x, %y, %w, %h, %fill, %edge)
{
    newObject(%name, FearGui::FGControl, %x, %y, %w, %h);
    HudKit::addChild(%panelName, %name);
    %o = Control::getId(%name);
    %o.opaque = "True";
    %o.fillColor = %fill;
    if (String::len(%edge) > 0) {
        %o.border = "True";
        %o.borderColor = %edge;
    }
}

// the fill of the dark fields (slider tracks, input boxes, off switches) and the light knobs: set
// $HudKit::FieldColor and $HudKit::KnobColor (std.hudtheme does this for you)
function HudKit::fieldColor()
{
    if (String::len($HudKit::FieldColor) == 0) {
        return "0.06 0.06 0.06";
    }
    return HudKit::color($HudKit::FieldColor);
}

// a fill for menus and dialogs that is not the black of the boxes around them: the field color with a third of the
// frame color mixed in, so it takes the tint of the theme. std.hudtheme repaints it when the field or frame changes.
function HudKit::surfaceOf(%field, %frame)
{
    %out = "";
    for (%i = 0; %i < 3; %i++) {
        %v = getWord(%field, %i) + 0.35 * getWord(%frame, %i);
        if (%v > 1) { %v = 1; }
        %out = %out @ %v @ " ";
    }
    return %out;
}

function HudKit::surfaceColor()
{
    return HudKit::surfaceOf(HudKit::fieldColor(), HudKit::edgeColor());
}

// 1 if two "r g b" colors are the same to within a hair
function HudKit::sameColor(%a, %b)
{
    for (%i = 0; %i < 3; %i++) {
        %d = getWord(%a, %i) - getWord(%b, %i);
        if (%d < 0) { %d = 0 - %d; }
        if (%d > 0.012) {
            return 0;
        }
    }
    return 1;
}

// every control below %c with the fill %old gets the fill %new (used to give a menu the surface color)
function HudKit::swapFill(%c, %old, %new)
{
    %count = Group::objectCount(%c);
    for (%i = 0; %i < %count; %i++) {
        %k = Group::getObject(%c, %i);
        if (HudKit::sameColor(%k.fillColor, %old)) {
            %k.fillColor = %new;
        }
        HudKit::swapFill(%k, %old, %new);
    }
}

function HudKit::knobColor()
{
    if (String::len($HudKit::KnobColor) == 0) {
        return "0.9 0.9 0.9";
    }
    return HudKit::color($HudKit::KnobColor);
}

// the fill of a chosen box button or tab: green unless $HudKit::OnColor is set
function HudKit::onColor()
{
    if (String::len($HudKit::OnColor) == 0) {
        return "0 0.27 0.08";
    }
    return HudKit::color($HudKit::OnColor);
}

function HudBoxButton::setOn(%this, %on)
{
    %o = Control::getId(Obj::get(%this, "box"));
    if (%on == 1) {
        %o.fillColor = HudKit::onColor();
    }
    else {
        %o.fillColor = "0 0 0";
    }
}

function HudBoxButton::onClick(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudBoxButton::click(%this, %label)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), Obj::get(%this, "label"));
    }
}

function HudBoxButton::onDestroy(%this)
{
    Obj::set(%this, "fn", "");
    HudLabel::setText(Obj::get(%this, "text"), "");
}
