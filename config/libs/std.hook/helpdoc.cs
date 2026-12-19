// helpdoc.cs  -  the function descriptions std.help shows for std.hook.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hook", "std.hook: run your function before or after another");
Help::add("std.hook", "Hook::before", "Hook::before(\"Target::function\", \"MyMod::hook\")", "Run your function before the target. Gives 1 when it is hooked, or 0 with a message if your function does not exist or is already hooked somewhere else. Hooking the same pair again attaches it afresh, so running your script again is safe.");
Help::line("function Demo::double(%n)");
Help::line("{");
Help::line("    return %n * 2;");
Help::line("}");
Help::line("");
Help::line("function MyMod::ten(%n)");
Help::line("{");
Help::line("    %n = 10;              // the target now receives 10");
Help::line("}");
Help::line("");
Help::line("Hook::before(\"Demo::double\", \"MyMod::ten\");");
Help::line("echo(Demo::double(3));    // 20");
Help::add("std.hook", "Hook::after", "Hook::after(\"Target::function\", \"MyMod::hook\")", "Run your function after the target. Inside it, %ret is the result and return_chained changes it.");
Help::line("function MyMod::plusOne(%n)");
Help::line("{");
Help::line("    return_chained %ret + 1;");
Help::line("}");
Help::line("");
Help::line("Hook::after(\"Demo::double\", \"MyMod::plusOne\");");
Help::add("std.hook", "Hook::remove", "Hook::remove(\"MyMod::hook\")", "Take one hook off, by the name of its function. Gives 1, or 0 if it was not hooked.");
Help::line("Hook::remove(\"MyMod::ten\");");
Help::add("std.hook", "Hook::removeAll", "Hook::removeAll(\"Target::function\")", "Take off every hook that this library put on one target. Gives how many it removed.");
Help::line("Hook::removeAll(\"Demo::double\");");
Help::add("std.hook", "Hook::clear", "Hook::clear()", "Take off every hook this library made.");
Help::line("Hook::clear();");
Help::add("std.hook", "Hook::has", "Hook::has(\"MyMod::hook\")", "1 if that function is hooked.");
Help::line("if (Hook::has(\"MyMod::ten\")) { echo(\"hooked\"); }");
Help::add("std.hook", "Hook::count", "Hook::count()", "How many hooks there are.");
Help::line("echo(Hook::count());");
Help::add("std.hook", "Hook::list", "Hook::list()", "Print every hook and what it is on.");
Help::line("Hook::list();");
