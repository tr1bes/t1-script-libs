// hudstudio.cs  -  Studio: one window to design the colors of every std.hud control and where the HUDs sit.
//
//   import("std.hudstudio");
//   HudStudio::open();            // the window opens in the middle of the screen
//   HudStudio::close();
//   HudStudio::flip();            // open it if it is shut, shut it if it is open
//   HudStudio::openKey("f8");     // bind a key to flip
//   HudStudio::parts();           // My HUDs: color the parts of your own HUDs one by one
//
// The window is laid out like a paint program:
//   top        the menus (File, Edit), the Theme drop-down with a name box, Save and Delete, and at the right
//              My HUDs, Layout, Original, Undo and Redo.
//   workspace  the screen being worked on, made of real controls: Match, Scoreboard, Menu, Controls (one card per
//              kind of control) or Layout (a small copy of your real screen with a box for each HUD).
//              Click any part of a screen and a blue box marks it; the Color panel jumps to its color place.
//   right      three panels, one under the other:
//              Color       the four color places as chips, and the color picker
//              Screens     the list of screens
//              Properties  what you chose: its name, kind, color place, position and size. On the Layout screen:
//                          the HUD (pick one or drag its box), the grid and Snap to grid, and your saved layouts
//                          (Save, Load, Delete, Reset every HUD, Rescan HUDs).
//   Undo       every color change is a step; Original shows the colors you opened the Studio with and Mine
//              brings yours back.
//   Export     File > Export theme asks for a name in a small dialog (OK or Cancel) and writes hudtheme_NAME.cs in
//              the config folder; File > Import themes adds every such file found there to the theme list (a file
//              made this session is found at the next start).
//
//   My HUDs    the Studio steps aside into a column on the right. Pick one of your HUDs: it comes to the middle,
//              you click its parts (a button, a slider, its frame) and give each its own color. The parts you did
//              not color keep the theme's. Done puts the HUD back where it was and brings the Studio back.
//
// The window is made to fit the screen the first time it opens: 95 percent of the screen (at least 720 by 480).

Class::create("HudStudioClass");

$HudStudio::ScreenNames = "Match Scoreboard Menu Controls Layout";
$HudStudio::ListNames = "Match Scoreboard Menu Controls";
$HudStudio::ColorScreen = "Match";
$HudStudio::PartNames = "Tabs Button Toggle Slider Segment List Input Bar";
$HudStudio::HiColor = "0.3 0.75 1";

$HudStudio::Shown = 0;
$HudStudio::DlgMade = 0;
$HudStudio::DlgShown = 0;
$HudStudio::Made = 0;
$HudStudio::N = 0;
$HudStudio::Pos = 0;
$HudStudio::Hold = 0;
$HudStudio::Cmp = 0;
$HudStudio::Token = "frame";
$HudStudio::Sel = "";
$HudStudio::LaySel = -1;

function HudStudio::about(%token)
{
    if (%token == "frame") { return "outlines of everything"; }
    if (%token == "on") { return "chosen tab, row, switch"; }
    if (%token == "field") { return "dark fill of boxes"; }
    if (%token == "knob") { return "switch knobs and edges"; }
    return "";
}

// the same line in My HUDs, where a color is for one part only
function HudStudio::partAbout(%token)
{
    if (%token == "frame") { return "this part's outline"; }
    if (%token == "on") { return "its fill when it is on"; }
    if (%token == "field") { return "its dark fill"; }
    if (%token == "knob") { return "its knob or handle"; }
    return "";
}

// ---- history (undo and redo) ----
// $HudStudio::S[0..N-1] are the colors after each step and SN[0..N-1] the name of the theme that was set then;
// Pos is the one on the screen now.

function HudStudio::reset()
{
    $HudStudio::S[0] = $HudTheme::Cur;
    $HudStudio::SN[0] = $HudTheme::Name;
    $HudStudio::N = 1;
    $HudStudio::Pos = 0;
    $HudStudio::Hold = 0;
    $HudStudio::Cmp = 0;
}

function HudStudio::unhold()
{
    $HudStudio::Hold = 0;
}

// a change was made: keep the colors as a step. Changes that follow each other quickly (a drag in the picker) share one.
function HudStudio::record(%merge)
{
    if ($HudStudio::Cmp == 1) {
        $HudStudio::Cmp = 0;
        HudStudio::label();
    }
    if (%merge == 1 && $HudStudio::Hold == 1 && $HudStudio::Pos > 0) {
        $HudStudio::S[$HudStudio::Pos] = $HudTheme::Cur;
        $HudStudio::SN[$HudStudio::Pos] = $HudTheme::Name;
        return;
    }
    $HudStudio::Pos = $HudStudio::Pos + 1;
    $HudStudio::S[$HudStudio::Pos] = $HudTheme::Cur;
    $HudStudio::SN[$HudStudio::Pos] = $HudTheme::Name;
    $HudStudio::N = $HudStudio::Pos + 1;
    if (%merge == 1) {
        $HudStudio::Hold = 1;
        schedule("HudStudio::unhold();", 1.5);
    }
    else {
        $HudStudio::Hold = 0;
    }
    HudStudio::status();
}

// put four colors on the screen without making a step, and make %name the theme that is set
function HudStudio::put(%four, %name)
{
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%four, %i));
    }
    $HudTheme::Name = %name;
    HudTheme::keep();
    HudStudio::refresh();
}

function HudStudio::undo()
{
    if ($HudStudio::Cmp == 1) {
        HudStudio::compare();
    }
    if ($HudStudio::Pos > 0) {
        $HudStudio::Pos = $HudStudio::Pos - 1;
        $HudStudio::Hold = 0;
        HudStudio::put($HudStudio::S[$HudStudio::Pos], $HudStudio::SN[$HudStudio::Pos]);
    }
    HudStudio::status();
}

function HudStudio::redo()
{
    if ($HudStudio::Cmp == 1) {
        HudStudio::compare();
    }
    if ($HudStudio::Pos < $HudStudio::N - 1) {
        $HudStudio::Pos = $HudStudio::Pos + 1;
        $HudStudio::Hold = 0;
        HudStudio::put($HudStudio::S[$HudStudio::Pos], $HudStudio::SN[$HudStudio::Pos]);
    }
    HudStudio::status();
}

// back to the colors the Studio was opened with (a step, so it can be undone)
function HudStudio::revert()
{
    HudStudio::put($HudStudio::S[0], $HudStudio::SN[0]);
    HudStudio::record(0);
}

// Original: show the colors the Studio was opened with. Press again (it says Mine) to come back to yours.
function HudStudio::compare()
{
    if ($HudStudio::Cmp != 1) {
        $HudStudio::Back = $HudTheme::Cur;
        $HudStudio::BackName = $HudTheme::Name;
        HudStudio::put($HudStudio::S[0], $HudStudio::SN[0]);
        $HudStudio::Cmp = 1;
    }
    else {
        HudStudio::put($HudStudio::Back, $HudStudio::BackName);
        $HudStudio::Cmp = 0;
    }
    HudStudio::label();
    HudStudio::status();
}

function HudStudio::label()
{
    if ($HudStudio::Made == 1) {
        if ($HudStudio::Cmp == 1) {
            HudBoxButton::setLabel($HudStudio::BCmp, "Mine");
            HudBoxButton::setOn($HudStudio::BCmp, 1);
        }
        else {
            HudBoxButton::setLabel($HudStudio::BCmp, "Original");
            HudBoxButton::setOn($HudStudio::BCmp, 0);
        }
    }
}

// ---- the inspector ----

function HudStudio::status()
{
    if ($HudStudio::Made != 1) {
        return;
    }
    HudStudio::themeShow();
    %t = "Editing " @ $HudStudio::Token @ ": " @ HudStudio::about($HudStudio::Token);
    if ($HudStudio::Screen == "Layout") {
        %t = "Drag a box to move its HUD";
    }
    HudLabel::setText($HudStudio::LStatus, %t @ "      undo " @ $HudStudio::Pos @ "   redo " @ ($HudStudio::N - 1 - $HudStudio::Pos));
}

// the picker shows the color of the place being edited
function HudStudio::refresh()
{
    if ($HudStudio::Made == 1) {
        HudColor::set($HudStudio::Color, HudTheme::get($HudStudio::Token));
    }
}

// choose which color place is edited (this does not change a color)
function HudStudio::select(%token)
{
    $HudStudio::Token = %token;
    if ($HudStudio::Made == 1) {
        for (%i = 0; %i < 4; %i++) {
            %t = getWord($HudTheme::Tokens, %i);
            HudBoxButton::setOn($HudStudio::Chip[%t], %t == %token);
        }
        HudLabel::setText($HudStudio::LAbout, HudStudio::about(%token));
    }
    HudStudio::refresh();
    HudStudio::status();
}

// a chip was clicked
function HudStudio::chipClick(%arg, %label)
{
    HudStudio::select(%arg);
}

// the picker was dragged
function HudStudio::colorChange(%arg, %rgb, %hex)
{
    if (HudTheme::get($HudStudio::Token) == HudKit::hex(HudKit::color(%hex))) {
        return;
    }
    HudTheme::set($HudStudio::Token, %hex);
    HudStudio::record(1);
}

function HudStudio::fillThemes()
{
    HudSelect::clear($HudStudio::ThemeSel);
    for (%k = 0; getWord(HudTheme::presets(), %k) != -1; %k++) {
        HudSelect::add($HudStudio::ThemeSel, getWord(HudTheme::presets(), %k));
    }
    HudStudio::themeShow();
}

// 1 if two sets of four colors are the same to within a hair (the game keeps colors as fractions, so a hex
// color read back can be one step off)
function HudStudio::sameFour(%a, %b)
{
    for (%i = 0; %i < 4; %i++) {
        if (!HudKit::sameColor(HudKit::color(getWord(%a, %i)), HudKit::color(getWord(%b, %i)))) {
            return 0;
        }
    }
    return 1;
}

// the drop-down shows the theme that is set (std.hudtheme keeps its name; changing a color keeps it too)
function HudStudio::themeShow()
{
    HudSelect::set($HudStudio::ThemeSel, HudTheme::name());
}

function HudStudio::themePick(%arg, %text, %index)
{
    HudInput::set($HudStudio::Name, %text);
    HudStudio::put(HudTheme::find(%text), %text);
    HudStudio::record(0);
}

function HudStudio::save(%arg, %label)
{
    %name = HudInput::get($HudStudio::Name);
    if (String::len(%name) == 0) {
        HudStudio::say("Type a theme name in the box first");
        return;
    }
    HudTheme::save(%name);
    HudStudio::fillThemes();
    HudStudio::say("Saved the theme " @ %name);
}

function HudStudio::delete(%arg, %label)
{
    %name = HudInput::get($HudStudio::Name);
    if (String::len(%name) == 0) {
        HudStudio::say("Pick a theme or type its name first");
        return;
    }
    HudTheme::delete(%name);
    HudStudio::fillThemes();
    HudStudio::say("Deleted the theme " @ %name);
}

// ---- files ----

// File > Export theme: a small dialog asks for a name; OK writes the file, Cancel (or Esc in the box) shuts it
function HudStudio::export()
{
    if ($HudStudio::DlgMade != 1) {
        $HudStudio::DlgMade = 1;
        %d = Obj::named("HudStudioDlg", "HudPanel", 0, 0, 300, 150, 2);
                HudKit::box(Obj::get(%d, "name"), "HudStudioDlgBg", 0, 0, 300, 150, HudKit::surfaceColor(), HudKit::edgeColor());
        HudKit::box(Obj::get(%d, "name"), "HudStudioDlgBand", 1, 1, 298, 22, HudKit::onColor(), "");
        HudStudio::text(%d, "HudStudioDlgT", 14, 5, 270, "Export theme");
        HudStudio::text(%d, "HudStudioDlgL", 14, 34, 270, "Name for the theme file:");
        $HudStudio::DlgName = Obj::named("HudStudioDlgName", "HudInput", %d, 14, 56, 270);
        $HudStudio::DlgMsg = HudStudio::text(%d, "HudStudioDlgM", 14, 84, 270, "");
        %b = Obj::named("HudStudioDlgOk", "HudBoxButton", %d, 14, 112, 130, "OK");
        HudBoxButton::onClick(%b, "HudStudio::exportOk", "");
        %b = Obj::named("HudStudioDlgCancel", "HudBoxButton", %d, 154, 112, 130, "Cancel");
        HudBoxButton::onClick(%b, "HudStudio::exportCancel", "");
        $HudStudio::Dlg = %d;
    }
    %name = HudInput::get($HudStudio::Name);
    if (String::len(%name) == 0) {
        %name = HudTheme::name();
        if (HudStudio::goodName(%name) != 1) {
            %name = "mytheme";
        }
    }
    HudInput::set($HudStudio::DlgName, %name);
    HudLabel::setText($HudStudio::DlgMsg, "Letters, digits, _ and - only");
    HudPanel::show($HudStudio::Dlg);
    HudPanel::center($HudStudio::Dlg);
    $HudStudio::DlgShown = 1;
}

