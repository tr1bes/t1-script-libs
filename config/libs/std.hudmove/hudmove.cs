// hudmove.cs  -  a layout editor: drag the game's own HUDs (and your own) where you want them, with a
// snap grid and guide lines, then save the layout under a name and bring it back later.
//
//   import("std.hudmove");
//
//   HudMove::add("chatDisplayHud");          // a HUD by its control name
//   HudMove::addAll();                       // or every HUD at once (the grips of std.hudsize are left out)
//   HudMove::skip("myFixedHud");             // addAll leaves this one out
//   HudMove::edit(1);                        // show the grips: drag one to move its HUD (edit(0) hides them)
//   HudMove::openKey("f6");                  // this key switches edit mode on and off
//   HudMove::toolbar();                      // the small "Layout" window: grid, names, Save, Load, Reset
//
//   HudMove::set("chatDisplayHud", 40, 300); // from a script, and the other way round:
//   HudMove::get("chatDisplayHud");          // "x y"
//   HudMove::reset("chatDisplayHud");        // back to where it was when it was added
//   HudMove::resetAll();
//   HudMove::forget("name");                 // stop moving it: its grip is deleted
//   HudMove::setGrid(16);                    // snap to a 16 pixel grid (0 for none; the default is 8)
//
//   HudMove::saveLayout("Fight");            // remember where every added HUD is, under a name
//   HudMove::useLayout("Fight");             // put them all back
//   HudMove::layouts();                      // the names, as one string
//   HudMove::deleteLayout("Fight");
//
// How it works. In edit mode each added HUD gets a small square grip on its top left corner and its name
// beside it. The grip is an empty HudCtrl that the game drags for you; a timer reads where it is and moves
// the HUD there. While you drag, the HUD snaps to the grid, and to the edges of the screen and of the other
// HUDs when it comes within 6 pixels; a thin line shows the edge it caught. The grips and lines are hidden
// outside edit mode, so they never get in the way of play. Edit mode turns the mouse on (cursorOn) and
// turning it off turns it off again.
//
// Positions are remembered: they are saved in hudmove_saved.cs in your config folder, and layouts in
// hudmove_layouts.cs. HudMove::add puts a saved position back. Add your HUDs from a script that loads at
// start up; they are built as soon as the HUD exists, which is when a match starts for most of them.

$HudMove::N = 0;
$HudMove::Grid = 8;
$HudMove::Reach = 6;
$HudMove::Editing = 0;
$HudMove::Tick = 0;
$HudMove::File = "config\\hudmove_saved.cs";
$HudMove::LFile = "config\\hudmove_layouts.cs";

// The files hold "S words" and "L words": export does not write an empty variable, so a lone first word keeps
// the file from ever being empty (and an old copy from coming back).
function HudMove::rest(%s)
{
    %out = "";
    for (%i = 1; getWord(%s, %i) != -1; %i++) {
        %out = %out @ getWord(%s, %i) @ " ";
    }
    return %out;
}

function HudMove::load()
{
    if (Lib::fileExists("hudmove_saved.cs")) {
        exec("hudmove_saved.cs");
        $HudMove::Saved = HudMove::rest($HudMove::SavedFile);
    }
    if (Lib::fileExists("hudmove_layouts.cs")) {
        exec("hudmove_layouts.cs");
        $HudMove::Layouts = HudMove::rest($HudMove::LayoutsFile);
    }
}

function HudMove::flushSaved()
{
    $HudMove::SavedFile = "S " @ $HudMove::Saved;
    export("$HudMove::SavedFile", $HudMove::File);
}

function HudMove::flushLayouts()
{
    $HudMove::LayoutsFile = "L " @ $HudMove::Layouts;
    export("$HudMove::LayoutsFile", $HudMove::LFile);
}

HudMove::load();

function HudMove::find(%name)
{
    for (%i = 0; %i < $HudMove::N; %i++) {
        if ($HudMove::Name[%i] == %name) {
            return %i;
        }
    }
    return -1;
}

