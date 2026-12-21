// hudlayout_demo.cs  -  a settings-style panel laid out without counting pixels.
//
//   exec("demos\hudlayout_demo.cs");
//   HudLayoutDemo::run();

import("std.hud");
import("std.hudlayout");

function HudLayoutDemo::run()
{
    %p = Obj::named("LayoutDemo", "HudPanel", 60, 60, 340, 250, 2);
    HudPanel::setTitle(%p, "Layout demo");

    // a column of controls
    %col = Obj::named("LayoutDemoCol", "HudStack", 16, 34, "down");
    HudStack::reset(%col);
    %pos = HudStack::next(%col, 200, 18);
    Obj::named("LayoutDemoVol", "HudSlider", %p, getWord(%pos, 0), getWord(%pos, 1), 150, "0 100");
    %pos = HudStack::next(%col, 120, 18);
    Obj::named("LayoutDemoSound", "HudToggle", %p, getWord(%pos, 0), getWord(%pos, 1), "Sound");
    %pos = HudStack::next(%col, 120, 18);
    Obj::named("LayoutDemoNight", "HudToggle", %p, getWord(%pos, 0), getWord(%pos, 1), "Night mode");
    HudStack::skip(%col, 8);

    // buttons that wrap onto the next row when the panel's width runs out
    %row = Obj::named("LayoutDemoRow", "HudStack", 16, 34 + getWord(HudStack::size(%col), 1) + 14, "flow", 300);
    HudStack::reset(%row);
    for (%i = 1; %i <= 7; %i++) {
        %pos = HudStack::next(%row, 70, 20);
        Obj::named("LayoutDemoB" @ %i, "HudBoxButton", %p, getWord(%pos, 0), getWord(%pos, 1), 70, "Kit " @ %i);
    }
    echo("the buttons use " @ HudStack::size(%row));
}