function HudStudio::exportCancel(%arg, %label)
{
    HudPanel::hide($HudStudio::Dlg);
    $HudStudio::DlgShown = 0;
}

// 1 if the name can be a file name: letters, digits, _ and - only
function HudStudio::goodName(%name)
{
    if (String::len(%name) == 0) {
        return 0;
    }
    for (%i = 0; %i < String::len(%name); %i++) {
        %c = String::getSubStr(%name, %i, 1);
        if (String::findSubStr("abcdefghijklmnopqrstuvwxyz0123456789_-", %c) == -1) {
            return 0;
        }
    }
    return 1;
}

function HudStudio::exportOk(%arg, %label)
{
    %name = HudInput::get($HudStudio::DlgName);
    if (HudStudio::goodName(%name) != 1) {
        HudLabel::setText($HudStudio::DlgMsg, "Not a good name: use letters, digits, _ and -");
        return;
    }
    HudStudio::writeExport(%name);
    HudPanel::hide($HudStudio::Dlg);
    $HudStudio::DlgShown = 0;
}

// write the colors now to config\hudtheme_NAME.cs
function HudStudio::writeExport(%name)
{
    $HudStudio::Out = "T " @ %name @ " " @ $HudTheme::Cur;
    export("$HudStudio::Out", "config\\hudtheme_" @ %name @ ".cs");
    HudLabel::setText($HudStudio::LStatus, "Exported config\\hudtheme_" @ %name @ ".cs");
}

function HudStudio::import()
{
    %pat = "hudtheme_*.cs";
    %n = 0;
    for (%f = File::findFirst(%pat); String::len(%f) > 0; %f = File::findNext(%pat)) {
        if (String::findSubStr(%f, "hudtheme_saved") == -1) {
            exec(%f);
            %w = $HudStudio::Out;
            if (getWord(%w, 0) == "T" && HudTheme::addPreset(getWord(%w, 1), getWord(%w, 2) @ " " @ getWord(%w, 3) @ " " @ getWord(%w, 4) @ " " @ getWord(%w, 5))) {
                %n++;
            }
        }
    }
    HudStudio::fillThemes();
    if (%n == 0) {
        // the game lists the config folder once, at start: newer files show after a restart
        HudLabel::setText($HudStudio::LStatus, "No theme files found: put hudtheme_NAME.cs in config and restart the game");
        return;
    }
    HudLabel::setText($HudStudio::LStatus, "Imported " @ %n @ " theme(s)");
}

// ---- the screens ----

// show a screen in the workspace: Match, Scoreboard, Menu, Controls or Layout
function HudStudio::show(%name)
{
    %idx = -1;
    for (%i = 0; getWord($HudStudio::ScreenNames, %i) != -1; %i++) {
        if (getWord($HudStudio::ScreenNames, %i) == %name) {
            %idx = %i;
            %name = getWord($HudStudio::ScreenNames, %i);
        }
    }
    if (%idx == -1) {
        return;
    }
    HudSelect::close($HudStudio::ThemeSel);
    HudSelect::close($HudStudio::LayHudSel);
    HudStudio::hiClear();
    $HudStudio::Sel = "";
    for (%i = 0; getWord($HudStudio::ScreenNames, %i) != -1; %i++) {
        %s = getWord($HudStudio::ScreenNames, %i);
        HudSection::place($HudStudio::Sec[%s], $HudStudio::WX, $HudStudio::WY, %s == %name);
    }
    $HudStudio::Screen = %name;
    if (%name != "Layout") {
        $HudStudio::ColorScreen = %name;
        HudList::select($HudStudio::ScreenList, %idx);
    }
    else {
        HudList::select($HudStudio::ScreenList, -1);
    }
    HudBoxButton::setOn($HudStudio::BLayout, %name == "Layout");
    HudSection::place($HudStudio::PropColor, $HudStudio::IX, $HudStudio::PY, %name != "Layout");
    HudSection::place($HudStudio::PropLayout, $HudStudio::IX, $HudStudio::PY, %name == "Layout");
    if (%name == "Layout") {
        HudStudio::layShow();
    }
    else {
        HudStudio::props();
    }
    HudStudio::status();
}

// the Layout button: the Layout screen, or back to the screen you were coloring
function HudStudio::layoutClick(%arg, %label)
{
    if ($HudStudio::Screen == "Layout") {
        HudStudio::show($HudStudio::ColorScreen);
    }
    else {
        HudStudio::show("Layout");
    }
}

// a row of the Screens list was clicked
function HudStudio::screenPick(%arg, %text, %index)
{
    HudStudio::show(%text);
}

// a line of the Properties panel, in the white font
function HudStudio::ptext(%l, %text)
{
    HudLabel::setText(%l, "<f2>" @ %text);
}

// a line in the status bar at the bottom
function HudStudio::say(%text)
{
    HudLabel::setText($HudStudio::LStatus, %text);
}

// ---- small building blocks ----

// a text line: a label with its text, in a section or panel
function HudStudio::text(%s, %key, %x, %y, %w, %text)
{
    %l = Obj::named(%key, "HudLabel", %s, %x, %y, %w, 14);
    HudLabel::setText(%l, %text);
    return %l;
}

// a box with the frame outline and the field fill, like a HUD of the game
function HudStudio::hudBox(%s, %key, %x, %y, %w, %h)
{
    HudKit::box(Obj::get(%s, "name"), %key, %x, %y, %w, %h, HudKit::fieldColor(), HudKit::edgeColor());
}

// a see-through button that does nothing: a press on an empty spot would otherwise fall through to the
// window and drag the whole Studio. What is made after it is on top of it.
function HudStudio::stop(%s, %key, %x, %y, %w, %h)
{
    if ($HudKit::LabelMade[%key] != 1) {
        $HudKit::LabelMade[%key] = 1;
        %b = newObject(%key, FearGui::FGUniversalButton, %x, %y, %w, %h);
        HudKit::addChild(Obj::get(%s, "name"), %key);
        %b.active = "True";
    }
}

// the dark picture a screen sits on, with a stop over it
function HudStudio::canvas(%s, %key, %w, %h)
{
    HudKit::box(Obj::get(%s, "name"), %key, 0, 0, %w, %h, "0.13 0.15 0.17", "");
    HudStudio::stop(%s, %key @ "Stop", 0, 0, %w, %h);
}

// the title band of a panel in the right column
function HudStudio::head(%s, %key, %y, %w, %text)
{
    HudKit::box(Obj::get(%s, "name"), %key, 0, %y, %w, 20, HudKit::surfaceColor(), HudKit::edgeColor());
    HudStudio::text(%s, %key @ "T", 8, %y + 1, %w - 16, %text);
}

// a panel of the right column: a title band, and a see-through stop under the panel (a press on an empty spot
// does not drag the window)
function HudStudio::panel(%s, %key, %w, %h, %title)
{
    HudStudio::stop(%s, %key @ "Stop", 0, 0, %w, %h);
    HudStudio::head(%s, %key @ "H", 0, %w, %title);
}

// a text box with a frame all round it (the game's box draws only a line under the text)
function HudStudio::field(%s, %key, %x, %y, %w)
{
    HudKit::box(Obj::get(%s, "name"), %key @ "Fr", %x - 1, %y - 1, %w + 2, 20, HudKit::fieldColor(), HudKit::edgeColor());
    return Obj::named(%key, "HudInput", %s, %x, %y, %w);
}

// remember a part of a screen: where it is (for the blue box), its color place, a name and its kind
function HudStudio::mark(%s, %key, %x, %y, %w, %h, %token, %what, %kind)
{
    $HudStudio::MSec[%key] = %s;
    $HudStudio::MX[%key] = %x;
    $HudStudio::MY[%key] = %y;
    $HudStudio::MW[%key] = %w;
    $HudStudio::MH[%key] = %h;
    $HudStudio::MTok[%key] = %token;
    $HudStudio::MWhat[%key] = %what;
    $HudStudio::MKind[%key] = %kind;
}

// make a plain box of a screen clickable: an empty button over it (made after the box and its text)
function HudStudio::clicker(%s, %key, %x, %y, %w, %h, %token, %what)
{
    %b = Obj::named(%key, "HudButton", %s, %x, %y, %w, %h);
    HudButton::onClick(%b, "HudStudio::pick", %key);
    HudStudio::mark(%s, %key, %x, %y, %w, %h, %token, %what, "HUD box");
}

// ---- choosing a part: the blue box and the Properties panel ----

// a part of a screen was used (%arg is its key), or a color place was named (%arg is frame, on, field or knob)
function HudStudio::pick(%arg, %a, %b)
{
    %tok = $HudStudio::MTok[%arg];
    if (String::len(%tok) == 0) {
        %tok = %arg;
    }
    else {
        $HudStudio::Sel = %arg;
        HudStudio::hiDraw($HudStudio::MSec[%arg], $HudStudio::MX[%arg], $HudStudio::MY[%arg], $HudStudio::MW[%arg], $HudStudio::MH[%arg]);
    }
    if (%tok != $HudStudio::Token) {
        HudStudio::select(%tok);
    }
    HudStudio::props();
}

function HudStudio::props()
{
    if ($HudStudio::Made != 1) {
        return;
    }
    %k = $HudStudio::Sel;
    if (String::len(%k) == 0) {
        HudStudio::ptext($HudStudio::PName, "Nothing chosen");
        HudStudio::ptext($HudStudio::PKind, "Click any part");
        HudStudio::ptext($HudStudio::PTok, "");
        HudStudio::ptext($HudStudio::PPos, "");
        HudStudio::ptext($HudStudio::PSize, "");
        return;
    }
    HudStudio::ptext($HudStudio::PName, $HudStudio::MWhat[%k]);
    HudStudio::ptext($HudStudio::PKind, "Kind: " @ $HudStudio::MKind[%k]);
    HudStudio::ptext($HudStudio::PTok, "Color: " @ $HudStudio::MTok[%k]);
    HudStudio::ptext($HudStudio::PPos, "Position: " @ $HudStudio::MX[%k] @ " " @ $HudStudio::MY[%k]);
    HudStudio::ptext($HudStudio::PSize, "Size: " @ $HudStudio::MW[%k] @ " x " @ $HudStudio::MH[%k]);
}

// the blue box: four thin lines just outside the chosen part, made on top of the screen it is in
function HudStudio::hiClear()
{
    if ($HudStudio::HiOn == 1) {
        for (%i = 0; %i < 4; %i++) {
            %c = Control::getId("HudStudioHi" @ $HudStudio::HiGen @ "_" @ %i);
            if (%c != -1) {
                deleteObject(%c);
            }
        }
    }
    $HudStudio::HiOn = 0;
}

function HudStudio::hiDraw(%s, %x, %y, %w, %h)
{
    HudStudio::hiClear();
    $HudStudio::HiGen = $HudStudio::HiGen + 1;
    $HudStudio::HiW = %w;
    $HudStudio::HiH = %h;
    %sn = Obj::get(%s, "name");
    %g = "HudStudioHi" @ $HudStudio::HiGen @ "_";
    HudKit::box(%sn, %g @ 0, 0, 0, %w + 6, 2, $HudStudio::HiColor, "");
    HudKit::box(%sn, %g @ 1, 0, 0, %w + 6, 2, $HudStudio::HiColor, "");
    HudKit::box(%sn, %g @ 2, 0, 0, 2, %h + 6, $HudStudio::HiColor, "");
    HudKit::box(%sn, %g @ 3, 0, 0, 2, %h + 6, $HudStudio::HiColor, "");
    $HudStudio::HiOn = 1;
    HudStudio::hiMove(%x, %y);
}

