// hudmenubar_demo.cs  -  a menu bar with a submenu. Click File, then Recent.
//   exec("demos/hudmenubar_demo.cs");  HudMenuBarDemo::run();

function HudMenuBarDemo::say(%arg)
{
    echo("menu bar demo: " @ %arg);
}

function HudMenuBarDemo::run()
{
    import("std.hudmenubar");
    %p = Obj::named("MenuDemo", "HudPanel", 300, 60, 280, 120, 2);
    HudPanel::setTitle(%p, "Menu bar");
    %m = Obj::named("MenuDemoBar", "HudMenuBar", %p, 14, 30);
    HudMenuBar::add(%m, "File/Open", "HudMenuBarDemo::say", "open");
    HudMenuBar::add(%m, "File/Recent/Map one", "HudMenuBarDemo::say", "one");
    HudMenuBar::add(%m, "File/Recent/Map two", "HudMenuBarDemo::say", "two");
    HudMenuBar::add(%m, "File/Quit", "HudMenuBarDemo::say", "quit");
    HudMenuBar::add(%m, "Edit/Undo", "HudMenuBarDemo::say", "undo");
    HudPanel::show(%p);
    cursorOn(MainWindow);
}
