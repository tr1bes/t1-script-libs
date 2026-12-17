// hud.cs  -  on-screen HUD pieces for classes.
//
// This sits on top of the HUD manager script most T1 setups already load
// (the one with Hud::New, Hud::New::Shaded and Hud::Add). It does not replace
// it. If that script is missing you get a message when a panel is created.
//
// Three classes:
//
//   HudPanel   a box on screen            Obj::new("HudPanel", x, y, w, h, shaded)
//   HudLabel   one line of text in a box  Obj::new("HudLabel", panel, x, y, w, h)
//   HudLines   a stack of lines that      Obj::new("HudLines", panel, x, y, w, count)
//              scroll like a feed
//
// and a few text helpers:
//
//   HudText::color(2)            "<f2>"   font/colour 2, as used in CTFHud
//   HudText::escape(%name)       makes player names safe inside HUD text
//   HudText::image(%path, 3, 3)  "<b3,3:path>"  a bitmap inside text
//
// Notes
//   * HUD objects are never deleted while the game runs (the HUD manager keeps
//     a list of them). Destroying a panel or label hides it and blanks its text.
//   * Panels are added to the play screen by the HUD manager when it opens.
//     If you create one while already in a game, also run
//         HudPanel::attach(%panel);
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
function HudPanel::init(%this, %x, %y, %w, %h, %shaded)
{
    %name = "HudKitPanel" @ %this;
    Obj::set(%this, "name", %name);

    if (!HudKit::check()) {
        return;
    }
    if (%shaded == 1) {
        Hud::New::Shaded(%name, %x, %y, %w, %h, "HudKit::noop", "HudKit::noop");
    }
    else {
        Hud::New(%name, %x, %y, %w, %h, "HudKit::noop", "HudKit::noop", "");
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

function HudPanel::hide(%this)
{
    Control::SetVisible(Obj::get(%this, "name"), false);
}

// Add the panel to the play screen right now. Only needed if you create the
// panel while a game is already running.
function HudPanel::attach(%this)
{
    %name = Obj::get(%this, "name");
    %handle = $Hud::Huds[%name];
    addToSet(playGui, %handle);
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
    %name = "HudKitLabel" @ %this;
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);

    if (!HudKit::check()) {
        return;
    }
    newObject(%name, FearGuiFormattedText, %x, %y, %w, %h);
    %panelName = Obj::get(%panel, "name");
    Hud::Add(%panelName, %name);
}

// Text can use the colour and bitmap tags from HudText::.
function HudLabel::setText(%this, %text)
{
    Obj::set(%this, "text", %text);
    Control::SetValue(Obj::get(%this, "name"), %text);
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
// HudLines
// ------------------------------------------------------------
Class::create("HudLines");

// Obj::new("HudLines", panel, x, y, width, lineCount)
// Newest line at the bottom. Line height comes from $HudKit::lineHeight.
function HudLines::init(%this, %panel, %x, %y, %w, %count)
{
    Obj::set(%this, "count", %count);
    %lh = $HudKit::lineHeight;
    for (%i = 0; %i < %count; %i++) {
        %ly = %y + (%i * %lh);
        %label = Obj::new("HudLabel", %panel, %x, %ly, %w, %lh);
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
    schedule("HudLines::expire(" @ %this @ ");", %seconds);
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
