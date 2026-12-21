// hudsize_demo.cs  -  resize the chat box and the Tab score screen. In a match, press F7: grips
// appear on those two (the score screen's after you press Tab once). Drag a grip to resize.
//   exec("demos/hudsize_demo.cs");  HudSizeDemo::run();

function HudSizeDemo::run()
{
    import("std.hudsize");
    HudSize::add("chatDisplayHud", 150, 40);
    HudSize::add("ScoreGui", 400, 250);
    HudSize::openKey("f7");
    echo("hudsize demo: press F7 in a match, then drag a grip");
}
