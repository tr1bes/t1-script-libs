// hudtheme.cs  -  the colors of every std.hud control in four named places, changed live, with presets and an
// editor window.
//
//   import("std.hudtheme");
//
//   HudTheme::set("frame", "#f08020");     // change one color: every control on the screen follows at once
//   HudTheme::get("frame");                // "f08020"
//   HudTheme::use("tangerine");            // a whole set of four colors by name (also green and slate)
//   HudTheme::save("Mine");                // keep the four colors you have now under a name
//   HudTheme::presets();                   // the names, as one string
//   HudTheme::delete("Mine");              // forget a preset you saved (the three built in stay)
//   HudTheme::editor();                    // the Theme window: pick a color place, drag a color, pick or save presets
//
// The four places:
//   frame   the outlines of panels, boxes, fields and the track and knob edges
//   on      the fill of a chosen tab, box button or switch
//   field   the dark fill of slider tracks, input boxes, list areas and switches that are off
//   knob    the light knobs and handles
//
// The text keeps its own colors: the game only has a few fonts (orange and white), so this changes boxes, not letters.
//
// How it works. Controls that std.hud draws read these colors when they are made ($HudKit::FrameColor,
// $HudKit::OnColor, $HudKit::FieldColor and $HudKit::KnobColor, which HudTheme sets). To change the ones that are
// already on the screen, HudTheme walks every control under the play screen and gives each one that has the old color
// (within a hair, as the game stores colors a little differently) the new one. That also turns the game's own green
// controls to your frame color when they had the same green. The current colors and the presets you saved are kept in
// hudtheme_saved.cs in your config folder and come back the next time you import the library.

$HudTheme::Tokens = "frame on field knob";
$HudTheme::File = "config\\hudtheme_saved.cs";

// the built in presets: a name and four hex colors (frame on field knob)
$HudTheme::Built = "green 2c990f 004514 0f0f0f e6e6e6 tangerine f08020 964a0e 1a1008 ffd9a8 slate 6aa0d0 1a3550 0a1018 e0ecf8";

// ---- what the colors are now ----

function HudTheme::index(%token)
{
    for (%i = 0; getWord($HudTheme::Tokens, %i) != -1; %i++) {
        if (getWord($HudTheme::Tokens, %i) == %token) {
            return %i;
        }
    }
    return -1;
}

function HudTheme::get(%token)
{
    %i = HudTheme::index(%token);
    if (%i < 0) {
        return "";
    }
    return getWord($HudTheme::Cur, %i);
}

// the color as the game wants it, "r g b"
function HudTheme::rgb(%token)
{
    return HudKit::color(HudTheme::get(%token));
}

// the std.hud variables for a token (the colors std.hud reads when it makes a control)
function HudTheme::apply(%token, %hex)
{
    if (%token == "frame") { $HudKit::FrameColor = %hex; }
    if (%token == "on") { $HudKit::OnColor = %hex; }
    if (%token == "field") { $HudKit::FieldColor = %hex; }
    if (%token == "knob") { $HudKit::KnobColor = %hex; }
}

// ---- painting what is on the screen ----

// 1 if two "r g b" colors are the same to within a hair
function HudTheme::same(%a, %b)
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

// every control below %c that has the old color gets the new one; gives how many were changed. The picker in the
// Theme window (named HudThemeColor...) is left alone: its cells hold the colors you pick from.
function HudTheme::paint(%c, %old, %new)
{
    %n = 0;
    %count = Group::objectCount(%c);
    for (%i = 0; %i < %count; %i++) {
        %k = Group::getObject(%c, %i);
        %name = Object::getName(%k);
        if (String::findSubStr(%name, "HudThemeColor") == -1) {
            %changed = 0;
            if (HudTheme::same(%k.borderColor, %old)) {
                %k.borderColor = %new;
                %changed = 1;
            }
            if (HudTheme::same(%k.fillColor, %old)) {
                %k.fillColor = %new;
                %changed = 1;
            }
            if (HudTheme::same(%k.selectBorderColor, %old)) {
                %k.selectBorderColor = %new;
                %changed = 1;
            }
            %n = %n + %changed + HudTheme::paint(%k, %old, %new);
        }
    }
    return %n;
}

// a panel remembers its outline color in a table of its own (the boxes made in it later use it): update those that
// had the old one
function HudTheme::panels(%old, %new)
{
    for (%i = 0; getWord($HudKit::PanelList, %i) != -1; %i++) {
        %p = getWord($HudKit::PanelList, %i);
        if (HudTheme::same($HudKit::TabColor[%p], %old)) {
            $HudKit::TabColor[%p] = %new;
        }
    }
}

// ---- changing a color ----

