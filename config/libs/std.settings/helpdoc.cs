// helpdoc.cs  -  the function descriptions std.help shows for std.settings.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.settings", "std.settings: a panel of checkboxes and sliders");
Help::add("std.settings", "Settings::toggle", "Settings::toggle(\"Auto kit\", \"$pref::MyMod::AutoKit\", 1)", "Add a checkbox. The arguments are the label, the variable name and the default (1 or 0). The default is only used the first time: a variable that is already set keeps its value.");
Help::add("std.settings", "Settings::slider", "Settings::slider(\"Kit below\", \"$pref::MyMod::Below\", 20, 90, 65)", "Add a slider: label, variable, minimum, maximum and default. If both ends are whole numbers, the slider gives whole numbers.");
Help::add("std.settings", "Settings::on", "Settings::on(\"$pref::MyMod::AutoKit\")", "1 if a toggle is on. A checkbox stores the text True or False, so read toggles with this and not a plain if. Read a slider as the plain variable: if ($Health < $pref::MyMod::Below) { ... }.");
Help::add("std.settings", "Settings::openKey, open, close and flip", "Settings::openKey(\"f9\")", "Makes a key that opens and closes the panel. Or call Settings::open(), Settings::close() or Settings::flip() yourself. Adding the same variable again only changes its label, so reloading your script is safe. To move or size the panel set $Settings::X, $Settings::Y and $Settings::Width before the first call; $Settings::Rows is how many rows it has (default 8). Open turns the mouse on and close turns it off again.");
