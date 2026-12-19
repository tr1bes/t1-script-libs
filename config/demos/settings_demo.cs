// settings_demo.cs  -  a settings panel with two checkboxes and a slider. Run it in a game.
//
//   exec("demos\\settings_demo.cs");
//   SettingsDemo::run();
//
// Press F9 (or run Settings::flip();) to open and close the panel. Click the boxes and
// move the slider, then run SettingsDemo::show(); to see the variables. They are named
// $pref::..., so the game keeps them in ClientPrefs.cs and they are back next time.

import("std.settings");

function SettingsDemo::run()
{
    Settings::toggle("Auto kit", "$pref::SettingsDemo::AutoKit", 1);
    Settings::toggle("Sound", "$pref::SettingsDemo::Sound", 0);
    Settings::slider("Kit below", "$pref::SettingsDemo::Below", 20, 90, 65);
    Settings::openKey("f9");
    echo("Settings ready: press F9, or run Settings::flip();");
}

function SettingsDemo::show()
{
    echo("AutoKit = " @ Settings::on("$pref::SettingsDemo::AutoKit") @ "   Sound = " @ Settings::on("$pref::SettingsDemo::Sound") @ "   Below = " @ $pref::SettingsDemo::Below);
}
