// helpdoc.cs  -  the function descriptions std.help shows for std.mock.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.mock", "std.mock: stand in for a function while you test");
Help::add("std.mock", "Mock::returns", "Mock::returns(\"Target::function\", value, \"cl\")", "Make the function answer with a value without running. The last part lists its parameter names.");
Help::line("Mock::returns(\"Client::getTeam\", 1, \"cl\");");
Help::add("std.mock", "Mock::with", "Mock::with(\"Target::function\", \"MyTest::fake\", \"name stat\")", "Make the function answer from one of your own functions, which gets the same arguments.");
Help::line("function MyTest::fake(%name, %stat)");
Help::line("{");
Help::line("    return 99;");
Help::line("}");
Help::line("");
Help::line("Mock::with(\"PlayerStats::get\", \"MyTest::fake\", \"name stat\");");
Help::add("std.mock", "Mock::calls", "Mock::calls(\"Target::function\")", "How many times the stand-in was called.");
Help::line("echo(Mock::calls(\"Client::getTeam\"));");
Help::add("std.mock", "Mock::restore", "Mock::restore(\"Target::function\")", "Put one function back.");
Help::line("Mock::restore(\"Client::getTeam\");");
Help::add("std.mock", "Mock::restoreAll", "Mock::restoreAll()", "Put everything back. Call it at the end of a test.");
Help::line("Test::teardown(\"mysuite\", \"Mock::restoreAll\");");
Help::add("std.mock", "Mock::list", "Mock::list()", "Print what is mocked.");
Help::line("Mock::list();");