// ---- the saved positions: "name x y name x y ..." in one variable ----

function HudMove::saved(%name)
{
    for (%i = 0; getWord($HudMove::Saved, %i + 2) != -1; %i = %i + 3) {
        if (getWord($HudMove::Saved, %i) == %name) {
            return getWord($HudMove::Saved, %i + 1) @ " " @ getWord($HudMove::Saved, %i + 2);
        }
    }
    return "";
}

// remember %x, %y for %name (an empty %x forgets it)
function HudMove::keep(%name, %x, %y)
{
    %out = "";
    for (%i = 0; getWord($HudMove::Saved, %i + 2) != -1; %i = %i + 3) {
        if (getWord($HudMove::Saved, %i) != %name) {
            %out = %out @ getWord($HudMove::Saved, %i) @ " " @ getWord($HudMove::Saved, %i + 1) @ " " @ getWord($HudMove::Saved, %i + 2) @ " ";
        }
    }
    if (String::len(%x) > 0) {
        %out = %out @ %name @ " " @ %x @ " " @ %y @ " ";
    }
    $HudMove::Saved = %out;
    HudMove::flushSaved();
}

// ---- layouts: "name count hud x y hud x y name count ..." in one variable ----

// the start of the named layout in $HudMove::Layouts as a word number, or -1
function HudMove::layoutAt(%name)
{
    %w = 0;
    while (getWord($HudMove::Layouts, %w + 1) != -1) {
        if (getWord($HudMove::Layouts, %w) == %name) {
            return %w;
        }
        %w = %w + 2 + getWord($HudMove::Layouts, %w + 1) * 3;
    }
    return -1;
}

function HudMove::layouts()
{
    %out = "";
    %w = 0;
    while (getWord($HudMove::Layouts, %w + 1) != -1) {
        %out = %out @ getWord($HudMove::Layouts, %w) @ " ";
        %w = %w + 2 + getWord($HudMove::Layouts, %w + 1) * 3;
    }
    return %out;
}

function HudMove::deleteLayout(%name)
{
    %at = HudMove::layoutAt(%name);
    if (%at < 0) {
        return;
    }
    %end = %at + 2 + getWord($HudMove::Layouts, %at + 1) * 3;
    %out = "";
    for (%w = 0; getWord($HudMove::Layouts, %w) != -1; %w++) {
        if (%w < %at || %w >= %end) {
            %out = %out @ getWord($HudMove::Layouts, %w) @ " ";
        }
    }
    $HudMove::Layouts = %out;
    HudMove::flushLayouts();
}

// remember where every added HUD is, under a name (a name used before is replaced)
function HudMove::saveLayout(%name)
{
    if (String::len(%name) == 0) {
        return;
    }
    HudMove::deleteLayout(%name);
    %n = 0;
    %body = "";
    for (%i = 0; %i < $HudMove::N; %i++) {
        %c = Control::getId($HudMove::Name[%i]);
        if ($HudMove::Built[%i] == 1 && %c != -1) {
            %body = %body @ $HudMove::Name[%i] @ " " @ getWord(%c.position, 0) @ " " @ getWord(%c.position, 1) @ " ";
            %n++;
        }
    }
    $HudMove::Layouts = $HudMove::Layouts @ %name @ " " @ %n @ " " @ %body;
    HudMove::flushLayouts();
}

// put every HUD in the layout where it was; 1 if the layout exists
function HudMove::useLayout(%name)
{
    %at = HudMove::layoutAt(%name);
    if (%at < 0) {
        return 0;
    }
    %n = getWord($HudMove::Layouts, %at + 1);
    for (%k = 0; %k < %n; %k++) {
        %w = %at + 2 + %k * 3;
        HudMove::set(getWord($HudMove::Layouts, %w), getWord($HudMove::Layouts, %w + 1), getWord($HudMove::Layouts, %w + 2));
    }
    return 1;
}

