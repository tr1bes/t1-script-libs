// palette_demo.cs  -  a command palette. Press P in the game, click the box, type "re", press Enter.
//   exec("demos/palette_demo.cs");  PaletteDemo::run();

function PaletteDemo::say(%arg)
{
    echo("palette ran: " @ %arg);
}

function PaletteDemo::run()
{
    import("std.palette");
    Palette::clear();
    Palette::add("Reload the HUD", "PaletteDemo::say", "reload", "HUD");
    Palette::add("Reset the score board", "PaletteDemo::say", "reset", "HUD");
    Palette::add("Night mode", "PaletteDemo::say", "night", "Mode");
    Palette::add("Day mode", "PaletteDemo::say", "day", "Mode");
    Palette::add("Respawn", "PaletteDemo::say", "respawn", "Game");
    Palette::add("Say good game", "PaletteDemo::say", "gg", "Chat");
    Palette::add("Toggle sound", "PaletteDemo::say", "sound", "Settings");
    Palette::add("Open the scripts list", "PaletteDemo::say", "scripts", "Settings");
    Palette::add("Resize chat", "PaletteDemo::say", "chat", "HUD");
    Palette::bind("p");
    echo("palette demo: press P");
}
