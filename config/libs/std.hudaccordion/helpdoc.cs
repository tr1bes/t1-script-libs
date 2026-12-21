// helpdoc.cs  -  the function descriptions std.help shows for std.hudaccordion.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudaccordion", "std.hudaccordion: sections you open and close");
Help::add("std.hudaccordion", "Obj::named HudAccordion", "Obj::named(\"Opts\", \"HudAccordion\", %panel, x, y, width)", "Make the accordion. Headers are 20 pixels high, 2 apart, and the width is the same for every section.");
Help::line("%a = Obj::named(\"Opts\", \"HudAccordion\", %panel, 14, 34, 250);");
Help::add("std.hudaccordion", "HudAccordion::add", "HudAccordion::add(%accordion, \"title\", height)", "Add a section; height is the height of its content area. Returns the area, to use as the panel of the controls inside it.");
Help::line("%video = HudAccordion::add(%a, \"Video\", 60);");
Help::line("Obj::named(\"Fov\", \"HudSlider\", %video, 4, 4, 200, \"60 120\");");
Help::add("std.hudaccordion", "HudAccordion::setSingle", "HudAccordion::setSingle(%accordion, 1)", "With 1, opening a section closes the others, so only one shows at a time.");
Help::line("HudAccordion::setSingle(%a, 1);");
Help::add("std.hudaccordion", "HudAccordion::onToggle", "HudAccordion::onToggle(%accordion, \"Function\", arg)", "Function(arg, title, open) runs when a section opens or closes, with open 1 or 0. With setSingle it runs for the one that closed too.");
Help::line("HudAccordion::onToggle(%a, \"MyMod::folded\", \"\");");