function HudStudio::hiMove(%x, %y)
{
    if ($HudStudio::HiOn != 1) {
        return;
    }
    %g = "HudStudioHi" @ $HudStudio::HiGen @ "_";
    Control::getId(%g @ 0).position = (%x - 3) @ " " @ (%y - 3);
    Control::getId(%g @ 1).position = (%x - 3) @ " " @ (%y + $HudStudio::HiH + 1);
    Control::getId(%g @ 2).position = (%x - 3) @ " " @ (%y - 3);
    Control::getId(%g @ 3).position = (%x + $HudStudio::HiW + 1) @ " " @ (%y - 3);
}

// ---- the mock screens ----
// Each is made top to bottom and left to right: a label or button reaches to the right edge of its screen and
// covers what was made before it there.

function HudStudio::mockMatch(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsMcBg", %w, %h);
    // compass
    %cx = floor(%w / 2) - 90;
    HudStudio::hudBox(%s, "HsMcCompass", %cx, 10, 180, 22);
    HudStudio::text(%s, "HsMcCompassT", %cx + 10, 14, 170, "W  NW  N  NE  E");
    HudStudio::clicker(%s, "HsMcCompassK", %cx, 10, 180, 22, "frame", "Compass");
    // team score
    HudStudio::hudBox(%s, "HsMcScore", %w - 176, 10, 166, 42);
    HudStudio::text(%s, "HsMcScoreA", %w - 168, 15, 150, "Blood Eagle     3");
    HudStudio::text(%s, "HsMcScoreB", %w - 168, 32, 150, "Diamond Sword   2");
    HudStudio::clicker(%s, "HsMcScoreK", %w - 176, 10, 166, 42, "frame", "Team score");
    // chat
    HudStudio::hudBox(%s, "HsMcChat", 10, 62, 200, 62);
    HudStudio::text(%s, "HsMcChat1", 16, 67, 190, "Ana: flag is ours");
    HudStudio::text(%s, "HsMcChat2", 16, 83, 190, "Bo: heading out");
    HudStudio::text(%s, "HsMcChat3", 16, 99, 190, "Cy: need repairs");
    HudStudio::clicker(%s, "HsMcChatK", 10, 62, 200, 62, "frame", "Chat");
    // flag
    %fy = floor(%h / 2) - 14;
    HudStudio::hudBox(%s, "HsMcFlag", %w - 176, %fy, 166, 28);
    HudStudio::text(%s, "HsMcFlagT", %w - 168, %fy + 7, 150, "Enemy flag: home");
    HudStudio::clicker(%s, "HsMcFlagK", %w - 176, %fy, 166, 28, "frame", "Flag status");
    // crosshair
    HudStudio::text(%s, "HsMcCross", floor(%w / 2) - 3, floor(%h / 2) - 7, 12, "+");
    // health and energy
    HudStudio::hudBox(%s, "HsMcBars", 10, %h - 56, 196, 46);
    HudStudio::text(%s, "HsMcHealthT", 16, %h - 52, 60, "Armor");
    %b = Obj::named("HsMcHealth", "HudBar", %s, 62, %h - 50, 138, 12);
    HudBar::set(%b, 75);
    HudStudio::text(%s, "HsMcEnergyT", 16, %h - 32, 60, "Energy");
    %b = Obj::named("HsMcEnergy", "HudBar", %s, 62, %h - 30, 138, 12);
    HudBar::set(%b, 40);
    HudStudio::clicker(%s, "HsMcBarsK", 10, %h - 56, 196, 46, "frame", "Armor and energy");
    // the items
    for (%i = 0; %i < 5; %i++) {
        %k = "HsMcItem" @ %i;
        %x = %w - 10 - (5 - %i) * 36;
        %b = Obj::named(%k, "HudBoxButton", %s, %x, %h - 34, 32, %i + 1);
        if (%i == 1) {
            HudBoxButton::setOn(%b, 1);
            HudStudio::mark(%s, %k, %x, %h - 34, 32, 20, "on", "Item 2 (in hand)", "HudBoxButton");
        }
        else {
            HudStudio::mark(%s, %k, %x, %h - 34, 32, 20, "frame", "Item " @ (%i + 1), "HudBoxButton");
        }
        HudBoxButton::onClick(%b, "HudStudio::pick", %k);
    }
}

function HudStudio::mockScore(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsScBg", %w, %h);
    HudStudio::hudBox(%s, "HsScBox", 10, 10, %w - 20, %h - 20);
    HudStudio::stop(%s, "HsScBoxStop", 10, 10, %w - 20, %h - 20);
    HudStudio::text(%s, "HsScTitle", 20, 15, %w - 40, "Scoreboard        Blood Eagle 3   Diamond Sword 2");
    HudStudio::clicker(%s, "HsScTitleK", 10, 10, %w - 20, 22, "frame", "Scoreboard box");
    %t = Obj::named("HsScTabs", "HudTabs", %s, 20, 36);
    HudTabs::add(%t, "Blood Eagle");
    HudTabs::add(%t, "Diamond Sword");
    HudTabs::onSelect(%t, "HudStudio::pick", "HsScTabs");
    HudStudio::mark(%s, "HsScTabs", 20, 36, Obj::get(%t, "nextx") - 24, 20, "on", "Team tabs", "HudTabs");
    // the tabs' page reaches over everything under them: a stop on it keeps the window still
    HudStudio::stop(%s, "HsScPageStop", 10, 60, %w - 20, %h - 70);
    %l = Obj::named("HsScList", "HudList", %s, 20, 66, %w - 40, %h - 110);
    HudList::add(%l, "Ana        12     3");
    HudList::add(%l, "Bo          8     5");
    HudList::add(%l, "Cy          5     7");
    HudList::add(%l, "Dee         2     9");
    HudList::add(%l, "Eli         7     4");
    HudList::add(%l, "Fay         3     6");
    HudList::add(%l, "Gus        10     2");
    HudList::add(%l, "Hal         1     8");
    HudList::select(%l, 1);
    HudList::onPick(%l, "HudStudio::pick", "HsScList");
    HudStudio::mark(%s, "HsScList", 20, 66, %w - 40, %h - 110, "on", "Player list", "HudList");
    %b = Obj::named("HsScBar", "HudBar", %s, 20, %h - 34, %w - 40, 12);
    HudBar::set(%b, 55);
    HudStudio::clicker(%s, "HsScBarK", 20, %h - 34, %w - 40, 12, "frame", "Team score bar");
}

function HudStudio::mockMenu(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsMnBg", %w, %h);
    %mw = 300;
    %mh = 248;
    %x = floor((%w - %mw) / 2);
    %y = floor((%h - %mh) / 2);
    %bw = %mw - 24;
    HudStudio::hudBox(%s, "HsMnBox", %x, %y, %mw, %mh);
    HudStudio::stop(%s, "HsMnBoxStop", %x, %y, %mw, %mh);
    HudStudio::text(%s, "HsMnTitle", %x + 12, %y + 8, %bw, "Options");
    HudStudio::clicker(%s, "HsMnTitleK", %x, %y, %mw, 26, "frame", "Menu box");
    %b = Obj::named("HsMnPlay", "HudBoxButton", %s, %x + 12, %y + 32, %bw, "Play");
    HudBoxButton::setOn(%b, 1);
    HudBoxButton::onClick(%b, "HudStudio::pick", "HsMnPlay");
    HudStudio::mark(%s, "HsMnPlay", %x + 12, %y + 32, %bw, 20, "on", "Play button (chosen)", "HudBoxButton");
    %b = Obj::named("HsMnServers", "HudBoxButton", %s, %x + 12, %y + 58, %bw, "Servers");
    HudBoxButton::onClick(%b, "HudStudio::pick", "HsMnServers");
    HudStudio::mark(%s, "HsMnServers", %x + 12, %y + 58, %bw, 20, "frame", "Servers button", "HudBoxButton");
    %b = Obj::named("HsMnQuit", "HudBoxButton", %s, %x + 12, %y + 84, %bw, "Quit");
    HudBoxButton::onClick(%b, "HudStudio::pick", "HsMnQuit");
    HudStudio::mark(%s, "HsMnQuit", %x + 12, %y + 84, %bw, 20, "frame", "Quit button", "HudBoxButton");
    %g = Obj::named("HsMnSound", "HudToggle", %s, %x + 12, %y + 114, "Sound");
    HudToggle::set(%g, 1);
    HudToggle::onChange(%g, "HudStudio::pick", "HsMnSound");
    HudStudio::mark(%s, "HsMnSound", %x + 12, %y + 114, 46 + Text::width("Sound"), 18, "knob", "Sound switch", "HudToggle");
    %i = Obj::named("HsMnName", "HudInput", %s, %x + 12, %y + 142, %bw);
    HudInput::set(%i, "player name");
    HudInput::onChange(%i, "HudStudio::pick", "HsMnName");
    HudStudio::mark(%s, "HsMnName", %x + 12, %y + 142, %bw, 19, "field", "Name box", "HudInput");
    %sl = Obj::named("HsMnVol", "HudSlider", %s, %x + 12, %y + 172, %bw, "0 10");
    HudSlider::set(%sl, 6);
    HudSlider::onChange(%sl, "HudStudio::pick", "HsMnVol");
    HudStudio::mark(%s, "HsMnVol", %x + 12, %y + 172, %bw, 16, "knob", "Volume slider", "HudSlider");
    %hw = floor((%bw - 8) / 2);
    %b = Obj::named("HsMnOk", "HudBoxButton", %s, %x + 12, %y + 208, %hw, "OK");
    HudBoxButton::onClick(%b, "HudStudio::pick", "HsMnOk");
    HudStudio::mark(%s, "HsMnOk", %x + 12, %y + 208, %hw, 20, "frame", "OK button", "HudBoxButton");
    %b = Obj::named("HsMnCancel", "HudBoxButton", %s, %x + 20 + %hw, %y + 208, %hw, "Cancel");
    HudBoxButton::onClick(%b, "HudStudio::pick", "HsMnCancel");
    HudStudio::mark(%s, "HsMnCancel", %x + 20 + %hw, %y + 208, %hw, 20, "frame", "Cancel button", "HudBoxButton");
}

// how tall the samples of a part are
function HudStudio::partH(%n)
{
    if (%n == "Slider") { return 44; }
    if (%n == "List") { return 100; }
    if (%n == "Input") { return 46; }
    if (%n == "Bar") { return 52; }
    return 20;
}

// every kind of control on one screen: a card each, two to a row, each row as tall as its tallest samples.
// Tabs come first: its page reaches over everything under it, so what is made after it must be on top.
function HudStudio::mockControls(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsCtBg", %w, %h);
    %cw = floor((%w - 30) / 2);
    %cy = 10;
    for (%i = 0; getWord($HudStudio::PartNames, %i) != -1; %i = %i + 2) {
        %ch = HudStudio::partH(getWord($HudStudio::PartNames, %i));
        if (HudStudio::partH(getWord($HudStudio::PartNames, %i + 1)) > %ch) {
            %ch = HudStudio::partH(getWord($HudStudio::PartNames, %i + 1));
        }
        for (%col = 0; %col < 2; %col++) {
            %n = getWord($HudStudio::PartNames, %i + %col);
            %cx = 10 + %col * (%cw + 10);
            HudStudio::hudBox(%s, "HsCt" @ %n @ "Card", %cx, %cy, %cw, %ch + 40);
            HudStudio::stop(%s, "HsCt" @ %n @ "Stop", %cx, %cy, %cw, %ch + 40);
            HudStudio::text(%s, "HsCt" @ %n @ "T", %cx + 10, %cy + 6, %cw - 20, %n);
            HudStudio::partMake(%n, %s, %cx + 10, %cy + 28, %cw - 20, HudStudio::partH(%n));
            if (%n == "Tabs") {
                HudStudio::stop(%s, "HsCtPageStop", 0, %cy + 52, %w, %h - %cy - 52);
            }
        }
        %cy = %cy + %ch + 50;
    }
}

