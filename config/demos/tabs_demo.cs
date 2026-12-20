// tabs_demo.cs  -  a panel with three tabs.
//
//   exec("demos\tabs_demo.cs");
//   TabsDemo::run();
//
// A panel opens in the middle of the screen with the tabs Info, Colors and About. Click a tab
// (or call TabsDemo::go("Colors")) to switch. Each tab is its own area, and the labels and
// buttons made with a tab as their panel only show while that tab is showing. The button on
// Colors counts clicks, to show a control on a hidden tab works when it comes back.
// Needs the HUD manager, and the mouse on to click (the panel turns it on).

import("std.hud");

$TabsDemo::Clicks = 0;

function TabsDemo::click(%arg, %label)
{
    $TabsDemo::Clicks++;
    HudButton::setLabel(Obj::named("TabsDemoBtn"), "Clicked " @ $TabsDemo::Clicks @ " times");
}

function TabsDemo::go(%tab)
{
    HudTabs::select(Obj::named("TabsDemoTabs"), %tab);
    echo("tab: " @ HudTabs::current(Obj::named("TabsDemoTabs")));
}

function TabsDemo::run()
{
    %panel = Obj::named("TabsDemoPanel", "HudPanel", 100, 100, 360, 200, 2);
    HudPanel::setTitle(%panel, "Tabs demo");
    %tabs = Obj::named("TabsDemoTabs", "HudTabs", %panel, 14, 28);

    %info = HudTabs::add(%tabs, "Info");
    %colors = HudTabs::add(%tabs, "Colors");
    %about = HudTabs::add(%tabs, "About");

    %a = Obj::named("TabsDemoInfo", "HudLabel", %info, 14, 8, 320, 16);
    HudLabel::setText(%a, "This is the Info tab.");
    %b = Obj::named("TabsDemoInfo2", "HudLabel", %info, 14, 28, 320, 16);
    HudLabel::setText(%b, "Click Colors or About above.");

    %c = Obj::named("TabsDemoBtn", "HudButton", %colors, 14, 8, 200, 18);
    HudButton::setLabel(%c, "Click me");
    HudButton::onClick(%c, "TabsDemo::click", "");
    %d = Obj::named("TabsDemoColors", "HudLabel", %colors, 14, 34, 320, 16);
    HudLabel::setText(%d, HudText::color(2) @ "Green" @ HudText::color(3) @ " and " @ HudText::color(1) @ "yellow");

    %e = Obj::named("TabsDemoAbout", "HudLabel", %about, 14, 8, 320, 16);
    HudLabel::setText(%e, "About: one container per tab.");

    HudPanel::onClose(%panel, "TabsDemo::closed", "");
    HudPanel::expand(%panel);
    HudPanel::center(%panel);
    HudPanel::show(%panel);
    cursorOn(MainWindow);
}

function TabsDemo::closed()
{
    cursorOff(MainWindow);
}
