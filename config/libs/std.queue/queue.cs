// queue.cs  -  a line of items: first in, first out.
//
//   import("std.queue");
//
//   %q = Queue::create();
//   Queue::push(%q, "one");          // join the back of the line
//   Queue::push(%q, "two");
//   Queue::size(%q);                 // 2
//   Queue::peek(%q);                 // "one"   (look at the front, leave it there)
//   Queue::pop(%q);                  // "one"   (take it from the front)
//   Queue::isEmpty(%q);              // 0
//   Queue::clear(%q);   Queue::destroy(%q);
//
// An empty item looks the same as an empty queue when you pop, so use
// Queue::isEmpty or Queue::size to tell them apart.
//
// One at a time:
//   Queue::drain(%q, "MyMod::show", 2);
// calls MyMod::show(%item) for each item, at most one every 2 seconds, and keeps
// going whenever new items are pushed. The first item goes out straight away if
// the line has been quiet. Queue::stopDrain(%q) stops it.
//
//   function MyMod::show(%item) { echo(%item); }
//
// Do not destroy a queue from inside the function that drain calls.

$Queue::Next = $Queue::Next + 0;

function Queue::create()
{
    $Queue::Next++;
    %q = $Queue::Next;
    $Queue::Alive[%q] = 1;
    $Queue::Head[%q] = 0;
    $Queue::Tail[%q] = 0;
    $Queue::Fn[%q] = "";
    $Queue::Busy[%q] = 0;
    return %q;
}

function Queue::size(%q)
{
    return $Queue::Tail[%q] - $Queue::Head[%q];
}

function Queue::isEmpty(%q)
{
    if ($Queue::Tail[%q] == $Queue::Head[%q]) {
        return 1;
    }
    return 0;
}

function Queue::peek(%q)
{
    if (Queue::isEmpty(%q)) {
        return "";
    }
    return $Queue::Item[%q @ "_" @ $Queue::Head[%q]];
}

function Queue::pop(%q)
{
    if (Queue::isEmpty(%q)) {
        return "";
    }
    %h = $Queue::Head[%q];
    %item = $Queue::Item[%q @ "_" @ %h];
    $Queue::Item[%q @ "_" @ %h] = "";
    $Queue::Head[%q] = %h + 1;
    if ($Queue::Head[%q] == $Queue::Tail[%q]) {
        $Queue::Head[%q] = 0;                // empty: start counting from 0 again
        $Queue::Tail[%q] = 0;
    }
    return %item;
}

function Queue::push(%q, %item)
{
    %t = $Queue::Tail[%q];
    $Queue::Item[%q @ "_" @ %t] = %item;
    $Queue::Tail[%q] = %t + 1;
    if (String::len($Queue::Fn[%q]) > 0) {
        if ($Queue::Busy[%q] != 1) {
            Queue::step(%q);
        }
    }
    return Queue::size(%q);
}

function Queue::clear(%q)
{
    while (!Queue::isEmpty(%q)) {
        Queue::pop(%q);
    }
}

function Queue::destroy(%q)
{
    Queue::clear(%q);
    $Queue::Alive[%q] = 0;
    $Queue::Fn[%q] = "";
}

// ------------------------------------------------------------
// One at a time
// ------------------------------------------------------------

function Queue::drain(%q, %fn, %seconds)
{
    if (%seconds < 0.1) {
        %seconds = 0.1;
    }
    $Queue::Fn[%q] = %fn;
    $Queue::Secs[%q] = %seconds;
    if ($Queue::Busy[%q] != 1) {
        Queue::step(%q);
    }
}

function Queue::stopDrain(%q)
{
    $Queue::Fn[%q] = "";
}

// Hand over one item (if there is one), then stay "busy" for the gap so the next
// item cannot come out any sooner.
function Queue::step(%q)
{
    if ($Queue::Alive[%q] != 1) {
        return;
    }
    if (String::len($Queue::Fn[%q]) == 0) {
        $Queue::Busy[%q] = 0;
        return;
    }
    if (Queue::isEmpty(%q)) {
        $Queue::Busy[%q] = 0;
        return;
    }
    $Queue::Busy[%q] = 1;
    %fn = $Queue::Fn[%q];
    %item = Queue::pop(%q);
    Schedule::Add("Queue::step(" @ %q @ ");", $Queue::Secs[%q]);
    Fn::call(%fn, %item);
}
