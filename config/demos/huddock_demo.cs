// huddock_demo.cs  -  four panels in a dock. Drag Tools near an edge and leave it: it docks there.
//   exec("demos/huddock_demo.cs");  HudDockDemo::run();

function HudDockDemo::run()
{
    import("std.huddock");
    %a = Obj::named("DockDemoPlayers", "HudPanel", 50, 50, 200, 200, 2);
    HudPanel::setTitle(%a, "Players");
    %b = Obj::named("DockDemoLog", "HudPanel", 50, 50, 200, 120, 2);
    HudPanel::setTitle(%b, "Log");
    %c = Obj::named("DockDemoMap", "HudPanel", 50, 50, 200, 200, 2);
    HudPanel::setTitle(%c, "Map");
    %t = Obj::named("DockDemoTools", "HudPanel", 400, 200, 170, 90, 2);
    HudPanel::setTitle(%t, "Tools");
    HudPanel::show(%a);
    HudPanel::show(%b);
    HudPanel::show(%c);
    HudPanel::show(%t);
    %d = Obj::named("DockDemo", "HudDock", 20, 20, 600, 440);
    HudDock::add(%d, %a, "left", 160);
    HudDock::add(%d, %b, "bottom", 100);
    HudDock::add(%d, %c, "center", 0);
    HudDock::allowSnap(%d, %t);
    cursorOn(MainWindow);
}
