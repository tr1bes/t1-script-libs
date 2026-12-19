// helpdoc.cs  -  the function descriptions std.help shows for std.listen.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.listen", "std.listen: server text to method calls");
Help::add("std.listen", "Listen::on", "Listen::on(\"Class\", \"pattern\", \"method\")", "Add a rule. Every instance of the class gets Class::method(%this, capture1, capture2, ...) when a line fits the pattern. Adding the same class and pattern again replaces the rule, so reloading your script is safe. Add one rule per wording if servers phrase the same thing differently; several rules can point at the same method.");
Help::add("std.listen", "Listen::feed", "Listen::feed(\"message\")", "Hand it one line of text by hand. Incoming server text is fed automatically, so this is for testing from the console with no server.");
Help::line("Listen::feed(\"Zed captured the Red flag\");");
