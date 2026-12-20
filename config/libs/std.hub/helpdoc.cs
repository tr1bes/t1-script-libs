// helpdoc.cs  -  the function descriptions std.help shows for std.hub.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hub", "std.hub: one key for all your panels");
Help::add("std.hub", "Hub::openKey", "Hub::openKey(\"F7\")", "A key that opens and closes the list. Call it once from your script.");
Help::line("Hub::openKey(\"F7\");");
Help::add("std.hub", "Hub::add", "Hub::add(\"label\", \"Function\")", "Add a panel to the list. The function is called with no arguments after the list closes. Adding the same label again only changes its function, so running your script again is safe.");
Help::line("Hub::add(\"My panel\", \"MyMod::openPanel\");");
Help::add("std.hub", "Hub::remove", "Hub::remove(\"label\")", "Take a panel out of the list. This works for the built-in ones too, such as \"Settings\".");
Help::line("Hub::remove(\"Settings\");");
Help::add("std.hub", "Hub::open", "Hub::open()", "Show the list. It is built each time, so a library you imported since the last time shows up.");
Help::line("Hub::open();");
Help::add("std.hub", "Hub::close", "Hub::close()", "Close the list.");
Help::line("Hub::close();");
Help::add("std.hub", "Hub::flip", "Hub::flip()", "Open the list, or close it if it is open.");
Help::line("Hub::flip();");
