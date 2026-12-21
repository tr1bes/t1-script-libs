// hudaccordion_demo.cs  -  a panel with three sections; click a header to open or close it.
//   exec("demos/hudaccordion_demo.cs");  HudAccordionDemo::run();

function HudAccordionDemo::run()
{
    import("std.hudaccordion");
    %p = Obj::named("AccDemo", "HudPanel", 300, 60, 280, 260, 2);
    HudPanel::setTitle(%p, "Accordion");
    %a = Obj::named("AccDemoList", "HudAccordion", %p, 14, 34, 250);
    %v = HudAccordion::add(%a, "Video", 50);
    HudAccordion::add(%a, "Sound", 40);
    HudAccordion::add(%a, "Controls", 30);
    Obj::named("AccDemoFov", "HudSlider", %v, 4, 4, 200, "60 120");
    HudAccordion::open(%a, "Video");
    HudPanel::show(%p);
    cursorOn(MainWindow);
}
