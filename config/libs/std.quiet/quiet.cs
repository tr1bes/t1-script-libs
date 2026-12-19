// quiet.cs  -  keep a server's sound from playing.
//
//   import("std.quiet");
//
//   Quiet::always("buysell");     // drop every server sound whose name has "buysell" in it
//   Quiet::next("buysell");       // drop only the next one (play your own sound instead)
//   Quiet::off("buysell");        // let it play again
//   Quiet::list();                // what is muted right now
//
// A server tags a message with a sound, like "~wC_BuySell.wav". The game plays that
// sound itself, so you cannot stop it by playing something else. Quiet looks at each
// message before the game does and drops a message that is only a sound.
// Limit: a sound tag stuck to the end of a line of text ("...Link!~wc_buysell.wav" as one
// message) is NOT silenced; cutting the tag off the text does not stop the game playing it.
//
// The word is any part of the sound's name, in any letter case, with no spaces.
// To find the name, mute nothing and run Quiet::watch(1); every sound tag it sees
// is echoed. Quiet::watch(0) turns that off.

function Quiet::always(%word)
{
    Quiet::wire();
    $Quiet::Always = Quiet::add($Quiet::Always, %word);
}

function Quiet::next(%word)
{
    Quiet::wire();
    $Quiet::Next = Quiet::add($Quiet::Next, %word);
}

function Quiet::off(%word)
{
    $Quiet::Always = Quiet::drop($Quiet::Always, %word);
    $Quiet::Next = Quiet::drop($Quiet::Next, %word);
}

function Quiet::watch(%on)
{
    Quiet::wire();
    $Quiet::Watch = %on;
}

function Quiet::list()
{
    echo("quiet: always [" @ $Quiet::Always @ "] next [" @ $Quiet::Next @ "]");
}

// ---- word lists (a word list is words separated by spaces, all lower case)

function Quiet::add(%list, %word)
{
    %word = String::toLower(%word);
    if (Quiet::has(%list, %word)) {
        return %list;
    }
    if (String::len(%list) == 0) {
        return %word;
    }
    return %list @ " " @ %word;
}

function Quiet::drop(%list, %word)
{
    %word = String::toLower(%word);
    %out = "";
    for (%i = 0; getWord(%list, %i) != -1; %i++) {
        %w = getWord(%list, %i);
        if (%w != %word) {
            %out = Quiet::add(%out, %w);
        }
    }
    return %out;
}

function Quiet::has(%list, %word)
{
    for (%i = 0; getWord(%list, %i) != -1; %i++) {
        if (getWord(%list, %i) == %word) {
            return 1;
        }
    }
    return 0;
}

// Does the sound name contain any word in the list? Returns that word, or "".
function Quiet::hit(%list, %tag)
{
    for (%i = 0; getWord(%list, %i) != -1; %i++) {
        %w = getWord(%list, %i);
        if (String::findSubStr(%tag, %w) != -1) {
            return %w;
        }
    }
    return "";
}

// ---- the hook (made by the first call above, safe to make again)

function Quiet::wire()
{
    Hook::before("onClientMessage", "Quiet::filter");
}

// Runs before the game handles each message. The parameters match onClientMessage.
function Quiet::filter(%cl, %msg, %type)
{
    %i = String::findSubStr(%msg, "~");
    if (%i == -1) {
        return;
    }
    %tag = String::toLower(String::getSubStr(%msg, %i + 1, 10000));
    if ($Quiet::Watch == 1) {
        echo("quiet: sound tag [" @ %tag @ "] always [" @ $Quiet::Always @ "] next [" @ $Quiet::Next @ "] text [" @ String::getSubStr(%msg, 0, %i) @ "]");
    }
    %w = Quiet::hit($Quiet::Next, %tag);
    if (String::len(%w) > 0) {
        $Quiet::Next = Quiet::drop($Quiet::Next, %w);        // one shot: used up
    }
    else {
        %w = Quiet::hit($Quiet::Always, %tag);
    }
    if (String::len(%w) == 0) {
        return;
    }
    if (%i < 1) {
        halt 0;                                              // the message is only the sound
    }
    %msg = String::getSubStr(%msg, 0, %i);                   // keep the text, lose the sound
}
