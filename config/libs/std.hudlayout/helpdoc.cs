// helpdoc.cs  -  the function descriptions std.help shows for std.hudlayout.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudlayout", "std.hudlayout: place controls without counting pixels");
Help::add("std.hudlayout", "Obj::named HudStack", "Obj::named(\"MyStack\", \"HudStack\", x, y, \"down\")", "Where the first control goes, and the way it goes: \"down\" (one under the other, the default), \"across\" (side by side) or \"flow\" (side by side, and on to the next row when the width runs out; give the width as a fifth number: Obj::named(\"MyFlow\", \"HudStack\", 10, 30, \"flow\", 300)).");
Help::line("%row = Obj::named(\"MyRow\", \"HudStack\", 10, 30, \"flow\", 300);");
Help::add("std.hudlayout", "HudStack::next", "HudStack::next(%stack, width, height)", "Gives the \"x y\" for the next control, which needs that much room, and moves on past it. In a flow, a control that does not fit in what is left of the row goes at the start of the next row.");
Help::line("%pos = HudStack::next(%row, 70, 20);");
Help::line("Obj::named(\"MyKit1\", \"HudBoxButton\", %panel, getWord(%pos, 0), getWord(%pos, 1), 70, \"Kit 1\");");
Help::add("std.hudlayout", "HudStack::setGap", "HudStack::setGap(%stack, pixels)", "The space between controls. It is 6 to begin with.");
Help::line("HudStack::setGap(%col, 10);");
Help::add("std.hudlayout", "HudStack::skip", "HudStack::skip(%stack, pixels)", "Extra space before the next control, in the way the stack goes: down for a column, across for a row.");
Help::line("HudStack::skip(%col, 8);");
Help::add("std.hudlayout", "HudStack::wrap", "HudStack::wrap(%stack)", "Start the next row (across and flow) or the next column (down) now.");
Help::line("HudStack::wrap(%col);");
Help::add("std.hudlayout", "HudStack::size", "HudStack::size(%stack)", "The \"width height\" of everything placed so far, to size a panel around its controls.");
Help::line("%size = HudStack::size(%col);");
Help::line("echo(getWord(%size, 0) @ \" by \" @ getWord(%size, 1));");
Help::add("std.hudlayout", "HudStack::reset", "HudStack::reset(%stack)", "Go back to the start. A script that runs again gets the same stack back from Obj::named, still where it stopped, so call this first and the controls come out in the same places.");
Help::line("HudStack::reset(%col);");
