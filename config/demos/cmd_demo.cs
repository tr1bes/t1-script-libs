// cmd_demo.cs  -  chat commands. Run it in a game.
//
//   exec("demos\\cmd_demo.cs");
//   CmdDemo::run();
//
// Then type in chat:   !hello world     prints "hello: world" in the console, not in chat
//                      !cmds            lists the commands
//                      hello            is sent as normal chat
// Cmd::remove("!hello") takes a command away.

import("std.cmd");

function CmdDemo::hello(%args, %channel)
{
    echo("hello: " @ %args @ "   (channel " @ %channel @ ")");
}

function CmdDemo::cmds(%args, %channel)
{
    Cmd::list();
}

function CmdDemo::run()
{
    Cmd::add("!hello", "CmdDemo::hello", "say hello to the console");
    Cmd::add("!cmds", "CmdDemo::cmds", "list the chat commands");
    echo("Chat commands ready: type !hello world, or !cmds");
}
