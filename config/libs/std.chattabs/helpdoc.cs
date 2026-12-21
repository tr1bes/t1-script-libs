// helpdoc.cs  -  the function descriptions std.help shows for std.chattabs.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.chattabs", "std.chattabs: tabs on the chat");
Help::add("std.chattabs", "ChatTabs::addTab", "ChatTabs::addTab(\"name\", \"types\", \"contains\")", "Add a tab. The types are the game's message type numbers it takes, as words (\"2 3\"), or \"\" for any: 0 system, 1 game, 2 chat, 3 team chat, 4 command. The text is something a line must contain (capitals do not matter), or \"\" for none. Adding a name that exists changes nothing. Returns the tab's number.");
Help::line("ChatTabs::addTab(\"Mentions\", \"\", \"alex\");");
Help::line("ChatTabs::addTab(\"Team talk\", \"3\", \"\");");
Help::add("std.chattabs", "ChatTabs::select", "ChatTabs::select(\"name\")", "Show a tab by name or number. All shows the game's own chat box; any other tab hides it and draws the matching lines in the same place, wrapped to fit, newest at the bottom (it keeps following the bottom unless you scrolled up). A tab you are not looking at counts new lines in its name, like Team (3); opening it clears the count.");
Help::line("ChatTabs::select(\"Team\");");
