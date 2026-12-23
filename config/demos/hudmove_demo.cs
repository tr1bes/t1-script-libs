// hudmove_demo.cs  -  move the game's HUDs. In a match, press F6: a small orange
// square appears on every HUD; drag one to move its HUD. For the grid and saved layouts use the Layout screen
// of std.hudstudio (HudStudio::open(); then the Layout tab).
//   exec("demos/hudmove_demo.cs");  HudMoveDemo::run();

function HudMoveDemo::run()
{
    import("std.hudmove");
    HudMove::addAll();
    HudMove::openKey("f6");
    echo("hudmove demo: drag the orange squares; press F6 to switch edit mode off");
}
