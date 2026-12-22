// hudmove_demo.cs  -  move the game's HUDs. In a match, press F6 (or use the Layout window): a small orange
// square appears on every HUD; drag one to move its HUD. Type a name in the Layout window and press Save to
// keep the layout, Load to bring it back.
//   exec("demos/hudmove_demo.cs");  HudMoveDemo::run();

function HudMoveDemo::run()
{
    import("std.hudmove");
    HudMove::addAll();
    HudMove::openKey("f6");
    HudMove::toolbar();
    echo("hudmove demo: drag the orange squares; press F6 to switch edit mode off");
}
