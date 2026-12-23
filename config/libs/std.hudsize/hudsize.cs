// hudsize.cs  -  resize the game's own HUDs (chat, health, the Tab score screen) with a grip.
//
//   import("std.hudsize");
//
//   HudSize::add("chatDisplayHud", 150, 40);     // a HUD by its control name, and its smallest width and height
//   HudSize::add("ScoreGui", 400, 250);          // the Tab score screen (see below)
//   HudSize::addAll(30, 16);                     // or every HUD at once: chat, CtfHUD, item HUD and so on
//   HudSize::skip("myFixedHud");                 // addAll leaves out fixed pictures (health, clock...) and this one
//   HudSize::edit(1);                            // show the grips: drag one to resize its HUD
//   HudSize::edit(0);                            // hide them again (HudSize::flip() switches)
//   HudSize::openKey("f7");                      // this key switches edit mode on and off
//
//   HudSize::set("chatDisplayHud", 400, 90);     // from a script
//   HudSize::reset("chatDisplayHud");            // back to the size it had when it was added
//   HudSize::get("chatDisplayHud");              // "width height"
//
// How it works. In edit mode each added HUD gets a small grip on its bottom right corner. The grip
// is an empty HudCtrl that the game drags for you; a timer reads where it is and sets the HUD's
// size from that. The grips are hidden outside edit mode, so they never get in the way of play.
// Edit mode turns the mouse on (cursorOn) and turning it off turns it off again.
//
// Sizes are remembered: they are saved in hudsize_saved.cs in your config folder, and
// HudSize::add puts a saved size back. Add your HUDs from a script that loads at start up; they
// are built (and sized) as soon as the HUD exists, which is when a match starts for most of them.
//
// A HUD with controls inside it (CtfHUD::Container, a HudKit panel) has them scaled along with it, so
// their places stretch with the HUD; their text keeps its size.
//
// What resizing does. The game draws a HUD's own picture and text at their own size, so a bigger
// HUD means more room, not bigger letters: the chat box shows more lines, the score screen shows
// more players. A HUD that is only a fixed bitmap (health bar, clock) does not stretch.
//
// The Tab score screen (ScoreGui). The game only makes it the first time you press Tab. HudSize
// watches for it, and sizes the menu in the middle of it and everything inside. While it is up in
// edit mode, its grip is on the menu's bottom right corner.

$HudSize::N = 0;
$HudSize::File = "config\\hudsize_saved.cs";

// the saved sizes live in hudsize_saved.cs in your config folder (a $pref:: string came back empty
// after a restart, so this file is written with export, the way std.scripts saves its list)
function HudSize::load()
{
    if (Lib::fileExists("hudsize_saved.cs")) {
        exec("hudsize_saved.cs");
    }
}

HudSize::load();

function HudSize::find(%name)
{
    for (%i = 0; %i < $HudSize::N; %i++) {
        if ($HudSize::Name[%i] == %name) {
            return %i;
        }
    }
    return -1;
}

// ---- the saved sizes: "name w h name w h ..." in one variable ----

function HudSize::saved(%name)
{
    for (%i = 0; %i < 90 && getWord($HudSize::Saved, %i + 2) != -1; %i = %i + 3) {
        if (getWord($HudSize::Saved, %i) == %name) {
            return getWord($HudSize::Saved, %i + 1) @ " " @ getWord($HudSize::Saved, %i + 2);
        }
    }
    return "";
}

// remember %w x %h for %name (an empty size forgets it)
function HudSize::keep(%name, %w, %h)
{
    %out = "";
    for (%i = 0; %i < 90 && getWord($HudSize::Saved, %i + 2) != -1; %i = %i + 3) {
        if (getWord($HudSize::Saved, %i) != %name) {
            %out = %out @ getWord($HudSize::Saved, %i) @ " " @ getWord($HudSize::Saved, %i + 1) @ " " @ getWord($HudSize::Saved, %i + 2) @ " ";
        }
    }
    if (String::len(%w) > 0) {
        %out = %out @ %name @ " " @ %w @ " " @ %h @ " ";
    }
    $HudSize::Saved = %out;
    export("$HudSize::Saved", $HudSize::File);
}

