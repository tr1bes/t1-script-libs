// helpdoc.cs  -  the function descriptions std.help shows for std.pile.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.pile", "std.pile: a pile of items");
Help::add("std.pile", "Pile::create", "Pile::create()", "Make an empty pile. Returns its number.");
Help::line("%s = Pile::create();");
Help::add("std.pile", "Pile::push", "Pile::push(%pile, item)", "Put an item on top. Returns how many are in the pile.");
Help::line("Pile::push(%s, \"main menu\");");
Help::add("std.pile", "Pile::pop", "Pile::pop(%pile)", "Take the top item off. Gives nothing if the pile is empty.");
Help::line("echo(Pile::pop(%s));");
Help::add("std.pile", "Pile::peek", "Pile::peek(%pile)", "Look at the top item and leave it there.");
Help::line("echo(Pile::peek(%s));");
Help::add("std.pile", "Pile::size", "Pile::size(%pile)", "How many items.");
Help::line("echo(Pile::size(%s));");
Help::add("std.pile", "Pile::isEmpty", "Pile::isEmpty(%pile)", "1 if there is nothing in it.");
Help::line("if (Pile::isEmpty(%s)) { echo(\"empty\"); }");
Help::add("std.pile", "Pile::clear", "Pile::clear(%pile)", "Remove every item.");
Help::line("Pile::clear(%s);");
Help::add("std.pile", "Pile::destroy", "Pile::destroy(%pile)", "Throw the pile away.");
Help::line("Pile::destroy(%s);");
