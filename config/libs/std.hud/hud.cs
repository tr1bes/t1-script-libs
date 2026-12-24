// hud.cs  -  on-screen HUD pieces for classes.
//
// This sits on top of the HUD manager script most T1 setups already load
// (the one with Hud::New, Hud::New::Shaded and Hud::Add). It does not replace
// it. If that script is missing you get a message when a panel is created.
//
// Start with HudBox: a box on screen with text in it. Most HUDs need nothing else.
//
// The library is split into files by kind of control; import("std.hud") loads them all.
//   hud.cs      panels, labels, HudLines, HudBox, text helpers, arrow keys
//   buttons.cs  HudButton, HudBoxButton        layout.cs  HudTabs, HudSplit
//   inputs.cs   HudSlider, HudToggle, HudRadio, HudSegment, HudStepper
//   knobs.cs    HudPad, HudDial, HudColor      native.cs  HudBar, HudInput, HudSelect, HudList
//   grid.cs     HudGrid    tree.cs  HudTree    graph.cs   HudGraph, HudClickMap
//
//   %box = Obj::named("MyHud", "HudBox", 400, 8, 260, 80);
//   HudBox::setText(%box, "hello");
//
//   HudBox::setText(%box, text)    change the text (HudText:: tags work)
//   HudBox::getText(%box)  HudBox::clear(%box)
//   HudBox::show(%box)     HudBox::hide(%box)
//   HudBox::attach(%box)   add it to the play screen right now (rarely needed, see Notes)
//
// A fifth number makes the background clear instead of dark: ..., 200, 40, 0).
//
// For more control there are three smaller pieces HudBox is built from:
//
//   HudPanel   a box on screen            Obj::named("Key", "HudPanel", x, y, w, h, shaded)
//   HudLabel   one block of text in it    Obj::named("Key", "HudLabel", panel, x, y, w, h)
//   HudLines   a stack of lines that      Obj::named("Key", "HudLines", panel, x, y, w, count)
//              scroll like a feed
//
// and a few text helpers:
//
//   HudText::color(2)            "<f2>"   font/color 2, as used in CTFHud
//   HudText::escape(%name)       makes player names safe inside HUD text
//   HudText::image(%path, 3, 3)  "<b3,3:path>"  a bitmap inside text
//
// Running a script again
//   Re-running a script is normal while you fix it, and it must not add a second
//   copy of a HUD to playGui. Give each piece a key with Obj::named (from
//   std.class) and the library keeps track of what is already loaded:
//
//       %box   = Obj::named("MyHud", "HudBox", 400, 8, 260, 160);
//       %panel = Obj::named("MyPanel", "HudPanel", 440, 150, 200, 130, 1);
//       %label = Obj::named("MyPanelText", "HudLabel", %panel, 6, 4, 188, 124);
//
//   Run it again and you get the same box, panel and label back. Nothing is
//   created twice and nothing is added to playGui twice.
//       Obj::isLoaded("MyHud")    is it already there?
//       Obj::find("MyHud")        its id
//   The key is also the GUI object name, so use letters and digits only. Fixed
//   names also let the HUD manager remember where you dragged a panel.
//
//   Functions are redefined on every run, so fixes apply to the running HUD. A
//   panel's or label's size and position are only used the first time; to change
//   them, Obj::destroy the old one first.
//
//   Without a key (Obj::new("HudPanel", ...)) a panel gets a new name every run,
//   which is fine for something you create once.
//
// Notes
//   * HUD objects are never deleted while the game runs (the HUD manager keeps
//     a list of them). Destroying a panel or label hides it and blanks its text.
//   * Panels are added to the play screen by the HUD manager when it opens.
//     A panel adds itself to the play screen when it is created (HudPanel::attach
//     is safe to call again at any time if you ever need to).
//   * Positions are saved and restored by the HUD manager (in
//     $pref::hudPositions, by panel name), and every panel is removed when the
//     game exits.
//   * The manager calls each panel's wake and sleep function by name with no
//     arguments, which is why panels pass HudKit::noop.

$HudKit::lineHeight = 14;

// ------------------------------------------------------------
// Helpers
// ------------------------------------------------------------

// HUD functions the manager calls when the play screen opens or closes.
// Panels do not need them, but the manager insists on a name.
function HudKit::noop()
{
}

function HudKit::check()
{
    if (!isFunction("Hud::New")) {
        echo("std.hud: Hud::New was not found. Load your HUD manager script (Hud.cs) first.");
        return 0;
    }
    return 1;
}

function HudText::color(%n)
{
    return "<f" @ %n @ ">";
}

function HudText::escape(%s)
{
    return String::escapeFormatting(%s);
}

// a bitmap inside text; the two numbers are the offsets CTFHud uses (3,3)
function HudText::image(%path, %x, %y)
{
    if (String::len(%x) == 0) {
        %x = 0;
    }
    if (String::len(%y) == 0) {
        %y = 0;
    }
    return "<b" @ %x @ "," @ %y @ ":" @ %path @ ">";
}

