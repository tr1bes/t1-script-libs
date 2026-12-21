// helpdoc.cs  -  the function descriptions std.help shows for std.hudchart.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudchart", "std.hudchart: a line chart with axes and a legend");
Help::add("std.hudchart", "Obj::named HudChart", "Obj::named(\"Fps\", \"HudChart\", %panel, x, y, width, height)", "Make the chart. The left axis takes 34 pixels, and under the plot there is a row for the captions and one for the legend, so the plot is 36 pixels shorter than the height.");
Help::line("%c = Obj::named(\"Fps\", \"HudChart\", %panel, 20, 40, 260, 140);");
Help::add("std.hudchart", "HudChart::addSeries", "HudChart::addSeries(%chart, \"name\", \"color\")", "Add a line. The color is hex like #e08030 or \"r g b\"; leave it out to take the next one in the set (the theme's frame color first). Returns the line's number, from 0. Add every line before the first number.");
Help::line("HudChart::addSeries(%c, \"Ping\", \"#e08030\");");
Help::line("HudChart::addSeries(%c, \"Fps\");");
Help::add("std.hudchart", "HudChart::setRange", "HudChart::setRange(%chart, \"min max\")", "Fix the bottom and top. \"\" goes back to fitting the data. A number outside the range is drawn at the edge.");
Help::line("HudChart::setRange(%c, \"0 100\");");
Help::add("std.hudchart", "HudChart::setXAxis", "HudChart::setXAxis(%chart, \"left\", \"right\")", "The two captions under the plot.");
Help::line("HudChart::setXAxis(%c, \"30 s ago\", \"now\");");
Help::add("std.hudchart", "HudChart::clear", "HudChart::clear(%chart)", "Forget every number. The lines and the legend stay.");
Help::line("HudChart::clear(%c);");
Help::add("std.hudchart", "HudChart::setStep", "HudChart::setStep(%chart, pixels)", "The distance between numbers (4 by default; at least 2). Call it before the first line is added: it decides how many numbers fit.");
Help::line("HudChart::setStep(%c, 3);");
