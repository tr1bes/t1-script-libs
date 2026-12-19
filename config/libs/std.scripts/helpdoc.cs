// helpdoc.cs  -  the function descriptions std.help shows for std.scripts.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.scripts", "std.scripts: switch your scripts on or off");
Help::add("std.scripts", "Scripts::openKey, open, close and flip", "Scripts::openKey(\"f10\")", "Scripts::openKey(\"f10\") makes a key that opens and closes the window. Scripts::open(), Scripts::close() and Scripts::flip() do the same from your own code.");
Help::add("std.scripts", "Scripts::isOff and setOff", "Scripts::isOff(\"Name.acs.cs\")", "Scripts::isOff(\"ZoomReset.acs.cs\") is 1 if the script is saved as off. Scripts::setOff(\"ZoomReset.acs.cs\", 1) saves it as off (0 to turn it back on). The list is saved in scripts_off.cs in your config folder.");
Help::add("std.scripts", "Scripts::count and name", "Scripts::count()", "Scripts::count() and Scripts::name(i) give the sorted list of file names, after the window has been opened once. If your folder or pattern differ, set $Scripts::Folder and $Scripts::Pattern before the import.");
