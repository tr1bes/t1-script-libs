// helpdoc.cs  -  the function descriptions std.help shows for std.huddock.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.huddock", "std.huddock: panels that share the edges of the screen");
Help::add("std.huddock", "Obj::named HudDock", "Obj::named(\"Main\", \"HudDock\", x, y, width, height)", "The area the panels share. With 0, 0, 0, 0 it is the whole screen.");
Help::line("%d = Obj::named(\"Main\", \"HudDock\", 0, 0, 0, 0);");
Help::add("std.huddock", "HudDock::add", "HudDock::add(%dock, %panel, \"edge\", size)", "Dock a panel. The edge is \"left\", \"right\", \"top\", \"bottom\" or \"center\". The size is the width for left and right and the height for top and bottom; the center ignores it. Top and bottom panels run the full width of the area; left and right panels fill what is between them; the center gets the rest. Several panels on one edge sit side by side in the order they were added. A panel cannot be smaller than 150 by 60.");
Help::line("HudDock::add(%d, %players, \"left\", 200);");
Help::line("HudDock::add(%d, %log, \"bottom\", 120);");
Help::line("HudDock::add(%d, %map, \"center\", 0);");
Help::add("std.huddock", "HudDock::layout", "HudDock::layout(%dock)", "Place every docked panel again. The dock does this itself whenever something changes; call it after the screen size changes.");
Help::line("HudDock::layout(%d);");
