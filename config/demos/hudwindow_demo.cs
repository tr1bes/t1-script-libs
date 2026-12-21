// hudwindow_demo.cs  -  a modal dialog and a drawer. Press M for the dialog and D for the drawer.
//   exec("demos/hudwindow_demo.cs");  HudWindowDemo::run();

function HudWindowDemo::say(%arg)
{
    echo("hudwindow demo: " @ %arg);
}

function HudWindowDemo::modal()
{
    HudModal::show($HudWindowDemo::Modal);
}

function HudWindowDemo::drawer()
{
    HudDrawer::toggle($HudWindowDemo::Drawer);
}

function HudWindowDemo::run()
{
    import("std.hudwindow");
    import("std.menu");
    $HudWindowDemo::Modal = Obj::named("DemoModal", "HudModal", 300, 140, "Delete this?");
    HudModal::setText($HudWindowDemo::Modal, "This cannot be undone. Really delete the thing?");
    HudModal::addButton($HudWindowDemo::Modal, "Delete", "HudWindowDemo::say", "delete");
    HudModal::addButton($HudWindowDemo::Modal, "Cancel", "HudWindowDemo::say", "cancel");
    HudModal::setDismiss($HudWindowDemo::Modal, 1);
    $HudWindowDemo::Drawer = Obj::named("DemoDrawer", "HudDrawer", "right", 200);
    HudPanel::setTitle(HudDrawer::panel($HudWindowDemo::Drawer), "Drawer");
    KeyMenu::bindKey("m", "HudWindowDemo::modal();");
    KeyMenu::bindKey("d", "HudWindowDemo::drawer();");
    echo("hudwindow demo: press M for the dialog, D for the drawer");
}