// ------------------------------------------------------------
// HudPanel
// ------------------------------------------------------------
Class::create("HudPanel");

// Obj::new("HudPanel", x, y, width, height, shaded)
// shaded = 1 gives a dark background; leave it off for text only.
// shaded = 2 gives a titled frame: a dark panel with a thin outline inside it and the
// title sitting on the outline's top edge. Place labels inside from y = 22 down. The
// outline is green; change it with HudPanel::setColor(%panel, "r g b"), or set
// $HudKit::FrameColor before the first frame is made.
function HudPanel::init(%this, %x, %y, %w, %h, %shaded)
{
    %name = Obj::newKey();                  // set when made with Obj::named
    if (String::len(%name) == 0) {
        %name = "HudKitPanel" @ %this;
    }
    Obj::set(%this, "name", %name);
    $HudKit::LabelCount[%name] = 0;         // labels start numbering again
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);

    if (!HudKit::check()) {
        return;
    }
    // Hud::New does nothing if a panel with this name already exists, so a
    // re-run reuses the same GUI object.
    if (%shaded == 1 || %shaded == 2) {
        Hud::New(%name, %x, %y, %w, %h, "HudKit::noop", "HudKit::noop", "shaded");
    }
    else {
        Hud::New(%name, %x, %y, %w, %h, "HudKit::noop", "HudKit::noop", "");
    }
    if (Control::getId(%name) == -1) {
        echo("std.hud: the HUD " @ %name @ " was not created (shaded=" @ %shaded @ ").");
    }
    Control::SetVisible(%name, true);
    HudPanel::attach(%this);                // on the play screen straight away
    if (%shaded == 2) {
        HudPanel::makeFrame(%this, %w, %h);
    }
}

function HudPanel::name(%this)
{
    return Obj::get(%this, "name");
}

function HudPanel::show(%this)
{
    %name = Obj::get(%this, "name");
    if (!Control::getVisible(%name)) {
        HudSlider::rearm();                     // leaving a game loses the tick that drags its sliders
    }
    Control::SetVisible(%name, true);
}

// Move the panel to the middle of the screen (the play screen's size and the panel's own).
// Call it when you open the panel; a panel you dragged goes back to the middle.
function HudPanel::center(%this)
{
    %obj = Control::getId(Obj::get(%this, "name"));
    %w = getWord(playGui.extent, 0);
    %h = getWord(playGui.extent, 1);
    %x = floor(%w / 2 - getWord(%obj.extent, 0) / 2);
    %y = floor(%h / 2 - getWord(%obj.extent, 1) / 2);
    %obj.position = %x @ " " @ %y;
}

// Make the panel cover the whole screen (the play screen's size). Call it each time you show
// it, so it fits if the window size changed. With the shaded look (1) it dims what is behind.
function HudPanel::fill(%this)
{
    %obj = Control::getId(Obj::get(%this, "name"));
    %obj.position = "0 0";
    %obj.extent = getWord(playGui.extent, 0) @ " " @ getWord(playGui.extent, 1);
}

// Send the panel to the back of the play screen: every other HUD draws over it and gets the
// clicks first. (The play screen draws its objects in order, and a click goes to the one on top.)
// It takes everything out of playGui and puts it back after this panel, so call it when you show
// the panel, not many times a second.
function HudPanel::toBack(%this)
{
    %handle = $Hud::Huds[Obj::get(%this, "name")];
    removeFromSet(playGui, %handle);
    %count = Group::objectCount(playGui);
    for (%i = 0; %i < %count; %i++) {
        $HudKit::Tail[%i] = Group::getObject(playGui, 0);
        removeFromSet(playGui, $HudKit::Tail[%i]);
    }
    addToSet(playGui, %handle);
    for (%i = 0; %i < %count; %i++) {
        addToSet(playGui, $HudKit::Tail[%i]);
    }
}

function HudPanel::hide(%this)
{
    Control::SetVisible(Obj::get(%this, "name"), false);
}

// Add the panel to the play screen right now. It is never added twice, however
// many times you call it.
function HudPanel::attach(%this)
{
    %name = Obj::get(%this, "name");
    %handle = $Hud::Huds[%name];
    removeFromSet(playGui, %handle);     // so it is never in the set twice
    addToSet(playGui, %handle);
    $HudKit::Attached[%name] = 1;
}

// The extra pieces of a titled frame, each a child of the panel, so the HUD manager
// owns them all: the content outline, and above it a small title box (a tab) whose
// bottom edge sits on the outline's top line. Created once, so running again is safe.
function HudPanel::makeFrame(%this, %w, %h)
{
    %name = Obj::get(%this, "name");
    %outline = %name @ "Outline";
    Obj::set(%this, "outline", %outline);
    Obj::set(%this, "tab", "");
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    if ($HudKit::LabelMade[%outline] != 1) {
        $HudKit::LabelMade[%outline] = 1;
        %color = HudKit::color($HudKit::FrameColor);
        if (String::len(%color) == 0) {
            %color = "0.172549 0.6 0.070588";
        }
        $HudKit::TabColor[%name] = %color;
        $HudKit::PanelList = $HudKit::PanelList @ %name @ " ";       // std.hudtheme repaints these
        %o = newObject(%outline, FearGui::FGControl, 8, 20, %w - 16, %h - 28);
        HudKit::addChild(%name, %outline);
        %o.border = "True";
        %o.borderColor = %color;
        HudKit::own(%o, %outline);
    }
    HudPanel::setTitle(%this, "");
}