// ---- adding a HUD ----

function HudMove::add(%name)
{
    %i = HudMove::find(%name);
    if (%i < 0) {
        %i = $HudMove::N;
        $HudMove::N = $HudMove::N + 1;
        $HudMove::Name[%i] = %name;
        $HudMove::Built[%i] = 0;
    }
    HudMove::build();
}

// Add every HUD there is: each control in playGui that has a name and a real size. It leaves out the
// grips and marks of this library and of std.hudsize, controls with no name and the 1 pixel ones the game
// uses for sounds and hooks. HUDs the game makes later (CtfHUD::Container and the like) are added when a
// match starts.
function HudMove::addAll()
{
    $HudMove::All = 1;
    if ($HudMove::AllHook != 1) {
        $HudMove::AllHook = 1;
        Event::Attach(eventMatchStarted, "schedule(\"HudMove::sweep();\", 1);");
    }
    HudMove::sweep();
}

function HudMove::skip(%name)
{
    $HudMove::Skip = $HudMove::Skip @ " " @ %name;
}

function HudMove::skipped(%name)
{
    for (%i = 0; getWord($HudMove::Skip, %i) != -1; %i++) {
        if (getWord($HudMove::Skip, %i) == %name) {
            return 1;
        }
    }
    return 0;
}

// 1 for the controls this library and std.hudsize make
function HudMove::ours(%name)
{
    return String::findSubStr(%name, "HudMove") != -1 || String::findSubStr(%name, "MoveGrip") != -1 || String::findSubStr(%name, "MoveMark") != -1
        || String::findSubStr(%name, "MoveName") != -1 || String::findSubStr(%name, "SizeMark") != -1 || String::findSubStr(%name, "SizeGrip") != -1;
}

function HudMove::sweep()
{
    if ($HudMove::All != 1) {
        return;
    }
    %n = Group::objectCount(playGui);
    for (%i = 0; %i < %n; %i++) {
        %k = Group::getObject(playGui, %i);
        %name = Object::getName(%k);
        if (String::len(%name) > 0 && %name != "false" && HudMove::skipped(%name) == 0 && getWord(%k.extent, 0) >= 24 && getWord(%k.extent, 1) >= 12
            && HudMove::ours(%name) == 0 && HudMove::find(%name) < 0) {
            HudMove::add(%name);
        }
    }
    HudMove::build();
}

// stop moving a HUD: its grip and marks are deleted and it is no longer added (its saved place stays)
function HudMove::forget(%name)
{
    %i = HudMove::find(%name);
    if (%i < 0) {
        return;
    }
    HudMove::purge(%name @ "MoveMark");
    HudMove::purge(%name @ "MoveName");
    HudMove::purge(%name @ "MoveGrip");
    for (%k = %i; %k < $HudMove::N - 1; %k++) {
        $HudMove::Name[%k] = $HudMove::Name[%k + 1];
        $HudMove::Built[%k] = $HudMove::Built[%k + 1];
        $HudMove::OP[%k] = $HudMove::OP[%k + 1];
        $HudMove::Grab[%k] = $HudMove::Grab[%k + 1];
        $HudMove::Idle[%k] = $HudMove::Idle[%k + 1];
    }
    $HudMove::N = $HudMove::N - 1;
}

// make the grips for every added HUD that exists now (safe to call again)
function HudMove::build()
{
    HudMove::guides();
    for (%i = 0; %i < $HudMove::N; %i++) {
        if ($HudMove::Built[%i] != 1 && Control::getId($HudMove::Name[%i]) != -1) {
            HudMove::make(%i);
        }
    }
}

// The game saves the whole HUD layout (play.gui.cs) when it exits, grips included, and loads them back
// next time. Delete the old copies before making new ones.
function HudMove::purge(%name)
{
    if (Control::getId(%name) != -1) {
        deleteObject(Control::getId(%name));
    }
}

