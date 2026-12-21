// hud.cs  -  on-screen HUD pieces for classes.
//
// This sits on top of the HUD manager script most T1 setups already load
// (the one with Hud::New, Hud::New::Shaded and Hud::Add). It does not replace
// it. If that script is missing you get a message when a panel is created.
//
// Start with HudBox: a box on screen with text in it. Most HUDs need nothing else.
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
    Control::SetVisible(Obj::get(%this, "name"), true);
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
        %o = newObject(%outline, FearGui::FGControl, 8, 20, %w - 16, %h - 28);
        HudKit::addChild(%name, %outline);
        %o.border = "True";
        %o.borderColor = %color;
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
    // fit the title box to the text, every time the title changes
    %shown = Text::fit(%title, Obj::get(%this, "w") - 96);
    %tw = Text::width(%shown) + 14;
    %t = Control::getId(%tab);
    %t.extent = %tw @ " 18";
    %x = Control::getId(%text);
    %x.extent = (%tw - 10) @ " 16";
    Control::SetValue(%text, HudText::color(2) @ HudText::escape(%shown));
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
        HudKit::box(%name, %name @ "GripMark", %w - 24, %h - 24, 12, 12, "0.06 0.06 0.06", HudKit::edgeColor());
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

// the new size: the panel, its frame and its title boxes; then your onResize function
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
// HudLines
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
        HudKit::box(%pn, %name @ "T", %x, %y + 6, %w, 6, "0.06 0.06 0.06", %edge);
        HudKit::box(%pn, %name @ "F", %x + 1, %y + 7, 1, 4, %edge, "");
        HudKit::box(%pn, %name @ "K", %x, %y + 1, 7, 16, %edge, "0.9 0.9 0.9");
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
function HudSlider::tick()
{
    if (!isCursorOn(MainWindow)) {
        schedule("HudSlider::tick();", 0.03);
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
    schedule("HudSlider::tick();", 0.03);
}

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
// HudGrid: a table with a header row, sorting, a picked row and a scroll bar
// ------------------------------------------------------------
//   %g = Obj::named("Players", "HudGrid", %panel, 10, 30, 300, 12);   // 12 rows show at once
//   HudGrid::addColumn(%g, "Name", 160);
//   HudGrid::addColumn(%g, "Score", 60, "right");
//   HudGrid::addRow(%g, "Link", 12);
//   HudGrid::onSelect(%g, "MyMod::picked", arg);                        // MyMod::picked(arg, row)
// Click a heading to sort by it (again to reverse it), click a row to pick it, drag the bar or click
// above or below it to scroll. In a panel opened with KeyMenu::claimPanel, up and down move the picked
// row and left and right go a page. Add every column before the first row: the rows are made after
// the headings, and a heading made later would sit on top of the row buttons and swallow their clicks.
// Only the rows that show have controls; the data is kept in $HudGrid::Cell and drawn from there.
// Rows are numbered in the order they were added and keep that number when the grid is sorted.
Class::create("HudGrid");

function HudGrid::init(%this, %panel, %x, %y, %w, %rows)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitGrid" @ %this;
    }
    if (%rows < 1) {
        %rows = 10;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "rows", %rows);
    Obj::set(%this, "cols", 0);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "at", -1);              // the picked row's place on screen order, -1 for none
    Obj::set(%this, "sel", -1);             // the picked row's number
    Obj::set(%this, "sortCol", -1);
    if ($HudKit::GridIn[%this] != 1) {
        $HudKit::GridIn[%this] = 1;
        $HudKit::Grid[$HudKit::GridN + 0] = %this;
        $HudKit::GridN = $HudKit::GridN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    HudKit::keyItem(%panel, %this, "HudGrid::page", "HudGrid::mark", "HudGrid::upDown");
}

// a column: its heading, its width in pixels and "left" (the default), "center" or "right".
// Adding a column with a heading that is already there changes that column instead.
function HudGrid::addColumn(%this, %title, %w, %align)
{
    %c = HudGrid::find(%this, %title);
    if (%c == -1) {
        %c = Obj::get(%this, "cols");
        Obj::set(%this, "cols", %c + 1);
    }
    if (String::len(%align) == 0) {
        %align = "left";
    }
    $HudGrid::Head[%this @ "_" @ %c] = %title;
    $HudGrid::ColW[%this @ "_" @ %c] = %w;
    $HudGrid::Align[%this @ "_" @ %c] = %align;
    return %c;
}

// the column with heading %title, or -1
function HudGrid::find(%this, %title)
{
    %n = Obj::get(%this, "cols");
    for (%i = 0; %i < %n; %i++) {
        if ($HudGrid::Head[%this @ "_" @ %i] == %title) {
            return %i;
        }
    }
    return -1;
}

// a column given by its heading or its number
function HudGrid::col(%this, %c)
{
    %i = HudGrid::find(%this, %c);
    if (%i == -1) {
        return %c;
    }
    return %i;
}

// a row at the bottom, one value per column (up to 8). Returns its row number.
function HudGrid::addRow(%this, %a0, %a1, %a2, %a3, %a4, %a5, %a6, %a7)
{
    %r = Obj::get(%this, "n");
    Obj::set(%this, "n", %r + 1);
    Obj::set(%this, "dirty", 1);
    $HudGrid::All[%this @ "_" @ %r] = %r;
    %k = %this @ "_" @ %r @ "_";
    $HudGrid::Cell[%k @ 0] = %a0;
    $HudGrid::Cell[%k @ 1] = %a1;
    $HudGrid::Cell[%k @ 2] = %a2;
    $HudGrid::Cell[%k @ 3] = %a3;
    $HudGrid::Cell[%k @ 4] = %a4;
    $HudGrid::Cell[%k @ 5] = %a5;
    $HudGrid::Cell[%k @ 6] = %a6;
    $HudGrid::Cell[%k @ 7] = %a7;
    HudGrid::later(%this);
    return %r;
}

// change one value; a row number past the end adds empty rows up to it
function HudGrid::setCell(%this, %row, %col, %text)
{
    %n = Obj::get(%this, "n");
    Obj::set(%this, "dirty", 1);
    for (%r = %n; %r <= %row; %r++) {
        $HudGrid::All[%this @ "_" @ %r] = %r;
        for (%c = 0; %c < 8; %c++) {
            $HudGrid::Cell[%this @ "_" @ %r @ "_" @ %c] = "";
        }
    }
    if (%row >= %n) {
        Obj::set(%this, "n", %row + 1);
    }
    $HudGrid::Cell[%this @ "_" @ %row @ "_" @ HudGrid::col(%this, %col)] = %text;
    HudGrid::later(%this);
}

function HudGrid::getCell(%this, %row, %col)
{
    return $HudGrid::Cell[%this @ "_" @ %row @ "_" @ HudGrid::col(%this, %col)];
}

function HudGrid::count(%this)
{
    return Obj::get(%this, "n");
}

// remove every row (the columns stay)
function HudGrid::clear(%this)
{
    Obj::set(%this, "n", 0);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "at", -1);
    Obj::set(%this, "sel", -1);
    Obj::set(%this, "sortCol", -1);
    Obj::set(%this, "dirty", 1);
    HudGrid::later(%this);
}

