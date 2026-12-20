// NightMode.acs.cs  -  dims the game view with a key (F8). Colors: black, amber, red, green.
//
// $pref::NightMode::Key       the key (F8), $pref::NightMode::ColorKey  steps the color (none unless set)
// $pref::NightMode::Level     how dark, 0 to 100 (25)
// $pref::NightMode::Color     black, amber, red or green
// These are saved by the game. Needs the NightMode folder (four small pictures) next to this file.
// One picture covers the screen: its bmpTag is set to the chosen color's picture and its alpha is
// the level. It sits behind every HUD, so HUDs stay bright and clickable.

import("std.hud");
import("std.menu");
import("std.when");

IDBMP_NIGHT_black = 00160030, "Modules/NightMode/black.png";
IDBMP_NIGHT_amber = 00160031, "Modules/NightMode/amber.png";
IDBMP_NIGHT_red = 00160032, "Modules/NightMode/red.png";
IDBMP_NIGHT_green = 00160033, "Modules/NightMode/green.png";

$NightMode::Colors = "black amber red green";

// show it at the current level; NightMode::show("amber") also changes the color
function NightMode::show(%color)
{
    if (isFile("config/Modules/NightMode/" @ %color @ ".png")) {
        $pref::NightMode::Color = %color;
    }
    HudKit::overlay("NightMode", "IDBMP_NIGHT_" @ $pref::NightMode::Color, $pref::NightMode::Level / 100);
    $pref::NightMode::On = 1;
}

function NightMode::toggle()
{
    if ($pref::NightMode::On == 1) {
        HudKit::overlayOff("NightMode");
        $pref::NightMode::On = 0;
    }
    else {
        NightMode::show();
    }
}

// black, amber, red, green, and back to black
function NightMode::nextColor()
{
    NightMode::show(getWord($NightMode::Colors, $NightMode::Index = ($NightMode::Index + 1) % 4));
}

// redraw if it is on (after a change, and at each match start for the new screen size)
function NightMode::restore()
{
    if ($pref::NightMode::On == 1) { NightMode::show(); }
}

function NightMode::start()
{
    if ($pref::NightMode::Key == "") { $pref::NightMode::Key = "F8"; }
    if ($pref::NightMode::Level == "") { $pref::NightMode::Level = 25; }
    if ($pref::NightMode::Color == "") { $pref::NightMode::Color = "black"; }
    KeyMenu::bindKey($pref::NightMode::Key, "NightMode::toggle();");
    if ($pref::NightMode::ColorKey != "") { KeyMenu::bindKey($pref::NightMode::ColorKey, "NightMode::nextColor();"); }
    When::onMatchStart("run", "NightMode::restore");
}

NightMode::start();