function HudMove::guides()
{
    if ($HudMove::GuidesMade == 1) {
        return;
    }
    $HudMove::GuidesMade = 1;
    HudMove::purge("HudMoveGuideV");
    HudMove::purge("HudMoveGuideH");
    newObject("HudMoveGuideV", FearGui::FGControl, 0, 0, 1, 480);
    newObject("HudMoveGuideH", FearGui::FGControl, 0, 0, 640, 1);
    addToSet(playGui, Control::getId("HudMoveGuideV"));
    addToSet(playGui, Control::getId("HudMoveGuideH"));
    for (%k = 0; %k < 2; %k++) {
        %g = Control::getId("HudMoveGuide" @ getWord("V H", %k));
        %g.opaque = "True";
        %g.fillColor = "0.94 0.5 0.12";
        %g.visible = "False";
    }
}

function HudMove::make(%i)
{
    %name = $HudMove::Name[%i];
    %c = Control::getId(%name);
    $HudMove::Built[%i] = 1;
    $HudMove::OP[%i] = %c.position;
    HudMove::purge(%name @ "MoveMark");
    HudMove::purge(%name @ "MoveName");
    HudMove::purge(%name @ "MoveGrip");
    newObject(%name @ "MoveMark", FearGui::FGControl, 0, 0, 12, 12);
    addToSet(playGui, Control::getId(%name @ "MoveMark"));
    %m = Control::getId(%name @ "MoveMark");
    %m.opaque = "True";
    %m.fillColor = "0.94 0.5 0.12";
    %m.border = "True";
    %m.borderColor = "0 0 0";
    newObject(%name @ "MoveName", FearGuiFormattedText, 0, 0, 160, 16);
    addToSet(playGui, Control::getId(%name @ "MoveName"));
    Control::SetValue(%name @ "MoveName", "<f1>" @ String::escapeFormatting(%name));
    newObject(%name @ "MoveGrip", FearGui::HudCtrl, 0, 0, 12, 12);
    addToSet(playGui, Control::getId(%name @ "MoveGrip"));      // added last, so it is on top and gets the press
    %s = HudMove::saved(%name);
    if (String::len(%s) > 0) {
        HudMove::put(%i, getWord(%s, 0), getWord(%s, 1));
    }
    HudMove::place(%i);
    HudMove::show(%i, $HudMove::Editing);
}

// put the grip and its marks on the HUD's top left corner
function HudMove::place(%i)
{
    %name = $HudMove::Name[%i];
    %c = Control::getId(%name);
    %x = getWord(%c.position, 0);
    %y = getWord(%c.position, 1);
    Control::getId(%name @ "MoveMark").position = %x @ " " @ %y;
    Control::getId(%name @ "MoveName").position = (%x + 14) @ " " @ %y;
    Control::getId(%name @ "MoveGrip").position = %x @ " " @ %y;
    $HudMove::Grab[%i] = %x @ " " @ %y;
}

// the grip goes back on top of everything (the game adds HUDs of its own later, and a grip under one would not get the press)
function HudMove::raise(%i)
{
    %g = Control::getId($HudMove::Name[%i] @ "MoveGrip");
    if (%g != -1) {
        removeFromSet(playGui, %g);
        addToSet(playGui, %g);
    }
}

function HudMove::show(%i, %on)
{
    %v = "False";
    if (%on == 1) { %v = "True"; }
    %name = $HudMove::Name[%i];
    if (Control::getId(%name @ "MoveGrip") == -1) {
        return;
    }
    Control::getId(%name @ "MoveMark").visible = %v;
    Control::getId(%name @ "MoveName").visible = %v;
    Control::getId(%name @ "MoveGrip").visible = %v;
}

// ---- moving ----

function HudMove::get(%name)
{
    %c = Control::getId(%name);
    if (%c == -1) {
        return "";
    }
    return %c.position;
}

