// helpdoc.cs  -  the function descriptions std.help shows for std.hudmove.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudmove", "std.hudmove: move the HUDs and save layouts");
Help::add("std.hudmove", "HudMove::toolbar", "HudMove::toolbar()", "Opens the small Layout window: a switch for edit mode, the grid size (0, 8, 16 or 32), the list of saved layouts (click one to choose it), a box for a name and the buttons Save, Load, Delete and Reset every HUD.");
Help::line("HudMove::toolbar();");
Help::add("std.hudmove", "HudMove::setGrid", "HudMove::setGrid(pixels)", "The size of the snap grid. 0 turns the grid off; the default is 8.");
Help::line("HudMove::setGrid(16);");