// HudGrid::onSelect(%g, "MyMod::picked", arg): MyMod::picked(arg, row) runs when a click or a key picks a row
function HudGrid::onSelect(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// the picked row's number, or -1
function HudGrid::selected(%this)
{
    return Obj::get(%this, "sel");
}

// pick a row by its number (-1 for none) and scroll to it. This does not call the onSelect function.
function HudGrid::select(%this, %row)
{
    %p = HudGrid::placeOf(%this, %row);
    Obj::set(%this, "at", %p);
    Obj::set(%this, "sel", -1);
    if (%p >= 0) {
        Obj::set(%this, "sel", %row);
        HudGrid::show(%this, %p);
    }
    HudGrid::refresh(%this);
}

// where row %row is in the shown order, or -1
function HudGrid::placeOf(%this, %row)
{
    %n = HudGrid::vn(%this);
    for (%p = 0; %p < %n; %p++) {
        if ($HudGrid::Order[%this @ "_" @ %p] == %row) {
            return %p;
        }
    }
    return -1;
}

// scroll so that the row at place %top is the first one showing
function HudGrid::scrollTo(%this, %top)
{
    Obj::set(%this, "top", %top);
    HudGrid::refresh(%this);
}

// sort by a column (heading or number), "up" (a to z, lowest first) or "down". A column that holds only
// numbers sorts as numbers. The picked row stays picked.
function HudGrid::sort(%this, %col, %dir)
{
    %c = HudGrid::col(%this, %col);
    if (%dir != "down") {
        %dir = "up";
    }
    %mode = 0;
    if (HudGrid::numbers(%this, %c)) {
        %mode = 2;
    }
    %n = Obj::get(%this, "n");
    for (%i = 1; %i < %n; %i++) {           // insertion sort: equal rows keep their order
        %key = $HudGrid::All[%this @ "_" @ %i];
        %kv = $HudGrid::Cell[%this @ "_" @ %key @ "_" @ %c];
        %j = %i - 1;
        %go = 1;
        for (%k = 0; %k <= %i && %go == 1; %k++) {
            if (%j < 0) {
                %go = 0;
            }
            else {
                %cur = $HudGrid::All[%this @ "_" @ %j];
                %cv = $HudGrid::Cell[%this @ "_" @ %cur @ "_" @ %c];
                if (%dir == "down") {
                    %first = List::goesBefore(%cv, %kv, %mode);
                }
                else {
                    %first = List::goesBefore(%kv, %cv, %mode);
                }
                if (%first == 1) {
                    $HudGrid::All[%this @ "_" @ (%j + 1)] = %cur;
                    %j--;
                }
                else {
                    %go = 0;
                }
            }
        }
        $HudGrid::All[%this @ "_" @ (%j + 1)] = %key;
    }
    Obj::set(%this, "dirty", 1);
    Obj::set(%this, "sortCol", %c);
    Obj::set(%this, "sortDir", %dir);
    if (Obj::get(%this, "sel") >= 0) {
        Obj::set(%this, "at", HudGrid::placeOf(%this, Obj::get(%this, "sel")));
    }
    HudGrid::later(%this);
}

// 1 if every value in column %c that is not empty is a number
function HudGrid::numbers(%this, %c)
{
    %n = Obj::get(%this, "n");
    for (%r = 0; %r < %n; %r++) {
        %v = $HudGrid::Cell[%this @ "_" @ %r @ "_" @ %c];
        if (String::len(%v) > 0 && (%v + 0) @ "" != %v) {
            return 0;
        }
    }
    return 1;
}

// ---- the filter ----
// HudGrid::setFilter(%g, "ana") shows only the rows with that text in any column (capitals do not
// matter); "" shows them all. HudGrid::addFilter(%g) puts a text box above the grid that does this as
// you type (leave 22 pixels free above the grid's y; on a grid with no heading it sits just inside it). Sorting, picking and the scroll bar all work on
// the rows that show. Row numbers do not change, so onSelect and getCell still mean the same row.
function HudGrid::setFilter(%this, %text)
{
    Obj::set(%this, "filter", %text);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "dirty", 1);
    HudGrid::later(%this);
}

function HudGrid::getFilter(%this)
{
    return Obj::get(%this, "filter");
}

// how many rows show with the filter on
function HudGrid::shown(%this)
{
    return HudGrid::vn(%this);
}

// the text box that sets the filter as you type
function HudGrid::addFilter(%this)
{
    %fy = Obj::get(%this, "y") - 22;
    if (Obj::get(%this, "noHead") == 1) {           // no heading row: the box sits right on top of the rows
        %fy = Obj::get(%this, "y") + 1;
    }
    %f = Obj::named(Obj::get(%this, "name") @ "Filter", "HudInput", Obj::get(%this, "panel"), Obj::get(%this, "x"), %fy, Obj::get(%this, "w"));
    HudInput::onChange(%f, "HudGrid::filterTyped", %this);
    Obj::set(%this, "filterBox", %f);
    return %f;
}

function HudGrid::filterTyped(%this, %text)
{
    HudGrid::setFilter(%this, %text);
}

// the number of rows that show; the shown order is rebuilt from the full order when something changed
function HudGrid::vn(%this)
{
    if (Obj::get(%this, "dirty") == 1) {
        Obj::set(%this, "dirty", 0);
        %n = Obj::get(%this, "n");
        %v = 0;
        for (%p = 0; %p < %n; %p++) {
            %row = $HudGrid::All[%this @ "_" @ %p];
            if (HudGrid::matches(%this, %row)) {
                $HudGrid::Order[%this @ "_" @ %v] = %row;
                %v++;
            }
        }
        Obj::set(%this, "vn", %v);
        Obj::set(%this, "at", -1);
        for (%p = 0; %p < %v; %p++) {
            if ($HudGrid::Order[%this @ "_" @ %p] == Obj::get(%this, "sel") && Obj::get(%this, "sel") >= 0) {
                Obj::set(%this, "at", %p);
            }
        }
    }
    return Obj::get(%this, "vn") + 0;
}

function HudGrid::matches(%this, %row)
{
    %f = Obj::get(%this, "filter");
    %fl = String::len(%f);
    if (%fl == 0) {
        return 1;
    }
    for (%c = 0; %c < Obj::get(%this, "cols"); %c++) {
        %cell = $HudGrid::Cell[%this @ "_" @ %row @ "_" @ %c];
        for (%i = 0; %i <= String::len(%cell) - %fl; %i++) {
            if (String::getSubStr(%cell, %i, %fl) == %f) {     // == ignores capitals
                return 1;
            }
        }
    }
    return 0;
}

// a change from a script draws once, a moment later, so filling 50 rows does not draw 50 times
function HudGrid::later(%this)
{
    if (Obj::get(%this, "pending") != 1) {
        Obj::set(%this, "pending", 1);
        schedule("HudGrid::refresh(" @ %this @ ");", 0.1);
    }
}