// ---- adding a HUD ----

function HudSize::add(%name, %minW, %minH)
{
    %i = HudSize::find(%name);
    if (%i < 0) {
        %i = $HudSize::N;
        $HudSize::N = $HudSize::N + 1;
        $HudSize::Name[%i] = %name;
        $HudSize::Built[%i] = 0;
    }
    if (String::len(%minW) == 0) { %minW = 100; }
    if (String::len(%minH) == 0) { %minH = 30; }
    $HudSize::MinW[%i] = %minW;
    $HudSize::MinH[%i] = %minH;
    HudSize::build();
    HudSize::watch();
}

// Add every HUD there is: each control in playGui that has a name and a real size. It leaves out
// the grips themselves, controls with no name, and the 1 pixel ones the game uses for sounds and
// hooks. HUDs the game makes later (CtfHUD::Container and the like) are added when a match starts.
function HudSize::addAll(%minW, %minH)
{
    $HudSize::AllW = %minW;
    $HudSize::AllH = %minH;
    if ($HudSize::AllHook != 1) {
        $HudSize::AllHook = 1;
        Event::Attach(eventMatchStarted, "schedule(\"HudSize::sweep();\", 1);");
    }
    HudSize::sweep();
}

// HUDs that are one fixed picture do not stretch, so addAll leaves them out: the health and energy
// bars, the clock, the compass, the sensor light, the reticle and the weapon icon. Skip more of
// your own with HudSize::skip("name") (before addAll); HudSize::add still works on any of them.
$HudSize::Skip = "healthHud jetPackHud clockHud compassHud sensorHUD reticleCompass weaponHud crosshairHud";

function HudSize::skip(%name)
{
    $HudSize::Skip = $HudSize::Skip @ " " @ %name;
}

function HudSize::skipped(%name)
{
    for (%i = 0; %i < 60 && getWord($HudSize::Skip, %i) != -1; %i++) {
        if (getWord($HudSize::Skip, %i) == %name) {
            return 1;
        }
    }
    return 0;
}

function HudSize::sweep()
{
    if (String::len($HudSize::AllW) == 0) {
        return;
    }
    %n = Group::objectCount(playGui);
    for (%i = 0; %i < %n; %i++) {
        %k = Group::getObject(playGui, %i);
        %name = Object::getName(%k);
        if (String::len(%name) > 0 && %name != "false" && HudSize::skipped(%name) == 0 && getWord(%k.extent, 0) >= 24 && getWord(%k.extent, 1) >= 12
            && String::findSubStr(%name, "SizeMark") == -1 && String::findSubStr(%name, "SizeGrip") == -1) {
            if (HudSize::find(%name) < 0) {
                HudSize::add(%name, $HudSize::AllW, $HudSize::AllH);
            }
        }
    }
    HudSize::build();
}

// make the grips and the saved sizes for every added HUD that exists now (safe to call again)
function HudSize::build()
{
    for (%i = 0; %i < $HudSize::N; %i++) {
        %name = $HudSize::Name[%i];
        if (%name != "ScoreGui" && $HudSize::Built[%i] != 1 && Control::getId(%name) != -1) {
            HudSize::make(%i);
        }
    }
}

function HudSize::make(%i)
{
    %name = $HudSize::Name[%i];
    %c = Control::getId(%name);
    $HudSize::Built[%i] = 1;
    $HudSize::OW[%i] = getWord(%c.extent, 0);
    $HudSize::OH[%i] = getWord(%c.extent, 1);
    if (Group::objectCount(%c) > 0) {
        $HudSize::Kids[%i] = 1;               // a HUD with controls inside: they are scaled along with it
        HudSize::kidsNote(%c);
    }
    HudSize::markMake(%name, playGui);
    newObject(%name @ "SizeGrip", FearGui::HudCtrl, 0, 0, 12, 12);
    addToSet(playGui, Control::getId(%name @ "SizeGrip"));
    %s = HudSize::saved(%name);
    if (String::len(%s) > 0) {
        HudSize::set(%name, getWord(%s, 0), getWord(%s, 1));
    }
    HudSize::place(%i);
    HudSize::show(%i, $HudSize::Editing);
}