// Set the title. The title box grows or shrinks to fit it; a title too long for the panel
// is cut with "...". Panels need a width of at least 150. Needs std.textfit.
function HudPanel::setTitle(%this, %title)
{
    %name = Obj::get(%this, "name");
    %tab = %name @ "Tab";
    %text = %name @ "TabText";
    if (String::len(%title) == 0 && $HudKit::LabelMade[%tab] != 1) {
        return;
    }
    if ($HudKit::LabelMade[%tab] != 1) {
        $HudKit::LabelMade[%tab] = 1;
        %w = Obj::get(%this, "w");
        %shown = Text::fit(%title, %w - 96);
        %tw = Text::width(%shown) + 14;
        %path = "playGui\\" @ %name;
        // The tab, the close box and what is on them are added straight to the panel (not
        // through HudKit::addChild), so a minimize never hides them.
        %t = newObject(%tab, FearGui::FGControl, 24, 2, %tw, 18);
        addToSet(%path, %tab);               // props after adding
        %t.border = "True";
        %t.borderColor = $HudKit::TabColor[%name];
        %t.opaque = "True";
        %t.fillColor = "0 0 0";
        HudKit::own(%t, %tab);
        newObject(%text, FearGuiFormattedText, 32, 2, %tw - 10, 16);   // 7 pixels each side (checked on screen)
        addToSet(%path, %text);
        // the close box: top right, bottom edge on the outline's top line, right edge
        // lined up with the outline's right edge
        %cx = %w - 8 - 22;
        %x = newObject(%name @ "CloseBox", FearGui::FGControl, %cx, 2, 22, 18);
        addToSet(%path, %name @ "CloseBox");
        %x.border = "True";
        %x.borderColor = $HudKit::TabColor[%name];
        %x.opaque = "True";
        %x.fillColor = "0 0 0";
        HudKit::own(%x, %name @ "CloseBox");
        newObject(%name @ "CloseX", FearGuiFormattedText, %cx + 8, 1, 12, 16);   // the x sits 2 pixels higher than the -
        addToSet(%path, %name @ "CloseX");
        Control::SetValue(%name @ "CloseX", HudText::color(2) @ "x");
        // the minimize box (-), just left of the close box
        %mx = %cx - 22;
        %m = newObject(%name @ "MinBox", FearGui::FGControl, %mx, 2, 22, 18);
        addToSet(%path, %name @ "MinBox");
        %m.border = "True";
        %m.borderColor = $HudKit::TabColor[%name];
        %m.opaque = "True";
        %m.fillColor = "0 0 0";
        HudKit::own(%m, %name @ "MinBox");
        newObject(%name @ "MinText", FearGuiFormattedText, %mx + 8, 3, 12, 16);
        addToSet(%path, %name @ "MinText");
        Control::SetValue(%name @ "MinText", HudText::color(2) @ "-");
        // the click layers go on top: - (minimize) and x (close)
        %b = newObject(%name @ "TabBtn", FearGui::FGUniversalButton, %mx + 1, 3, 20, 16);
        addToSet(%path, %name @ "TabBtn");
        %b.active = "True";
        %b.consoleCommand = "HudPanel::toggle(" @ %this @ ");";
        %c = newObject(%name @ "TabClose", FearGui::FGUniversalButton, %cx + 1, 3, 20, 16);
        addToSet(%path, %name @ "TabClose");
        %c.active = "True";
        %c.consoleCommand = "HudPanel::close(" @ %this @ ");";
        $HudKit::TabWidth[%name] = %tw;
    }
    Obj::set(%this, "tab", %text);
    Obj::set(%this, "title", %title);
    HudPanel::fitTitle(%this);
}

// fit the title box to the title and the panel's width: when the title changes and
// when the panel is resized, so a title set before the panel got its size shows in full
function HudPanel::fitTitle(%this)
{
    %name = Obj::get(%this, "name");
    if ($HudKit::LabelMade[%name @ "Tab"] != 1) {
        return;
    }
    %shown = Text::fit(Obj::get(%this, "title"), Obj::get(%this, "w") - 96);
    Obj::set(%this, "titleShown", %shown);   // what the tab shows (formatted text cannot be read back)
    %tw = Text::width(%shown) + 14;
    %t = Control::getId(%name @ "Tab");
    %t.extent = %tw @ " 18";
    %x = Control::getId(%name @ "TabText");
    %x.extent = (%tw - 10) @ " 16";
    Control::SetValue(%name @ "TabText", HudText::color(2) @ HudText::escape(%shown));
}