// the samples on one card, at %x %y in a room %w by %h
function HudStudio::partMake(%n, %s, %x, %y, %w, %h)
{
    %sw = %w;
    if (%sw > 300) {
        %sw = 300;
    }
    if (%n == "Tabs") {
        %t = Obj::named("HsPtTabs", "HudTabs", %s, %x, %y);
        HudTabs::add(%t, "First");
        HudTabs::add(%t, "Second");
        HudTabs::add(%t, "Third");
        HudTabs::onSelect(%t, "HudStudio::pick", "HsPtTabs");
        HudStudio::mark(%s, "HsPtTabs", %x, %y, Obj::get(%t, "nextx") - %x - 4, 20, "on", "Tabs", "HudTabs");
    }
    if (%n == "Button") {
        %b = Obj::named("HsPtBtnOff", "HudBoxButton", %s, %x, %y, 120, "Not chosen");
        HudBoxButton::onClick(%b, "HudStudio::pick", "HsPtBtnOff");
        HudStudio::mark(%s, "HsPtBtnOff", %x, %y, 120, 20, "frame", "Button, not chosen", "HudBoxButton");
        %b = Obj::named("HsPtBtnOn", "HudBoxButton", %s, %x + 130, %y, 120, "Chosen");
        HudBoxButton::setOn(%b, 1);
        HudBoxButton::onClick(%b, "HudStudio::pick", "HsPtBtnOn");
        HudStudio::mark(%s, "HsPtBtnOn", %x + 130, %y, 120, 20, "on", "Button, chosen", "HudBoxButton");
    }
    if (%n == "Toggle") {
        %g = Obj::named("HsPtTogOn", "HudToggle", %s, %x, %y, "Sound");
        HudToggle::set(%g, 1);
        HudToggle::onChange(%g, "HudStudio::pick", "HsPtTogOn");
        HudStudio::mark(%s, "HsPtTogOn", %x, %y, 46 + Text::width("Sound"), 18, "knob", "Switch, on", "HudToggle");
        %g = Obj::named("HsPtTogOff", "HudToggle", %s, %x + 130, %y, "Music");
        HudToggle::onChange(%g, "HudStudio::pick", "HsPtTogOff");
        HudStudio::mark(%s, "HsPtTogOff", %x + 130, %y, 46 + Text::width("Music"), 18, "knob", "Switch, off", "HudToggle");
    }
    if (%n == "Slider") {
        %sl = Obj::named("HsPtSlider", "HudSlider", %s, %x, %y, %sw, "0 10");
        HudSlider::set(%sl, 4);
        HudSlider::onChange(%sl, "HudStudio::pick", "HsPtSlider");
        HudStudio::mark(%s, "HsPtSlider", %x, %y, %sw, 16, "knob", "Slider", "HudSlider");
        %sl = Obj::named("HsPtSlider2", "HudSlider", %s, %x, %y + 28, %sw, "0 10");
        HudSlider::set(%sl, 8);
        HudSlider::onChange(%sl, "HudStudio::pick", "HsPtSlider2");
        HudStudio::mark(%s, "HsPtSlider2", %x, %y + 28, %sw, 16, "knob", "Slider", "HudSlider");
    }
    if (%n == "Segment") {
        %g = Obj::named("HsPtSeg", "HudSegment", %s, %x, %y, 70);
        HudSegment::add(%g, "One");
        HudSegment::add(%g, "Two");
        HudSegment::add(%g, "Three");
        HudSegment::onChange(%g, "HudStudio::pick", "HsPtSeg");
        HudStudio::mark(%s, "HsPtSeg", %x, %y, 208, 20, "on", "Segment", "HudSegment");
    }
    if (%n == "List") {
        %l = Obj::named("HsPtList", "HudList", %s, %x, %y, %sw, %h);
        HudList::add(%l, "Ana");
        HudList::add(%l, "Bo");
        HudList::add(%l, "Cy");
        HudList::add(%l, "Di");
        HudList::add(%l, "Eve");
        HudList::add(%l, "Flo");
        HudList::select(%l, 1);
        HudList::onPick(%l, "HudStudio::pick", "HsPtList");
        HudStudio::mark(%s, "HsPtList", %x, %y, %sw, %h, "on", "List", "HudList");
    }
    if (%n == "Input") {
        %i = Obj::named("HsPtInput", "HudInput", %s, %x, %y, %sw);
        HudInput::set(%i, "type here");
        HudInput::onChange(%i, "HudStudio::pick", "HsPtInput");
        HudStudio::mark(%s, "HsPtInput", %x, %y, %sw, 19, "field", "Text box", "HudInput");
        HudStudio::text(%s, "HsPtInputH", %x, %y + 28, %sw, "Type in the box to choose it");
    }
    if (%n == "Bar") {
        %b = Obj::named("HsPtBar1", "HudBar", %s, %x, %y, %sw, 12);
        HudBar::set(%b, 25);
        %b = Obj::named("HsPtBar2", "HudBar", %s, %x, %y + 20, %sw, 12);
        HudBar::set(%b, 60);
        %b = Obj::named("HsPtBar3", "HudBar", %s, %x, %y + 40, %sw, 12);
        HudBar::set(%b, 100);
        HudStudio::clicker(%s, "HsPtBarK", %x, %y, %sw, 52, "frame", "Bars");
    }
}

// ---- building the window ----

function HudStudio::build()
{
    %sw = getWord(playGui.extent, 0);
    %sh = getWord(playGui.extent, 1);
    %W = floor(%sw * 19 / 20);
    %H = floor(%sh * 19 / 20);
    if (%W < 720) { %W = 720; }
    if (%H < 480) { %H = 480; }
    if (%W > %sw) { %W = %sw; }
    if (%H > %sh) { %H = %sh; }
    $HudStudio::W = %W;
    $HudStudio::H = %H;

    %p = Obj::named("HudStudio", "HudPanel", 40, 30, %W, %H, 2);
    HudPanel::setTitle(%p, "Studio");
    $HudStudio::Panel = %p;
    %pn = Obj::get(%p, "name");

    // ---- the top bar, made left to right (a label or button reaches to the right edge and would cover
    // what was made before it): the menus, the theme row, then Original, Undo and Redo at the right end.
    // On a narrow window the theme row goes under the menus.
    %m = Obj::named("HudStudioMenu", "HudMenuBar", %p, 8, 28);
    HudMenuBar::add(%m, "File/Export theme", "HudStudio::export");
    HudMenuBar::add(%m, "File/Import themes", "HudStudio::import");
    HudMenuBar::add(%m, "File/Close", "HudStudio::close");
    HudMenuBar::add(%m, "Edit/Undo", "HudStudio::undo");
    HudMenuBar::add(%m, "Edit/Redo", "HudStudio::redo");
    HudMenuBar::add(%m, "Edit/Back to the start colors", "HudStudio::revert");
    $HudStudio::Bar = %m;
    if (%W >= 960) {
        %tx = 124;
        %ty = 28;
        %wy = 56;
    }
    else {
        %tx = 8;
        %ty = 56;
        %wy = 84;
    }
    HudStudio::text(%p, "HudStudioLTheme", %tx, %ty + 2, 46, "Theme");
    $HudStudio::ThemeSel = Obj::named("HudStudioThemeSel", "HudSelect", %p, %tx + 48, %ty, 200, "");
    HudSelect::onChange($HudStudio::ThemeSel, "HudStudio::themePick", "");
    HudSelect::setEmpty($HudStudio::ThemeSel, "pick a theme");
    $HudStudio::Name = HudStudio::field(%p, "HudStudioName", %tx + 257, %ty + 1, 120);
    %b = Obj::named("HudStudioSave", "HudBoxButton", %p, %tx + 386, %ty, 56, "Save");
    HudBoxButton::onClick(%b, "HudStudio::save", "");
    %b = Obj::named("HudStudioDelete", "HudBoxButton", %p, %tx + 446, %ty, 64, "Delete");
    HudBoxButton::onClick(%b, "HudStudio::delete", "");
    %b = Obj::named("HudStudioPartsBtn", "HudBoxButton", %p, %W - 8 - 64 - 63 - 6 - 84 - 6 - 80 - 6 - 80, 28, 80, "My HUDs");
    HudBoxButton::onClick(%b, "HudStudio::partsClick", "");
    $HudStudio::BLayout = Obj::named("HudStudioLayoutBtn", "HudBoxButton", %p, %W - 8 - 64 - 63 - 6 - 84 - 6 - 80, 28, 80, "Layout");
    HudBoxButton::onClick($HudStudio::BLayout, "HudStudio::layoutClick", "");
    $HudStudio::BCmp = Obj::named("HudStudioCmp", "HudBoxButton", %p, %W - 8 - 64 - 63 - 6 - 84, 28, 84, "Original");
    HudBoxButton::onClick($HudStudio::BCmp, "HudStudio::cmpClick", "");
    $HudStudio::BUndo = Obj::named("HudStudioUndo", "HudBoxButton", %p, %W - 8 - 64 - 63, 28, 64, "< Undo");
    HudBoxButton::onClick($HudStudio::BUndo, "HudStudio::undoClick", "");
    $HudStudio::BRedo = Obj::named("HudStudioRedo", "HudBoxButton", %p, %W - 8 - 64, 28, 64, "Redo >");
    HudBoxButton::onClick($HudStudio::BRedo, "HudStudio::redoClick", "");

    // ---- the workspace: one container per screen, all in the same place; one shows at a time
    %iw = 206;
    %ix = %W - 8 - %iw;
    $HudStudio::WX = 8;
    $HudStudio::WY = %wy;
    %ww = %ix - 8 - 8;
    %wh = %H - %wy - 28;
    for (%i = 0; getWord($HudStudio::ScreenNames, %i) != -1; %i++) {
        %n = getWord($HudStudio::ScreenNames, %i);
        %s = Obj::named("HudStudioScr" @ %n, "HudSection", %p, 8, %wy, %ww, %wh);
        $HudStudio::Sec[%n] = %s;
        if (%n == "Match") { HudStudio::mockMatch(%s, %ww, %wh); }
        if (%n == "Scoreboard") { HudStudio::mockScore(%s, %ww, %wh); }
        if (%n == "Menu") { HudStudio::mockMenu(%s, %ww, %wh); }
        if (%n == "Controls") { HudStudio::mockControls(%s, %ww, %wh); }
        if (%n == "Layout") { HudStudio::mockLayout(%s, %ww, %wh); }
        HudSection::place(%s, 8, %wy, 0);
    }

    // ---- the right column: Color, Screens and Properties, one under the other. Each is a framed panel with a
    // title band; what is in it sits 8 pixels in from the sides (%px) and is %cw wide.
    $HudStudio::IX = %ix;
    %px = 8;
    %cw = %iw - 16;
    %c = Obj::named("HudStudioPColor", "HudSection", %p, %ix, %wy, %iw, 262);
    HudStudio::panel(%c, "HudStudioBColor", %iw, 262, "Color");
    for (%i = 0; %i < 4; %i++) {
        %t = getWord($HudTheme::Tokens, %i);
        HudKit::box(Obj::get(%c, "name"), "HudStudioSw" @ %t, %px, 29 + %i * 22, 18, 18, HudTheme::rgb(%t), HudKit::edgeColor());
        $HudStudio::Chip[%t] = Obj::named("HudStudioChip" @ %t, "HudBoxButton", %c, %px + 24, 28 + %i * 22, %cw - 24, %t);
        HudBoxButton::onClick($HudStudio::Chip[%t], "HudStudio::chipClick", %t);
    }
    $HudStudio::LAbout = HudStudio::text(%c, "HudStudioAbout", %px, 118, %cw, "");
    $HudStudio::Color = Obj::named("HudStudioColor", "HudColor", %c, %px + 1, 138);
    HudColor::onChange($HudStudio::Color, "HudStudio::colorChange", "");
    HudSection::place(%c, %ix, %wy, 1);

    %sy = %wy + 268;
    %l = Obj::named("HudStudioPScreens", "HudSection", %p, %ix, %sy, %iw, 104);
    HudStudio::panel(%l, "HudStudioBScreens", %iw, 104, "Screens");
    $HudStudio::ScreenList = Obj::named("HudStudioScreenList", "HudList", %l, %px, 28, %cw, 68);
    for (%i = 0; getWord($HudStudio::ListNames, %i) != -1; %i++) {
        HudList::add($HudStudio::ScreenList, getWord($HudStudio::ListNames, %i));
    }
    HudList::onPick($HudStudio::ScreenList, "HudStudio::screenPick", "");
    HudSection::place(%l, %ix, %sy, 1);

    // Properties: what was chosen on a screen, or on the Layout screen the HUD, the grid and the saved layouts
    %py = %sy + 110;
    $HudStudio::PY = %py;
    %r = Obj::named("HudStudioPProps", "HudSection", %p, %ix, %py, %iw, 132);
    $HudStudio::PropColor = %r;
    HudStudio::panel(%r, "HudStudioBProps", %iw, 132, "Properties");
    $HudStudio::PName = HudStudio::text(%r, "HudStudioPName", %px, 28, %cw, "");
    $HudStudio::PKind = HudStudio::text(%r, "HudStudioPKind", %px, 48, %cw, "");
    $HudStudio::PTok = HudStudio::text(%r, "HudStudioPTok", %px, 68, %cw, "");
    $HudStudio::PPos = HudStudio::text(%r, "HudStudioPPos", %px, 88, %cw, "");
    $HudStudio::PSize = HudStudio::text(%r, "HudStudioPSize", %px, 108, %cw, "");
    HudSection::place(%r, %ix, %py, 1);

    %li = Obj::named("HudStudioPLayout", "HudSection", %p, %ix, %py, %iw, 392);
    $HudStudio::PropLayout = %li;
    HudStudio::panel(%li, "HudStudioBLay", %iw, 392, "Properties");
    HudStudio::text(%li, "HudStudioLayHudT", %px, 33, 34, "<f2>HUD");
    $HudStudio::LayHudSel = Obj::named("HudStudioLayHudSel", "HudSelect", %li, %px + 36, 30, %cw - 36, "");
    HudSelect::setEmpty($HudStudio::LayHudSel, "Choose a HUD");
    HudSelect::onChange($HudStudio::LayHudSel, "HudStudio::layHudPick", "");
    $HudStudio::LayPos = HudStudio::text(%li, "HudStudioLayPos", %px, 60, %cw, "");
    $HudStudio::LaySize = HudStudio::text(%li, "HudStudioLaySize", %px, 80, %cw, "");
    HudStudio::text(%li, "HudStudioLayGridT", %px, 111, 40, "<f2>Grid");
    $HudStudio::LayGrid = Obj::named("HudStudioLayGrid", "HudSegment", %li, %px + 40, 108, 40);
    HudSegment::add($HudStudio::LayGrid, "8");
    HudSegment::add($HudStudio::LayGrid, "16");
    HudSegment::add($HudStudio::LayGrid, "32");
    HudSegment::onChange($HudStudio::LayGrid, "HudStudio::layGrid", "");
    // the Snap to grid check box: a small box button with an x, and the words beside it, which click too
    $HudStudio::LaySnapBox = Obj::named("HudStudioLaySnapBox", "HudBoxButton", %li, %px, 138, 20, "");
    HudBoxButton::onClick($HudStudio::LaySnapBox, "HudStudio::laySnapClick", "");
    %b = Obj::named("HudStudioLaySnapT", "HudButton", %li, %px + 26, 139, 150, 18);
    HudButton::setLabel(%b, "Snap to grid");
    HudButton::onClick(%b, "HudStudio::laySnapClick", "");
    $HudStudio::LayGridInfo = HudStudio::text(%li, "HudStudioLayGridI", %px, 166, %cw, "");
    HudStudio::head(%li, "HudStudioHSaved", 194, %iw, "Saved layouts");
    $HudStudio::LayList = Obj::named("HudStudioLayList", "HudList", %li, %px, 222, %cw, 52);
    HudList::onPick($HudStudio::LayList, "HudStudio::layPick", "");
    $HudStudio::LayName = HudStudio::field(%li, "HudStudioLayName", %px + 1, 282, %cw - 2);
    %bw = floor((%cw - 8) / 3);
    %b = Obj::named("HudStudioLaySave", "HudBoxButton", %li, %px, 310, %bw, "Save");
    HudBoxButton::onClick(%b, "HudStudio::laySave", "");
    %b = Obj::named("HudStudioLayLoad", "HudBoxButton", %li, %px + %bw + 4, 310, %bw, "Load");
    HudBoxButton::onClick(%b, "HudStudio::layLoad", "");
    %b = Obj::named("HudStudioLayDel", "HudBoxButton", %li, %px + %cw - %bw, 310, %bw, "Delete");
    HudBoxButton::onClick(%b, "HudStudio::layDelete", "");
    %b = Obj::named("HudStudioLayReset", "HudBoxButton", %li, %px, 338, %cw, "Reset every HUD");
    HudBoxButton::onClick(%b, "HudStudio::layReset", "");
    %b = Obj::named("HudStudioLayScan", "HudBoxButton", %li, %px, 364, %cw, "Rescan HUDs");
    HudBoxButton::onClick(%b, "HudStudio::layScan", "");
    HudSection::place(%li, %ix, %py, 0);

    // status line
    $HudStudio::LStatus = HudStudio::text(%p, "HudStudioStatus", 8, %H - 22, %W - 16, "");
}

