// hudstudio.cs  -  Theme Studio: one window to design the colors of every std.hud control.
//
//   import("std.hudstudio");
//   HudStudio::open();            // the window opens in the middle of the screen
//   HudStudio::close();
//   HudStudio::flip();            // open it if it is shut, shut it if it is open
//   HudStudio::openKey("f8");     // bind a key to flip
//
// The window has a menu bar (File, Edit, View), a toolbar (Undo, Redo, Original / Mine), a list of screens and
// themes on the left, the workspace in the middle and the inspector on the right.
//   Workspace  a mock game screen made of real controls: Match (chat, bars, compass, items), Scoreboard,
//              Menu and Controls. They recolor as you edit. Click or use a part and the inspector jumps to the
//              color place that part is made of.
//   Inspector  the four color places (frame, on, field, knob), the color picker, a name box with Save and Delete
//              for themes of your own.
//   Undo       every change is a step; Original shows the colors you opened the Studio with and Mine brings
//              yours back.
//   Export     File > Export theme asks for a name in a small dialog (OK or Cancel) and writes hudtheme_NAME.cs in the config folder; File > Import themes adds
//              every such file found there to the theme list (a file made this session is found at the next start).
//
// The window is made to fit the screen the first time it opens: four fifths of the screen, at most 960 by 680.

Class::create("HudStudioClass");

$HudStudio::ScreenNames = "Match Scoreboard Menu Controls";
$HudStudio::Shown = 0;
$HudStudio::DlgMade = 0;
$HudStudio::DlgShown = 0;
$HudStudio::Made = 0;
$HudStudio::N = 0;
$HudStudio::Pos = 0;
$HudStudio::Hold = 0;
$HudStudio::Cmp = 0;
$HudStudio::Token = "frame";

// ---- what each color place is for ----

function HudStudio::about(%token)
{
    if (%token == "frame") { return "outlines of everything"; }
    if (%token == "on") { return "chosen tab, row, switch"; }
    if (%token == "field") { return "dark fill of boxes"; }
    if (%token == "knob") { return "switch knobs and edges"; }
    return "";
}

// ---- history (undo and redo) ----
// $HudStudio::S[0..N-1] are the colors after each step; Pos is the one on the screen now.

function HudStudio::reset()
{
    $HudStudio::S[0] = $HudTheme::Cur;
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
        return;
    }
    $HudStudio::Pos = $HudStudio::Pos + 1;
    $HudStudio::S[$HudStudio::Pos] = $HudTheme::Cur;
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

// put four colors on the screen without making a step
function HudStudio::put(%four)
{
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%four, %i));
    }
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
        HudStudio::put($HudStudio::S[$HudStudio::Pos]);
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
        HudStudio::put($HudStudio::S[$HudStudio::Pos]);
    }
    HudStudio::status();
}

// back to the colors the Studio was opened with (a step, so it can be undone)
function HudStudio::revert()
{
    HudStudio::put($HudStudio::S[0]);
    HudStudio::record(0);
}