// the controls, made the first time the grid is drawn (by then the columns are known).
// The order matters: the box, the bar for the picked row, the text, then the buttons on top.
function HudGrid::build(%this)
{
    if (Obj::get(%this, "built") == 1 || !HudKit::check()) {
        return;
    }
    Obj::set(%this, "built", 1);
    %name = Obj::get(%this, "name");
    %panel = Obj::get(%this, "panel");
    %pn = Obj::get(%panel, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %rows = Obj::get(%this, "rows");
    %cols = Obj::get(%this, "cols");
    %edge = HudKit::edgeColor();
    %cx = %x;
    for (%c = 0; %c < %cols; %c++) {
        %cw = $HudGrid::ColW[%this @ "_" @ %c];
        $HudGrid::X[%this @ "_" @ %c] = %cx;
        if (Obj::get(%this, "noHead") != 1) {         // a list with no header has no title buttons
            %b = Obj::named(%name @ "H" @ %c, "HudBoxButton", %panel, %cx, %y, %cw, $HudGrid::Head[%this @ "_" @ %c]);
            HudBoxButton::onClick(%b, "HudGrid::headClick", %this @ " " @ %c);
            Obj::set(%this, "h" @ %c, %b);
        }
        %cx = %cx + %cw;
    }
    if ($HudKit::LabelMade[%name @ "B"] != 1) {
        $HudKit::LabelMade[%name @ "B"] = 1;
        HudKit::box(%pn, %name @ "B", %x, %y + 21, %w, %rows * 16 + 4, "0 0 0", %edge);
        HudKit::box(%pn, %name @ "S", %x + 1, %y + 23, 0, 0, HudKit::onColor(), "");
    }
    for (%r = 0; %r < %rows; %r++) {
        for (%c = 0; %c < %cols; %c++) {
            %l = Obj::named(%name @ "R" @ %r @ "C" @ %c, "HudLabel", %panel, $HudGrid::X[%this @ "_" @ %c] + 3, %y + 23 + %r * 16, $HudGrid::ColW[%this @ "_" @ %c] - 6, 16);
            Obj::set(%this, "L" @ %r @ "_" @ %c, %l);
        }
    }
    if ($HudKit::LabelMade[%name @ "Row"] != 1) {
        $HudKit::LabelMade[%name @ "Row"] = 1;
        for (%r = 0; %r < %rows; %r++) {
            %b = newObject(%name @ "Row" @ %r, FearGui::FGUniversalButton, %x + 1, %y + 23 + %r * 16, %w - 12, 16);
            HudKit::addChild(%pn, %name @ "Row" @ %r);
            %b.active = "True";
            %b.consoleCommand = "HudGrid::clickRow(" @ %this @ ", " @ %r @ ");";
        }
        // the scroll bar: a track, a thumb, click strips, and on top an empty HudCtrl to drag
        %sx = %x + %w - 11;
        HudKit::box(%pn, %name @ "T", %sx, %y + 21, 11, %rows * 16 + 4, "0.06 0.06 0.06", %edge);
        HudKit::box(%pn, %name @ "K", %sx, %y + 22, 11, 12, %edge, "0.9 0.9 0.9");
        for (%r = 0; %r < %rows; %r++) {
            %b = newObject(%name @ "P" @ %r, FearGui::FGUniversalButton, %sx, %y + 23 + %r * 16, 11, 16);
            HudKit::addChild(%pn, %name @ "P" @ %r);
            %b.active = "True";
            %b.consoleCommand = "HudGrid::trackAt(" @ %this @ ", " @ %r @ ");";
        }
        newObject(%name @ "G", FearGui::HudCtrl, %sx, %y + 22, 11, 12);
        HudKit::addChild(%pn, %name @ "G");
    }
}

// draw the rows that show, the picked row, the headings and the scroll bar
function HudGrid::refresh(%this)
{
    Obj::set(%this, "pending", 0);
    HudGrid::build(%this);
    if (Obj::get(%this, "built") != 1) {
        return;
    }
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %rows = Obj::get(%this, "rows");
    %cols = Obj::get(%this, "cols");
    %n = HudGrid::vn(%this);
    %most = %n - %rows;
    if (%most < 0) { %most = 0; }
    %top = Obj::get(%this, "top");
    if (%top > %most) { %top = %most; }
    if (%top < 0) { %top = 0; }
    Obj::set(%this, "top", %top);
    for (%r = 0; %r < %rows; %r++) {
        %p = %top + %r;
        for (%c = 0; %c < %cols; %c++) {
            %l = Obj::get(%this, "L" @ %r @ "_" @ %c);
            %t = "";
            if (%p < %n) {
                %t = $HudGrid::Cell[%this @ "_" @ $HudGrid::Order[%this @ "_" @ %p] @ "_" @ %c];
            }
            HudGrid::drawCell(%this, %l, %c, %y + 23 + %r * 16, %t);
        }
    }
    %at = Obj::get(%this, "at");
    %s = Control::getId(%name @ "S");
    if (%at >= %top && %at < %top + %rows && %at >= 0 && %at < %n) {
        %s.position = (%x + 1) @ " " @ (%y + 23 + (%at - %top) * 16);
        %s.extent = (%w - 12) @ " 16";
    }
    else {
        %s.extent = "0 0";
    }
    for (%c = 0; %c < %cols; %c++) {
        HudGrid::drawHead(%this, %c);
    }
    HudGrid::placeBar(%this);
}

// a heading: the sorted one is filled and has " ^" (up) or " v" (down) after it when that fits
function HudGrid::drawHead(%this, %c)
{
    if (Obj::get(%this, "noHead") == 1) {
        return;
    }
    %head = $HudGrid::Head[%this @ "_" @ %c];
    %room = $HudGrid::ColW[%this @ "_" @ %c] - 6;
    %on = 0;
    if (%c == Obj::get(%this, "sortCol")) {
        %on = 1;
        %mark = "^";
        if (Obj::get(%this, "sortDir") == "down") {
            %mark = "v";
        }
        if (Text::width(%head @ " " @ %mark) <= %room) {
            %head = %head @ " " @ %mark;
        }
        else if (Text::width(%head @ %mark) <= %room) {
            %head = %head @ %mark;
        }
    }
    %head = Text::fit(%head, %room, "...");
    %b = Obj::get(%this, "h" @ %c);
    if (HudBoxButton::getLabel(%b) != %head) {
        HudBoxButton::setLabel(%b, %head);
    }
    if (Obj::get(%b, "on") != %on) {
        Obj::set(%b, "on", %on);
        HudBoxButton::setOn(%b, %on);
    }
}

// one cell: the text cut to fit ("..."), and placed for the column's alignment. Text that has not
// changed is not set again.
function HudGrid::drawCell(%this, %l, %c, %ly, %t)
{
    %cw = $HudGrid::ColW[%this @ "_" @ %c];
    %cx = $HudGrid::X[%this @ "_" @ %c];
    %t = Text::fit(%t, %cw - 6, "...");
    %lx = %cx + 3;
    %align = $HudGrid::Align[%this @ "_" @ %c];
    if (%align == "right") {
        %lx = %cx + %cw - 3 - Text::width(%t);
    }
    if (%align == "center") {
        %lx = %cx + floor((%cw - Text::width(%t)) / 2);
    }
    if (Obj::get(%l, "x") != %lx) {
        Obj::set(%l, "x", %lx);
        Control::getId(Obj::get(%l, "name")).position = %lx @ " " @ %ly;
    }
    %text = HudText::color(1) @ HudText::escape(%t);
    if (HudLabel::getText(%l) != %text) {
        HudLabel::setText(%l, %text);
    }
}

// the scroll bar's thumb: its size shows how much of the list shows, its place where
function HudGrid::placeBar(%this)
{
    %name = Obj::get(%this, "name");
    %y = Obj::get(%this, "y");
    %rows = Obj::get(%this, "rows");
    %n = HudGrid::vn(%this);
    %sx = Obj::get(%this, "x") + Obj::get(%this, "w") - 11;
    %th = %rows * 16 + 2;
    %kh = %th;
    if (%n > %rows) {
        %kh = floor(%th * %rows / %n);
    }
    if (%kh < 12) { %kh = 12; }
    %most = %n - %rows;
    %ky = %y + 22;
    if (%most > 0) {
        %ky = %y + 22 + floor((%th - %kh) * Obj::get(%this, "top") / %most + 0.5);
    }
    Obj::set(%this, "kh", %kh);
    Obj::set(%this, "ky", %ky);
    %k = Control::getId(%name @ "K");
    %k.position = %sx @ " " @ %ky;
    %k.extent = "11 " @ %kh;
    if (Obj::get(%this, "drag") != 1) {     // while dragged, the mouse places the handle
        %g = Control::getId(%name @ "G");
        %g.position = %sx @ " " @ %ky;
        %g.extent = "11 " @ %kh;
        Obj::set(%this, "grab", %sx @ " " @ %ky);
    }
}

// the scroll bar's handle was dragged to %pos: scroll to match, keeping the handle on the bar
function HudGrid::dragged(%this, %pos)
{
    %y = Obj::get(%this, "y");
    %sx = Obj::get(%this, "x") + Obj::get(%this, "w") - 11;
    %th = Obj::get(%this, "rows") * 16 + 2;
    %kh = Obj::get(%this, "kh");
    %most = HudGrid::vn(%this) - Obj::get(%this, "rows");
    %gy = getWord(%pos, 1);
    if (%gy < %y + 22) { %gy = %y + 22; }
    if (%gy > %y + 22 + %th - %kh) { %gy = %y + 22 + %th - %kh; }
    if (%gy != getWord(%pos, 1) || getWord(%pos, 0) != %sx) {
        Control::getId(Obj::get(%this, "name") @ "G").position = %sx @ " " @ %gy;
    }
    Obj::set(%this, "grab", %sx @ " " @ %gy);
    %top = 0;
    if (%most > 0 && %th > %kh) {
        %top = floor((%gy - %y - 22) / (%th - %kh) * %most + 0.5);
    }
    if (%top != Obj::get(%this, "top")) {
        Obj::set(%this, "drag", 1);
        HudGrid::scrollTo(%this, %top);
        Obj::set(%this, "drag", 0);
    }
    HudKit::keyPick(%this);
}

// a click on the scroll bar above or below the thumb: a page up or down
function HudGrid::trackAt(%this, %r)
{
    %cy = Obj::get(%this, "y") + 23 + %r * 16 + 8;
    %by = Obj::get(%this, "rows");
    if (%cy < Obj::get(%this, "ky")) {
        %by = 0 - %by;
    }
    HudGrid::scrollTo(%this, Obj::get(%this, "top") + %by);
    HudKit::keyPick(%this);
}

// a click on a heading: sort by it, or reverse it if it is already the sort. Numbers start highest first.
function HudGrid::headClick(%arg, %label)
{
    %this = getWord(%arg, 0);
    %c = getWord(%arg, 1);
    %hf = Obj::get(%this, "headFn");
    if (String::len(%hf) > 0) {                 // a HudTree sorts its own rows
        Fn::call(%hf, Obj::get(%this, "headArg"), %c);
        return;
    }
    if (Obj::get(%this, "fixed") == 1) {
        return;                             // HudGrid::setSortable(%g, 0): the headings only name the columns
    }
    %dir = "up";
    if (Obj::get(%this, "sortCol") == %c) {
        if (Obj::get(%this, "sortDir") == "up") {
            %dir = "down";
        }
    }
    else if (HudGrid::numbers(%this, %c)) {
        %dir = "down";
    }
    HudGrid::sort(%this, %c, %dir);
    HudGrid::refresh(%this);
    HudKit::keyPick(%this);
}

// a click on the row showing at line %r
function HudGrid::clickRow(%this, %r)
{
    %p = Obj::get(%this, "top") + %r;
    if (%p < HudGrid::vn(%this)) {
        HudGrid::pick(%this, %p);
        %fn = Obj::get(%this, "clickFn");
        if (String::len(%fn) > 0) {
            Fn::call(%fn, Obj::get(%this, "clickArg"), $HudGrid::Order[%this @ "_" @ %p]);
        }
    }
    HudKit::keyPick(%this);
}

// HudGrid::onClickRow(%g, "MyMod::clicked", arg): MyMod::clicked(arg, row) runs when a row is clicked with
// the mouse, after it is picked (onSelect runs for the keys too)
function HudGrid::onClickRow(%this, %fn, %arg)
{
    Obj::set(%this, "clickFn", %fn);
    Obj::set(%this, "clickArg", %arg);
}

// 0 makes the headings plain names: a click on one no longer sorts
function HudGrid::setSortable(%this, %on)
{
    if (%on == 0) {
        Obj::set(%this, "fixed", 1);
    }
    else {
        Obj::set(%this, "fixed", 0);
    }
}

// HudGrid::onStepKeys(%g, "MyMod::key", arg): the left and right keys call MyMod::key(arg, -1 or 1) instead of
// going a page
function HudGrid::onStepKeys(%this, %fn, %arg)
{
    Obj::set(%this, "stepFn", %fn);
    Obj::set(%this, "stepArg", %arg);
}

// scroll just enough that place %p shows
function HudGrid::show(%this, %p)
{
    %top = Obj::get(%this, "top");
    %rows = Obj::get(%this, "rows");
    if (%p < %top) {
        Obj::set(%this, "top", %p);
    }
    if (%p >= %top + %rows) {
        Obj::set(%this, "top", %p - %rows + 1);
    }
}

// pick the row at place %p, show it, and tell the onSelect function
function HudGrid::pick(%this, %p)
{
    %row = $HudGrid::Order[%this @ "_" @ %p];
    Obj::set(%this, "at", %p);
    Obj::set(%this, "sel", %row);
    HudGrid::show(%this, %p);
    HudGrid::refresh(%this);
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), %row);
    }
}

