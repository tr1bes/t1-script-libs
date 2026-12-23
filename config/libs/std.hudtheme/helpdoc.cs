// helpdoc.cs  -  the function descriptions std.help shows for std.hudtheme.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudtheme", "std.hudtheme: change the colors of every HUD");
Help::add("std.hudtheme", "HudTheme::name", "HudTheme::name()", "The theme that is set: the one you last put on with use (or saved with save), kept in hudtheme_saved.cs so it comes back next time. Changing one color keeps the name. When no theme was set this way (the colors came from a script of your own), it gives the preset whose colors are closest to the ones on the screen.");
Help::line("echo(HudTheme::name());");
Help::add("std.hudtheme", "HudTheme::parts", "HudTheme::parts()", "Every own color that is set, as one string of three words each: the key, the place and the hex color.");
Help::line("echo(HudTheme::parts());   // OkBtn on c03020 MyHud frame 148c40");