// Minimize: hide everything in the panel but the title tab. Click the - box to toggle,
// or call these yourself. A panel that is shown again with HudPanel::show keeps its state.
function HudPanel::collapse(%this)
{
    HudPanel::setOpen(%this, 0);
}

function HudPanel::expand(%this)
{
    HudPanel::setOpen(%this, 1);
}

function HudPanel::toggle(%this)
{
    HudPanel::setOpen(%this, Obj::get(%this, "collapsed") == 1);
}

function HudPanel::setOpen(%this, %open)
{
    %name = Obj::get(%this, "name");
    if (%open == 1) {
        Obj::set(%this, "collapsed", 0);
    }
    else {
        Obj::set(%this, "collapsed", 1);
    }
    %n = $HudKit::KidCount[%name];
    for (%i = 0; %i < %n; %i++) {
        %kid = $HudKit::Kid[%name @ "_" @ %i];
        Control::SetVisible(%kid, %open == 1 && HudKit::onPage(%name, %kid));
    }
    Control::SetVisible(%name @ "Outline", %open == 1);
    // the shaded background shrinks to the title row when minimized, and grows back
    %c = Control::getId(%name);
    if (%open == 1) {
        %c.extent = Obj::get(%this, "w") @ " " @ Obj::get(%this, "h");
    }
    else {
        %c.extent = Obj::get(%this, "w") @ " 22";
    }
}

// The x in the top right corner. It hides the panel, then calls your function if you set one with
// HudPanel::onClose(%panel, "Function", arg); the function gets (arg).
function HudPanel::onClose(%this, %fn, %arg)
{
    Obj::set(%this, "closeFn", %fn);
    Obj::set(%this, "closeArg", %arg);
}

function HudPanel::close(%this)
{
    HudPanel::hide(%this);
    %fn = Obj::get(%this, "closeFn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "closeArg"));
    }
}

// Change the color of a frame's outline: HudPanel::setColor(%panel, "0.2 0.7 1").
// Each number is 0 to 1: red, green, blue.
function HudPanel::setColor(%this, %rgb)
{
    %rgb = HudKit::color(%rgb);
    %o = Control::getId(Obj::get(%this, "outline"));
    %o.borderColor = %rgb;
    $HudKit::TabColor[Obj::get(%this, "name")] = %rgb;
    %t = Control::getId(Obj::get(%this, "name") @ "Tab");
    if (%t != -1) {
        %t.borderColor = %rgb;
    }
    %m = Control::getId(Obj::get(%this, "name") @ "MinBox");
    if (%m != -1) {
        %m.borderColor = %rgb;
    }
    %x = Control::getId(Obj::get(%this, "name") @ "CloseBox");
    if (%x != -1) {
        %x.borderColor = %rgb;
    }
}