// up and down keys: the next row up or down. 0 past the first or last row, so the panel picks
// the item before or after the grid.
function HudGrid::upDown(%this, %dir)
{
    %n = HudGrid::vn(%this);
    %at = Obj::get(%this, "at");
    %p = %at + %dir;
    if (%at < 0) {
        %p = Obj::get(%this, "top");
    }
    if (%n == 0 || %p < 0 || %p >= %n) {
        return 0;
    }
    HudGrid::pick(%this, %p);
    return 1;
}

// left and right keys: a page up or down
function HudGrid::page(%this, %dir)
{
    %f = Obj::get(%this, "stepFn");
    if (String::len(%f) > 0) {
        Fn::call(%f, Obj::get(%this, "stepArg"), %dir);
        return;
    }
    %n = HudGrid::vn(%this);
    if (%n == 0) {
        return;
    }
    %rows = Obj::get(%this, "rows");
    %at = Obj::get(%this, "at");
    if (%at < 0) {
        %at = Obj::get(%this, "top");
    }
    %p = %at + %dir * %rows;
    if (%p < 0) { %p = 0; }
    if (%p > %n - 1) { %p = %n - 1; }
    Obj::set(%this, "top", Obj::get(%this, "top") + %dir * %rows);
    HudGrid::pick(%this, %p);
}

// picked by the keys: nothing extra is drawn, the picked row's bar shows it (a box's edge color set
// after it is made did not change on screen)
function HudGrid::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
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
        HudKit::box(%pn, %name @ "T", %x, %y + 2, 28, 14, "0.06 0.06 0.06", HudKit::edgeColor());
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
        %t.fillColor = HudKit::onColor();
        %k.fillColor = "0.9 0.9 0.9";
    }
    else {
        %t.fillColor = "0.06 0.06 0.06";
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
        HudKit::box(%pn, %name @ "D" @ %i, %x, %ly + 3, 11, 11, "0.06 0.06 0.06", HudKit::edgeColor());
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
        %d.fillColor = HudKit::edgeColor();
        if (Obj::get(%this, "mark") == 1) { %color = "<f2>"; }
    }
    else {
        %d.fillColor = "0.06 0.06 0.06";
    }
    HudLabel::setText($HudRadio::Text[%this @ "_" @ %i], %color @ HudText::escape($HudRadio::Label[%this @ "_" @ %i]));
}

function HudRadio::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
    HudRadio::drawLine(%this, Obj::get(%this, "sel"));
}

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
        HudKit::box(%pn, %name @ "K", %x, %y, 9, 9, %edge, "0.9 0.9 0.9");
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
        %on = HudKit::edgeColor();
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
        HudKit::box(%pn, %name @ "M", %x, %y, 0, 0, %edge, "0.9 0.9 0.9");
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

// ------------------------------------------------------------
// The game's own controls, wrapped: HudInput (a text box), HudSelect (a drop-down), HudList (a
// scrolling list) and HudBar (a progress bar). They draw and behave like the game's own menus.
// ------------------------------------------------------------

// ---- HudBar ----
//   %b = Obj::named("Fuel", "HudBar", %panel, 20, 40, 150, 12);          // x, y, width, height
//   HudBar::setRange(%b, "0 100");  HudBar::set(%b, 70);  HudBar::get(%b);
//   HudBar::setColor(%b, "#2c9912");                                      // the bar's color
//   HudBar::warn(%b, 0.3, "#e03020");                                     // below 30 percent, this color
// A bar that fills from the left over a dark track. The default range is 0 to 100.
Class::create("HudBar");

function HudBar::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitBar" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "min", 0);
    Obj::set(%this, "max", 100);
    Obj::set(%this, "v", 0);
    Obj::set(%this, "color", HudKit::edgeColor());
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        instant SimGui::ProgressCtrl %name {
            position = "0 0";
            extent = "100 12";
            fillColor = "0.172549 0.6 0.070588";
            active = "False";
            rangeLow = "0";
            rangeHigh = "100";
            increment = "1";
        };
        HudKit::addChild(Obj::get(%panel, "name"), %name);
        %o = Control::getId(%name);
        %o.position = %x @ " " @ %y;
        %o.extent = %w @ " " @ %h;
    }
    HudBar::set(%this, 0);
}

function HudBar::setRange(%this, %range)
{
    Obj::set(%this, "min", getWord(%range, 0));
    Obj::set(%this, "max", getWord(%range, 1));
    HudBar::set(%this, Obj::get(%this, "v"));
}

