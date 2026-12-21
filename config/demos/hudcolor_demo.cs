// hudcolor_demo.cs  -  a color picker. Drag a knob or click a cell; the swatch shows the color.
//   exec("demos/hudcolor_demo.cs");  HudColorDemo::run();

function HudColorDemo::picked(%arg, %rgb, %hex)
{
    echo("color " @ %hex @ "  (" @ %rgb @ ")");
}

function HudColorDemo::run()
{
    import("std.hud");
    %p = Obj::named("ColorDemo", "HudPanel", 60, 60, 230, 200, 2);
    HudPanel::setTitle(%p, "Color demo");
    %c = Obj::named("ColorDemoPick", "HudColor", %p, 16, 34);
    HudColor::onChange(%c, "HudColorDemo::picked", "");
    HudColor::set(%c, "#f08020");
    HudPanel::show(%p);
    cursorOn(MainWindow);
}
