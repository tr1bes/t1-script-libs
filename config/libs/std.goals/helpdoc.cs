// helpdoc.cs  -  the function descriptions std.help shows for std.goals.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.goals", "std.goals: be told when a stat reaches a number");
Help::add("std.goals", "Goal::add", "Goal::add(\"name\", \"stat\", target, \"Function\")", "Fire the function when anyone reaches the target. The goal name is one word. Adding a goal with the same name replaces it, so it is safe to run your script again.");
Help::line("function MyMod::onGoal(%goal, %name, %value)");
Help::line("{");
Help::line("    echo(%name @ \" reached \" @ %value);");
Help::line("}");
Help::line("");
Help::line("Goal::add(\"fragger\", \"kills\", 10, \"MyMod::onGoal\");");
Help::add("std.goals", "Goal::me", "Goal::me(\"name\", \"stat\", target, \"Function\")", "The same, but only for your own name.");
Help::line("Goal::me(\"capper\", \"caps\", 2, \"MyMod::onGoal\");");
Help::add("std.goals", "Goal::remove", "Goal::remove(\"name\")", "Remove a goal. Gives 1, or 0 if there was none.");
Help::line("Goal::remove(\"fragger\");");
Help::add("std.goals", "Goal::clear", "Goal::clear()", "Remove every goal.");
Help::line("Goal::clear();");
Help::add("std.goals", "Goal::count", "Goal::count()", "How many goals there are.");
Help::line("echo(Goal::count());");
Help::add("std.goals", "Goal::list", "Goal::list()", "Print every goal.");
Help::line("Goal::list();");