// ---- the grip's picture: a triangle in the corner, made of 12 rows, each one pixel taller than the last ----

// The game saves the whole HUD layout (play.gui.cs) when it exits, grips included, and loads them
// back next time. Delete those old copies before making new ones.
function HudSize::purge(%name)
{
    for (%r = 0; %r < 12; %r++) {
        if (Control::getId(%name @ "SizeMark" @ %r) != -1) {
            deleteObject(Control::getId(%name @ "SizeMark" @ %r));
        }
    }
    if (Control::getId(%name @ "SizeGrip") != -1) {
        deleteObject(Control::getId(%name @ "SizeGrip"));
    }
}

// ---- old copies ----
// The game saves the whole play screen (play.gui.cs) when it exits and builds it again at the next start. Grips
// saved that way come back as dead copies: they never move with their HUD or hide. So the grips and marks are
// deleted when the game exits, and copies from a file saved before (or by an older version) are deleted when a
// match starts.

// the HUD a grip or mark is for ("chatDisplayHud" for chatDisplayHudSizeMark3), or "" when it is not one
function HudSize::owner(%name)
{
    %at = String::findSubStr(%name, "SizeMark");
    if (%at > 0) {
        %rest = String::getSubStr(%name, %at + 8, 9);
        %digits = String::len(%rest) > 0;
        for (%c = 0; %c < String::len(%rest); %c++) {
            if (String::findSubStr("0123456789", String::getSubStr(%rest, %c, 1)) == -1) {
                %digits = 0;
            }
        }
        if (%digits == 1) {
            return String::getSubStr(%name, 0, %at);
        }
    }
    %at = String::findSubStr(%name, "SizeGrip");
    if (%at > 0 && %at + 8 == String::len(%name)) {
        return String::getSubStr(%name, 0, %at);
    }
    return "";
}

// delete the grips and marks on the play screen: all of them (%all = 1), or only the ones that are not for a HUD
// this library has built since the game started
function HudSize::stale(%all)
{
    if (Control::getId("playGui") == -1) {
        return;
    }
    for (%i = Group::objectCount(playGui) - 1; %i >= 0; %i--) {
        %k = Group::getObject(playGui, %i);
        %hud = HudSize::owner(Object::getName(%k));
        if (String::len(%hud) > 0) {
            %n = HudSize::find(%hud);
            if (%all == 1 || %n < 0 || $HudSize::Built[%n] != 1) {
                deleteObject(%k);
                if (%n >= 0) {
                    $HudSize::Built[%n] = 0;      // HudSize::build makes them again
                }
            }
        }
    }
}

function HudSize::atExit()
{
    HudSize::stale(1);
}

function HudSize::hooks()
{
    if ($HudSize::Hooked == 1) {
        return;
    }
    $HudSize::Hooked = 1;
    Event::Attach(eventExit, "HudSize::atExit();");
    Event::Attach(eventMatchStarted, "schedule(\"HudSize::stale(0);\", 0.5);");
}

HudSize::hooks();
HudSize::stale(0);

function HudSize::markMake(%name, %parent)
{
    HudSize::purge(%name);
    for (%r = 0; %r < 12; %r++) {
        newObject(%name @ "SizeMark" @ %r, FearGui::FGControl, 0, 0, %r + 1, 1);
        addToSet(%parent, Control::getId(%name @ "SizeMark" @ %r));
        %m = Control::getId(%name @ "SizeMark" @ %r);
        %m.opaque = "True";
        %m.fillColor = "0.17 0.6 0.07";
    }
}