// Original: show the colors the Studio was opened with. Press again (it says Mine) to come back to yours.
function HudStudio::compare()
{
    if ($HudStudio::Cmp != 1) {
        $HudStudio::Back = $HudTheme::Cur;
        HudStudio::put($HudStudio::S[0]);
        $HudStudio::Cmp = 1;
    }
    else {
        HudStudio::put($HudStudio::Back);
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
    %t = "Editing " @ $HudStudio::Token @ ": " @ HudStudio::about($HudStudio::Token);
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
    HudSegment::set($HudStudio::Seg, %token);
    HudStudio::refresh();
    HudStudio::status();
}

function HudStudio::segChange(%arg, %number, %label)
{
    $HudStudio::Token = %label;
    HudStudio::refresh();
    HudStudio::status();
}

// a part of the workspace was used: the inspector moves to its color place
function HudStudio::pick(%arg, %a, %b)
{
    if (%arg != $HudStudio::Token) {
        HudStudio::select(%arg);
    }
}

// the picker was dragged
function HudStudio::colorChange(%arg, %rgb, %hex)
{
    if (HudTheme::get($HudStudio::Token) == HudKit::hex(HudKit::color(%hex))) {
        return;
    }
    $HudTheme::Dragging = 1;
    HudTheme::set($HudStudio::Token, %hex);
    $HudTheme::Dragging = 0;
    HudStudio::record(1);
}

function HudStudio::fillThemes()
{
    HudList::clear($HudStudio::Themes);
    for (%k = 0; getWord(HudTheme::presets(), %k) != -1; %k++) {
        HudList::add($HudStudio::Themes, getWord(HudTheme::presets(), %k));
    }
}

function HudStudio::themePick(%arg, %text, %index)
{
    HudInput::set($HudStudio::Name, %text);
    HudStudio::put(HudTheme::find(%text));
    HudStudio::record(0);
}

function HudStudio::save(%arg, %label)
{
    HudTheme::save(HudInput::get($HudStudio::Name));
    HudStudio::fillThemes();
}

function HudStudio::delete(%arg, %label)
{
    HudTheme::delete(HudInput::get($HudStudio::Name));
    HudStudio::fillThemes();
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
        %name = "mytheme";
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
    HudLabel::setText($HudStudio::LStatus, "Imported " @ %n @ " theme(s)");
}

// ---- the screens ----

function HudStudio::show(%name)
{
    for (%i = 0; getWord($HudStudio::ScreenNames, %i) != -1; %i++) {
        %s = getWord($HudStudio::ScreenNames, %i);
        HudSection::place($HudStudio::Sec[%s], $HudStudio::WX, $HudStudio::WY, %s == %name);
    }
    $HudStudio::Screen = %name;
    if (HudTabs::current($HudStudio::ScreenTabs) != %name) {
        HudTabs::select($HudStudio::ScreenTabs, %name);
    }
}

// a screen tab was clicked
function HudStudio::screenTab(%arg, %label)
{
    HudStudio::show(%label);
}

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

// the dark picture the mock screens sit on
function HudStudio::canvas(%s, %key, %w, %h)
{
    HudKit::box(Obj::get(%s, "name"), %key, 0, 0, %w, %h, "0.13 0.15 0.17", "");
}

function HudStudio::mockMatch(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsMcBg", %w, %h);
    // compass
    HudStudio::hudBox(%s, "HsMcCompass", floor(%w / 2) - 90, 10, 180, 22);
    HudStudio::text(%s, "HsMcCompassT", floor(%w / 2) - 80, 14, 170, "W  NW  N  NE  E");
    // team score
    HudStudio::hudBox(%s, "HsMcScore", %w - 176, 10, 166, 42);
    HudStudio::text(%s, "HsMcScoreA", %w - 168, 15, 150, "Blood Eagle     3");
    HudStudio::text(%s, "HsMcScoreB", %w - 168, 32, 150, "Diamond Sword   2");
    // chat
    HudStudio::hudBox(%s, "HsMcChat", 10, 10, 200, 62);
    HudStudio::text(%s, "HsMcChat1", 16, 15, 190, "Ana: flag is ours");
    HudStudio::text(%s, "HsMcChat2", 16, 31, 190, "Bo: heading out");
    HudStudio::text(%s, "HsMcChat3", 16, 47, 190, "Cy: need repairs");
    // flag
    HudStudio::hudBox(%s, "HsMcFlag", %w - 176, floor(%h / 2) - 14, 166, 28);
    HudStudio::text(%s, "HsMcFlagT", %w - 168, floor(%h / 2) - 7, 150, "Enemy flag: home");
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
    // the items
    for (%i = 0; %i < 5; %i++) {
        %b = Obj::named("HsMcItem" @ %i, "HudBoxButton", %s, %w - 10 - (5 - %i) * 36, %h - 34, 32, %i + 1);
        if (%i == 1) {
            HudBoxButton::setOn(%b, 1);
        }
        HudBoxButton::onClick(%b, "HudStudio::pick", "on");
    }
    HudStudio::text(%s, "HsMcHint", 10, %h - 76, 230, "Click an item to edit its color");
}

function HudStudio::mockScore(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsScBg", %w, %h);
    HudStudio::hudBox(%s, "HsScBox", 10, 10, %w - 20, %h - 20);
    HudStudio::text(%s, "HsScTitle", 20, 16, 200, "Blood Eagle      Score");
    %t = Obj::named("HsScTabs", "HudTabs", %s, 20, 34);
    HudTabs::add(%t, "Blood Eagle");
    HudTabs::add(%t, "Diamond Sword");
    HudTabs::onSelect(%t, "HudStudio::pick", "on");
    %l = Obj::named("HsScList", "HudList", %s, 20, 62, %w - 40, 96);
    HudList::add(%l, "Ana        12     3");
    HudList::add(%l, "Bo          8     5");
    HudList::add(%l, "Cy          5     7");
    HudList::add(%l, "Dee         2     9");
    HudList::select(%l, 1);
    HudList::onPick(%l, "HudStudio::pick", "on");
    %b = Obj::named("HsScBar", "HudBar", %s, 20, 168, %w - 40, 12);
    HudBar::set(%b, 55);
}

function HudStudio::mockMenu(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsMnBg", %w, %h);
    %x = floor(%w / 2) - 90;
    HudStudio::hudBox(%s, "HsMnBox", %x, 14, 180, 190);
    HudStudio::text(%s, "HsMnTitle", %x + 10, 20, 160, "Options");
    %b = Obj::named("HsMnPlay", "HudBoxButton", %s, %x + 10, 40, 160, "Play");
    HudBoxButton::setOn(%b, 1);
    HudBoxButton::onClick(%b, "HudStudio::pick", "on");
    %b = Obj::named("HsMnServers", "HudBoxButton", %s, %x + 10, 66, 160, "Servers");
    HudBoxButton::onClick(%b, "HudStudio::pick", "frame");
    %b = Obj::named("HsMnQuit", "HudBoxButton", %s, %x + 10, 92, 160, "Quit");
    HudBoxButton::onClick(%b, "HudStudio::pick", "frame");
    %g = Obj::named("HsMnSound", "HudToggle", %s, %x + 10, 122, "Sound");
    HudToggle::set(%g, 1);
    HudToggle::onChange(%g, "HudStudio::pick", "knob");
    %i = Obj::named("HsMnName", "HudInput", %s, %x + 10, 148, 160);
    HudInput::set(%i, "player name");
    HudInput::onChange(%i, "HudStudio::pick", "field");
    %sl = Obj::named("HsMnVol", "HudSlider", %s, %x + 10, 174, 140, "0 10");
    HudSlider::set(%sl, 6);
    HudSlider::onChange(%sl, "HudStudio::pick", "knob");
}

function HudStudio::mockControls(%s, %w, %h)
{
    HudStudio::canvas(%s, "HsCtBg", %w, %h);
    %t = Obj::named("HsCtTabs", "HudTabs", %s, 10, 10);
    HudTabs::add(%t, "Home");
    HudTabs::add(%t, "Stats");
    HudTabs::onSelect(%t, "HudStudio::pick", "on");
    %b = Obj::named("HsCtOn", "HudBoxButton", %s, 10, 40, 110, "Chosen");
    HudBoxButton::setOn(%b, 1);
    HudBoxButton::onClick(%b, "HudStudio::pick", "on");
    %b = Obj::named("HsCtOff", "HudBoxButton", %s, 130, 40, 110, "Not chosen");
    HudBoxButton::onClick(%b, "HudStudio::pick", "frame");
    %sl = Obj::named("HsCtSlider", "HudSlider", %s, 10, 72, 200, "0 10");
    HudSlider::set(%sl, 4);
    HudSlider::onChange(%sl, "HudStudio::pick", "knob");
    %g = Obj::named("HsCtSwOn", "HudToggle", %s, 10, 98, "Sound");
    HudToggle::set(%g, 1);
    HudToggle::onChange(%g, "HudStudio::pick", "knob");
    %g = Obj::named("HsCtSwOff", "HudToggle", %s, 120, 98, "Music");
    HudToggle::onChange(%g, "HudStudio::pick", "knob");
    %i = Obj::named("HsCtInput", "HudInput", %s, 10, 126, 220);
    HudInput::set(%i, "type here");
    HudInput::onChange(%i, "HudStudio::pick", "field");
    %l = Obj::named("HsCtList", "HudList", %s, 10, 152, 220, 56);
    HudList::add(%l, "Ana");
    HudList::add(%l, "Bo");
    HudList::add(%l, "Cy");
    HudList::select(%l, 1);
    HudList::onPick(%l, "HudStudio::pick", "on");
    %b = Obj::named("HsCtBar", "HudBar", %s, 10, 216, 220, 12);
    HudBar::set(%b, 60);
}

// ---- building the window ----

function HudStudio::build()
{
    %sw = getWord(playGui.extent, 0);
    %sh = getWord(playGui.extent, 1);
    %W = floor(%sw * 4 / 5);
    %H = floor(%sh * 4 / 5);
    if (%W > 960) { %W = 960; }
    if (%H > 680) { %H = 680; }
    if (%W < 620) { %W = 620; }
    if (%H < 440) { %H = 440; }
    if (%W > %sw) { %W = %sw; }
    if (%H > %sh) { %H = %sh; }
    $HudStudio::W = %W;
    $HudStudio::H = %H;

    %p = Obj::named("HudStudio", "HudPanel", 40, 30, %W, %H, 2);
    HudPanel::setTitle(%p, "Theme Studio");
    $HudStudio::Panel = %p;

    // menu bar
    %m = Obj::named("HudStudioMenu", "HudMenuBar", %p, 8, 28);
    HudMenuBar::add(%m, "File/Export theme", "HudStudio::export");
    HudMenuBar::add(%m, "File/Import themes", "HudStudio::import");
    HudMenuBar::add(%m, "File/Close", "HudStudio::close");
    HudMenuBar::add(%m, "Edit/Undo", "HudStudio::undo");
    HudMenuBar::add(%m, "Edit/Redo", "HudStudio::redo");
    HudMenuBar::add(%m, "Edit/Revert to start", "HudStudio::revert");
    HudMenuBar::add(%m, "View/Match", "HudStudio::show", "Match");
    HudMenuBar::add(%m, "View/Scoreboard", "HudStudio::show", "Scoreboard");
    HudMenuBar::add(%m, "View/Menu", "HudStudio::show", "Menu");
    HudMenuBar::add(%m, "View/Controls", "HudStudio::show", "Controls");
    HudMenuBar::add(%m, "View/Original or Mine", "HudStudio::compare");
    $HudStudio::Bar = %m;

    // history buttons: joined Undo/Redo and the Original toggle, right end of the menu row; made left to right, because a button's label reaches to the right and would cover the next one
    $HudStudio::BCmp = Obj::named("HudStudioCmp", "HudBoxButton", %p, %W - 8 - 64 - 63 - 14 - 84, 28, 84, "Original");
    HudBoxButton::onClick($HudStudio::BCmp, "HudStudio::cmpClick", "");
    $HudStudio::BUndo = Obj::named("HudStudioUndo", "HudBoxButton", %p, %W - 8 - 64 - 63, 28, 64, "< Undo");
    HudBoxButton::onClick($HudStudio::BUndo, "HudStudio::undoClick", "");
    $HudStudio::BRedo = Obj::named("HudStudioRedo", "HudBoxButton", %p, %W - 8 - 64, 28, 64, "Redo >");
    HudBoxButton::onClick($HudStudio::BRedo, "HudStudio::redoClick", "");

    // left column: the themes
    %top = 58;
    %lw = 118;
    HudStudio::text(%p, "HudStudioLThemes", 8, %top, %lw, "Themes");
    %lh = %H - (%top + 16) - 34;
    $HudStudio::Themes = Obj::named("HudStudioThemes", "HudList", %p, 8, %top + 16, %lw, %lh);
    HudList::onPick($HudStudio::Themes, "HudStudio::themePick", "");

    // the workspace (made before the inspector: a tab's area is a full-width container, and what is
    // made after it sits on top and gets the clicks)
    %iw = 206;
    %ix = %W - 8 - %iw;
    $HudStudio::WX = 134;
    $HudStudio::WY = %top + 26;
    %ww = %ix - 8 - 134;
    %wh = %H - %top - 26 - 34;
    $HudStudio::ScreenTabs = Obj::named("HudStudioScreenTabs", "HudTabs", %p, 134, %top);
    for (%i = 0; getWord($HudStudio::ScreenNames, %i) != -1; %i++) {
        HudTabs::add($HudStudio::ScreenTabs, getWord($HudStudio::ScreenNames, %i));
    }
    HudTabs::onSelect($HudStudio::ScreenTabs, "HudStudio::screenTab", "");
    for (%i = 0; getWord($HudStudio::ScreenNames, %i) != -1; %i++) {
        %n = getWord($HudStudio::ScreenNames, %i);
        %s = Obj::named("HudStudioScr" @ %n, "HudSection", %p, $HudStudio::WX, $HudStudio::WY, %ww, %wh);
        $HudStudio::Sec[%n] = %s;
        if (%n == "Match") { HudStudio::mockMatch(%s, %ww, %wh); }
        if (%n == "Scoreboard") { HudStudio::mockScore(%s, %ww, %wh); }
        if (%n == "Menu") { HudStudio::mockMenu(%s, %ww, %wh); }
        if (%n == "Controls") { HudStudio::mockControls(%s, %ww, %wh); }
    }

    // right column: the inspector
    $HudStudio::Seg = Obj::named("HudStudioSeg", "HudSegment", %p, %ix, %top, 48);
    HudSegment::add($HudStudio::Seg, "frame");
    HudSegment::add($HudStudio::Seg, "on");
    HudSegment::add($HudStudio::Seg, "field");
    HudSegment::add($HudStudio::Seg, "knob");
    HudSegment::onChange($HudStudio::Seg, "HudStudio::segChange", "");
    $HudStudio::Color = Obj::named("HudStudioColor", "HudColor", %p, %ix, %top + 32);
    HudColor::onChange($HudStudio::Color, "HudStudio::colorChange", "");
    $HudStudio::Name = Obj::named("HudStudioName", "HudInput", %p, %ix, %top + 168, %iw - 10);
    %b = Obj::named("HudStudioSave", "HudBoxButton", %p, %ix, %top + 194, 96, "Save");
    HudBoxButton::onClick(%b, "HudStudio::save", "");
    %b = Obj::named("HudStudioDelete", "HudBoxButton", %p, %ix + 104, %top + 194, 96, "Delete");
    HudBoxButton::onClick(%b, "HudStudio::delete", "");

    // the legend: what each color place is for (the swatches recolor with the theme)
    HudStudio::text(%p, "HudStudioLLegend", %ix, %top + 226, %iw, "Color places");
    for (%i = 0; %i < 4; %i++) {
        %t = getWord($HudTheme::Tokens, %i);
        HudKit::box(Obj::get(%p, "name"), "HudStudioSw" @ %t, %ix, %top + 246 + %i * 34, 22, 14, HudTheme::rgb(%t), "");
        HudStudio::text(%p, "HudStudioSwT" @ %t, %ix + 30, %top + 244 + %i * 34, %iw - 30, %t);
        HudStudio::text(%p, "HudStudioSwA" @ %t, %ix + 30, %top + 258 + %i * 34, %iw - 30, HudStudio::about(%t));
    }

    // status line
    $HudStudio::LStatus = HudStudio::text(%p, "HudStudioStatus", 8, %H - 24, %W - 16, "");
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
    if ($HudStudio::Made == 1) {
        HudMenuBar::close($HudStudio::Bar);
        HudPanel::hide($HudStudio::Panel);
    }
    $HudStudio::Shown = 0;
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
