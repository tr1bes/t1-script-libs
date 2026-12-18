// cmd.cs  -  chat commands: type "!kit now" in chat and a function runs.
//
//   import("std.cmd");
//
//   function MyMod::kit(%args, %channel)
//   {
//       echo("kit command, args: " @ %args);       // "now"
//   }
//
//   Cmd::add("!kit", "MyMod::kit", "use a repair kit");
//
//   Cmd::add("!name", "Function", "help text")    register a command (the word includes its
//                                                  ! or /, so you choose the style)
//   Cmd::remove("!name")                           Cmd::count()    Cmd::list()
//
// The function gets (args, channel): everything after the command word, and the chat
// channel (0 is normal chat). The command is NOT sent to chat, so nobody else sees it.
// Words you have not registered are sent as normal chat. The command word ignores upper
// and lower case. Registering the same word again replaces it, so it is safe to reload.
//
// How it works: the first Cmd::add puts a hook on the game's say() function (std.hook).
// Only one hook can sit on say(): if another script already hooks it, Cmd::add says so.

function Cmd::index(%word)
{
    for (%i = 0; %i < $Cmd::N; %i++) {
        if (Str::eq($Cmd::Word[%i], %word)) {
            return %i;
        }
    }
    return -1;
}

function Cmd::add(%word, %fn, %help)
{
    if (String::len(%word) == 0 || String::len(%fn) == 0) {
        echo("Cmd::add: needs a word and a function");
        return 0;
    }
    if (String::len($Cmd::N) == 0) {
        $Cmd::N = 0;
    }
    if (!Cmd::hook()) {
        return 0;
    }
    %i = Cmd::index(%word);
    if (%i == -1) {
        %i = $Cmd::N;
        $Cmd::N++;
    }
    $Cmd::Word[%i] = %word;
    $Cmd::Fn[%i] = %fn;
    $Cmd::Help[%i] = %help;
    return 1;
}

function Cmd::remove(%word)
{
    %i = Cmd::index(%word);
    if (%i == -1) {
        return 0;
    }
    $Cmd::N--;
    $Cmd::Word[%i] = $Cmd::Word[$Cmd::N];
    $Cmd::Fn[%i] = $Cmd::Fn[$Cmd::N];
    $Cmd::Help[%i] = $Cmd::Help[$Cmd::N];
    return 1;
}

function Cmd::count()
{
    return $Cmd::N + 0;
}

function Cmd::list()
{
    echo("Chat commands: " @ Cmd::count());
    for (%i = 0; %i < $Cmd::N; %i++) {
        echo("  " @ $Cmd::Word[%i] @ "  " @ $Cmd::Help[%i]);
    }
}

// put the hook on say() once
function Cmd::hook()
{
    if ($Cmd::Hooked == 1) {
        return 1;
    }
    if (!isFunction("say")) {
        echo("Cmd::add: the game's say() function was not found");
        return 0;
    }
    if (!Hook::before("say", "Cmd::onSay")) {
        return 0;
    }
    $Cmd::Hooked = 1;
    return 1;
}

// runs before say(); the parameters must match say's
function Cmd::onSay(%channel, %message)
{
    %word = getWord(%message, 0);
    %i = Cmd::index(%word);
    if (%i == -1) {
        return;
    }
    %args = String::getSubStr(%message, String::len(%word) + 1, String::len(%message));
    Fn::call($Cmd::Fn[%i], %args, %channel);
    halt "";                                 // do not send it to chat
}