function HudBar::setColor(%this, %color)
{
    Obj::set(%this, "color", HudKit::color(%color));
    HudBar::set(%this, Obj::get(%this, "v"));
}

// below this fraction (0 to 1) of the range the bar uses another color
function HudBar::warn(%this, %fraction, %color)
{
    Obj::set(%this, "warnAt", %fraction);
    Obj::set(%this, "warnColor", HudKit::color(%color));
    HudBar::set(%this, Obj::get(%this, "v"));
}

function HudBar::set(%this, %v)
{
    %min = Obj::get(%this, "min");
    %max = Obj::get(%this, "max");
    if (%v < %min) { %v = %min; }
    if (%v > %max) { %v = %max; }
    Obj::set(%this, "v", %v);
    %f = 0;
    if (%max != %min) {
        %f = (%v - %min) / (%max - %min);
    }
    %o = Control::getId(Obj::get(%this, "name"));
    if (%o == -1) {
        return;
    }
    Control::setValue(Obj::get(%this, "name"), %f);
    %c = Obj::get(%this, "color");
    if (String::len(Obj::get(%this, "warnAt")) > 0 && %f < Obj::get(%this, "warnAt")) {
        %c = Obj::get(%this, "warnColor");
    }
    %o.fillColor = %c;
}

function HudBar::get(%this)
{
    return Obj::get(%this, "v");
}

// ---- HudInput ----
//   %t = Obj::named("Nick", "HudInput", %panel, 20, 40, 150);            // x, y, width
//   HudInput::set(%t, "hello");  HudInput::get(%t);
//   HudInput::onChange(%t, "MyMod::typed", arg);                         // MyMod::typed(arg, text) on every key
//   HudInput::onEnter(%t, "MyMod::done", arg);                           // MyMod::done(arg, text) on Enter
//   HudInput::setNumbers(%t, 1);  HudInput::setMax(%t, 12);              // digits only; at most 12 characters
// The game's own text box. Click it to type; Esc gives the keys back to the game (Enter does not).
// While it is active it takes every key, so your key binds do not see them.
Class::create("HudInput");

function HudInput::init(%this, %panel, %x, %y, %w)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitInput" @ %this;
    }
    Obj::set(%this, "name", %name);
    if (HudKit::check() && $HudKit::LabelMade[%name] != 1) {
        $HudKit::LabelMade[%name] = 1;
        instant FearGui::TestEdit %name {
            position = "0 0";
            extent = "100 19";
            consoleVariable = "";
            consoleCommand = "";
            altConsoleCommand = "";
            active = "True";
            opaque = "True";
            fillColor = "0.06 0.06 0.06";
            border = "True";
            borderColor = "0.17 0.6 0.07";
            fontNameTag = "IDFNT_10_STANDARD";
            fontNameTagHL = "IDFNT_10_SELECTED";
            fontNameTagDisabled = "IDFNT_10_DISABLED";
            text = "";
            align = "left";
            numbersOnly = "False";
            maxStrLen = "255";
        };
        HudKit::addChild(Obj::get(%panel, "name"), %name);
        %o = Control::getId(%name);
        %o.position = %x @ " " @ %y;
        %o.extent = %w @ " 19";
        %o.borderColor = HudKit::edgeColor();
        %o.selectBorderColor = HudKit::edgeColor();
        %o.ghostBorderColor = HudKit::edgeColor();
        %o.selectFillColor = "0.06 0.06 0.06";
        %o.ghostFillColor = "0.06 0.06 0.06";
        // the game draws a green line under the text that no color setting changes: cover it with the
        // fill color, and redraw the bottom edge in the frame color
        HudKit::box(Obj::get(%panel, "name"), %name @ "Cov", %x + 1, %y + 15, %w - 2, 3, "0.06 0.06 0.06", "");
        HudKit::box(Obj::get(%panel, "name"), %name @ "Edge", %x, %y + 18, %w, 1, HudKit::edgeColor(), "");
        %o.consoleCommand = "HudInput::keyed(" @ %this @ ");";
        %o.altConsoleCommand = "HudInput::entered(" @ %this @ ");";
        HudInput::set(%this, "");
    }
}

function HudInput::get(%this)
{
    return Control::getValue(Obj::get(%this, "name"));
}

// show this text (this does not call the onChange function)
function HudInput::set(%this, %text)
{
    Control::setValue(Obj::get(%this, "name"), %text);
    Obj::set(%this, "last", %text);
}

function HudInput::setNumbers(%this, %on)
{
    %v = "False";
    if (%on == 1) { %v = "True"; }
    Control::getId(Obj::get(%this, "name")).numbersOnly = %v;
}

function HudInput::setMax(%this, %n)
{
    Control::getId(Obj::get(%this, "name")).maxStrLen = %n;
}

function HudInput::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudInput::onEnter(%this, %fn, %arg)
{
    Obj::set(%this, "efn", %fn);
    Obj::set(%this, "earg", %arg);
}

// the game runs this for every key press and release: act only when the text is different
function HudInput::keyed(%this)
{
    Obj::set(%this, "keys", Obj::get(%this, "keys") + 1);
    %t = HudInput::get(%this);
    if (%t != Obj::get(%this, "last") || String::len(%t) != String::len(Obj::get(%this, "last"))) {
        Obj::set(%this, "last", %t);
        %fn = Obj::get(%this, "fn");
        if (String::len(%fn) > 0) {
            Fn::call(%fn, Obj::get(%this, "arg"), %t);
        }
    }
}

// The game also runs this when the box is clicked, but a click does not run keyed, so an Enter is
// a call that comes after a key event since the last one.
function HudInput::entered(%this)
{
    %k = Obj::get(%this, "keys") + 0;
    if (%k == Obj::get(%this, "keysAtEnter") + 0) {
        return;
    }
    Obj::set(%this, "keysAtEnter", %k);
    %fn = Obj::get(%this, "efn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "earg"), HudInput::get(%this));
    }
}

// ---- HudSelect ----
//   %s = Obj::named("Mode", "HudSelect", %panel, 20, 40, 200, "Mode");   // x, y, width, title shown before the choice
//   HudSelect::add(%s, "Day");  HudSelect::add(%s, "Night");  HudSelect::add(%s, "Auto");
//   HudSelect::set(%s, "Night");  HudSelect::get(%s);  HudSelect::getIndex(%s);
//   HudSelect::onChange(%s, "MyMod::mode", arg);                          // MyMod::mode(arg, text, index)
// A drop-down drawn in your colors: a box showing the choice, and a list that opens under it when you
// click the box (click it again to close). The choices stay in the order you add them; the index counts
// from 0 in that order. The list is its own small panel, so it opens over whatever is below the
// select and is not cut off at the edge of your panel. Add all the choices before the first click.
// With the keys, left and right move to the previous and next choice.
Class::create("HudSelect");

function HudSelect::init(%this, %panel, %x, %y, %w, %title)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitSelect" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "title", %title);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    Obj::set(%this, "open", 0);
    Obj::set(%this, "box", Obj::named(%name @ "Box", "HudBoxButton", %panel, %x, %y, %w, ""));
    HudBoxButton::onClick(Obj::get(%this, "box"), "HudSelect::toggle", %this);
    // the arrow cell at the right edge: a box in the "on" color with a small triangle; its own button
    // on top (the cell is added after the box button, so it would otherwise swallow the click)
    %pn = Obj::get(%panel, "name");
    %cx = %x + %w - 18;
    HudKit::box(%pn, %name @ "Cell", %cx, %y, 18, 20, HudKit::onColor(), HudKit::edgeColor());
    for (%i = 0; %i < 5; %i++) {
        HudKit::box(%pn, %name @ "Tri" @ %i, %cx + 5 + %i, %y + 7 + %i, 9 - %i * 2, 1, "1 1 1", "");
    }
    %b = Obj::named(%name @ "Arrow", "HudButton", %panel, %cx + 1, %y + 1, 16, 18);
    HudButton::onClick(%b, "HudSelect::toggle", %this);
    HudKit::keyItem(%panel, %this, "HudSelect::step", "HudSelect::mark");
    HudSelect::draw(%this);
}