// move the HUD to %x, %y (kept on the screen) without remembering it
function HudMove::put(%i, %x, %y)
{
    %name = $HudMove::Name[%i];
    %c = Control::getId(%name);
    if (%c == -1) {
        return;
    }
    %x = HudMove::clamp(floor(%x), getWord(%c.extent, 0), getWord(playGui.extent, 0));
    %y = HudMove::clamp(floor(%y), getWord(%c.extent, 1), getWord(playGui.extent, 1));
    %c.position = %x @ " " @ %y;
}

// %v kept between 0 and (%screen - %size)
function HudMove::clamp(%v, %size, %screen)
{
    if (%v > %screen - %size) { %v = %screen - %size; }
    if (%v < 0) { %v = 0; }
    return %v;
}

// move a HUD from a script and remember where it is
function HudMove::set(%name, %x, %y)
{
    %i = HudMove::find(%name);
    if (%i < 0) {
        return;
    }
    HudMove::put(%i, %x, %y);
    %c = Control::getId(%name);
    if (%c != -1) {
        if ($HudMove::Built[%i] == 1) {
            HudMove::place(%i);
        }
        HudMove::keep(%name, getWord(%c.position, 0), getWord(%c.position, 1));
    }
}

function HudMove::reset(%name)
{
    %i = HudMove::find(%name);
    if (%i < 0 || $HudMove::OP[%i] == "") {
        return;
    }
    HudMove::set(%name, getWord($HudMove::OP[%i], 0), getWord($HudMove::OP[%i], 1));
    HudMove::keep(%name, "", "");
}

function HudMove::resetAll()
{
    for (%i = 0; %i < $HudMove::N; %i++) {
        HudMove::reset($HudMove::Name[%i]);
    }
}

// ---- snapping ----

function HudMove::setGrid(%px)
{
    $HudMove::Grid = %px + 0;
}

function HudMove::getGrid()
{
    return $HudMove::Grid;
}

// %v moved to the nearest multiple of the grid
function HudMove::onGrid(%v)
{
    %g = $HudMove::Grid;
    if (%g <= 0) {
        return %v;
    }
    return floor((%v + %g / 2) / %g) * %g;
}

// A HUD at %v (its left or top) and %size wide or high, and the edges (a string of numbers) it may catch:
// its near side to an edge, or its far side to an edge. Gives "new_v edge", the edge being -1 when nothing
// is within the reach of 6 pixels.
function HudMove::snapEdge(%v, %size, %edges)
{
    %best = 1000;
    %nv = %v;
    %edge = -1;
    for (%k = 0; getWord(%edges, %k) != -1; %k++) {
        %e = getWord(%edges, %k);
        %d = %e - %v;
        if (%d < 0) { %d = 0 - %d; }
        if (%d < %best) {
            %best = %d;
            %nv = %e;
            %edge = %e;
        }
        %d = %e - (%v + %size);
        if (%d < 0) { %d = 0 - %d; }
        if (%d < %best) {
            %best = %d;
            %nv = %e - %size;
            %edge = %e;
        }
    }
    if (%best > $HudMove::Reach) {
        return %v @ " -1";
    }
    return %nv @ " " @ %edge;
}

// the edges of the screen and of the other added HUDs that are showing, along one axis (0 = x, 1 = y)
function HudMove::edges(%self, %axis)
{
    %out = "0 " @ getWord(playGui.extent, %axis) @ " ";
    for (%j = 0; %j < $HudMove::N; %j++) {
        %c = Control::getId($HudMove::Name[%j]);
        if (%j != %self && $HudMove::Built[%j] == 1 && %c != -1 && %c.visible != "False") {
            %p = getWord(%c.position, %axis);
            %out = %out @ %p @ " " @ (%p + getWord(%c.extent, %axis)) @ " ";
        }
    }
    return %out;
}