// a click lights the button in the "on" color for half a second (there is no hover look to use);
// a newer click restarts the time, so an older timer cannot switch it off early
function HudStudio::flash(%b)
{
    HudStudio::unflash(0);
    HudBoxButton::setOn(%b, 1);
    $HudStudio::FlashId = $HudStudio::FlashId + 1;
    schedule("HudStudio::unflash(" @ $HudStudio::FlashId @ ");", 0.5);
}

function HudStudio::unflash(%id)
{
    if ($HudStudio::Made == 1 && (%id == 0 || %id == $HudStudio::FlashId)) {
        HudBoxButton::setOn($HudStudio::BUndo, 0);
        HudBoxButton::setOn($HudStudio::BRedo, 0);
    }
}

function HudStudio::undoClick(%arg, %label)
{
    HudStudio::undo();
    HudStudio::flash($HudStudio::BUndo);
}

function HudStudio::redoClick(%arg, %label)
{
    HudStudio::redo();
    HudStudio::flash($HudStudio::BRedo);
}

function HudStudio::cmpClick(%arg, %label)
{
    HudStudio::compare();
}

// ---- the Layout screen ----
// A small copy of the real screen: one box per HUD, made as three groups (all boxes, then all names, then
// all drag handles), because a text label is as wide as its container and covers what was made before it,
// and the handles must be on top. A handle is an empty HudCtrl the size of the box; the game drags it and a
// timer (layTick, 20 times a second, only while this screen shows) moves the real HUD to where it went.

function HudStudio::mockLayout(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsLyBg", %w, %h);
    $HudStudio::LayW = %w;
    $HudStudio::LayH = %h;
    $HudStudio::LayN = 0;
}

// 1 if a HUD of this name should not be in the map (the Studio's own windows, the editors' grips, full screen layers)
function HudStudio::layLeave(%name)
{
    if (String::findSubStr(%name, "HudStudio") != -1 || String::findSubStr(%name, "HudTheme") != -1 || HudMove::ours(%name) == 1) {
        return 1;
    }
    %c = Control::getId(%name);
    if (%c == -1) {
        return 1;
    }
    if (getWord(%c.extent, 0) >= getWord(playGui.extent, 0) * 0.9 && getWord(%c.extent, 1) >= getWord(playGui.extent, 1) * 0.9) {
        return 1;
    }
    return 0;
}

// take the old boxes away
function HudStudio::layClear()
{
    if (Control::getId("HudStudioLayScr") != -1) {
        deleteObject(Control::getId("HudStudioLayScr"));
    }
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        deleteObject(Control::getId("HudStudioLayB" @ $HudStudio::LayGen @ "_" @ %k));
        deleteObject(Control::getId("HudStudioLayT" @ $HudStudio::LayGen @ "_" @ %k));
        deleteObject(Control::getId("HudStudioLayH" @ $HudStudio::LayGen @ "_" @ %k));
    }
    for (%k = 0; %k < $HudStudio::LayGN; %k++) {
        deleteObject(Control::getId("HudStudioLayG" @ $HudStudio::LayGen @ "_" @ %k));
    }
    $HudStudio::LayN = 0;
    $HudStudio::LayGN = 0;
}

// the grid on the map: faint lines where HUDs snap to (every grid line, or every 2nd, 4th... when they would be
// closer than 4 pixels on the small map). Made right after the screen outline, so they lie under the boxes.
function HudStudio::layLines(%sn, %sw, %sh, %sc)
{
    $HudStudio::LayGN = 0;
    $HudStudio::LayEvery = 0;
    %g = $HudStudio::LayStep;
    if (%g < 1) {
        return;
    }
    %m = 1;
    while (%g * %m * %sc < 4) {
        %m = %m * 2;
    }
    %step = %g * %m;
    $HudStudio::LayEvery = %step;
    for (%v = %step; %v < %sw; %v = %v + %step) {
        HudKit::box(%sn, "HudStudioLayG" @ $HudStudio::LayGen @ "_" @ $HudStudio::LayGN, 2 + floor(%v * %sc), 3, 1, floor(%sh * %sc) - 2, "0.2 0.23 0.27", "");
        $HudStudio::LayGN++;
    }
    for (%v = %step; %v < %sh; %v = %v + %step) {
        HudKit::box(%sn, "HudStudioLayG" @ $HudStudio::LayGen @ "_" @ $HudStudio::LayGN, 3, 2 + floor(%v * %sc), floor(%sw * %sc) - 2, 1, "0.2 0.23 0.27", "");
        $HudStudio::LayGN++;
    }
}

// what the grid does, under the check box
function HudStudio::layGridText()
{
    if ($HudStudio::LaySnap != 1) {
        HudStudio::ptext($HudStudio::LayGridInfo, "Off: HUDs go anywhere");
        return;
    }
    %t = "HUDs snap every " @ $HudStudio::LayStep @ " px";
    if ($HudStudio::LayEvery > $HudStudio::LayStep) {
        %t = "Snap " @ $HudStudio::LayStep @ " px, a line per " @ $HudStudio::LayEvery;
    }
    HudStudio::ptext($HudStudio::LayGridInfo, %t);
}

// make the map from the HUDs std.hudmove knows (and look for more)
function HudStudio::layBuild()
{
    if ($HudStudio::LaySkipped != 1) {
        $HudStudio::LaySkipped = 1;
        HudMove::skip("HudStudio");
        HudMove::skip("HudStudioDlg");
    }
    HudMove::addAll();
    HudStudio::hiClear();
    HudStudio::layClear();
    $HudStudio::LayGen = $HudStudio::LayGen + 1;
    %sw = getWord(playGui.extent, 0);
    %sh = getWord(playGui.extent, 1);
    %sc = ($HudStudio::LayW - 4) / %sw;
    if (($HudStudio::LayH - 4) / %sh < %sc) {
        %sc = ($HudStudio::LayH - 4) / %sh;
    }
    $HudStudio::LayScale = %sc;
    %sec = $HudStudio::Sec["Layout"];
    %sn = Obj::get(%sec, "name");
    // the screen itself: an outline the size of the game screen, under all the boxes
    HudKit::box(%sn, "HudStudioLayScr", 2, 2, floor(%sw * %sc), floor(%sh * %sc), "0.07 0.08 0.09", HudKit::edgeColor());
    HudStudio::layLines(%sn, %sw, %sh, %sc);
    %k = 0;
    for (%i = 0; %i < $HudMove::N; %i++) {
        %hud = $HudMove::Name[%i];
        if (HudStudio::layLeave(%hud) == 0) {
            $HudStudio::LayHud[%k] = %hud;
            $HudStudio::LayGrab[%k] = "";
            $HudStudio::LayIdle[%k] = 0;
            %k++;
        }
    }
    $HudStudio::LayN = %k;
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        %c = Control::getId($HudStudio::LayHud[%k]);
        %w = floor(getWord(%c.extent, 0) * %sc);
        %h = floor(getWord(%c.extent, 1) * %sc);
        if (%w < 5) { %w = 5; }
        if (%h < 5) { %h = 5; }
        $HudStudio::LayBoxW[%k] = %w;
        $HudStudio::LayBoxH[%k] = %h;
        HudKit::box(%sn, "HudStudioLayB" @ $HudStudio::LayGen @ "_" @ %k, 0, 0, %w, %h, HudKit::fieldColor(), HudKit::edgeColor());
    }
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        %w = $HudStudio::LayBoxW[%k];
        %t = "";
        if (%w >= 24) {
            %t = Text::fit($HudStudio::LayHud[%k], %w - 6);
        }
        HudStudio::text(%sec, "HudStudioLayT" @ $HudStudio::LayGen @ "_" @ %k, 0, 0, %w, %t);
    }
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        newObject("HudStudioLayH" @ $HudStudio::LayGen @ "_" @ %k, FearGui::HudCtrl, 0, 0, $HudStudio::LayBoxW[%k], $HudStudio::LayBoxH[%k]);
        HudKit::addChild(%sn, "HudStudioLayH" @ $HudStudio::LayGen @ "_" @ %k);
    }
    $HudStudio::LaySel = -1;
    HudStudio::layRefresh();
    // the HUD drop-down in Properties, and the HUD that was chosen before (if it is still here)
    HudSelect::clear($HudStudio::LayHudSel);
    %found = -1;
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        HudSelect::add($HudStudio::LayHudSel, $HudStudio::LayHud[%k]);
        if ($HudStudio::LayHud[%k] == $HudStudio::LaySelName) {
            %found = %k;
        }
    }
    if (%found >= 0) {
        HudStudio::laySelect(%found);
    }
    else {
        HudStudio::layProps();
    }
}