// ------------------------------------------------------------
// A panel the user can resize: HudPanel::resizable adds a grip in the bottom right corner
// ------------------------------------------------------------
//   HudPanel::resizable(%panel, 200, 120);               // smallest width and height
//   HudPanel::onResize(%panel, "MyMod::fit", arg);       // MyMod::fit(arg, width, height)
//   HudPanel::setSize(%panel, 300, 200);                 // from a script
// Drag the grip to make the panel bigger or smaller. The frame, the title boxes and the panel itself
// follow; what is inside does not move by itself, so your onResize function sets the sizes of
// labels (HudLabel::setSize) and splits (HudSplit::setBounds). Needs a titled frame (shaded 2).
// The grip is an empty HudCtrl. The game keeps a dragged HudCtrl inside its parent, so the grip sits
// 12 pixels in from the corner and the panel is always made 12 pixels larger than that: pulling the
// grip to the edge of the panel makes the panel grow, and the grip stays under the mouse.
function HudPanel::resizable(%this, %minW, %minH)
{
    %name = Obj::get(%this, "name");
    Obj::set(%this, "minW", %minW);
    Obj::set(%this, "minH", %minH);
    if (!HudKit::check()) {
        return;
    }
    %w = Obj::get(%this, "w");
    %h = Obj::get(%this, "h");
    if ($HudKit::LabelMade[%name @ "Grip"] != 1) {
        $HudKit::LabelMade[%name @ "Grip"] = 1;
        HudKit::box(%name, %name @ "GripMark", %w - 24, %h - 24, 12, 12, HudKit::fieldColor(), HudKit::edgeColor());
        newObject(%name @ "Grip", FearGui::HudCtrl, %w - 24, %h - 24, 12, 12);
        HudKit::addChild(%name, %name @ "Grip");
    }
    Obj::set(%this, "grab", (%w - 24) @ " " @ (%h - 24));
    if ($HudKit::GripIn[%this] != 1) {
        $HudKit::GripIn[%this] = 1;
        $HudKit::Grip[$HudKit::GripN + 0] = %this;
        $HudKit::GripN = $HudKit::GripN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
}

function HudPanel::onResize(%this, %fn, %arg)
{
    Obj::set(%this, "sizeFn", %fn);
    Obj::set(%this, "sizeArg", %arg);
}

// make the panel this size (kept between the smallest size and the screen's) and move its grip
function HudPanel::setSize(%this, %w, %h)
{
    %name = Obj::get(%this, "name");
    Obj::set(%this, "drag", 0);
    HudPanel::applySize(%this, %w, %h);
    if (Obj::get(%this, "w") != "" && $HudKit::LabelMade[%name @ "Grip"] == 1) {
        %pos = (Obj::get(%this, "w") - 24) @ " " @ (Obj::get(%this, "h") - 24);
        Control::getId(%name @ "Grip").position = %pos;
        Obj::set(%this, "grab", %pos);
    }
}

// the new size: the panel, its frame, its title boxes and the title; then your onResize function
function HudPanel::applySize(%this, %w, %h)
{
    %name = Obj::get(%this, "name");
    %minW = Obj::get(%this, "minW");
    %minH = Obj::get(%this, "minH");
    if (String::len(%minW) == 0) { %minW = 150; }
    if (String::len(%minH) == 0) { %minH = 60; }
    %w = floor(%w);
    %h = floor(%h);
    if (%w < %minW) { %w = %minW; }
    if (%h < %minH) { %h = %minH; }
    if (%w > getWord(playGui.extent, 0)) { %w = getWord(playGui.extent, 0); }
    if (%h > getWord(playGui.extent, 1)) { %h = getWord(playGui.extent, 1); }
    if (%w == Obj::get(%this, "w") && %h == Obj::get(%this, "h")) {
        return;
    }
    Obj::set(%this, "w", %w);
    Obj::set(%this, "h", %h);
    %c = Control::getId(%name);
    if (Obj::get(%this, "collapsed") == 1) {
        %c.extent = %w @ " 22";
    }
    else {
        %c.extent = %w @ " " @ %h;
    }
    Control::getId(%name @ "Outline").extent = (%w - 16) @ " " @ (%h - 28);
    %cx = %w - 8 - 22;
    Control::getId(%name @ "CloseBox").position = %cx @ " 2";
    Control::getId(%name @ "CloseX").position = (%cx + 8) @ " 1";
    Control::getId(%name @ "TabClose").position = (%cx + 1) @ " 3";
    Control::getId(%name @ "MinBox").position = (%cx - 22) @ " 2";
    Control::getId(%name @ "MinText").position = (%cx - 22 + 8) @ " 3";
    Control::getId(%name @ "TabBtn").position = (%cx - 22 + 1) @ " 3";
    HudPanel::fitTitle(%this);
    %fn = Obj::get(%this, "sizeFn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "sizeArg"), %w, %h);
    }
}

// the grip was dragged to %pos: the panel's size is that plus 24
function HudPanel::gripped(%this, %pos)
{
    Obj::set(%this, "grab", %pos);
    HudPanel::applySize(%this, getWord(%pos, 0) + 24, getWord(%pos, 1) + 24);
    %m = Control::getId(Obj::get(%this, "name") @ "GripMark");
    %m.position = %pos;
}

// Add a picture to a panel: a bitmap control (resource tag %tag, for example "IDBMP_MY_PIC"),
// clear at first. Show it with HudKit::alpha; stretch it with HudKit::fit; change what it
// shows with HudKit::image. It does not set "transparent": with that on, a changed picture
// stops showing at a low alpha.
function HudKit::picture(%panelName, %name, %tag)
{
    newObject(%name, FearGui::FGBitmapCtrl, 0, 0, 800, 600);
    HudKit::addChild(%panelName, %name);
    %f = Control::getId(%name);
    %f.alpha = "0";
    HudKit::image(%name, %tag);
}

// Change the picture a bitmap control shows: HudKit::image("MyFade", "IDBMP_OTHER"). The tag
// goes through a variable first, because the game wants a plain string here.
function HudKit::image(%name, %tag)
{
    %f = Control::getId(%name);
    %f.bmpTag = %tag;
}

// A picture over the whole game view, behind every HUD, so the HUDs stay bright and clickable.
// HudKit::overlay("Dim", "IDBMP_DIM_PIC", 0.4) shows it (the first call makes it) and calling it
// again changes the picture or the alpha; HudKit::overlayOff("Dim") hides it. Call it from a
// function that runs after the game has started, not while the script is loading.
function HudKit::overlay(%name, %tag, %alpha)
{
    %panel = Obj::named(%name @ "Panel", "HudPanel", 0, 0, 800, 600, 0);
    if ($HudKit::OverlayMade[%name] != 1) {
        $HudKit::OverlayMade[%name] = 1;
        HudKit::picture(%name @ "Panel", %name @ "Image", %tag);
    }
    HudPanel::fill(%panel);
    HudKit::image(%name @ "Image", %tag);
    HudKit::fit(%name @ "Image");
    HudKit::alpha(%name @ "Image", %alpha);
    HudPanel::show(%panel);
    HudPanel::toBack(%panel);
}

function HudKit::overlayOff(%name)
{
    HudPanel::hide(Obj::named(%name @ "Panel"));
}

// Stretch a control over the whole play screen, at the screen's size right now.
function HudKit::fit(%name)
{
    %f = Control::getId(%name);
    %f.position = "0 0";
    %f.extent = playGui.extent;
}

// A color for a control's fillColor or borderColor. Give a hex color ("#f08020" or "f08020") or
// a Tribes color ("0.94 0.5 0.12", returned as it is); you get the Tribes "r g b" back.
function HudKit::color(%in)
{
    if (String::getSubStr(%in, 0, 1) == "#") {
        %in = String::getSubStr(%in, 1, 6);
    }
    if (String::len(%in) != 6) {
        return %in;
    }
    %r = HudKit::byte(String::getSubStr(%in, 0, 2)) / 255;
    %g = HudKit::byte(String::getSubStr(%in, 2, 2)) / 255;
    %b = HudKit::byte(String::getSubStr(%in, 4, 2)) / 255;
    return %r @ " " @ %g @ " " @ %b;
}

// The other way: a Tribes color ("0.94 0.5 0.12") as hex ("f08020").
function HudKit::hex(%rgb)
{
    %out = "";
    for (%i = 0; %i < 3; %i++) {
        %v = floor(getWord(%rgb, %i) * 255 + 0.5);
        %out = %out @ String::getSubStr("0123456789abcdef", floor(%v / 16), 1) @ String::getSubStr("0123456789abcdef", %v % 16, 1);
    }
    return %out;
}

// two hex digits as a number from 0 to 255
function HudKit::byte(%two)
{
    %n = 0;
    for (%i = 0; %i < 2; %i++) {
        %c = String::getSubStr(%two, %i, 1);
        %d = String::findSubStr("0123456789abcdef", %c);
        if (%d < 0) {
            %d = 10 + String::findSubStr("ABCDEF", %c);
        }
        %n = %n * 16 + %d;
    }
    return %n;
}

// Set how see-through any control is: 0 is invisible, 1 is solid. Works on a picture
// (FGBitmapCtrl) you added to a panel; give its name, the way HudKit::addChild does.
function HudKit::alpha(%name, %value)
{
    Control::getId(%name).alpha = %value;
}

// Add a child (a label) to a panel. A panel that is on the play screen is found by
// its full path (playGui\Name), the way FlappyBird adds to its container; one that
// is not yet on the screen is found by its plain name.
function HudKit::addChild(%panelName, %child)
{
    if ($HudKit::IsTab[%panelName] == 1) {
        addToSet(Control::getId(%panelName), %child);       // inside the tab's own area
        return;
    }
    %n = $HudKit::KidCount[%panelName] + 0;
    $HudKit::Kid[%panelName @ "_" @ %n] = %child;
    $HudKit::KidCount[%panelName] = %n + 1;
    if ($HudKit::Attached[%panelName] == 1) {
        addToSet("playGui\\" @ %panelName, %child);
    }
    else {
        Hud::Add(%panelName, %child);
    }
}

function HudPanel::onDestroy(%this)
{
    HudPanel::hide(%this);
}

// ------------------------------------------------------------
// HudLabel
// ------------------------------------------------------------
Class::create("HudLabel");

// Obj::new("HudLabel", panel, x, y, width, height)
function HudLabel::init(%this, %panel, %x, %y, %w, %h)
{
    %panelName = Obj::get(%panel, "name");
    %name = Obj::newKey();                  // set when made with Obj::named
    if (String::len(%name) == 0) {
        %n = $HudKit::LabelCount[%panelName];
        $HudKit::LabelCount[%panelName] = %n + 1;
        %name = %panelName @ "L" @ %n;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);

    if (!HudKit::check()) {
        return;
    }
    // create the GUI label only once
    if ($HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        newObject(%name, FearGuiFormattedText, %x, %y, %w, %h);
        HudKit::addChild(%panelName, %name);
    }
}

// Text can use the color and bitmap tags from HudText::.
function HudLabel::setText(%this, %text)
{
    Obj::set(%this, "text", %text);
    Control::SetValue(Obj::get(%this, "name"), %text);
}

// make the label this wide and high (a label's text wraps at its width)
function HudLabel::setSize(%this, %w, %h)
{
    Control::getId(Obj::get(%this, "name")).extent = %w @ " " @ %h;
}

function HudLabel::getText(%this)
{
    return Obj::get(%this, "text");
}

function HudLabel::clear(%this)
{
    HudLabel::setText(%this, "");
}

function HudLabel::onDestroy(%this)
{
    HudLabel::clear(%this);
}

// ------------------------------------------------------------
// Keys for a panel: anything that can be changed with the arrow keys registers here, in the order
// it was made. HudPanel::arrow(%panel, dir) picks (up, down) and changes (left, right) them.
// ------------------------------------------------------------

// HudKit::keyItem(%panel, %item, "Step::fn", "Mark::fn"): Step::fn(%item, 1 or -1) changes it,
// Mark::fn(%item, 1 or 0) shows whether it is picked. %panel may be a tab.
// An item with rows of its own (a grid) passes a fifth "Up::fn": Up::fn(%item, -1 or 1) runs on up and
// down while it is picked and returns 1 if it used the key (0 at its first or last row: the next item is picked).
function HudKit::keyItem(%panel, %item, %stepFn, %markFn, %vertFn)
{
    %in = Obj::get(%panel, "name");
    %top = %panel;
    if ($HudKit::IsTab[%in] == 1) {
        %top = Obj::get(%panel, "panel");
    }
    %tn = Obj::get(%top, "name");
    %n = $HudKit::KeyN[%tn] + 0;
    for (%i = 0; %i < %n; %i++) {
        if ($HudKit::KeyItem[%tn @ "_" @ %i] == %item) {
            return;                         // running the script again adds nothing twice
        }
    }
    $HudKit::KeyItem[%tn @ "_" @ %n] = %item;
    $HudKit::KeyIn[%tn @ "_" @ %n] = %in;
    $HudKit::KeyStep[%tn @ "_" @ %n] = %stepFn;
    $HudKit::KeyMark[%tn @ "_" @ %n] = %markFn;
    $HudKit::KeyVert[%tn @ "_" @ %n] = %vertFn;
    $HudKit::KeyTop[%item] = %tn;
    $HudKit::KeyN[%tn] = %n + 1;
}

// make %item the picked one of its panel (a click on it does this)
function HudKit::keyPick(%item)
{
    %tn = $HudKit::KeyTop[%item];
    for (%i = 0; %i < $HudKit::KeyN[%tn]; %i++) {
        if ($HudKit::KeyItem[%tn @ "_" @ %i] == %item) {
            HudKit::keyMarkAt(%tn, %i);
        }
    }
}

function HudKit::keyMarkAt(%tn, %i)
{
    %old = $HudKit::KeyPick[%tn];
    if (String::len(%old) > 0 && %old != %i) {
        Fn::call($HudKit::KeyMark[%tn @ "_" @ %old], $HudKit::KeyItem[%tn @ "_" @ %old], 0);
    }
    $HudKit::KeyPick[%tn] = %i;
    Fn::call($HudKit::KeyMark[%tn @ "_" @ %i], $HudKit::KeyItem[%tn @ "_" @ %i], 1);
}

// is item %i on the page (tab) that is showing?
function HudKit::keyShown(%tn, %i)
{
    return HudKit::onPage(%tn, $HudKit::KeyIn[%tn @ "_" @ %i]);
}

// the arrow keys for a panel: up and down pick, left and right change. "" just marks the first.
function HudPanel::arrow(%panel, %dir)
{
    %tn = Obj::get(%panel, "name");
    %n = $HudKit::KeyN[%tn] + 0;
    if (%n == 0) {
        return;
    }
    %at = $HudKit::KeyPick[%tn];
    if (String::len(%at) == 0 || !HudKit::keyShown(%tn, %at)) {
        // nothing picked on this tab yet: start at its first item
        for (%i = %n - 1; %i >= 0; %i--) {
            if (HudKit::keyShown(%tn, %i)) { %first = %i; }
        }
        if (String::len(%first) == 0) {
            return;
        }
        HudKit::keyMarkAt(%tn, %first);
        if (%dir == "up" || %dir == "down" || %dir == "") {
            return;
        }
        %at = %first;
    }
    if (%dir == "up" || %dir == "down") {
        %by = 1;
        if (%dir == "up") { %by = -1; }
        %vert = $HudKit::KeyVert[%tn @ "_" @ %at];
        if (String::len(%vert) > 0) {
            if (Fn::call(%vert, $HudKit::KeyItem[%tn @ "_" @ %at], %by) == 1) {
                return;                     // the item moved inside itself (a grid's rows)
            }
        }
        %i = %at;
        for (%k = 0; %k < %n; %k++) {
            %i = (%i + %by + %n) % %n;
            if (HudKit::keyShown(%tn, %i)) {
                HudKit::keyMarkAt(%tn, %i);
                return;
            }
        }
        return;
    }
    if (%dir == "left") {
        Fn::call($HudKit::KeyStep[%tn @ "_" @ %at], $HudKit::KeyItem[%tn @ "_" @ %at], -1);
    }
    if (%dir == "right") {
        Fn::call($HudKit::KeyStep[%tn @ "_" @ %at], $HudKit::KeyItem[%tn @ "_" @ %at], 1);
    }
}

// ------------------------------------------------------------
// HudLines: a stack of lines that scroll like a feed
// ------------------------------------------------------------
Class::create("HudLines");

// Obj::new("HudLines", panel, x, y, width, lineCount)
// Newest line at the bottom. Line height comes from $HudKit::lineHeight.
function HudLines::init(%this, %panel, %x, %y, %w, %count)
{
    %key = Obj::newKey();                   // read first: the labels below use keys too
    if (String::len(%key) == 0) {
        %key = "HudKitLines" @ %this;
    }
    Obj::set(%this, "count", %count);
    %lh = $HudKit::lineHeight;
    for (%i = 0; %i < %count; %i++) {
        %ly = %y + (%i * %lh);
        %label = Obj::named(%key @ "L" @ %i, "HudLabel", %panel, %x, %ly, %w, %lh);
        Obj::set(%this, "label" @ %i, %label);
        Obj::set(%this, "text" @ %i, "");
    }
}

// add a line at the bottom; older lines move up
function HudLines::push(%this, %text)
{
    %n = Obj::get(%this, "count");
    for (%i = 0; %i < %n - 1; %i++) {
        %next = %i + 1;
        Obj::set(%this, "text" @ %i, Obj::get(%this, "text" @ %next));
    }
    %last = %n - 1;
    Obj::set(%this, "text" @ %last, %text);
    HudLines::redraw(%this);
}

// add a line that disappears after %seconds
function HudLines::pushFading(%this, %text, %seconds)
{
    HudLines::push(%this, %text);
    // Schedule::Add drops an earlier call with the same text, so every line gets its own tag
    $HudLines::Seq++;
    Schedule::Add("HudLines::expire(" @ %this @ ");", %seconds, "HudLines" @ $HudLines::Seq);
}

// remove the oldest line still showing
function HudLines::expire(%this)
{
    if (Str::isEmpty(Obj::className(%this))) {
        return;
    }
    %n = Obj::get(%this, "count");
    for (%i = 0; %i < %n; %i++) {
        if (!Str::isEmpty(Obj::get(%this, "text" @ %i))) {
            Obj::set(%this, "text" @ %i, "");
            HudLines::redraw(%this);
            return;
        }
    }
}

function HudLines::clear(%this)
{
    %n = Obj::get(%this, "count");
    for (%i = 0; %i < %n; %i++) {
        Obj::set(%this, "text" @ %i, "");
    }
    HudLines::redraw(%this);
}

function HudLines::redraw(%this)
{
    %n = Obj::get(%this, "count");
    for (%i = 0; %i < %n; %i++) {
        %label = Obj::get(%this, "label" @ %i);
        HudLabel::setText(%label, Obj::get(%this, "text" @ %i));
    }
}

function HudLines::onDestroy(%this)
{
    HudLines::clear(%this);
}

// ------------------------------------------------------------
// HudBox: a panel with one block of text in it
// ------------------------------------------------------------
Class::create("HudBox");

// Obj::named("MyHud", "HudBox", x, y, width, height, shaded)
// shaded is 2 (the framed look: outline, title, - and x) unless you pass 1 (a plain dark
// box) or 0 (no background). Width and height are the size of the whole window; the text
// area is inside the frame, 28 pixels down and 14 in from each side. Framed boxes need a
// width of at least 150. The title starts as the key; change it with HudBox::setTitle.
// The GUI objects are named after the key: MyHudPanel and MyHudText.
function HudBox::init(%this, %x, %y, %w, %h, %shaded)
{
    %key = Obj::newKey();                   // read first: the objects below use keys too
    if (String::len(%key) == 0) {
        %key = "HudKitBox" @ %this;
    }
    if (String::len(%shaded) == 0) {
        %shaded = 2;
    }
    %panel = Obj::named(%key @ "Panel", "HudPanel", %x, %y, %w, %h, %shaded);
    if (%shaded == 2) {
        HudPanel::setTitle(%panel, %key);
        %label = Obj::named(%key @ "Text", "HudLabel", %panel, 14, 28, %w - 28, %h - 42);
    }
    else {
        %label = Obj::named(%key @ "Text", "HudLabel", %panel, 4, 3, %w - 8, %h - 6);
    }
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "label", %label);
}

// the text on the title tab (framed boxes only)
function HudBox::setTitle(%this, %title)
{
    HudPanel::setTitle(Obj::get(%this, "panel"), %title);
}

function HudBox::setText(%this, %text)
{
    HudLabel::setText(Obj::get(%this, "label"), %text);
}

function HudBox::getText(%this)
{
    return HudLabel::getText(Obj::get(%this, "label"));
}

function HudBox::clear(%this)
{
    HudLabel::clear(Obj::get(%this, "label"));
}

function HudBox::show(%this)
{
    HudPanel::expand(Obj::get(%this, "panel"));      // a minimized box comes back open
    HudPanel::show(Obj::get(%this, "panel"));
}

function HudBox::hide(%this)
{
    HudPanel::hide(Obj::get(%this, "panel"));
}

// Add the box to the play screen right now. A box already does this when it is
// created, so you rarely need it. Safe to call any time.
function HudBox::attach(%this)
{
    HudPanel::attach(Obj::get(%this, "panel"));
}

function HudBox::onDestroy(%this)
{
    Obj::destroy(Obj::get(%this, "label"));
    Obj::destroy(Obj::get(%this, "panel"));
}