// where a HUD wanted at (%x, %y) ends up: on the grid, then caught by an edge if one is close. The edges
// it caught are left in $HudMove::GX and $HudMove::GY (-1 for none) for the guide lines.
function HudMove::snap(%i, %x, %y)
{
    %c = Control::getId($HudMove::Name[%i]);
    %w = getWord(%c.extent, 0);
    %h = getWord(%c.extent, 1);
    %sx = HudMove::snapEdge(HudMove::onGrid(%x), %w, HudMove::edges(%i, 0));
    %sy = HudMove::snapEdge(HudMove::onGrid(%y), %h, HudMove::edges(%i, 1));
    $HudMove::GX = getWord(%sx, 1);
    $HudMove::GY = getWord(%sy, 1);
    return getWord(%sx, 0) @ " " @ getWord(%sy, 0);
}

function HudMove::guideShow()
{
    %v = Control::getId("HudMoveGuideV");
    %h = Control::getId("HudMoveGuideH");
    if ($HudMove::GX >= 0 && $HudMove::Editing == 1) {
        %v.position = $HudMove::GX @ " 0";
        %v.extent = "1 " @ getWord(playGui.extent, 1);
        %v.visible = "True";
    }
    else {
        %v.visible = "False";
    }
    if ($HudMove::GY >= 0 && $HudMove::Editing == 1) {
        %h.position = "0 " @ $HudMove::GY;
        %h.extent = getWord(playGui.extent, 0) @ " 1";
        %h.visible = "True";
    }
    else {
        %h.visible = "False";
    }
}

// ---- edit mode ----

function HudMove::edit(%on)
{
    HudMove::guides();
    if (%on == 1) {
        $HudMove::Editing = 1;
        cursorOn(MainWindow);
    }
    else {
        $HudMove::Editing = 0;
        cursorOff(MainWindow);
        $HudMove::GX = -1;
        $HudMove::GY = -1;
        HudMove::guideShow();
    }
    HudMove::sweep();
    HudMove::build();
    for (%i = 0; %i < $HudMove::N; %i++) {
        HudMove::show(%i, $HudMove::Editing);
        if ($HudMove::Editing == 1) {
            HudMove::raise(%i);
        }
    }
    if ($HudMove::Editing == 1 && $HudMove::Tick != 1) {
        $HudMove::Tick = 1;
        schedule("HudMove::tick();", 0.02);
    }
}

function HudMove::flip()
{
    if ($HudMove::Editing == 1) {
        HudMove::edit(0);
    }
    else {
        HudMove::edit(1);
    }
}

function HudMove::openKey(%key)
{
    KeyMenu::bindKey(%key, "HudMove::flip();");
}

// the timer, only while edit mode is on: a grip that is not where we left it was dragged
function HudMove::tick()
{
    if ($HudMove::Editing != 1) {
        $HudMove::Tick = 0;
        return;
    }
    for (%i = 0; %i < $HudMove::N; %i++) {
        if ($HudMove::Built[%i] == 1) {
            HudMove::gripTick(%i);
        }
    }
    schedule("HudMove::tick();", 0.02);
}

function HudMove::gripTick(%i)
{
    %name = $HudMove::Name[%i];
    %pos = Control::getPosition(%name @ "MoveGrip");
    if (String::len(%pos) > 0 && %pos != $HudMove::Grab[%i]) {
        $HudMove::Grab[%i] = %pos;
        %to = HudMove::snap(%i, getWord(%pos, 0), getWord(%pos, 1));
        HudMove::put(%i, getWord(%to, 0), getWord(%to, 1));
        %c = Control::getId(%name);
        Control::getId(%name @ "MoveMark").position = %c.position;
        Control::getId(%name @ "MoveName").position = (getWord(%c.position, 0) + 14) @ " " @ getWord(%c.position, 1);
        HudMove::keep(%name, getWord(%c.position, 0), getWord(%c.position, 1));
        HudMove::guideShow();
        $HudMove::Idle[%i] = 0;
    }
    else {
        // the grip rests: bring it back to the HUD's corner (the HUD may have snapped away from it)
        $HudMove::Idle[%i] = $HudMove::Idle[%i] + 1;
        if ($HudMove::Idle[%i] == 30) {
            HudMove::place(%i);
            $HudMove::GX = -1;
            $HudMove::GY = -1;
            HudMove::guideShow();
        }
    }
}

