// settings.cs  -  a settings panel of the game's own checkboxes and std.hud sliders.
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

// %var is a variable's name, such as "$pref::FOV"; *%var is that variable
function Settings::read(%var)
{
    return *%var;
}

function Settings::write(%var, %value)
{
    *%var = %value;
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
    $Settings::Label[%i] = %label;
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
    %y = 28 + %i * 20;
    // std.hud's slider: drag the knob, click along it, or use the arrow keys (it shows its own number)
    $Settings::Slider[%i] = Obj::named("SettingsS" @ %i, "HudSlider", Settings::panel(), $Settings::Width - 170, %y, 110, %min @ " " @ %max);
    HudSlider::onChange($Settings::Slider[%i], "Settings::slid", %i);
    Settings::place(%i);
}

// put the slider where the variable says
function Settings::place(%i)
{
    HudSlider::set($Settings::Slider[%i], Settings::read($Settings::Var[%i]));
}

// slider %i moved to %v
function Settings::slid(%i, %v)
{
    Settings::write($Settings::Var[%i], %v);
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
    Settings::placeAll();
    KeyMenu::claimPanel("Settings::close", Settings::panel());   // escape closes it; arrows pick and move sliders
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
