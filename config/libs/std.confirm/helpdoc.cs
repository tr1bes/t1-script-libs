// helpdoc.cs  -  the function descriptions std.help shows for std.confirm.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.confirm", "std.confirm: a yes or no question");
Help::add("std.confirm", "Confirm::ask", "Confirm::ask(\"Question?\", \"YesFunction\", \"NoFunction\", arg)", "Show the question with Yes and No. The chosen function is called with the optional argument, after the box has closed, so it may ask another question. The No function and the argument can be left out. Keep the question short, because it is the box title.");
Help::line("Confirm::ask(\"Reset all stats?\", \"MyMod::doReset\", \"MyMod::cancelled\");");
