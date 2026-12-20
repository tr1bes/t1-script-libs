// helpdoc.cs  -  the function descriptions std.help shows for std.profiles.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.profiles", "std.profiles: switch between sets of settings");
Help::add("std.profiles", "Profiles::set", "Profiles::set(\"profile\", \"$variable\", value)", "Add a variable and its value to a profile. The profile is made the first time. Setting the same variable again replaces its value.");
Help::line("Profiles::set(\"sniper\", \"$pref::Sens\", 0.3);");
Help::line("Profiles::set(\"sniper\", \"$pref::Zoom\", \"True\");");
Help::add("std.profiles", "Profiles::capture", "Profiles::capture(\"profile\", \"$var1 $var2\")", "Make a profile from what the variables hold right now. Give the names separated by spaces. Handy after you have tuned things by hand.");
Help::line("Profiles::capture(\"mine\", \"$pref::Sens $pref::Zoom\");");
Help::add("std.profiles", "Profiles::apply", "Profiles::apply(\"profile\")", "Set every variable in the profile. Returns how many were set, or 0 (and prints a message) if there is no such profile.");
Help::line("Profiles::apply(\"sniper\");");
Help::add("std.profiles", "Profiles::byMap", "Profiles::byMap(\"MapName\", \"profile\")", "Apply the profile by itself whenever that map loads. A second call for the same map replaces the first.");
Help::line("Profiles::byMap(\"Raindance\", \"sniper\");");
Help::add("std.profiles", "Profiles::noMap", "Profiles::noMap(\"MapName\")", "Remove the rule for a map.");
Help::line("Profiles::noMap(\"Raindance\");");
Help::add("std.profiles", "Profiles::current", "Profiles::current()", "The name of the profile applied last, or nothing if none has been.");
Help::line("echo(Profiles::current());");
Help::add("std.profiles", "Profiles::exists", "Profiles::exists(\"profile\")", "1 if there is a profile with that name, otherwise 0.");
Help::line("if (Profiles::exists(\"sniper\")) { Profiles::apply(\"sniper\"); }");
Help::add("std.profiles", "Profiles::list", "Profiles::list()", "Print every profile with its variables, the map rules and the current profile.");
Help::line("Profiles::list();");
Help::add("std.profiles", "Profiles::remove", "Profiles::remove(\"profile\")", "Forget a profile, and the map rules that use it.");
Help::line("Profiles::remove(\"sniper\");");
