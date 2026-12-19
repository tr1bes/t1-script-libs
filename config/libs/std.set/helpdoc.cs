// helpdoc.cs  -  the function descriptions std.help shows for std.set.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.set", "std.set: things with no duplicates");
Help::add("std.set", "Set::create", "Set::create()", "Make an empty set. Returns its number.");
Help::line("%seen = Set::create();");
Help::add("std.set", "Set::add", "Set::add(%set, value)", "Add a value. Gives 1 if it was new and 0 if it was already there, which makes it easy to spot first times.");
Help::line("if (Set::add(%seen, \"Ana\")) {");
Help::line("    echo(\"first time seeing Ana\");");
Help::line("}");
Help::add("std.set", "Set::has", "Set::has(%set, value)", "1 if the value is in the set.");
Help::line("if (Set::has(%seen, \"ana\")) { echo(\"yes\"); }");
Help::add("std.set", "Set::remove", "Set::remove(%set, value)", "Take a value out. Gives 1, or 0 if it was not there.");
Help::line("Set::remove(%seen, \"Ana\");");
Help::add("std.set", "Set::size", "Set::size(%set)", "How many values.");
Help::line("echo(Set::size(%seen));");
Help::add("std.set", "Set::nameAt", "Set::nameAt(%set, position)", "The value at a position, counted from 0, in the order added.");
Help::line("echo(Set::nameAt(%seen, 0));");
Help::add("std.set", "Set::each", "Set::each(%set, \"Function\", extra)", "Call Function(value, position, extra) for every value. Do not add or remove values inside it.");
Help::line("Set::each(%seen, \"Demo::show\");");
Help::add("std.set", "Set::union", "Set::union(%a, %b)", "A new set of everything in either one.");
Help::line("%all = Set::union(%a, %b);");
Help::add("std.set", "Set::intersect", "Set::intersect(%a, %b)", "A new set of what is in both.");
Help::line("%both = Set::intersect(%a, %b);");
Help::add("std.set", "Set::minus", "Set::minus(%a, %b)", "A new set of what is in the first but not the second.");
Help::line("%only = Set::minus(%a, %b);");
Help::add("std.set", "Set::copy", "Set::copy(%set)", "A new set with the same values.");
Help::line("%c = Set::copy(%a);");
Help::add("std.set", "Set::clear", "Set::clear(%set)", "Remove every value.");
Help::line("Set::clear(%seen);");
Help::add("std.set", "Set::destroy", "Set::destroy(%set)", "Throw the set away completely.");
Help::line("Set::destroy(%seen);");
