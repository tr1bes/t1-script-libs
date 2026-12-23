// hudtheme.cs  -  the colors of every std.hud control in four named places, changed live, with presets. The
// editor for them is std.hudstudio.
//
//   import("std.hudtheme");
//
//   HudTheme::set("frame", "#f08020");     // change one color: every control on the screen follows at once
//   HudTheme::get("frame");                // "f08020"
//   HudTheme::use("tangerine");            // a whole set of four colors by name (also green and slate)
//   HudTheme::save("Mine");                // keep the four colors you have now under a name
//   HudTheme::presets();                   // the names, as one string
//   HudTheme::name();                      // the theme that is set: the one last used or saved, else the closest
//   HudTheme::delete("Mine");              // forget a preset you saved (the three built in stay)
//   HudTheme::setPart("OkBtn", "on", "#c03020");   // one part of a HUD gets its own color ("" = the theme's again)
//   HudTheme::part("OkBtn", "on");         // "c03020", or "" when it uses the theme's
//   HudTheme::parts();                     // every own color: "key place hex" three words each
//   (the window to design a theme in is std.hudstudio: HudStudio::open())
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
        // a part with its own color for the place being changed keeps it (std.hudstudio sets these)
        %keep = 0;
        if (String::len($HudTheme::Place) > 0 && String::len($HudKit::OwnKeys) > 0 && String::len(%name) > 0) {
            %keep = String::len($HudKit::Own[HudKit::top(%name) @ "_" @ $HudTheme::Place]) > 0;
        }
        if (String::findSubStr(%name, "HudThemeColor") == -1 && %keep == 0) {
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
            %n = %n + %changed;
        }
        if (String::findSubStr(%name, "HudThemeColor") == -1) {
            %n = %n + HudTheme::paint(%k, %old, %new);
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
    $HudTheme::Place = %token;
    %n = HudTheme::paint(playGui, HudKit::color(%old), HudKit::color(%new));
    $HudTheme::Place = "";
    if (%token == "frame") {
        HudTheme::panels(HudKit::color(%old), HudKit::color(%new));
    }
    HudTheme::setWord(%i, %new);
    HudTheme::apply(%token, %new);
    if (%token == "field" || %token == "frame") {
        HudTheme::paint(playGui, %surfOld, HudKit::surfaceColor());
    }
    HudTheme::keep();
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

// put on all four colors of a preset; 1 if there is such a preset. It becomes the theme that is set.
function HudTheme::use(%name)
{
    %c = HudTheme::find(%name);
    if (String::len(%c) == 0) {
        return 0;
    }
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%c, %i));
    }
    $HudTheme::Name = %name;
    HudTheme::keep();
    return 1;
}

// the theme that is set: the one last put on with use (or saved), as long as it is still a preset. When there is
// none (the colors came from a script), the preset whose colors are closest to the colors on the screen.
function HudTheme::name()
{
    if (String::len($HudTheme::Name) > 0 && String::len(HudTheme::find($HudTheme::Name)) > 0) {
        return $HudTheme::Name;
    }
    return HudTheme::nearest($HudTheme::Cur);
}

// the preset closest to four hex colors (the sum of the differences of every channel)
function HudTheme::nearest(%four)
{
    %best = "";
    %bestD = 1000;
    %names = HudTheme::presets();
    for (%k = 0; getWord(%names, %k) != -1; %k++) {
        %d = HudTheme::far(%four, HudTheme::find(getWord(%names, %k)));
        if (%d < %bestD) {
            %bestD = %d;
            %best = getWord(%names, %k);
        }
    }
    return %best;
}

// how far apart two sets of four hex colors are: every channel's difference (0 to 1 each), added up
function HudTheme::far(%a, %b)
{
    %d = 0;
    for (%i = 0; %i < 4; %i++) {
        %x = HudKit::color(getWord(%a, %i));
        %y = HudKit::color(getWord(%b, %i));
        for (%j = 0; %j < 3; %j++) {
            %e = getWord(%x, %j) - getWord(%y, %j);
            if (%e < 0) {
                %e = -%e;
            }
            %d = %d + %e;
        }
    }
    return %d;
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
    $HudTheme::Name = %name;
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
    if ($HudTheme::Name == %name) {
        $HudTheme::Name = "";
    }
    HudTheme::keep();
}

// ---- a part's own colors ----
// One control of a HUD (a part: anything made with Obj::named) can have its own color for a place; the theme then
// leaves that place of that part alone. std.hudstudio's My HUDs screen sets these; they are kept with the theme.

// give a part its own color for a place (hex or "r g b"), or "" to give it the theme's again
function HudTheme::setPart(%key, %place, %color)
{
    if (HudKit::setOwn(%key, %place, %color) != 1) {
        return 0;
    }
    HudTheme::keep();
    return 1;
}

// a part's own color for a place, hex, or "" when it uses the theme's
function HudTheme::part(%key, %place)
{
    return $HudKit::Own[%key @ "_" @ %place];
}

// every own color, as "key place hex" groups of three words
function HudTheme::parts()
{
    %out = "";
    for (%i = 0; getWord($HudKit::OwnKeys, %i) != -1; %i++) {
        %k = getWord($HudKit::OwnKeys, %i);
        for (%j = 0; %j < 4; %j++) {
            %p = getWord($HudTheme::Tokens, %j);
            if (String::len($HudKit::Own[%k @ "_" @ %p]) > 0) {
                %out = %out @ %k @ " " @ %p @ " " @ $HudKit::Own[%k @ "_" @ %p] @ " ";
            }
        }
    }
    return %out;
}

// ---- keeping it ----
// The file holds "T frame on field knob" and then the presets you saved. The first word is always there, so the
// variable is never empty (export does not write an empty one, and an old copy of the file would come back).
// The name of the theme that is set goes in a second variable, "N name" (a file from before it had none).

function HudTheme::keep()
{
    $HudTheme::SavedFile = "T " @ $HudTheme::Cur @ $HudTheme::Mine;
    $HudTheme::SavedName = "N " @ $HudTheme::Name;
    $HudTheme::SavedParts = "P " @ HudTheme::parts();
    export("$HudTheme::Saved*", $HudTheme::File);
}

// the colors std.hud has when nothing was set: frame and on as std.hud answers now, field and knob from the table
function HudTheme::start()
{
    $HudTheme::Cur = HudKit::hex(HudKit::edgeColor()) @ " " @ HudKit::hex(HudKit::onColor()) @ " " @ HudKit::hex(HudKit::fieldColor()) @ " " @ HudKit::hex(HudKit::knobColor()) @ " ";
    $HudTheme::Mine = "";
    if (Lib::fileExists("hudtheme_saved.cs")) {
        $HudTheme::SavedName = "";
        $HudTheme::SavedParts = "";
        exec("hudtheme_saved.cs");
        %saved = $HudTheme::SavedFile;
        if (getWord($HudTheme::SavedName, 0) == "N" && getWord($HudTheme::SavedName, 1) != -1) {
            $HudTheme::Name = getWord($HudTheme::SavedName, 1);
        }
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
        // the parts' own colors, "P key place hex ..."
        %parts = $HudTheme::SavedParts;
        if (getWord(%parts, 0) == "P") {
            for (%w = 1; getWord(%parts, %w + 2) != -1; %w = %w + 3) {
                HudKit::setOwn(getWord(%parts, %w), getWord(%parts, %w + 1), getWord(%parts, %w + 2));
            }
        }
    }
}

HudTheme::start();