// each box where its HUD is now
function HudStudio::layRefresh()
{
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        HudStudio::layPlace(%k, 1);
    }
    HudStudio::layProps();
}

// where box %k goes on the map: "x y"
function HudStudio::layAt(%k)
{
    %pos = HudMove::get($HudStudio::LayHud[%k]);
    if (String::len(%pos) == 0) {
        return "";
    }
    return (floor(getWord(%pos, 0) * $HudStudio::LayScale) + 2) @ " " @ (floor(getWord(%pos, 1) * $HudStudio::LayScale) + 2);
}

// put box %k (and its name, and with %handle also its handle) where the HUD is; the blue box goes with it
function HudStudio::layPlace(%k, %handle)
{
    %at = HudStudio::layAt(%k);
    if (String::len(%at) == 0) {
        return;
    }
    %x = getWord(%at, 0);
    %y = getWord(%at, 1);
    Control::getId("HudStudioLayB" @ $HudStudio::LayGen @ "_" @ %k).position = %x @ " " @ %y;
    Control::getId("HudStudioLayT" @ $HudStudio::LayGen @ "_" @ %k).position = (%x + 3) @ " " @ (%y + 2);
    if (%handle == 1) {
        Control::getId("HudStudioLayH" @ $HudStudio::LayGen @ "_" @ %k).position = %x @ " " @ %y;
        $HudStudio::LayGrab[%k] = %x @ " " @ %y;
    }
    if (%k == $HudStudio::LaySel) {
        HudStudio::hiMove(%x, %y);
    }
}

// choose HUD %k: the blue box goes round it and Properties shows it
function HudStudio::laySelect(%k)
{
    if (%k < 0 || %k >= $HudStudio::LayN) {
        return;
    }
    $HudStudio::LaySel = %k;
    $HudStudio::LaySelName = $HudStudio::LayHud[%k];
    HudSelect::set($HudStudio::LayHudSel, %k);
    %at = HudStudio::layAt(%k);
    HudStudio::hiDraw($HudStudio::Sec["Layout"], getWord(%at, 0), getWord(%at, 1), $HudStudio::LayBoxW[%k], $HudStudio::LayBoxH[%k]);
    HudStudio::layProps();
}

// a HUD was picked in the drop-down
function HudStudio::layHudPick(%arg, %text, %index)
{
    HudStudio::laySelect(%index);
}

// the chosen HUD's place and size, in Properties
function HudStudio::layProps()
{
    if ($HudStudio::Made != 1) {
        return;
    }
    %k = $HudStudio::LaySel;
    if (%k < 0 || %k >= $HudStudio::LayN) {
        HudSelect::set($HudStudio::LayHudSel, -1);
        HudStudio::ptext($HudStudio::LayPos, "Drag a box in the map");
        HudStudio::ptext($HudStudio::LaySize, "or choose a HUD above");
        return;
    }
    %c = Control::getId($HudStudio::LayHud[%k]);
    HudStudio::ptext($HudStudio::LayPos, "Position: " @ HudMove::get($HudStudio::LayHud[%k]));
    HudStudio::ptext($HudStudio::LaySize, "Size: " @ getWord(%c.extent, 0) @ " x " @ getWord(%c.extent, 1));
}

// the handle of box %k was dragged: move the real HUD (snapped to the grid) and its box, and choose it
function HudStudio::layPoll(%k)
{
    %pos = Control::getPosition("HudStudioLayH" @ $HudStudio::LayGen @ "_" @ %k);
    if (String::len(%pos) == 0) {
        return;
    }
    if (%pos != $HudStudio::LayGrab[%k]) {
        $HudStudio::LayGrab[%k] = %pos;
        $HudStudio::LayIdle[%k] = 0;
        %x = HudMove::onGrid(floor((getWord(%pos, 0) - 2) / $HudStudio::LayScale));
        %y = HudMove::onGrid(floor((getWord(%pos, 1) - 2) / $HudStudio::LayScale));
        HudMove::set($HudStudio::LayHud[%k], %x, %y);
        HudStudio::layPlace(%k, 0);
        if (%k != $HudStudio::LaySel) {
            HudStudio::laySelect(%k);
        }
        else {
            HudStudio::layProps();
        }
    }
    else {
        // at rest: bring the handle back onto its box (the HUD may have snapped or been kept on the screen)
        $HudStudio::LayIdle[%k] = $HudStudio::LayIdle[%k] + 1;
        if ($HudStudio::LayIdle[%k] == 10) {
            HudStudio::layPlace(%k, 1);
        }
    }
}

function HudStudio::layTick()
{
    if ($HudStudio::Shown != 1 || $HudStudio::Screen != "Layout") {
        $HudStudio::LayTicking = 0;
        return;
    }
    for (%k = 0; %k < $HudStudio::LayN; %k++) {
        HudStudio::layPoll(%k);
    }
    schedule("HudStudio::layTick();", 0.05);
}

// the Layout screen was shown
function HudStudio::layShow()
{
    // the grid size and the check box come from std.hudmove's grid (0 there means snapping is off)
    if (HudMove::getGrid() > 0) {
        $HudStudio::LayStep = HudMove::getGrid();
        $HudStudio::LaySnap = 1;
    }
    else {
        $HudStudio::LaySnap = 0;
    }
    if ($HudStudio::LayStep < 1) {
        $HudStudio::LayStep = 16;
    }
    HudStudio::layFill();
    HudStudio::layApply();
    if ($HudStudio::LayTicking != 1) {
        $HudStudio::LayTicking = 1;
        schedule("HudStudio::layTick();", 0.05);
    }
}

function HudStudio::layFill()
{
    HudList::clear($HudStudio::LayList);
    for (%k = 0; getWord(HudMove::layouts(), %k) != -1; %k++) {
        HudList::add($HudStudio::LayList, getWord(HudMove::layouts(), %k));
    }
}

// a grid size was chosen: it also turns snapping on (the map is made again with the new lines under the boxes)
function HudStudio::layGrid(%arg, %number, %label)
{
    $HudStudio::LayStep = %label;
    $HudStudio::LaySnap = 1;
    HudStudio::layApply();
}

// the Snap to grid box (or its words) was clicked
function HudStudio::laySnapClick(%arg, %label)
{
    $HudStudio::LaySnap = $HudStudio::LaySnap != 1;
    HudStudio::layApply();
}

// std.hudmove snaps to the grid size, or not at all when snapping is off (grid 0); the lines always show
function HudStudio::layApply()
{
    if ($HudStudio::LaySnap == 1) {
        HudMove::setGrid($HudStudio::LayStep);
        HudBoxButton::setLabel($HudStudio::LaySnapBox, "x");
    }
    else {
        HudMove::setGrid(0);
        HudBoxButton::setLabel($HudStudio::LaySnapBox, "");
    }
    HudSegment::set($HudStudio::LayGrid, $HudStudio::LayStep);
    HudStudio::layBuild();
    HudStudio::layGridText();
}

function HudStudio::layPick(%arg, %text, %index)
{
    HudInput::set($HudStudio::LayName, %text);
}

// the name in the layout box, or "" (and a line in the status bar) when it is empty
function HudStudio::layNamed()
{
    %name = HudInput::get($HudStudio::LayName);
    if (String::len(%name) == 0) {
        HudStudio::say("Type a layout name first, or pick one in the list");
    }
    return %name;
}

function HudStudio::laySave(%arg, %label)
{
    %name = HudStudio::layNamed();
    if (String::len(%name) > 0) {
        HudMove::saveLayout(%name);
        HudStudio::layFill();
        HudStudio::say("Saved the layout " @ %name);
    }
}

function HudStudio::layLoad(%arg, %label)
{
    %name = HudStudio::layNamed();
    if (String::len(%name) > 0) {
        HudMove::useLayout(%name);
        HudStudio::layRefresh();
        HudStudio::say("Loaded the layout " @ %name);
    }
}

function HudStudio::layDelete(%arg, %label)
{
    %name = HudStudio::layNamed();
    if (String::len(%name) > 0) {
        HudMove::deleteLayout(%name);
        HudStudio::layFill();
        HudInput::set($HudStudio::LayName, "");
        HudStudio::say("Deleted the layout " @ %name);
    }
}

function HudStudio::layReset(%arg, %label)
{
    HudMove::resetAll();
    HudStudio::layRefresh();
    HudStudio::say("Every HUD is back where its script put it");
}

function HudStudio::layScan(%arg, %label)
{
    HudStudio::layBuild();
    HudStudio::say("Found " @ $HudStudio::LayN @ " HUDs");
}

// ---- My HUDs: one part of a real HUD gets its own colors ----
// The Studio steps aside: the big window hides and a narrow column opens at the right edge, laid out like the
// right column of the big window (HUD, Color, Properties). The HUD you pick moves to the middle of the screen,
// and a see-through layer over it (HudStudioPick) has an empty button on each of its parts, so a click chooses a
// part instead of using it. The Color panel then edits that part's own colors (HudTheme::setPart). Done (or the
// x) puts the HUD back where it was and brings the big window back.
// A part is a control made with Obj::named; its pieces (the label of a box button) go with it (HudKit::top).

$HudStudio::Parts = 0;
$HudStudio::PHud = "";
$HudStudio::PSel = -1;
$HudStudio::PPlace = "frame";
$HudStudio::PkN = 0;
$HudStudio::PUN = 0;
$HudStudio::PUP = 0;
$HudStudio::OnKinds = " HudBoxButton HudToggle HudSegment HudTabs HudAccordion HudList HudGrid HudSelect ";
$HudKit::Layer["HudStudioPick"] = 1;            // the Studio's windows are not HUDs: std.hudmove leaves them out
$HudKit::Layer["HudStudioSide"] = 1;
$HudKit::Layer["HudStudio"] = 1;