// the triangle's square is at %pos ("x y"): row r is r + 1 wide, against the right edge
function HudSize::markAt(%name, %pos)
{
    for (%r = 0; %r < 12; %r++) {
        Control::getId(%name @ "SizeMark" @ %r).position = (getWord(%pos, 0) + 11 - %r) @ " " @ (getWord(%pos, 1) + %r);
    }
}

function HudSize::markShow(%name, %v)
{
    for (%r = 0; %r < 12; %r++) {
        Control::getId(%name @ "SizeMark" @ %r).visible = %v;
    }
}

// put the grip and its mark on the HUD's bottom right corner
function HudSize::place(%i)
{
    %name = $HudSize::Name[%i];
    %c = Control::getId(%name);
    %x = getWord(%c.position, 0) + getWord(%c.extent, 0) - 12;
    %y = getWord(%c.position, 1) + getWord(%c.extent, 1) - 12;
    HudSize::markAt(%name, %x @ " " @ %y);
    Control::getId(%name @ "SizeGrip").position = %x @ " " @ %y;
    $HudSize::Grab[%i] = %x @ " " @ %y;
}

function HudSize::show(%i, %on)
{
    %v = "False";
    if (%on == 1) { %v = "True"; }
    %name = $HudSize::Name[%i];
    if (Control::getId(%name @ "SizeGrip") == -1) {
        return;
    }
    HudSize::markShow(%name, %v);
    Control::getId(%name @ "SizeGrip").visible = %v;
}

// ---- sizing ----

function HudSize::get(%name)
{
    %c = Control::getId(%name);
    if (%c == -1) {
        return "";
    }
    return %c.extent;
}

// the HUD's size, and what is inside it scaled to match (when it has controls inside)
function HudSize::fit(%i, %c, %w, %h)
{
    if ($HudSize::Kids[%i] == 1 && $HudSize::OW[%i] > 0 && $HudSize::OH[%i] > 0) {
        HudSize::kidsScale(%c, %w / $HudSize::OW[%i], %h / $HudSize::OH[%i]);
    }
    %c.extent = %w @ " " @ %h;
}

// make a HUD this size (kept between its smallest size and the screen) and remember it
function HudSize::set(%name, %w, %h)
{
    %i = HudSize::find(%name);
    if (%i < 0) {
        return;
    }
    %w = floor(%w);
    %h = floor(%h);
    if (%w < $HudSize::MinW[%i]) { %w = $HudSize::MinW[%i]; }
    if (%h < $HudSize::MinH[%i]) { %h = $HudSize::MinH[%i]; }
    %c = Control::getId(%name);
    if (%name == "ScoreGui") {
        HudSize::scoreApply(%w, %h);
    }
    else if (%c != -1) {
        if (%w > getWord(playGui.extent, 0) - getWord(%c.position, 0)) { %w = getWord(playGui.extent, 0) - getWord(%c.position, 0); }
        if (%h > getWord(playGui.extent, 1) - getWord(%c.position, 1)) { %h = getWord(playGui.extent, 1) - getWord(%c.position, 1); }
        HudSize::fit(%i, %c, %w, %h);
        if ($HudSize::Built[%i] == 1) {
            HudSize::place(%i);
        }
    }
    HudSize::keep(%name, %w, %h);
}

function HudSize::reset(%name)
{
    %i = HudSize::find(%name);
    if (%i < 0 || $HudSize::OW[%i] == "") {
        return;
    }
    HudSize::set(%name, $HudSize::OW[%i], $HudSize::OH[%i]);
    HudSize::keep(%name, "", "");
}

// ---- edit mode ----

function HudSize::edit(%on)
{
    if (%on == 1) {
        $HudSize::Editing = 1;
        cursorOn(MainWindow);
    }
    else {
        $HudSize::Editing = 0;
        cursorOff(MainWindow);
    }
    HudSize::sweep();
    HudSize::build();
    for (%i = 0; %i < $HudSize::N; %i++) {
        HudSize::show(%i, $HudSize::Editing);
    }
    if ($HudSize::Editing == 1 && $HudSize::Tick != 1) {
        $HudSize::Tick = 1;
        schedule("HudSize::tick();", 0.02);
    }
}

