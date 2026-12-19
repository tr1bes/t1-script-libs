// helpdoc.cs  -  the function descriptions std.help shows for std.profile.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.profile", "std.profile: switch between sets of settings");
Help::add("std.profile", "Profile::set", "Profile::set(\"profile\", \"$variable\", value)", "Add a variable and its value to a profile. The profile is made the first time. Setting the same variable again replaces its value.");
Help::line("Profile::set(\"sniper\", \"$pref::Sens\", 0.3);");
Help::line("Profile::set(\"sniper\", \"$pref::Zoom\", \"True\");");
Help::add("std.profile", "Profile::capture", "Profile::capture(\"profile\", \"$var1 $var2\")", "Make a profile from what the variables hold right now. Give the names separated by spaces. Handy after you have tuned things by hand.");
Help::line("Profile::capture(\"mine\", \"$pref::Sens $pref::Zoom\");");
Help::add("std.profile", "Profile::apply", "Profile::apply(\"profile\")", "Set every variable in the profile. Returns how many were set, or 0 (and prints a message) if there is no such profile.");
Help::line("Profile::apply(\"sniper\");");
Help::add("std.profile", "Profile::byMap", "Profile::byMap(\"MapName\", \"profile\")", "Apply the profile by itself whenever that map loads. A second call for the same map replaces the first.");
Help::line("Profile::byMap(\"Raindance\", \"sniper\");");
Help::add("std.profile", "Profile::noMap", "Profile::noMap(\"MapName\")", "Remove the rule for a map.");
Help::line("Profile::noMap(\"Raindance\");");
Help::add("std.profile", "Profile::current", "Profile::current()", "The name of the profile applied last, or nothing if none has been.");
Help::line("echo(Profile::current());");
Help::add("std.profile", "Profile::exists", "Profile::exists(\"profile\")", "1 if there is a profile with that name, otherwise 0.");
Help::line("if (Profile::exists(\"sniper\")) { Profile::apply(\"sniper\"); }");
Help::add("std.profile", "Profile::list", "Profile::list()", "Print every profile with its variables, the map rules and the current profile.");
Help::line("Profile::list();");
Help::add("std.profile", "Profile::remove", "Profile::remove(\"profile\")", "Forget a profile, and the map rules that use it.");
Help::line("Profile::remove(\"sniper\");");