function HudSelect::add(%this, %text)
{
    %n = Obj::get(%this, "n");
    Obj::set(%this, "t" @ %n, %text);
    Obj::set(%this, "n", %n + 1);
    if (%n == 0) {
        Obj::set(%this, "sel", 0);
    }
    HudSelect::draw(%this);
}

function HudSelect::getIndex(%this)
{
    return Obj::get(%this, "sel");
}

function HudSelect::get(%this)
{
    return Obj::get(%this, "t" @ Obj::get(%this, "sel"));
}

// choose by text or by index (this does not call the onChange function)
function HudSelect::set(%this, %which)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        if (Obj::get(%this, "t" @ %i) == %which) {
            %which = %i;
        }
    }
    if (%which >= 0 && %which < %n) {
        Obj::set(%this, "sel", %which);
    }
    HudSelect::draw(%this);
}

function HudSelect::onChange(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// the box shows "Title: choice", with the arrow cell at its right
function HudSelect::draw(%this)
{
    %text = HudSelect::get(%this);
    if (String::len(Obj::get(%this, "title")) > 0) {
        %text = Obj::get(%this, "title") @ ": " @ %text;
    }
    %room = Obj::get(%this, "w") - 30;
    HudBoxButton::setLabel(Obj::get(%this, "box"), Text::fit(%text, %room, "..."));
}

function HudSelect::changed(%this)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), HudSelect::get(%this), HudSelect::getIndex(%this));
    }
}

// left (-1) and right (1) keys: the previous or next choice
function HudSelect::step(%this, %dir)
{
    %i = Obj::get(%this, "sel") + %dir;
    if (%i >= 0 && %i < Obj::get(%this, "n")) {
        Obj::set(%this, "sel", %i);
        HudSelect::draw(%this);
        HudSelect::changed(%this);
    }
}

function HudSelect::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
}

function HudSelect::toggle(%this)
{
    if (Obj::get(%this, "open") == 1) {
        HudSelect::close(%this);
    }
    else {
        HudSelect::open(%this);
    }
}

// the list: a panel with a header-less grid, made the first time (and again if choices were added)
function HudSelect::open(%this)
{
    %n = Obj::get(%this, "n");
    if (%n < 1) {
        return;
    }
    %rows = %n;
    if (%rows > 8) { %rows = 8; }
    %w = Obj::get(%this, "w");
    %h = %rows * 16 + 8;
    if (Obj::get(%this, "built") != %n) {
        Obj::set(%this, "built", %n);
        Obj::set(%this, "gen", Obj::get(%this, "gen") + 1);
        %pn = Obj::get(%this, "name") @ "Pop" @ Obj::get(%this, "gen");
        %pop = Obj::named(%pn, "HudPanel", 0, 0, %w, %h, 1);
        %g = Obj::named(%pn @ "Grid", "HudGrid", %pop, 2, -19, %w - 4, %rows);
        Obj::set(%g, "noHead", 1);
        HudGrid::addColumn(%g, "", %w - 4 - 11, "left");
        HudGrid::setSortable(%g, 0);
        for (%i = 0; %i < %n; %i++) {
            HudGrid::addRow(%g, Obj::get(%this, "t" @ %i));
        }
        HudGrid::onSelect(%g, "HudSelect::picked", %this);
        Obj::set(%this, "pop", %pop);
        Obj::set(%this, "grid", %g);
    }
    %pop = Obj::get(%this, "pop");
    %pp = Control::getPosition(Obj::get(Obj::get(%this, "panel"), "name"));
    %ax = getWord(%pp, 0) + Obj::get(%this, "x");
    %ay = getWord(%pp, 1) + Obj::get(%this, "y") + 20;
    if (%ay + %h > getWord(playGui.extent, 1)) {
        %ay = getWord(%pp, 1) + Obj::get(%this, "y") - %h;
    }
    Control::getId(Obj::get(%pop, "name")).position = %ax @ " " @ %ay;
    HudGrid::select(Obj::get(%this, "grid"), Obj::get(%this, "sel"));
    HudPanel::show(%pop);
    Obj::set(%this, "open", 1);
}

function HudSelect::close(%this)
{
    if (Obj::get(%this, "pop") != "") {
        HudPanel::hide(Obj::get(%this, "pop"));
    }
    Obj::set(%this, "open", 0);
}

// a row of the list was clicked
function HudSelect::picked(%this, %row)
{
    Obj::set(%this, "sel", %row);
    HudSelect::draw(%this);
    HudSelect::close(%this);
    HudSelect::changed(%this);
}

// ---- HudList ----
//   %l = Obj::named("Players", "HudList", %panel, 20, 40, 200, 90);      // x, y, width, height
//   HudList::add(%l, "Ana");  HudList::add(%l, "Bo");  HudList::clear(%l);
//   HudList::get(%l);  HudList::getIndex(%l);  HudList::select(%l, 2);   // the chosen line
//   HudList::onPick(%l, "MyMod::picked", arg);                           // MyMod::picked(arg, text, index)
// A scrolling list of lines in your colors: click a line to choose it, drag the scroll bar or click along
// it. It is a HudGrid with one column and no header, so it takes the same keys (up and down, page).
Class::create("HudList");

function HudList::init(%this, %panel, %x, %y, %w, %h)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitList" @ %this;
    }
    %rows = floor((%h - 4) / 16);
    if (%rows < 1) { %rows = 1; }
    Obj::set(%this, "name", %name);
    %g = Obj::named(%name @ "Grid", "HudGrid", %panel, %x, %y - 21, %w, %rows);
    Obj::set(%g, "noHead", 1);
    HudGrid::addColumn(%g, "", %w - 11, "left");
    HudGrid::setSortable(%g, 0);
    HudGrid::onSelect(%g, "HudList::picked", %this);
    Obj::set(%this, "grid", %g);
}

function HudList::add(%this, %text)
{
    HudGrid::addRow(Obj::get(%this, "grid"), %text);
}

function HudList::clear(%this)
{
    HudGrid::clear(Obj::get(%this, "grid"));
}

function HudList::count(%this)
{
    return HudGrid::count(Obj::get(%this, "grid"));
}

// the number of the chosen line (the first is 0), or -1
function HudList::getIndex(%this)
{
    return HudGrid::selected(Obj::get(%this, "grid"));
}

function HudList::get(%this)
{
    %i = HudList::getIndex(%this);
    if (%i < 0) {
        return "";
    }
    return HudGrid::getCell(Obj::get(%this, "grid"), %i, 0);
}

function HudList::select(%this, %i)
{
    HudGrid::select(Obj::get(%this, "grid"), %i);
}

function HudList::onPick(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

function HudList::picked(%this, %row)
{
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), HudList::get(%this), %row);
    }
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
        HudKit::box(%pn, %name @ "D", %x, %y, 6, 6, "0.06 0.06 0.06", HudKit::edgeColor());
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
        %m.fillColor = "0.9 0.9 0.9";
    }
    else {
        %m.fillColor = HudKit::edgeColor();
    }
}

// ------------------------------------------------------------
// HudTree: a table whose rows fold under their parents
// ------------------------------------------------------------
//   %t = Obj::named("Scripts", "HudTree", %panel, 10, 30, 340, 12);     // 12 rows show at once
//   HudTree::addColumn(%t, "Name", 220);                                // the first column holds the tree
//   HudTree::addColumn(%t, "Size", 90, "right");
//   %dir  = HudTree::add(%t, "", "Modules", "");                        // "" for the top level
//   %file = HudTree::add(%t, %dir, "Hud.cs", "12 KB");                  // a row under it
//   HudTree::open(%t, %dir);
//   HudTree::onSelect(%t, "MyMod::picked", arg);                        // MyMod::picked(arg, node)
// It is a HudGrid underneath (its scroll bar, its look and its keys), refilled with the rows that
// show whenever one is folded or unfolded. A row with rows under it shows "+" (folded) or "-"
// (open) before its text, and each level is indented. Click a row with rows under it to fold or
// unfold it; click any row to pick it. With the keys, up and down move, right unfolds (or goes to
// the first row under it), left folds (or goes to the parent row). The headings only name the
// columns: they do not sort. Nodes are numbered 0, 1, 2 in the order they were added.
Class::create("HudTree");