function HudSize::flip()
{
    if ($HudSize::Editing == 1) {
        HudSize::edit(0);
    }
    else {
        HudSize::edit(1);
    }
}

function HudSize::openKey(%key)
{
    KeyMenu::bindKey(%key, "HudSize::flip();");
}

// the timer, only while edit mode is on: a grip that is not where we left it was dragged
function HudSize::tick()
{
    if ($HudSize::Editing != 1) {
        $HudSize::Tick = 0;
        return;
    }
    for (%i = 0; %i < $HudSize::N; %i++) {
        if ($HudSize::Name[%i] == "ScoreGui") {
            HudSize::scoreTick(%i);
        }
        else if ($HudSize::Built[%i] == 1) {
            HudSize::gripTick(%i);
        }
    }
    schedule("HudSize::tick();", 0.02);
}

function HudSize::gripTick(%i)
{
    %name = $HudSize::Name[%i];
    %pos = Control::getPosition(%name @ "SizeGrip");
    if (String::len(%pos) > 0 && %pos != $HudSize::Grab[%i]) {
        $HudSize::Grab[%i] = %pos;
        %c = Control::getId(%name);
        %w = getWord(%pos, 0) - getWord(%c.position, 0) + 12;
        %h = getWord(%pos, 1) - getWord(%c.position, 1) + 12;
        if (%w < $HudSize::MinW[%i]) { %w = $HudSize::MinW[%i]; }
        if (%h < $HudSize::MinH[%i]) { %h = $HudSize::MinH[%i]; }
        HudSize::fit(%i, %c, %w, %h);
        HudSize::markAt(%name, %pos);
        HudSize::keep(%name, %w, %h);
        $HudSize::Idle[%i] = 0;
    }
    else {
        // the grip rests: if a limit stopped the HUD short of it, bring the grip back to the corner
        $HudSize::Idle[%i] = $HudSize::Idle[%i] + 1;
        if ($HudSize::Idle[%i] == 5) {
            HudSize::place(%i);
        }
    }
}

// ---- the Tab score screen ----
// ScoreGui is made on the first Tab, so a slow loop looks for it. Its menu (the 580 x 400 box in
// the middle) and every control inside it are scaled from the sizes they had when first seen.

function HudSize::watch()
{
    if ($HudSize::Watching == 1) {
        return;
    }
    if (HudSize::find("ScoreGui") < 0) {
        return;
    }
    $HudSize::Watching = 1;
    schedule("HudSize::look();", 0.3);
}

function HudSize::look()
{
    %sg = Control::getId("ScoreGui");
    if (%sg != -1 && %sg != $HudSize::Score) {
        HudSize::scoreFound(%sg);
    }
    schedule("HudSize::look();", 0.3);
}

// remember every size below %c as it is now (the originals the scaling starts from)
function HudSize::kidsNote(%c)
{
    %n = Group::objectCount(%c);
    for (%i = 0; %i < %n; %i++) {
        %k = Group::getObject(%c, %i);
        $HudSize::KP[%k] = %k.position;
        $HudSize::KE[%k] = %k.extent;
        HudSize::kidsNote(%k);
    }
}

function HudSize::kidsScale(%c, %fx, %fy)
{
    %n = Group::objectCount(%c);
    for (%i = 0; %i < %n; %i++) {
        %k = Group::getObject(%c, %i);
        if (String::len($HudSize::KE[%k]) > 0) {
            HudSize::kidsScale(%k, %fx, %fy);
            %p = $HudSize::KP[%k];
            %e = $HudSize::KE[%k];
            %k.position = floor(getWord(%p, 0) * %fx) @ " " @ floor(getWord(%p, 1) * %fy);
            %k.extent = floor(getWord(%e, 0) * %fx) @ " " @ floor(getWord(%e, 1) * %fy);
        }
    }
}

