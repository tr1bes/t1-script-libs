// settings.cs  -  a settings panel made from the game's own checkboxes and sliders.
//
//   import("std.settings");
//
//   Settings::toggle("Auto kit", "$pref::AutoKit::On", 1);          // label, variable, default
//   Settings::slider("Kit below", "$pref::AutoKit::Below", 20, 90, 65);   // label, variable, min, max, default
//   Settings::openKey("f9");                                         // this key opens and closes it
//
//   Settings::open()   Settings::close()   Settings::flip()
//
// Your script reads a toggle with Settings::on, and a slider as the plain variable:
//   if (Settings::on("$pref::AutoKit::On")) { ... }        if ($health < $pref::AutoKit::Below) { ... }
// A checkbox stores the text True or False, the way every checkbox in the game does.
//
// Why $pref::  The game saves every variable whose name starts with $pref:: to
// ClientPrefs.cs when you exit and loads it again next time, so settings are remembered
// with no code. A variable that is already set (loaded from ClientPrefs.cs) keeps its
// value; the default is only used the first time. A toggle default is 1 or 0; slider
// defaults and ranges are numbers.
// A slider whose range is whole numbers gives whole numbers.
//
// Adding the same variable again only changes its label, so reloading a script is safe.
// The panel has room for $Settings::Rows rows (default 8) and is built by the first
// Settings:: call. To move or size it, set $Settings::X, $Settings::Y and $Settings::Width
// before that. The mouse must be on the screen to click: if your setup needs
// open() turns it on with cursorOn(MainWindow) and close() turns it off.

function Settings::read(%var)
{
    eval("$Settings::Tmp = " @ %var @ ";");
    return $Settings::Tmp;
}

function Settings::write(%var, %value)
{
    eval(%var @ " = " @ %value @ ";");
}

// 1 if a toggle is on. A checkbox stores the text True or False (as every checkbox in
// the game does), so read toggles with this and not with a plain if: it also accepts 1.
function Settings::on(%var)
{
    %v = Settings::read(%var);
    if (Str::eq(%v, "true") || %v == 1) {
        return 1;
    }
    return 0;
}

function Settings::panel()
{
    if (String::len($Settings::Rows) == 0) {
        $Settings::Rows = 8;
    }
    if (String::len($Settings::X) == 0) {
        $Settings::X = 170;
    }
    if (String::len($Settings::Y) == 0) {
        $Settings::Y = 60;
    }
    if (String::len($Settings::Width) == 0) {
        $Settings::Width = 300;
    }
    %h = 28 + $Settings::Rows * 20 + 10;
    %p = Obj::named("SettingsPanel", "HudPanel", $Settings::X, $Settings::Y, $Settings::Width, %h, 2);
    HudPanel::setTitle(%p, "Settings");
    HudPanel::onClose(%p, "Settings::close", "");
    return %p;
}

function Settings::find(%var)
{
    for (%i = 0; %i < $Settings::N; %i++) {
        if (Str::eq($Settings::Var[%i], %var)) {
            return %i;
        }
    }
    return -1;
}

// make a control as a child of the panel
function Settings::control(%name, %class, %x, %y, %w, %h)
{
    %o = newObject(%name, %class, %x, %y, %w, %h);
    HudKit::addChild("SettingsPanel", %name);
    return %o;
}

// a new row: its label, and a place for its control. Returns the row number, or -1
// if the variable already has a row (its label is updated) or there is no room.
function Settings::row(%label, %var, %default)
{
    %p = Settings::panel();
    HudPanel::hide(%p);
    if (String::len($Settings::N) == 0) {
        $Settings::N = 0;
    }
    %i = Settings::find(%var);
    if (%i != -1) {
        Control::SetValue("SettingsL" @ %i, "<f1>" @ HudText::escape(%label));
        return -1;
    }
    if ($Settings::N >= $Settings::Rows) {
        echo("Settings: no room for '" @ %label @ "' (" @ $Settings::Rows @ " rows)");
        return -1;
    }
    %i = $Settings::N;
    $Settings::N++;
    $Settings::Var[%i] = %var;
    if (String::len(Settings::read(%var)) == 0) {
        Settings::write(%var, %default);
    }
    %y = 28 + %i * 20;
    Settings::control("SettingsL" @ %i, FearGuiFormattedText, 14, %y, $Settings::Width - 180, 16);
    Control::SetValue("SettingsL" @ %i, "<f1>" @ HudText::escape(%label));
    return %i;
}

