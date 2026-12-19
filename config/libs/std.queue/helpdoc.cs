// helpdoc.cs  -  the function descriptions std.help shows for std.queue.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.queue", "std.queue: a line of items");
Help::add("std.queue", "Queue::create", "Queue::create()", "Make an empty queue. Returns its number.");
Help::line("%q = Queue::create();");
Help::add("std.queue", "Queue::push", "Queue::push(%queue, item)", "Join the back of the line. Returns how many are waiting.");
Help::line("Queue::push(%q, \"one\");");
Help::add("std.queue", "Queue::pop", "Queue::pop(%queue)", "Take the item at the front. Gives nothing if the queue is empty.");
Help::line("echo(Queue::pop(%q));    // one");
Help::add("std.queue", "Queue::peek", "Queue::peek(%queue)", "Look at the front item and leave it there.");
Help::line("echo(Queue::peek(%q));");
Help::add("std.queue", "Queue::size", "Queue::size(%queue)", "How many are waiting.");
Help::line("echo(Queue::size(%q));");
Help::add("std.queue", "Queue::isEmpty", "Queue::isEmpty(%queue)", "1 if nothing is waiting.");
Help::line("if (Queue::isEmpty(%q)) { echo(\"nothing\"); }");
Help::add("std.queue", "Queue::drain", "Queue::drain(%queue, \"Function\", seconds)", "Call Function(item) for each item, at most one every so many seconds, and keep going whenever more items are pushed. The first item goes out at once if the line has been quiet. Do not destroy the queue from inside the function.");
Help::line("function MyMod::show(%item)");
Help::line("{");
Help::line("    echo(%item);");
Help::line("}");
Help::line("");
Help::line("Queue::drain(%q, \"MyMod::show\", 2);");
Help::add("std.queue", "Queue::stopDrain", "Queue::stopDrain(%queue)", "Stop handing items out. They stay in the queue.");
Help::line("Queue::stopDrain(%q);");
Help::add("std.queue", "Queue::clear", "Queue::clear(%queue)", "Throw away everything waiting.");
Help::line("Queue::clear(%q);");
Help::add("std.queue", "Queue::destroy", "Queue::destroy(%queue)", "Throw the queue away completely.");
Help::line("Queue::destroy(%q);");