// change one color place (frame, on, field or knob) to %color (hex or "r g b"): the controls on the screen follow
function HudTheme::set(%token, %color)
{
    %i = HudTheme::index(%token);
    if (%i < 0) {
        return 0;
    }
    %new = HudKit::hex(HudKit::color(%color));
    %old = HudTheme::get(%token);
    if (%old == %new) {
        return 0;
    }
    %surfOld = HudKit::surfaceColor();        // menus and dialogs use a fill made from the field and frame colors
    %n = HudTheme::paint(playGui, HudKit::color(%old), HudKit::color(%new));
    if (%token == "frame") {
        HudTheme::panels(HudKit::color(%old), HudKit::color(%new));
    }
    HudTheme::setWord(%i, %new);
    HudTheme::apply(%token, %new);
    if (%token == "field" || %token == "frame") {
        HudTheme::paint(playGui, %surfOld, HudKit::surfaceColor());
    }
    HudTheme::keep();
    if ($HudTheme::EdMade == 1 && %token == $HudTheme::EdToken && $HudTheme::Dragging != 1) {
        HudColor::set($HudTheme::EdColor, %new);              // the window shows the color it is now
    }
    return %n;
}

// put %hex in place %i of the current colors
function HudTheme::setWord(%i, %hex)
{
    %out = "";
    for (%k = 0; %k < 4; %k++) {
        if (%k == %i) {
            %out = %out @ %hex @ " ";
        }
        else {
            %out = %out @ getWord($HudTheme::Cur, %k) @ " ";
        }
    }
    $HudTheme::Cur = %out;
}

// ---- presets ----

// the user's presets are "name f o d k" groups of five words after the built in ones
function HudTheme::presets()
{
    %out = "";
    for (%w = 0; getWord($HudTheme::Built, %w) != -1; %w = %w + 5) {
        %out = %out @ getWord($HudTheme::Built, %w) @ " ";
    }
    for (%w = 0; getWord($HudTheme::Mine, %w) != -1; %w = %w + 5) {
        %out = %out @ getWord($HudTheme::Mine, %w) @ " ";
    }
    return %out;
}

// the four colors of a preset, or "" if there is none
function HudTheme::find(%name)
{
    for (%w = 0; getWord($HudTheme::Mine, %w) != -1; %w = %w + 5) {
        if (getWord($HudTheme::Mine, %w) == %name) {
            return getWord($HudTheme::Mine, %w + 1) @ " " @ getWord($HudTheme::Mine, %w + 2) @ " " @ getWord($HudTheme::Mine, %w + 3) @ " " @ getWord($HudTheme::Mine, %w + 4);
        }
    }
    for (%w = 0; getWord($HudTheme::Built, %w) != -1; %w = %w + 5) {
        if (getWord($HudTheme::Built, %w) == %name) {
            return getWord($HudTheme::Built, %w + 1) @ " " @ getWord($HudTheme::Built, %w + 2) @ " " @ getWord($HudTheme::Built, %w + 3) @ " " @ getWord($HudTheme::Built, %w + 4);
        }
    }
    return "";
}

// put on all four colors of a preset; 1 if there is such a preset
function HudTheme::use(%name)
{
    %c = HudTheme::find(%name);
    if (String::len(%c) == 0) {
        return 0;
    }
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%c, %i));
    }
    return 1;
}

// keep the colors you have now under a name (a name used before is replaced; the built in names cannot be used)
function HudTheme::save(%name)
{
    if (String::len(%name) == 0) {
        return 0;
    }
    for (%w = 0; getWord($HudTheme::Built, %w) != -1; %w = %w + 5) {
        if (getWord($HudTheme::Built, %w) == %name) {
            return 0;
        }
    }
    HudTheme::delete(%name);
    $HudTheme::Mine = $HudTheme::Mine @ %name @ " " @ $HudTheme::Cur;
    HudTheme::keep();
    return 1;
}

// keep four hex colors ("frame on field knob") under a name without putting them on (used by Import)
function HudTheme::addPreset(%name, %four)
{
    if (String::len(%name) == 0 || String::len(getWord(%four, 3)) == 0 || getWord(%four, 3) == -1) {
        return 0;
    }
    for (%w = 0; getWord($HudTheme::Built, %w) != -1; %w = %w + 5) {
        if (getWord($HudTheme::Built, %w) == %name) {
            return 0;
        }
    }
    HudTheme::delete(%name);
    $HudTheme::Mine = $HudTheme::Mine @ %name @ " " @ getWord(%four, 0) @ " " @ getWord(%four, 1) @ " " @ getWord(%four, 2) @ " " @ getWord(%four, 3) @ " ";
    HudTheme::keep();
    return 1;
}

function HudTheme::delete(%name)
{
    %out = "";
    for (%w = 0; getWord($HudTheme::Mine, %w) != -1; %w = %w + 5) {
        if (getWord($HudTheme::Mine, %w) != %name) {
            %out = %out @ getWord($HudTheme::Mine, %w) @ " " @ getWord($HudTheme::Mine, %w + 1) @ " " @ getWord($HudTheme::Mine, %w + 2) @ " " @ getWord($HudTheme::Mine, %w + 3) @ " " @ getWord($HudTheme::Mine, %w + 4) @ " ";
        }
    }
    $HudTheme::Mine = %out;
    HudTheme::keep();
}

// ---- keeping it ----
// The file holds "T frame on field knob" and then the presets you saved. The first word is always there, so the
// variable is never empty (export does not write an empty one, and an old copy of the file would come back).