function Settings::toggle(%label, %var, %default)
{
    %d = "\"False\"";
    if (%default == 1 || Str::eq(%default, "true")) {
        %d = "\"True\"";
    }
    Settings::toggleRow(%label, %var, %d);
}

function Settings::toggleRow(%label, %var, %default)
{
    %i = Settings::row(%label, %var, %default);
    if (%i == -1) {
        return;
    }
    %y = 28 + %i * 20;
    %b = Settings::control("SettingsC" @ %i, FearGui::FGUniversalButton, $Settings::Width - 40, %y, 18, 15);
    %b.bitmapRoot = "BTN_Checkbox";
    %b.isCheckbox = "True";
    %b.consoleVariable = %var;
    %b.mirrorConsoleVar = "True";
    %b.active = "True";
}

function Settings::slider(%label, %var, %min, %max, %default)
{
    %i = Settings::row(%label, %var, %default);
    if (%i == -1) {
        return;
    }
    $Settings::Min[%i] = %min;
    $Settings::Max[%i] = %max;
    $Settings::Whole[%i] = 0;
    if (floor(%min) == %min && floor(%max) == %max) {
        $Settings::Whole[%i] = 1;
    }
    %y = 28 + %i * 20;
    %s = Settings::control("SettingsS" @ %i, FearGui::FGSlider, $Settings::Width - 170, %y, 110, 17);
    %s.minVal = "0";
    %s.maxVal = "1";
    %s.numDiscreteValues = "0";
    %s.consoleCommand = "Settings::onSlide(" @ %i @ ");";
    %s.active = "False";                   // still clicks; "True" takes every key, escape too (checked in game)
    FGSlider::setDiscretePositions("SettingsS" @ %i, 0);
    Settings::control("SettingsV" @ %i, FearGuiFormattedText, $Settings::Width - 54, %y, 44, 16);
    Settings::place(%i);
}

// put the slider and its number where the variable says
function Settings::place(%i)
{
    %v = Settings::read($Settings::Var[%i]);
    %min = $Settings::Min[%i];
    %max = $Settings::Max[%i];
    Control::setValue("SettingsS" @ %i, (%v - %min) / (%max - %min));
    Control::SetValue("SettingsV" @ %i, "<f1>" @ %v);
}

// the slider moved: turn its 0 to 1 position into a value in the range
function Settings::onSlide(%i)
{
    %min = $Settings::Min[%i];
    %max = $Settings::Max[%i];
    %v = %min + Control::getValue("SettingsS" @ %i) * (%max - %min);
    if ($Settings::Whole[%i] == 1) {
        %v = floor(%v + 0.5);
    }
    Settings::write($Settings::Var[%i], %v);
    Control::SetValue("SettingsV" @ %i, "<f1>" @ %v);
}

// put every slider where its variable says (a script may have changed one)
function Settings::placeAll()
{
    for (%i = 0; %i < $Settings::N; %i++) {
        if ($Settings::Max[%i] != "" && $Settings::Max[%i] != $Settings::Min[%i]) {
            Settings::place(%i);
        }
    }
}

function Settings::open()
{
    HudPanel::expand(Settings::panel());
    HudPanel::center(Settings::panel());
    HudPanel::show(Settings::panel());
    schedule("Settings::placeAll();", 0.2); // a slider takes a value only once it has been on the screen a moment
    KeyMenu::claim("Settings::close");      // closes other panels; escape closes this one
    cursorOn(MainWindow);
    $Settings::Open = 1;
}

function Settings::close()
{
    HudPanel::hide(Settings::panel());
    cursorOff(MainWindow);
    $Settings::Open = 0;
    KeyMenu::release("Settings::close");
}

function Settings::flip()
{
    if ($Settings::Open == 1) {
        Settings::close();
    }
    else {
        Settings::open();
    }
}

// a key that opens and closes the panel (bound once, from your script)
function Settings::openKey(%key)
{
    KeyMenu::bindKey(%key, "Settings::flip();");
}