function HudSize::scoreFound(%sg)
{
    $HudSize::Score = %sg;
    %menu = Group::getObject(%sg, 0);
    $HudSize::MP = %menu.position;
    $HudSize::MW = getWord(%menu.extent, 0);
    $HudSize::MH = getWord(%menu.extent, 1);
    HudSize::kidsNote(%menu);
    %i = HudSize::find("ScoreGui");
    $HudSize::OW[%i] = $HudSize::MW;
    $HudSize::OH[%i] = $HudSize::MH;
    HudSize::markMake("ScoreGui", %sg);
    newObject("ScoreGuiSizeGrip", FearGui::HudCtrl, 0, 0, 12, 12);
    addToSet(%sg, Control::getId("ScoreGuiSizeGrip"));
    $HudSize::Built[%i] = 1;
    %s = HudSize::saved("ScoreGui");
    if (String::len(%s) > 0) {
        HudSize::scoreApply(getWord(%s, 0), getWord(%s, 1));
    }
    else {
        HudSize::scorePlace();
    }
    HudSize::show(%i, $HudSize::Editing);
}

// the menu this big, in the middle of the screen, and all that is in it scaled to match
function HudSize::scoreApply(%w, %h)
{
    if ($HudSize::Score == "") {
        return;
    }
    HudSize::scoreResize(%w, %h);
    HudSize::scorePlace();
}

function HudSize::scoreResize(%w, %h)
{
    %menu = Group::getObject($HudSize::Score, 0);
    HudSize::kidsScale(%menu, %w / $HudSize::MW, %h / $HudSize::MH);
    %menu.extent = %w @ " " @ %h;
    %sx = getWord(Control::getId("ScoreGui").extent, 0);
    %sy = getWord(Control::getId("ScoreGui").extent, 1);
    %menu.position = floor((%sx - %w) / 2) @ " " @ floor((%sy - %h) / 2);
}

function HudSize::scorePlace()
{
    %menu = Group::getObject($HudSize::Score, 0);
    %x = getWord(%menu.position, 0) + getWord(%menu.extent, 0) - 12;
    %y = getWord(%menu.position, 1) + getWord(%menu.extent, 1) - 12;
    HudSize::markAt("ScoreGui", %x @ " " @ %y);
    Control::getId("ScoreGuiSizeGrip").position = %x @ " " @ %y;
    $HudSize::ScoreGrab = %x @ " " @ %y;
}

// The menu stays centered, so its corner is at (screen + menu) / 2 and the menu is twice as far
// from the screen's middle as the grip. The grip is left where the mouse put it.
function HudSize::scoreTick(%i)
{
    if ($HudSize::Built[%i] == 1) {
        %pos = Control::getPosition("ScoreGuiSizeGrip");
        if (String::len(%pos) > 0 && %pos != $HudSize::ScoreGrab) {
            $HudSize::ScoreGrab = %pos;
            %sx = getWord(Control::getId("ScoreGui").extent, 0);
            %sy = getWord(Control::getId("ScoreGui").extent, 1);
            %w = 2 * (getWord(%pos, 0) + 12) - %sx;
            %h = 2 * (getWord(%pos, 1) + 12) - %sy;
            if (%w < $HudSize::MinW[%i]) { %w = $HudSize::MinW[%i]; }
            if (%h < $HudSize::MinH[%i]) { %h = $HudSize::MinH[%i]; }
            HudSize::scoreResize(%w, %h);
            HudSize::markAt("ScoreGui", %pos);
            HudSize::keep("ScoreGui", %w, %h);
            $HudSize::Idle[%i] = 0;
        }
        else {
            $HudSize::Idle[%i] = $HudSize::Idle[%i] + 1;
            if ($HudSize::Idle[%i] == 5) {
                HudSize::scorePlace();
            }
        }
    }
}
