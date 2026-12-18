Library::declare("std.queue", "1.0.0");
Library::requires("std.class", "1.0");     // Queue::drain uses Fn::call
Library::provides("Queue");
Library::files("queue.cs");
