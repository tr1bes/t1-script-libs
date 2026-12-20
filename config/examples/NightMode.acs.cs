// NightMode.acs.cs  -  a dark layer over the screen, toggled with a key (F8 unless you change it).
//
// F8 turns it on and off. $pref::NightMode::Key is the key; change it and restart the game.
// $pref::NightMode::Level is how dark it is, from 0 to 100 (25 is the default);
// NightMode::set(40) changes it right away.
// $pref::NightMode::Color is the tint: black (the default), amber, red or green.
// NightMode::color("amber") changes it right away and NightMode::nextColor() steps to the next one.
// $pref::NightMode::ColorKey is a key that does that (empty by default, so no key is taken).
// The on/off state, the level and the color are remembered for the next game ($pref:: variables
// are saved by the game).
//
// It is one picture of solid black with some of the see-through turned up, the same way a
// fade-out works. The layer is sent to the very back of the play screen, so it only dims the
// game view: every HUD draws over it, stays bright, and gets its clicks. Needs the libraries
// (import is in autoexec), the HUD manager, and the NightMode folder next to this file (black.png).

import("std.hud");
import("std.menu");

IDBMP_NIGHT_BLACK = 00160030, "Modules/NightMode/black.png";
IDBMP_NIGHT_AMBER = 00160031, "Modules/NightMode/amber.png";
IDBMP_NIGHT_RED = 00160032, "Modules/NightMode/red.png";
IDBMP_NIGHT_GREEN = 00160033, "Modules/NightMode/green.png";


function NightMode::panel()
{
    %p = Obj::named("NightModePanel", "HudPanel", 0, 0, 800, 600, 0);
    if ($NightMode::Built != 1) {
        $NightMode::Built = 1;
        // one layer per color, each picture set once when it is built
        NightMode::layer("black", "IDBMP_NIGHT_BLACK");
        NightMode::layer("amber", "IDBMP_NIGHT_AMBER");
        NightMode::layer("red", "IDBMP_NIGHT_RED");
        NightMode::layer("green", "IDBMP_NIGHT_GREEN");
    }
    return %p;
}

function NightMode::layer(%color, %tag)
{
    %name = "NightModeFade_" @ %color;
    newObject(%name, FearGui::FGBitmapCtrl, 0, 0, 800, 600);
    HudKit::addChild("NightModePanel", %name);
    %f = Control::getId(%name);
    %f.bmpTag = %tag;
    %f.transparent = "True";
    %f.alpha = "0";
}

// draw it for the current level and color (and the current screen size)
function NightMode::show()
{
    %p = NightMode::panel();
    HudPanel::fill(%p);
    %size = getWord(playGui.extent, 0) @ " " @ getWord(playGui.extent, 1);
    %want = NightMode::name($pref::NightMode::Color);
    NightMode::setLayer("black", %want, %size);
    NightMode::setLayer("amber", %want, %size);
    NightMode::setLayer("red", %want, %size);
    NightMode::setLayer("green", %want, %size);
    HudPanel::show(%p);
    HudPanel::toBack(%p);                   // under every HUD: they stay bright and keep their clicks
    $pref::NightMode::On = 1;
}

function NightMode::setLayer(%color, %want, %size)
{
    %f = Control::getId("NightModeFade_" @ %color);
    %f.position = "0 0";
    %f.extent = %size;
    if (%color == %want) {
        %f.alpha = $pref::NightMode::Level / 100;
    }
    else {
        %f.alpha = "0";
    }
}

// the color name to use; anything unknown is black
function NightMode::name(%color)
{
    if (%color == "amber") { return "amber"; }
    if (%color == "red") { return "red"; }
    if (%color == "green") { return "green"; }
    return "black";
}

function NightMode::color(%name)
{
    $pref::NightMode::Color = %name;
    if ($pref::NightMode::On == 1) {
        NightMode::show();
    }
}

// black, amber, red, green, and back to black
function NightMode::nextColor()
{
    %c = $pref::NightMode::Color;
    %next = "amber";
    if (%c == "amber") { %next = "red"; }
    if (%c == "red") { %next = "green"; }
    if (%c == "green") { %next = "black"; }
    NightMode::color(%next);
}

function NightMode::hide()
{
    HudPanel::hide(NightMode::panel());
    $pref::NightMode::On = 0;
}

function NightMode::toggle()
{
    if ($pref::NightMode::On == 1) {
        NightMode::hide();
    }
    else {
        NightMode::show();
    }
}

// how dark, 0 to 100
function NightMode::set(%percent)
{
    $pref::NightMode::Level = %percent;
    if ($pref::NightMode::On == 1) {
        NightMode::show();
    }
}

// at each match start: bring the layer back if it was on, at the new screen size
function NightMode::restore()
{
    if ($pref::NightMode::On == 1) {
        NightMode::show();
    }
}

function NightMode::start()
{
    if (String::len($pref::NightMode::Level) == 0) {
        $pref::NightMode::Level = 25;
    }
    if (String::len($pref::NightMode::Color) == 0) {
        $pref::NightMode::Color = "black";
    }
    if (String::len($pref::NightMode::Key) == 0) {
        $pref::NightMode::Key = "F8";
    }
    KeyMenu::bindKey($pref::NightMode::Key, "NightMode::toggle();");
    if (String::len($pref::NightMode::ColorKey) > 0) {
        KeyMenu::bindKey($pref::NightMode::ColorKey, "NightMode::nextColor();");
    }
    Event::Attach(eventMatchStarted, "NightMode::restore();");
}

NightMode::start();