// the column: made once
function HudStudio::sideBuild()
{
    %sw = getWord(playGui.extent, 0);
    %W = 222;
    %H = 594;
    %iw = 206;
    %px = 8;
    %cw = %iw - 16;
    %p = Obj::named("HudStudioSide", "HudPanel", %sw - %W - 8, 30, %W, %H, 2);
    HudPanel::setTitle(%p, "My HUDs");
    HudPanel::onClose(%p, "HudStudio::partsDone", "");
    $HudStudio::Side = %p;
    $HudStudio::SideW = %W;
    $HudStudio::SideH = %H;

    // HUD: which one to work on
    %h = Obj::named("HudStudioSHud", "HudSection", %p, 8, 28, %iw, 56);
    HudStudio::panel(%h, "HudStudioSBHud", %iw, 56, "HUD");
    $HudStudio::PHudSel = Obj::named("HudStudioSHudSel", "HudSelect", %h, %px, 28, %cw, "");
    HudSelect::setEmpty($HudStudio::PHudSel, "Choose a HUD");
    HudSelect::onChange($HudStudio::PHudSel, "HudStudio::partHudPick", "");
    HudSection::place(%h, 8, 28, 1);

    // Color: the same chips, about line and picker as the big window, for the chosen part
    %c = Obj::named("HudStudioSColor", "HudSection", %p, 8, 90, %iw, 262);
    HudStudio::panel(%c, "HudStudioSBColor", %iw, 262, "Color");
    for (%i = 0; %i < 4; %i++) {
        %t = getWord($HudTheme::Tokens, %i);
        HudKit::box(Obj::get(%c, "name"), "HudStudioSSw" @ %t, %px, 29 + %i * 22, 18, 18, HudTheme::rgb(%t), HudKit::edgeColor());
        $HudStudio::PChip[%t] = Obj::named("HudStudioSChip" @ %t, "HudBoxButton", %c, %px + 24, 28 + %i * 22, %cw - 24, %t);
        HudBoxButton::onClick($HudStudio::PChip[%t], "HudStudio::partChip", %t);
    }
    $HudStudio::PAbout = HudStudio::text(%c, "HudStudioSAbout", %px, 118, %cw, "");
    $HudStudio::PColor = Obj::named("HudStudioSPicker", "HudColor", %c, %px + 1, 138);
    HudColor::onChange($HudStudio::PColor, "HudStudio::partColor", "");
    HudSection::place(%c, 8, 90, 1);

    // Properties: the chosen part, and the button that gives it the theme's color again
    %r = Obj::named("HudStudioSProps", "HudSection", %p, 8, 358, %iw, 156);
    HudStudio::panel(%r, "HudStudioSBProps", %iw, 156, "Properties");
    $HudStudio::PPName = HudStudio::text(%r, "HudStudioSPName", %px, 28, %cw, "");
    $HudStudio::PPKind = HudStudio::text(%r, "HudStudioSPKind", %px, 48, %cw, "");
    $HudStudio::PPTok = HudStudio::text(%r, "HudStudioSPTok", %px, 68, %cw, "");
    $HudStudio::PPPos = HudStudio::text(%r, "HudStudioSPPos", %px, 88, %cw, "");
    %b = Obj::named("HudStudioSTheme", "HudBoxButton", %r, %px, 128, %cw, "Use the theme color");
    HudBoxButton::onClick(%b, "HudStudio::partTheme", "");
    HudSection::place(%r, 8, 358, 1);

    // Undo, Redo and Done, and a line that says what happened
    %bw = floor((%iw - 4) / 2);
    $HudStudio::PBUndo = Obj::named("HudStudioSUndo", "HudBoxButton", %p, 8, 520, %bw, "< Undo");
    HudBoxButton::onClick($HudStudio::PBUndo, "HudStudio::partUndo", "");
    $HudStudio::PBRedo = Obj::named("HudStudioSRedo", "HudBoxButton", %p, 8 + %iw - %bw, 520, %bw, "Redo >");
    HudBoxButton::onClick($HudStudio::PBRedo, "HudStudio::partRedo", "");
    %b = Obj::named("HudStudioSDone", "HudBoxButton", %p, 8, 546, %iw, "Done");
    HudBoxButton::onClick(%b, "HudStudio::partsDone", "");
    $HudStudio::PStatus = HudStudio::text(%p, "HudStudioSStatus", 8, 572, %iw, "");

    // the see-through layer over the HUD being worked on
    $HudStudio::Pick = Obj::named("HudStudioPick", "HudPanel", 0, 0, 10, 10, 0);
    HudPanel::hide($HudStudio::Pick);
}

// 1 if a game control is shown (the game may answer 1 or True)
function HudStudio::shown(%name)
{
    %v = Control::getVisible(%name);
    return %v == 1 || %v == "True";
}

function HudStudio::partSay(%text)
{
    HudStudio::ptext($HudStudio::PStatus, %text);
}

// the My HUDs button in the big window
function HudStudio::partsClick(%arg, %label)
{
    HudStudio::parts();
}

// step aside: the big window hides and the column opens
function HudStudio::parts()
{
    if ($HudStudio::Made != 1) {
        return;
    }
    HudMenuBar::close($HudStudio::Bar);
    HudSelect::close($HudStudio::ThemeSel);
    HudSelect::close($HudStudio::LayHudSel);
    HudStudio::hiClear();
    $HudStudio::Sel = "";
    if ($HudStudio::SideMade != 1) {
        HudStudio::sideBuild();
        $HudStudio::SideMade = 1;
    }
    HudPanel::hide($HudStudio::Panel);
    $HudStudio::Parts = 1;
    $HudStudio::PUN = 0;
    $HudStudio::PUP = 0;
    $HudStudio::PHud = "";
    $HudStudio::PSel = -1;
    HudStudio::partHuds();
    %sw = getWord(playGui.extent, 0);
    %sh = getWord(playGui.extent, 1);
    %y = 30;
    if (%y + $HudStudio::SideH > %sh) {
        %y = %sh - $HudStudio::SideH;
    }
    if (%y < 0) { %y = 0; }
    Control::getId("HudStudioSide").position = (%sw - $HudStudio::SideW - 8) @ " " @ %y;
    HudPanel::show($HudStudio::Side);
    HudPanel::attach($HudStudio::Side);
    HudStudio::partSelect("frame");
    HudStudio::partProps();
    HudStudio::partSay("Choose one of your HUDs above");
    cursorOn(MainWindow);
}

// the HUDs made with std.hud that can be worked on: named panels that are not the Studio's or a pop-up
function HudStudio::partHuds()
{
    HudSelect::clear($HudStudio::PHudSel);
    for (%i = 0; %i < $Obj::Count; %i++) {
        %id = $Obj::Id[%i];
        if (Obj::className(%id) == "HudPanel") {
            %k = Obj::get(%id, "name");
            if ($Obj::Known[%k] == 1 && $HudKit::Layer[%k] != 1 && Control::getId(%k) != -1
                && String::findSubStr(%k, "HudStudio") != 0 && String::findSubStr(%k, "HudTheme") != 0 && String::findSubStr(%k, "HudMove") != 0
                && HudKit::piece($Obj::MadeIn[%k]) == 0) {
                HudSelect::add($HudStudio::PHudSel, %k);
            }
        }
    }
    HudSelect::set($HudStudio::PHudSel, -1);         // nothing chosen yet (add chooses the first)
}

// a HUD was picked: it comes to the middle of the screen and its parts can be clicked
function HudStudio::partHudPick(%arg, %text, %index)
{
    HudStudio::partsHud(%text);
}

function HudStudio::partsHud(%key)
{
    %c = Control::getId(%key);
    if (%c == -1 || Obj::className(Obj::find(%key)) != "HudPanel") {
        return 0;
    }
    HudStudio::partPut();
    $HudStudio::PHud = %key;
    $HudStudio::PBack = %c.position;
    $HudStudio::PWasShown = HudStudio::shown(%key);
    HudPanel::show(Obj::find(%key));
    // the middle of the screen left of the column
    %w = getWord(%c.extent, 0);
    %h = getWord(%c.extent, 1);
    %area = getWord(Control::getId("HudStudioSide").position, 0);
    %x = floor((%area - %w) / 2);
    %y = floor((getWord(playGui.extent, 1) - %h) / 2);
    if (%x < 0) { %x = 0; }
    if (%y < 0) { %y = 0; }
    %c.position = %x @ " " @ %y;
    HudSelect::set($HudStudio::PHudSel, %key);
    HudStudio::partScan();
    $HudStudio::PSel = -1;
    HudStudio::partProps();
    HudStudio::partSay("Click a part of the HUD");
    return 1;
}

// put the HUD back where it was (and hide it again if it was hidden)
function HudStudio::partPut()
{
    if (String::len($HudStudio::PHud) == 0) {
        return;
    }
    %c = Control::getId($HudStudio::PHud);
    if (%c != -1) {
        %c.position = $HudStudio::PBack;
        if ($HudStudio::PWasShown != 1) {
            HudPanel::hide(Obj::find($HudStudio::PHud));
        }
    }
    $HudStudio::PHud = "";
}

// find the parts of the HUD and where each is (from its game controls), then make the click layer over it
function HudStudio::partScan()
{
    HudStudio::hiClear();
    for (%i = 0; %i < $HudStudio::PN; %i++) {
        $HudStudio::PIdx[$HudStudio::PKey[%i]] = "";
    }
    %hud = $HudStudio::PHud;
    %c = Control::getId(%hud);
    $HudStudio::PN = 1;
    $HudStudio::PKey[0] = %hud;
    $HudStudio::PIdx[%hud] = 0;
    $HudStudio::PL[0] = 0;
    $HudStudio::PT[0] = 0;
    $HudStudio::PR[0] = getWord(%c.extent, 0);
    $HudStudio::PB[0] = getWord(%c.extent, 1);
    $HudStudio::PNat[0] = %hud;
    HudStudio::partWalk(%c, 0, 0, %hud);
    // the layer: the size of the HUD, right over it, with a button per part (the biggest first, so the small ones
    // inside them are on top and get the click)
    for (%i = 0; %i < $HudStudio::PkN; %i++) {
        %b = Control::getId("HudStudioPk" @ $HudStudio::PkGen @ "_" @ %i);
        if (%b != -1) {
            deleteObject(%b);
        }
    }
    $HudStudio::PkGen = $HudStudio::PkGen + 1;
    %pk = Control::getId("HudStudioPick");
    %pk.position = %c.position;
    %pk.extent = %c.extent;
    for (%i = 0; %i < $HudStudio::PN; %i++) {
        $HudStudio::PDone[%i] = 0;
    }
    for (%n = 0; %n < $HudStudio::PN; %n++) {
        %best = -1;
        %bestA = -1;
        for (%i = 0; %i < $HudStudio::PN; %i++) {
            %a = ($HudStudio::PR[%i] - $HudStudio::PL[%i]) * ($HudStudio::PB[%i] - $HudStudio::PT[%i]);
            if ($HudStudio::PDone[%i] == 0 && %a > %bestA) {
                %best = %i;
                %bestA = %a;
            }
        }
        $HudStudio::PDone[%best] = 1;
        %bn = "HudStudioPk" @ $HudStudio::PkGen @ "_" @ %n;
        %b = newObject(%bn, FearGui::FGUniversalButton, $HudStudio::PL[%best], $HudStudio::PT[%best], $HudStudio::PR[%best] - $HudStudio::PL[%best], $HudStudio::PB[%best] - $HudStudio::PT[%best]);
        HudKit::addChild("HudStudioPick", %bn);
        %b.active = "True";
        %b.consoleCommand = "HudStudio::partPick(" @ %best @ ");";
    }
    $HudStudio::PkN = $HudStudio::PN;
    HudPanel::show($HudStudio::Pick);
    HudPanel::attach($HudStudio::Pick);
    HudPanel::attach($HudStudio::Side);
}

// every shown game control below %c: which part it belongs to, and the box round each part's controls
function HudStudio::partWalk(%c, %ox, %oy, %hud)
{
    %count = Group::objectCount(%c);
    for (%i = 0; %i < %count; %i++) {
        %k = Group::getObject(%c, %i);
        if (%k.visible != "False") {
            %name = Object::getName(%k);
            %x = %ox + getWord(%k.position, 0);
            %y = %oy + getWord(%k.position, 1);
            %w = getWord(%k.extent, 0);
            %h = getWord(%k.extent, 1);
            %top = "";
            if (String::len(%name) > 0 && %name != "false") {
                %top = HudKit::top(%name);
            }
            if (String::len(%top) == 0) {
                %top = %hud;
            }
            %j = $HudStudio::PIdx[%top];
            if (String::len(%j) == 0) {
                %j = $HudStudio::PN;
                $HudStudio::PN = %j + 1;
                $HudStudio::PIdx[%top] = %j;
                $HudStudio::PKey[%j] = %top;
                $HudStudio::PL[%j] = %x;
                $HudStudio::PT[%j] = %y;
                $HudStudio::PR[%j] = %x + %w;
                $HudStudio::PB[%j] = %y + %h;
                $HudStudio::PSolid[%j] = 0;
                $HudStudio::PNat[%j] = "";
            }
            // the box round a part: what it draws as a box and where it takes clicks. Its text is left out, as a
            // label reaches past the box it sits in; a part that is only text uses its text.
            %solid = %k.border == "True" || %k.opaque == "True" || %k.active == "True";
            if (%w > 0 && %h > 0 && %j > 0 && (%solid || $HudStudio::PSolid[%j] == 0)) {
                if (%solid && $HudStudio::PSolid[%j] == 0) {
                    $HudStudio::PSolid[%j] = 1;
                    $HudStudio::PL[%j] = %x;
                    $HudStudio::PT[%j] = %y;
                    $HudStudio::PR[%j] = %x + %w;
                    $HudStudio::PB[%j] = %y + %h;
                }
                if (%x < $HudStudio::PL[%j]) { $HudStudio::PL[%j] = %x; }
                if (%y < $HudStudio::PT[%j]) { $HudStudio::PT[%j] = %y; }
                if (%x + %w > $HudStudio::PR[%j]) { $HudStudio::PR[%j] = %x + %w; }
                if (%y + %h > $HudStudio::PB[%j]) { $HudStudio::PB[%j] = %y + %h; }
            }
            if (String::len(%name) > 0 && %name != "false") {
                $HudStudio::PNat[%j] = $HudStudio::PNat[%j] @ %name @ " ";
            }
            HudStudio::partWalk(%k, %x, %y, %hud);
        }
    }
}