function HudTree::init(%this, %panel, %x, %y, %w, %rows)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitTree" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    %g = Obj::named(%name @ "Grid", "HudGrid", %panel, %x, %y, %w, %rows);
    Obj::set(%this, "grid", %g);
    HudGrid::setSortable(%g, 0);
    HudGrid::onSelect(%g, "HudTree::picked", %this);
    HudGrid::onClickRow(%g, "HudTree::clicked", %this);
    HudGrid::onStepKeys(%g, "HudTree::key", %this);
}

// a column, as HudGrid::addColumn. The first one holds the tree (the indent and the + or -).
function HudTree::addColumn(%this, %title, %w, %align)
{
    return HudGrid::addColumn(Obj::get(%this, "grid"), %title, %w, %align);
}

// a row under %parent ("" for the top level), with its text for each column (up to 6). It starts
// folded. Returns its number.
function HudTree::add(%this, %parent, %a0, %a1, %a2, %a3, %a4, %a5)
{
    %n = Obj::get(%this, "n");
    Obj::set(%this, "n", %n + 1);
    %p = "r";
    %depth = 0;
    if (String::len(%parent) > 0 && %parent != -1) {
        %p = %parent;
        %depth = $HudTree::Dep[%this @ "_" @ %parent] + 1;
    }
    %k = %this @ "_" @ %n;
    $HudTree::Par[%k] = %p;
    $HudTree::Dep[%k] = %depth;
    $HudTree::Open[%k] = 0;
    $HudTree::KidN[%k] = 0;
    $HudTree::Txt[%k @ "_0"] = %a0;
    $HudTree::Txt[%k @ "_1"] = %a1;
    $HudTree::Txt[%k @ "_2"] = %a2;
    $HudTree::Txt[%k @ "_3"] = %a3;
    $HudTree::Txt[%k @ "_4"] = %a4;
    $HudTree::Txt[%k @ "_5"] = %a5;
    %i = $HudTree::KidN[%this @ "_" @ %p] + 0;
    $HudTree::Kid[%this @ "_" @ %p @ "_" @ %i] = %n;
    $HudTree::KidN[%this @ "_" @ %p] = %i + 1;
    HudTree::later(%this);
    return %n;
}

// no rows (the columns stay)
function HudTree::clear(%this)
{
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    $HudTree::KidN[%this @ "_r"] = 0;
    HudTree::later(%this);
}

function HudTree::setText(%this, %node, %col, %text)
{
    $HudTree::Txt[%this @ "_" @ %node @ "_" @ %col] = %text;
    HudTree::later(%this);
}

function HudTree::getText(%this, %node, %col)
{
    return $HudTree::Txt[%this @ "_" @ %node @ "_" @ %col];
}

function HudTree::isOpen(%this, %node)
{
    return $HudTree::Open[%this @ "_" @ %node] == 1;
}

function HudTree::open(%this, %node)
{
    $HudTree::Open[%this @ "_" @ %node] = 1;
    HudTree::later(%this);
}

function HudTree::close(%this, %node)
{
    $HudTree::Open[%this @ "_" @ %node] = 0;
    HudTree::later(%this);
}

function HudTree::toggle(%this, %node)
{
    $HudTree::Open[%this @ "_" @ %node] = 1 - ($HudTree::Open[%this @ "_" @ %node] + 0);
    HudTree::later(%this);
}

// unfold or fold every row that has rows under it
function HudTree::openAll(%this)
{
    HudTree::setAll(%this, 1);
}

function HudTree::closeAll(%this)
{
    HudTree::setAll(%this, 0);
}

function HudTree::setAll(%this, %open)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        $HudTree::Open[%this @ "_" @ %i] = %open;
    }
    HudTree::later(%this);
}

// the picked row's number, or -1
function HudTree::selected(%this)
{
    return Obj::get(%this, "sel");
}

// pick a row by its number: the rows above it unfold, and it scrolls into view. This does not call
// the onSelect function.
function HudTree::select(%this, %node)
{
    Obj::set(%this, "sel", %node);
    %p = $HudTree::Par[%this @ "_" @ %node];
    for (%k = 0; %k < 64 && String::len(%p) > 0 && %p != "r"; %k++) {
        $HudTree::Open[%this @ "_" @ %p] = 1;
        %p = $HudTree::Par[%this @ "_" @ %p];
    }
    HudTree::refresh(%this);
}

// HudTree::onSelect(%t, "MyMod::picked", arg): MyMod::picked(arg, node) runs when a click or a key picks a row
function HudTree::onSelect(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// ---- tree table: sort, roll-up sums and a filter ----
// HudTree::setSortable(%t, 1) lets a click on a heading sort the rows under each parent by that column
// (HudTree::sort(%t, col, "up" or "down") does it from a script). Rows keep their parents; only the order among
// brothers changes. A column of numbers sorts as numbers.
// HudTree::setRollup(%t, 2) makes a row that has rows under it show the sum of what is under it in that column
// (numbers only; the column number counts from 0, and the first column cannot be rolled up).
// HudTree::setFilter(%t, "txt") shows only the rows with that text in any column, with their parents above them
// opened so you can see where they sit; "" shows the tree as before. HudTree::addFilter(%t) puts a text box
// above the tree that does this as you type (leave 22 pixels above y).
function HudTree::setSortable(%this, %on)
{
    %g = Obj::get(%this, "grid");
    if (%on == 1) {
        Obj::set(%g, "headFn", "HudTree::headed");
        Obj::set(%g, "headArg", %this);
    }
    else {
        Obj::set(%g, "headFn", "");
    }
}

function HudTree::setRollup(%this, %col)
{
    $HudTree::Roll[%this @ "_" @ %col] = 1;
    HudTree::later(%this);
}

function HudTree::setFilter(%this, %text)
{
    Obj::set(%this, "filter", %text);
    HudTree::later(%this);
}

function HudTree::getFilter(%this)
{
    return Obj::get(%this, "filter");
}

function HudTree::addFilter(%this)
{
    %f = HudGrid::addFilter(Obj::get(%this, "grid"));
    HudInput::onChange(%f, "HudTree::filterTyped", %this);
    return %f;
}

function HudTree::filterTyped(%this, %text)
{
    HudTree::setFilter(%this, %text);
}

// a click on a heading: sort by it, or reverse it if it is already the sort
function HudTree::headed(%this, %c)
{
    %dir = "up";
    if (Obj::get(%this, "sortCol") == %c && Obj::get(%this, "sortDir") == "up") {
        %dir = "down";
    }
    HudTree::sort(%this, %c, %dir);
    HudKit::keyPick(Obj::get(%this, "grid"));
}

// the value a row sorts and shows by in a column: its own text, or the sum under it for a rolled-up column
function HudTree::value(%this, %n, %c)
{
    if ($HudTree::Roll[%this @ "_" @ %c] == 1 && $HudTree::KidN[%this @ "_" @ %n] > 0) {
        return HudTree::sum(%this, %n, %c);
    }
    return $HudTree::Txt[%this @ "_" @ %n @ "_" @ %c];
}

function HudTree::sum(%this, %n, %c)
{
    %total = 0;
    %kids = $HudTree::KidN[%this @ "_" @ %n] + 0;
    for (%i = 0; %i < %kids; %i++) {
        %kid = $HudTree::Kid[%this @ "_" @ %n @ "_" @ %i];
        if ($HudTree::KidN[%this @ "_" @ %kid] > 0) {
            %total = %total + HudTree::sum(%this, %kid, %c);
        }
        else {
            %total = %total + $HudTree::Txt[%this @ "_" @ %kid @ "_" @ %c];
        }
    }
    return %total;
}

function HudTree::sort(%this, %col, %dir)
{
    if (%dir != "down") {
        %dir = "up";
    }
    %numbers = 1;
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        %v = $HudTree::Txt[%this @ "_" @ %i @ "_" @ %col];
        if (String::len(%v) > 0 && (%v + 0) @ "" != %v) {
            %numbers = 0;
        }
    }
    if ($HudTree::Roll[%this @ "_" @ %col] == 1) {
        %numbers = 1;
    }
    HudTree::sortKids(%this, "r", %col, %dir, %numbers);
    for (%i = 0; %i < %n; %i++) {
        HudTree::sortKids(%this, %i, %col, %dir, %numbers);
    }
    Obj::set(%this, "sortCol", %col);
    Obj::set(%this, "sortDir", %dir);
    HudTree::refresh(%this);
}

