// helpdoc.cs  -  the function descriptions std.help shows for std.hudwindow.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudwindow", "std.hudwindow: dialogs and drawers");
Help::add("std.hudwindow", "Obj::named HudModal", "Obj::named(\"Sure\", \"HudModal\", width, height, \"title\")", "Make a dialog. It starts hidden.");
Help::line("%m = Obj::named(\"Sure\", \"HudModal\", 300, 140, \"Delete this?\");");
Help::line("HudModal::setText(%m, \"This cannot be undone.\");");
Help::line("HudModal::addButton(%m, \"Delete\", \"MyMod::delete\", 3);");
Help::line("HudModal::addButton(%m, \"Cancel\");");
Help::line("HudModal::show(%m);");
Help::add("std.hudwindow", "HudModal::addButton", "HudModal::addButton(%modal, \"label\", \"Function\", arg)", "A button at the bottom right. The first one added is the right-most and is filled. Function(arg) runs after the dialog has closed, so it may open another one. With no function the button just closes the dialog.");
Help::line("HudModal::addButton(%m, \"Cancel\");");
Help::add("std.hudwindow", "HudModal::panel", "HudModal::panel(%modal)", "The panel inside the dialog, so you can add your own controls to it (the content starts about 30 pixels down).");
Help::line("%p = HudModal::panel(%m);");
Help::add("std.hudwindow", "Obj::named HudDrawer", "Obj::named(\"Side\", \"HudDrawer\", \"edge\", size)", "A panel on an edge of the screen: \"left\", \"right\", \"top\" or \"bottom\". The size is its width for left and right, or its height for top and bottom; it fills the rest of that edge. It starts shut.");
Help::line("%d = Obj::named(\"Side\", \"HudDrawer\", \"right\", 220);");
Help::line("HudPanel::setTitle(HudDrawer::panel(%d), \"Players\");");
Help::add("std.hudwindow", "HudDrawer::panel", "HudDrawer::panel(%drawer)", "The panel to put your controls in.");
Help::line("%p = HudDrawer::panel(%d);");
