// TangerineStyle.acs.cs  -  a settings panel in a dark and orange style, made with std.hud:
// a row of tabs, and rows with an on/off box, a < > choice, or a slider. The values here do
// nothing in the game; it is a look and a layout to copy from.
//
//   Tan::open();     opens it (the panel turns the mouse on)      Tan::close();   closes it
//
// Colors can be written as hex ("#f08020") or as a Tribes color ("0.94 0.5 0.12");
// HudKit::color turns either into the Tribes one, and HudKit::hex goes the other way.

import("std.hud");

// the colors: the frame and tab edges, and the chosen tab
$HudKit::FrameColor = "#8c4714";
$HudKit::OnColor = "#964a0e";

// one tab, then its rows: Tan::row(tab number, label, key, kind, choices)
// kind is check, cycle (choices is its words) or slider (0 to 100)
function Tan::rows()
{
    Tan::row(0, "Terrain remaster", "remaster", "check", "");
    Tan::row(0, "Preset", "preset", "cycle", "low medium high ultra hyper");
    Tan::row(0, "Saturation", "saturation", "slider", "");
    Tan::row(0, "Shadow lift", "shadow", "slider", "");
    Tan::row(0, "Anisotropy", "aniso", "cycle", "off 2x 4x 8x 16x");
    Tan::row(1, "Detail textures", "detail", "check", "");
    Tan::row(1, "Texture scale", "scale", "slider", "");
    Tan::row(2, "Grid lines", "grid", "check", "");
    Tan::row(2, "Line width", "width", "slider", "");
    Tan::row(3, "Fog", "fog", "check", "");
    Tan::row(3, "Density", "dense", "slider", "");
    Tan::set("remaster", 1);
    Tan::set("preset", 4);
    Tan::set("saturation", 100);
    Tan::set("shadow", 0);
    Tan::set("aniso", 3);
    Tan::set("detail", 1);
    Tan::set("scale", 50);
    Tan::set("grid", 0);
    Tan::set("width", 30);
    Tan::set("fog", 1);
    Tan::set("dense", 70);
}

function Tan::row(%t, %label, %key, %kind, %items)
{
    %tab = $Tan::Tab[%t];
    %name = Obj::get(%tab, "name");
    %y = 8 + $Tan::N[%t] * 30;
    $Tan::N[%t]++;
    $Tan::Kind[%key] = %kind;
    $Tan::Items[%key] = %items;
    HudLabel::setText(Obj::named("Tan" @ %key @ "L", "HudLabel", %tab, 14, %y + 2, 180, 16), "<f1>" @ %label);
    %vx = 420;
    if (%kind == "cycle") { %vx = 230; }
    $Tan::Val[%key] = Obj::named("Tan" @ %key @ "V", "HudLabel", %tab, %vx, %y + 2, 200, 16);
    if (%kind == "check") {
        $Tan::Box[%key] = Obj::named("Tan" @ %key @ "B", "HudBoxButton", %tab, 200, %y, 56, "");
        HudBoxButton::onClick($Tan::Box[%key], "Tan::next", %key);
    }
    if (%kind == "cycle") {
        HudBoxButton::onClick(Obj::named("Tan" @ %key @ "P", "HudBoxButton", %tab, 200, %y, 22, "<"), "Tan::prev", %key);
        HudBoxButton::onClick(Obj::named("Tan" @ %key @ "N", "HudBoxButton", %tab, 458, %y, 22, ">"), "Tan::next", %key);
    }
    if (%kind == "slider") {
        %s = newObject("Tan" @ %key @ "S", FearGui::FGSlider, 200, %y, 210, 17);
        HudKit::addChild(%name, "Tan" @ %key @ "S");
        %s.minVal = "0";
        %s.maxVal = "1";
        %s.numDiscreteValues = "0";
        %s.consoleCommand = "Tan::slide(\"" @ %key @ "\");";
        %s.active = "True";
        FGSlider::setDiscretePositions("Tan" @ %key @ "S", 0);
    }
}

// set a value and show it
function Tan::set(%key, %v)
{
    $Tan::V[%key] = %v;
    %kind = $Tan::Kind[%key];
    if (%kind == "check") {
        HudBoxButton::setLabel($Tan::Box[%key], "off");
        if (%v == 1) { HudBoxButton::setLabel($Tan::Box[%key], "on"); }
        HudBoxButton::setOn($Tan::Box[%key], %v);
    }
    if (%kind == "cycle") {
        HudLabel::setText($Tan::Val[%key], "<f1>" @ getWord($Tan::Items[%key], %v));
    }
    if (%kind == "slider") {
        Control::SetValue("Tan" @ %key @ "S", %v / 100);
        HudLabel::setText($Tan::Val[%key], "<f1>" @ %v @ "%");
    }
}

function Tan::next(%key) { Tan::move(%key, 1); }
function Tan::prev(%key) { Tan::move(%key, -1); }

function Tan::move(%key, %by)
{
    %n = 2;
    if ($Tan::Kind[%key] == "cycle") {
        for (%n = 0; getWord($Tan::Items[%key], %n) != -1; %n++) { }
    }
    Tan::set(%key, ($Tan::V[%key] + %by + %n) % %n);
}

function Tan::slide(%key)
{
    $Tan::V[%key] = floor(Control::getValue("Tan" @ %key @ "S") * 100 + 0.5);
    HudLabel::setText($Tan::Val[%key], "<f1>" @ $Tan::V[%key] @ "%");
}

function Tan::open()
{
    if ($Tan::Built != 1) {
        $Tan::Built = 1;
        $Tan::Panel = Obj::named("TanPanel", "HudPanel", 0, 0, 520, 300, 2);
        HudPanel::setTitle($Tan::Panel, "Tangerine style demo");
        %tabs = Obj::named("TanTabs", "HudTabs", $Tan::Panel, 14, 28);
        $Tan::Tab[0] = HudTabs::add(%tabs, "Terrain");
        $Tan::Tab[1] = HudTabs::add(%tabs, "Ground");
        $Tan::Tab[2] = HudTabs::add(%tabs, "Lines");
        $Tan::Tab[3] = HudTabs::add(%tabs, "Fog");
        Tan::rows();
    }
    HudPanel::center($Tan::Panel);
    HudPanel::show($Tan::Panel);
    cursorOn(MainWindow);
}

function Tan::close()
{
    HudPanel::hide($Tan::Panel);
    cursorOff(MainWindow);
}