// insertion sort of the rows under %p: equal rows keep their order
function HudTree::sortKids(%this, %p, %col, %dir, %numbers)
{
    %k = %this @ "_" @ %p @ "_";
    %cnt = $HudTree::KidN[%this @ "_" @ %p] + 0;
    for (%i = 1; %i < %cnt; %i++) {
        %key = $HudTree::Kid[%k @ %i];
        %kv = HudTree::value(%this, %key, %col);
        %j = %i - 1;
        %go = 1;
        for (%t = 0; %t <= %i && %go == 1; %t++) {
            if (%j < 0) {
                %go = 0;
            }
            else {
                %cur = $HudTree::Kid[%k @ %j];
                %cv = HudTree::value(%this, %cur, %col);
                %first = 0;
                if (%numbers == 1) {
                    if (%dir == "up" && %kv < %cv) { %first = 1; }
                    if (%dir == "down" && %kv > %cv) { %first = 1; }
                }
                else if (%dir == "up") {
                    %first = List::goesBefore(%kv, %cv, 0);
                }
                else {
                    %first = List::goesBefore(%cv, %kv, 0);
                }
                if (%first == 1) {
                    $HudTree::Kid[%k @ (%j + 1)] = %cur;
                    %j--;
                }
                else {
                    %go = 0;
                }
            }
        }
        $HudTree::Kid[%k @ (%j + 1)] = %key;
    }
}

// 1 if the text is in any column of this row
function HudTree::textMatch(%this, %n, %f)
{
    %fl = String::len(%f);
    for (%c = 0; %c < 6; %c++) {
        %cell = HudTree::value(%this, %n, %c);
        for (%i = 0; %i <= String::len(%cell) - %fl; %i++) {
            if (String::getSubStr(%cell, %i, %fl) == %f) {      // == ignores capitals
                return 1;
            }
        }
    }
    return 0;
}

// mark which rows the filter keeps: a row that matches, or has one under it that does
function HudTree::mark(%this, %n, %f)
{
    %keep = HudTree::textMatch(%this, %n, %f);
    %kids = $HudTree::KidN[%this @ "_" @ %n] + 0;
    for (%i = 0; %i < %kids; %i++) {
        if (HudTree::mark(%this, $HudTree::Kid[%this @ "_" @ %n @ "_" @ %i], %f) == 1) {
            %keep = 1;
        }
    }
    $HudTree::Keep[%this @ "_" @ %n] = %keep;
    return %keep;
}

// a change from a script refills once, a moment later
function HudTree::later(%this)
{
    if (Obj::get(%this, "pending") != 1) {
        Obj::set(%this, "pending", 1);
        schedule("HudTree::refresh(" @ %this @ ");", 0.1);
    }
}

// refill the grid with the rows that show (a row under a folded one is left out), and keep the
// picked row picked and the scroll where it was
function HudTree::refresh(%this)
{
    Obj::set(%this, "pending", 0);
    %g = Obj::get(%this, "grid");
    %top = Obj::get(%g, "top");
    HudGrid::clear(%g);
    Obj::set(%this, "vn", 0);
    %f = Obj::get(%this, "filter");
    if (String::len(%f) > 0) {
        %kids = $HudTree::KidN[%this @ "_r"] + 0;
        for (%i = 0; %i < %kids; %i++) {
            HudTree::mark(%this, $HudTree::Kid[%this @ "_r_" @ %i], %f);
        }
    }
    HudTree::walk(%this, "r");
    if (String::len(Obj::get(%this, "sortCol")) > 0) {
        Obj::set(%g, "sortCol", Obj::get(%this, "sortCol"));
        Obj::set(%g, "sortDir", Obj::get(%this, "sortDir"));
    }
    Obj::set(%g, "top", %top);
    HudGrid::select(%g, HudTree::rowOf(%this, Obj::get(%this, "sel")));
}

// add the rows under %p, and under each open one of them
function HudTree::walk(%this, %p)
{
    %g = Obj::get(%this, "grid");
    %kids = $HudTree::KidN[%this @ "_" @ %p] + 0;
    for (%i = 0; %i < %kids; %i++) {
        %n = $HudTree::Kid[%this @ "_" @ %p @ "_" @ %i];
        %k = %this @ "_" @ %n;
        %filtered = String::len(Obj::get(%this, "filter")) > 0;
        if (!(%filtered && $HudTree::Keep[%k] != 1)) {
            %v = Obj::get(%this, "vn");
            $HudTree::Vis[%this @ "_" @ %v] = %n;
            Obj::set(%this, "vn", %v + 1);
            HudGrid::addRow(%g, HudTree::label(%this, %n), HudTree::value(%this, %n, 1), HudTree::value(%this, %n, 2), HudTree::value(%this, %n, 3), HudTree::value(%this, %n, 4), HudTree::value(%this, %n, 5));
            if ($HudTree::Open[%k] == 1 || %filtered) {
                HudTree::walk(%this, %n);
            }
        }
    }
}

// the first column's text: the indent, the + or - and the text
function HudTree::label(%this, %node)
{
    %k = %this @ "_" @ %node;
    %s = "";
    for (%d = 0; %d < $HudTree::Dep[%k]; %d++) {
        %s = %s @ "   ";
    }
    if ($HudTree::KidN[%k] > 0) {
        if ($HudTree::Open[%k] == 1 || String::len(Obj::get(%this, "filter")) > 0) {
            %s = %s @ "- ";
        }
        else {
            %s = %s @ "+ ";
        }
    }
    else {
        %s = %s @ "  ";
    }
    return %s @ $HudTree::Txt[%k @ "_0"];
}

// the row (place in the shown list) of a node, or -1 if it is not showing
function HudTree::rowOf(%this, %node)
{
    %vn = Obj::get(%this, "vn");
    for (%i = 0; %i < %vn; %i++) {
        if ($HudTree::Vis[%this @ "_" @ %i] == %node) {
            return %i;
        }
    }
    return -1;
}

// the grid's row picked (by a click or a key)
function HudTree::picked(%this, %row)
{
    %node = $HudTree::Vis[%this @ "_" @ %row];
    Obj::set(%this, "sel", %node);
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), %node);
    }
}

// the grid's row clicked with the mouse: a row with rows under it folds or unfolds
function HudTree::clicked(%this, %row)
{
    %node = $HudTree::Vis[%this @ "_" @ %row];
    if ($HudTree::KidN[%this @ "_" @ %node] > 0) {
        HudTree::toggle(%this, %node);
        HudTree::refresh(%this);
    }
}

// left and right keys
function HudTree::key(%this, %dir)
{
    %node = Obj::get(%this, "sel");
    if (%node == -1) {
        return;
    }
    %k = %this @ "_" @ %node;
    %g = Obj::get(%this, "grid");
    %row = HudTree::rowOf(%this, %node);
    if (%dir == 1 && $HudTree::KidN[%k] > 0) {
        if ($HudTree::Open[%k] != 1) {
            $HudTree::Open[%k] = 1;
            HudTree::refresh(%this);
        }
        else {
            HudGrid::pick(%g, %row + 1);        // the first row under it
        }
        return;
    }
    if (%dir == -1) {
        if ($HudTree::Open[%k] == 1) {
            $HudTree::Open[%k] = 0;
            HudTree::refresh(%this);
        }
        else if ($HudTree::Par[%k] != "r") {
            HudGrid::pick(%g, HudTree::rowOf(%this, $HudTree::Par[%k]));
        }
    }
}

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