// ---- the Layout window ----
// A small window for the editor: edit mode on and off, the grid size, the saved layouts (click one to
// choose it) and buttons to Save under the name typed, Load the chosen one, Delete it and Reset every HUD.

function HudMove::toolbar()
{
    %p = Obj::named("HudMoveBar", "HudPanel", 20, 60, 200, 232, 2);
    HudPanel::setTitle(%p, "Layout");
    if ($HudMove::BarMade != 1) {
        $HudMove::BarMade = 1;
        %t = Obj::named("HudMoveEdit", "HudToggle", %p, 10, 30, "Edit HUD positions");
        HudToggle::onChange(%t, "HudMove::barEdit", "");
        $HudMove::BarToggle = %t;
        Obj::named("HudMoveGridLabel", "HudLabel", %p, 10, 54, 40, 16);
        HudLabel::setText(Obj::named("HudMoveGridLabel"), "<f1>Grid");
        %s = Obj::named("HudMoveGridSeg", "HudSegment", %p, 50, 52, 34);
        HudSegment::add(%s, "0");
        HudSegment::add(%s, "8");
        HudSegment::add(%s, "16");
        HudSegment::add(%s, "32");
        HudSegment::onChange(%s, "HudMove::barGrid", "");
        $HudMove::BarSeg = %s;
        %l = Obj::named("HudMoveLayouts", "HudList", %p, 10, 78, 180, 70);
        HudList::onPick(%l, "HudMove::barPick", "");
        $HudMove::BarList = %l;
        %in = Obj::named("HudMoveNameBox", "HudInput", %p, 10, 154, 180);
        $HudMove::BarName = %in;
        %b = Obj::named("HudMoveSave", "HudBoxButton", %p, 10, 180, 56, "Save");
        HudBoxButton::onClick(%b, "HudMove::barSave", "");
        %b = Obj::named("HudMoveLoad", "HudBoxButton", %p, 70, 180, 56, "Load");
        HudBoxButton::onClick(%b, "HudMove::barLoad", "");
        %b = Obj::named("HudMoveDel", "HudBoxButton", %p, 130, 180, 60, "Delete");
        HudBoxButton::onClick(%b, "HudMove::barDelete", "");
        %b = Obj::named("HudMoveReset", "HudBoxButton", %p, 10, 204, 180, "Reset every HUD");
        HudBoxButton::onClick(%b, "HudMove::barReset", "");
        HudSegment::set(%s, "8");
    }
    HudMove::barFill();
    HudPanel::show(%p);
    cursorOn(MainWindow);
}

// the list of layouts
function HudMove::barFill()
{
    HudList::clear($HudMove::BarList);
    for (%k = 0; getWord(HudMove::layouts(), %k) != -1; %k++) {
        HudList::add($HudMove::BarList, getWord(HudMove::layouts(), %k));
    }
}

function HudMove::barEdit(%arg, %on)
{
    HudMove::edit(%on);
    cursorOn(MainWindow);                    // the window itself needs the mouse
}

function HudMove::barGrid(%arg, %number, %label)
{
    HudMove::setGrid(%label);
}

function HudMove::barPick(%arg, %text, %index)
{
    HudInput::set($HudMove::BarName, %text);
}

function HudMove::barSave(%arg, %label)
{
    HudMove::saveLayout(HudInput::get($HudMove::BarName));
    HudMove::barFill();
}

function HudMove::barLoad(%arg, %label)
{
    HudMove::useLayout(HudInput::get($HudMove::BarName));
}

function HudMove::barDelete(%arg, %label)
{
    HudMove::deleteLayout(HudInput::get($HudMove::BarName));
    HudMove::barFill();
}

function HudMove::barReset(%arg, %label)
{
    HudMove::resetAll();
}
