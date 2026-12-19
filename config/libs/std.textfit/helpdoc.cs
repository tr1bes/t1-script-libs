// helpdoc.cs  -  the function descriptions std.help shows for std.textfit.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.textfit", "std.textfit: make text fit");
Help::add("std.textfit", "Text::width", "Text::width(\"text\")", "How wide the text is in pixels.");
Help::line("echo(Text::width(\"Ana\"));");
Help::add("std.textfit", "Text::fit", "Text::fit(\"text\", pixels, \"ending\")", "Cut the text so it, plus the ending, is no wider than that. Text that already fits comes back unchanged. The ending is optional and defaults to ....");
Help::line("echo(Text::fit(\"[TR] A very long player name\", 90));    // [TR] A very lo...");
Help::add("std.textfit", "Text::wrap", "Text::wrap(\"text\", pixels)", "Add line breaks (\\n) between words so no line is wider than that. A word is never split, so a single long word gets a line to itself.");
Help::line("$HudText = Text::wrap(%message, 140);");
Help::add("std.textfit", "Text::setFont", "Text::setFont(\"font.pft\")", "Choose which font to measure with. The measurement must match the font your HUD really uses.");
Help::line("Text::setFont(\"sf_orange214_10.pft\");");
Help::add("std.textfit", "Text::font", "Text::font()", "The font the measuring uses: the one you set with Text::setFont, or the one StatHUD uses.");
Help::line("echo(Text::font());");
