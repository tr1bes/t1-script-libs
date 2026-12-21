// hudnative_demo.cs  -  the game's own text box, drop-down, list and bar in a panel.
//   exec("demos/hudnative_demo.cs");  HudNativeDemo::run();

function HudNativeDemo::say(%arg, %a, %b)
{
    echo(%arg @ ": " @ %a @ " " @ %b);
}

function HudNativeDemo::run()
{
    import("std.hud");
    %p = Obj::named("NativeDemo", "HudPanel", 300, 60, 280, 230, 2);
    HudPanel::setTitle(%p, "Native controls");
    %s = Obj::named("NativeDemoMode", "HudSelect", %p, 16, 34, 200, "Mode");
    HudSelect::add(%s, "Day");
    HudSelect::add(%s, "Night");
    HudSelect::add(%s, "Auto");
    HudSelect::onChange(%s, "HudNativeDemo::say", "mode");
    %b = Obj::named("NativeDemoBar", "HudBar", %p, 16, 62, 200, 12);
    HudBar::warn(%b, 0.3, "#e03020");
    HudBar::set(%b, 60);
    %t = Obj::named("NativeDemoText", "HudInput", %p, 16, 84, 150);
    HudInput::set(%t, "type here");
    HudInput::onEnter(%t, "HudNativeDemo::say", "enter");
    %l = Obj::named("NativeDemoList", "HudList", %p, 16, 112, 200, 70);
    for (%i = 1; %i <= 10; %i++) {
        HudList::add(%l, "Player " @ %i);
    }
    HudList::onPick(%l, "HudNativeDemo::say", "pick");
    HudPanel::show(%p);
    cursorOn(MainWindow);
}