// a part was clicked
function HudStudio::partPick(%i)
{
    if (%i < 0 || %i >= $HudStudio::PN) {
        return;
    }
    $HudStudio::PSel = %i;
    // the blue box leaves a 3 pixel gap round a part, so the part's own outline color shows; for the whole HUD
    // (and at its edges) it stays inside, or it would not show
    %l = $HudStudio::PL[%i];
    %t = $HudStudio::PT[%i];
    %r = $HudStudio::PR[%i];
    %b = $HudStudio::PB[%i];
    if (%i > 0) {
        %l = %l - 2;
        %t = %t - 2;
        %r = %r + 2;
        %b = %b + 2;
    }
    if (%l < 3) { %l = 3; }
    if (%t < 3) { %t = 3; }
    if (%r > $HudStudio::PR[0] - 3) { %r = $HudStudio::PR[0] - 3; }
    if (%b > $HudStudio::PB[0] - 3) { %b = $HudStudio::PB[0] - 3; }
    HudStudio::hiDraw($HudStudio::Pick, %l, %t, %r - %l, %b - %t);
    %place = $HudStudio::PPlace;
    if (HudStudio::partUses(%i, %place) != 1) {
        for (%k = 3; %k >= 0; %k--) {
            if (HudStudio::partUses(%i, getWord($HudTheme::Tokens, %k))) {
                %place = getWord($HudTheme::Tokens, %k);
            }
        }
    }
    HudStudio::partSelect(%place);
    HudStudio::partSay("Pick a color or a part");
}

// 1 if part %i shows the color of a place (on one of its controls now, or "on" for a control that can be chosen)
function HudStudio::partUses(%i, %place)
{
    %kind = $Obj::ClassOf[$HudStudio::PKey[%i]];
    if (%place == "on" && String::findSubStr($HudStudio::OnKinds, " " @ %kind @ " ") != -1) {
        return 1;
    }
    if (%place == "frame" && %kind == "HudBar") {
        return 1;
    }
    %rgb = HudKit::tint($HudStudio::PKey[%i], %place);
    %list = $HudStudio::PNat[%i];
    for (%w = 0; getWord(%list, %w) != -1; %w++) {
        %o = Control::getId(getWord(%list, %w));
        if (%o != -1) {
            if ((%o.border == "True" && HudKit::sameColor(%o.borderColor, %rgb)) || (%o.opaque == "True" && HudKit::sameColor(%o.fillColor, %rgb))) {
                return 1;
            }
        }
    }
    return 0;
}

// the key of the chosen part, or ""
function HudStudio::partKey()
{
    if ($HudStudio::PSel < 0) {
        return "";
    }
    return $HudStudio::PKey[$HudStudio::PSel];
}

// choose which place of the part the picker edits
function HudStudio::partSelect(%place)
{
    $HudStudio::PPlace = %place;
    for (%i = 0; %i < 4; %i++) {
        %t = getWord($HudTheme::Tokens, %i);
        HudBoxButton::setOn($HudStudio::PChip[%t], %t == %place);
    }
    HudStudio::partProps();
}

function HudStudio::partChip(%arg, %label)
{
    if ($HudStudio::PSel >= 0 && HudStudio::partUses($HudStudio::PSel, %arg) != 1) {
        HudStudio::partSay("No " @ %arg @ " on this part");
    }
    HudStudio::partSelect(%arg);
}

// the swatches, the picker and the Properties lines show the chosen part
function HudStudio::partProps()
{
    %key = HudStudio::partKey();
    for (%i = 0; %i < 4; %i++) {
        %t = getWord($HudTheme::Tokens, %i);
        %rgb = HudKit::theme(%t);
        if (String::len(%key) > 0) {
            %rgb = HudKit::tint(%key, %t);
        }
        Control::getId("HudStudioSSw" @ %t).fillColor = %rgb;
    }
    %place = $HudStudio::PPlace;
    if (String::len(%key) == 0) {
        HudColor::set($HudStudio::PColor, HudTheme::get(%place));
        HudStudio::ptext($HudStudio::PAbout, "Select a part to color");
        HudStudio::ptext($HudStudio::PPName, "Nothing chosen");
        if (String::len($HudStudio::PHud) == 0) {
            HudStudio::ptext($HudStudio::PPKind, "Choose a HUD above");
        }
        else {
            HudStudio::ptext($HudStudio::PPKind, "Click any part of it");
        }
        HudStudio::ptext($HudStudio::PPTok, "");
        HudStudio::ptext($HudStudio::PPPos, "");
        return;
    }
    %i = $HudStudio::PSel;
    HudColor::set($HudStudio::PColor, HudKit::hex(HudKit::tint(%key, %place)));
    if (HudStudio::partUses(%i, %place) == 1) {
        %what = HudStudio::partAbout(%place);
        if (%i == 0 && %place == "frame") { %what = "HUD outline and tab"; }
        HudStudio::ptext($HudStudio::PAbout, %what);
    }
    else {
        HudStudio::ptext($HudStudio::PAbout, "not on this part");
    }
    %kind = $Obj::ClassOf[%key];
    if (%i == 0) {
        %kind = "the HUD's frame";
    }
    HudStudio::ptext($HudStudio::PPName, %key);
    HudStudio::ptext($HudStudio::PPKind, "Kind: " @ %kind);
    %own = HudTheme::part(%key, %place);
    if (String::len(%own) > 0) {
        HudStudio::ptext($HudStudio::PPTok, %place @ ": own #" @ %own);
    }
    else {
        HudStudio::ptext($HudStudio::PPTok, %place @ ": theme (" @ HudTheme::name() @ ")");
    }
    HudStudio::ptext($HudStudio::PPPos, "Size: " @ ($HudStudio::PR[%i] - $HudStudio::PL[%i]) @ " x " @ ($HudStudio::PB[%i] - $HudStudio::PT[%i]));
}

// the picker was dragged: the chosen part gets its own color for the place
function HudStudio::partColor(%arg, %rgb, %hex)
{
    %key = HudStudio::partKey();
    if (String::len(%key) == 0) {
        HudStudio::partSay("Click a part first");
        return;
    }
    %place = $HudStudio::PPlace;
    %new = HudKit::hex(HudKit::color(%hex));
    if (HudKit::hex(HudKit::tint(%key, %place)) == %new) {
        return;
    }
    %old = HudTheme::part(%key, %place);
    HudTheme::setPart(%key, %place, %new);
    HudStudio::partRecord(%key, %place, %old, %new, 1);
    HudStudio::partProps();
}

// Use the theme color: the chosen place of the chosen part goes back to the theme's
function HudStudio::partTheme(%arg, %label)
{
    %key = HudStudio::partKey();
    if (String::len(%key) == 0) {
        HudStudio::partSay("Click a part first");
        return;
    }
    %old = HudTheme::part(%key, $HudStudio::PPlace);
    if (String::len(%old) == 0) {
        HudStudio::partSay("It has the theme color");
        return;
    }
    HudTheme::setPart(%key, $HudStudio::PPlace, "");
    HudStudio::partRecord(%key, $HudStudio::PPlace, %old, "", 0);
    HudStudio::partProps();
    HudStudio::partSay("Theme color again");
}

// ---- undo and redo for the parts: each step is "key place old new" (a color is hex, or - for the theme's) ----

function HudStudio::partRecord(%key, %place, %old, %new, %merge)
{
    if (String::len(%old) == 0) { %old = "-"; }
    if (String::len(%new) == 0) { %new = "-"; }
    %last = $HudStudio::PU[$HudStudio::PUP - 1];
    if (%merge == 1 && $HudStudio::PHold == 1 && $HudStudio::PUP > 0 && getWord(%last, 0) == %key && getWord(%last, 1) == %place) {
        $HudStudio::PU[$HudStudio::PUP - 1] = %key @ " " @ %place @ " " @ getWord(%last, 2) @ " " @ %new;
        return;
    }
    $HudStudio::PU[$HudStudio::PUP] = %key @ " " @ %place @ " " @ %old @ " " @ %new;
    $HudStudio::PUP = $HudStudio::PUP + 1;
    $HudStudio::PUN = $HudStudio::PUP;
    $HudStudio::PHold = %merge;
    if (%merge == 1) {
        schedule("HudStudio::partUnhold();", 1.5);
    }
}

function HudStudio::partUnhold()
{
    $HudStudio::PHold = 0;
}

// put on one color of a step (word 2 is the color before it, word 3 the color after)
function HudStudio::partApply(%step, %word)
{
    %c = getWord(%step, %word);
    if (%c == "-") { %c = ""; }
    HudTheme::setPart(getWord(%step, 0), getWord(%step, 1), %c);
}

function HudStudio::partUndo(%arg, %label)
{
    if ($HudStudio::PUP <= 0) {
        HudStudio::partSay("Nothing to undo");
        return;
    }
    $HudStudio::PUP = $HudStudio::PUP - 1;
    $HudStudio::PHold = 0;
    HudStudio::partApply($HudStudio::PU[$HudStudio::PUP], 2);
    HudStudio::partProps();
    HudStudio::partSay("Undone");
}

function HudStudio::partRedo(%arg, %label)
{
    if ($HudStudio::PUP >= $HudStudio::PUN) {
        HudStudio::partSay("Nothing to redo");
        return;
    }
    $HudStudio::PHold = 0;
    HudStudio::partApply($HudStudio::PU[$HudStudio::PUP], 3);
    $HudStudio::PUP = $HudStudio::PUP + 1;
    HudStudio::partProps();
    HudStudio::partSay("Redone");
}

// Done (or the column's x): the HUD goes back, the layer and the column go away, the big window comes back
function HudStudio::partsDone(%arg, %label)
{
    if ($HudStudio::Parts != 1) {
        return;
    }
    HudSelect::close($HudStudio::PHudSel);
    HudStudio::partPut();
    HudStudio::hiClear();
    HudPanel::hide($HudStudio::Pick);
    HudPanel::hide($HudStudio::Side);
    $HudStudio::Parts = 0;
    $HudStudio::PSel = -1;
    if ($HudStudio::Shown == 1) {
        HudPanel::show($HudStudio::Panel);
        HudStudio::show($HudStudio::Screen);
    }
}

// ---- opening and closing ----

function HudStudio::open()
{
    if ($HudStudio::Made != 1) {
        HudStudio::build();
        $HudStudio::Made = 1;
    }
    HudStudio::reset();
    HudStudio::label();
    HudStudio::fillThemes();
    HudInput::set($HudStudio::Name, "");
    HudStudio::show("Match");
    HudStudio::select("frame");
    HudPanel::show($HudStudio::Panel);
    HudPanel::center($HudStudio::Panel);
    $HudStudio::Shown = 1;
    cursorOn(MainWindow);
}

function HudStudio::close()
{
    if ($HudStudio::DlgShown == 1) {
        HudStudio::exportCancel();
    }
    $HudStudio::Shown = 0;
    HudStudio::partsDone();
    if ($HudStudio::Made == 1) {
        HudMenuBar::close($HudStudio::Bar);
        HudSelect::close($HudStudio::ThemeSel);
        HudSelect::close($HudStudio::LayHudSel);
        HudPanel::hide($HudStudio::Panel);
    }
}

function HudStudio::flip()
{
    if ($HudStudio::Shown == 1) {
        HudStudio::close();
    }
    else {
        HudStudio::open();
    }
}

function HudStudio::openKey(%key)
{
    KeyMenu::bindKey(%key, "HudStudio::flip();");
}