function HudTheme::keep()
{
    $HudTheme::SavedFile = "T " @ $HudTheme::Cur @ $HudTheme::Mine;
    export("$HudTheme::SavedFile", $HudTheme::File);
}

// the colors std.hud has when nothing was set: frame and on as std.hud answers now, field and knob from the table
function HudTheme::start()
{
    $HudTheme::Cur = HudKit::hex(HudKit::edgeColor()) @ " " @ HudKit::hex(HudKit::onColor()) @ " " @ HudKit::hex(HudKit::fieldColor()) @ " " @ HudKit::hex(HudKit::knobColor()) @ " ";
    $HudTheme::Mine = "";
    if (Lib::fileExists("hudtheme_saved.cs")) {
        exec("hudtheme_saved.cs");
        %saved = $HudTheme::SavedFile;
        $HudTheme::Mine = "";
        for (%w = 5; getWord(%saved, %w) != -1; %w++) {
            $HudTheme::Mine = $HudTheme::Mine @ getWord(%saved, %w) @ " ";
        }
        %want = getWord(%saved, 1) @ " " @ getWord(%saved, 2) @ " " @ getWord(%saved, 3) @ " " @ getWord(%saved, 4);
        if (String::len(getWord(%saved, 4)) > 0 && getWord(%saved, 4) != -1) {
            $HudTheme::Start = $HudTheme::Cur;
            for (%i = 0; %i < 4; %i++) {
                HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%want, %i));
            }
        }
    }
}

HudTheme::start();

// ---- the Theme window ----
// Pick one of the four places at the top, drag the color, and everything on the screen follows. The list holds the
// presets (click one to put it on); type a name and press Save to keep what you have now, Delete to forget a preset
// you saved.

function HudTheme::editor()
{
    %p = Obj::named("HudThemeBar", "HudPanel", 240, 60, 212, 318, 2);
    HudPanel::setTitle(%p, "Theme");
    if ($HudTheme::EdMade != 1) {
        $HudTheme::EdMade = 1;
        $HudTheme::EdToken = "frame";
        %s = Obj::named("HudThemeSeg", "HudSegment", %p, 10, 30, 48);
        HudSegment::add(%s, "frame");
        HudSegment::add(%s, "on");
        HudSegment::add(%s, "field");
        HudSegment::add(%s, "knob");
        HudSegment::onChange(%s, "HudTheme::edToken", "");
        $HudTheme::EdSeg = %s;
        %c = Obj::named("HudThemeColor", "HudColor", %p, 10, 60);
        HudColor::onChange(%c, "HudTheme::edColor", "");
        $HudTheme::EdColor = %c;
        %l = Obj::named("HudThemeList", "HudList", %p, 10, 192, 190, 64);
        HudList::onPick(%l, "HudTheme::edPick", "");
        $HudTheme::EdList = %l;
        $HudTheme::EdName = Obj::named("HudThemeNameBox", "HudInput", %p, 10, 262, 190);
        %b = Obj::named("HudThemeSave", "HudBoxButton", %p, 10, 288, 90, "Save");
        HudBoxButton::onClick(%b, "HudTheme::edSave", "");
        %b = Obj::named("HudThemeDelete", "HudBoxButton", %p, 110, 288, 90, "Delete");
        HudBoxButton::onClick(%b, "HudTheme::edDelete", "");
    }
    HudSegment::set($HudTheme::EdSeg, $HudTheme::EdToken);
    HudColor::set($HudTheme::EdColor, HudTheme::get($HudTheme::EdToken));
    HudTheme::edFill();
    HudPanel::show(%p);
    cursorOn(MainWindow);
}

function HudTheme::edFill()
{
    HudList::clear($HudTheme::EdList);
    for (%k = 0; getWord(HudTheme::presets(), %k) != -1; %k++) {
        HudList::add($HudTheme::EdList, getWord(HudTheme::presets(), %k));
    }
}

// a place was chosen: show its color in the picker (this does not change anything)
function HudTheme::edToken(%arg, %number, %label)
{
    $HudTheme::EdToken = %label;
    HudColor::set($HudTheme::EdColor, HudTheme::get(%label));
}

// the color was dragged
function HudTheme::edColor(%arg, %rgb, %hex)
{
    $HudTheme::Dragging = 1;                  // the picker made this change, so it is not set again from here
    HudTheme::set($HudTheme::EdToken, %hex);
    $HudTheme::Dragging = 0;
}

function HudTheme::edPick(%arg, %text, %index)
{
    HudTheme::use(%text);
    HudInput::set($HudTheme::EdName, %text);
    HudColor::set($HudTheme::EdColor, HudTheme::get($HudTheme::EdToken));
}

function HudTheme::edSave(%arg, %label)
{
    HudTheme::save(HudInput::get($HudTheme::EdName));
    HudTheme::edFill();
}

function HudTheme::edDelete(%arg, %label)
{
    HudTheme::delete(HudInput::get($HudTheme::EdName));
    HudTheme::edFill();
}
