// queue_demo.cs  -  a line of items, and handing them out one at a time.
//
//   exec("demos\\queue_demo.cs");
//   QueueDemo::run();
//
// A queue hands items out in the order they came in (first in, first out). "Drain"
// means hand them out one at a time, with a pause between. The first part prints
// straight away. The second part takes about nine seconds.

import("std.queue");

function QueueDemo::show(%item)
{
    echo("drain: " @ %item);
}

function QueueDemo::run()
{
    %q = Queue::create();
    Queue::push(%q, "one");
    Queue::push(%q, "two");
    Queue::push(%q, "three");
    echo(Queue::size(%q));          // 3
    echo(Queue::peek(%q));          // one
    echo(Queue::pop(%q));           // one
    echo(Queue::pop(%q));           // two
    echo(Queue::size(%q));          // 1
    echo(Queue::pop(%q));           // three
    echo(Queue::isEmpty(%q));       // 1
    echo("[" @ Queue::pop(%q) @ "]");   // []   (popping an empty queue gives nothing)

    // one item every 2 seconds
    $QueueDemo::Q = Queue::create();
    Queue::push($QueueDemo::Q, "a");
    Queue::push($QueueDemo::Q, "b");
    Queue::push($QueueDemo::Q, "c");
    Queue::drain($QueueDemo::Q, "QueueDemo::show", 2);
    // drain: a        (straight away)
    // drain: b        (2 seconds later)
    // drain: c        (4 seconds later)
    Schedule::Add("Queue::push($QueueDemo::Q, \"d\");", 6);
    // drain: d        (6 seconds, the line was quiet so it goes out at once)
    Schedule::Add("Queue::destroy($QueueDemo::Q);", 9);
    Queue::destroy(%q);
}
