// stack_demo.cs  -  a pile: last in, first out.
//
//   exec("stack_demo.cs");
//   StackDemo::run();

import("std.stack");

function StackDemo::run()
{
    %s = Stack::create();
    Stack::push(%s, "main menu");
    Stack::push(%s, "options");
    Stack::push(%s, "colours");
    echo(Stack::size(%s));         // 3
    echo(Stack::peek(%s));         // colours
    echo(Stack::pop(%s));          // colours
    echo(Stack::pop(%s));          // options
    echo(Stack::size(%s));         // 1
    echo(Stack::pop(%s));          // main menu
    echo(Stack::isEmpty(%s));      // 1
    echo("[" @ Stack::pop(%s) @ "]");   // []   (popping an empty stack gives nothing)
    Stack::destroy(%s);
}
