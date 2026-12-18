// toast.cs  -  short messages that show for a few seconds and go away.
//
//   import("std.toast");
//
//   Toast::show("Ana captured the flag");              // 4 seconds
//   Toast::show("Match starts in a minute", 8);        // 8 seconds
//   Toast::show("Warning!", 5, 3);                     // colour 3 (HudText::color)
//   Toast::clear();                                    // remove everything
//
// Messages stack from the top down, in the order they arrived. When all the lines
// are in use, new messages wait in a queue and appear as lines free up, so nothing
// is lost and nothing overlaps.
//
// The text is plain: it is cut to fit the width (std.textfit) and made safe for
// the HUD, so player names and server text can go straight in.
//
// Where it sits: set these BEFORE the first Toast::show (they are used once, and
// your HUD manager remembers where you drag the panel afterwards):
//   $Toast::X = 170;  $Toast::Y = 40;  $Toast::Width = 300;  $Toast::Lines = 4;
//   $Toast::Center = 1;      1 centres each message (0 = left-aligned)
//
// Needs your HUD manager script (the one with Hud::New), like std.hud.

Class::create("ToastBoard");

// Obj::named("ToastApp", "ToastBoard", x, y, width, lines)
function ToastBoard::init(%this, %x, %y, %w, %n)
{
    %key = Obj::newKey();                   // read first: the objects below use keys too
    if (String::len(%key) == 0) {
        %key = "ToastBoard" @ %this;
    }
    %lh = $HudKit::lineHeight;
    %panel = Obj::named(%key @ "Panel", "HudPanel", %x, %y, %w, %n * %lh, 0);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "n", %n);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "count", 0);
    Obj::set(%this, "next", 0);
    for (%i = 0; %i < %n; %i++) {
        %ly = %i * %lh;
        Obj::set(%this, "label" @ %i, Obj::named(%key @ "L" @ %i, "HudLabel", %panel, 0, %ly, %w, %lh));
    }
    Obj::set(%this, "queue", Queue::create());
    if ($HudKit::PlayOpen == 1) {
        HudPanel::attach(%panel);
    }
}

// show it now if there is a free line, otherwise wait in the queue
function ToastBoard::add(%this, %text, %seconds, %color)
{
    if (Obj::get(%this, "count") < Obj::get(%this, "n")) {
        ToastBoard::place(%this, %text, %seconds, %color);
    }
    else {
        // the queue holds "seconds colour text"; colour is - for none
        if (String::len(%color) == 0) {
            %color = "-";
        }
        Queue::push(Obj::get(%this, "queue"), %seconds @ " " @ %color @ " " @ %text);
    }
}

function ToastBoard::place(%this, %text, %seconds, %color)
{
    %w = Obj::get(%this, "w");
    %line = HudText::escape(Text::fit(%text, %w - 8));
    if (String::len(%color) > 0) {
        %line = HudText::color(%color) @ %line;
    }
    if ($Toast::Center != 0) {
        %line = "<jc>" @ %line;
    }
    %i = Obj::get(%this, "count");
    %tok = Obj::get(%this, "next") + 1;
    Obj::set(%this, "next", %tok);
    Obj::set(%this, "text" @ %i, %line);
    Obj::set(%this, "tok" @ %i, %tok);
    Obj::set(%this, "count", %i + 1);
    Timer::after(%this, "expire", %seconds, %tok);
    ToastBoard::redraw(%this);
}

// a message's time is up: remove it, close the gap, bring in the next waiting one
function ToastBoard::expire(%this, %tok)
{
    %count = Obj::get(%this, "count");
    %at = -1;
    for (%i = 0; %i < %count; %i++) {
        if (Obj::get(%this, "tok" @ %i) == %tok) {
            %at = %i;
        }
    }
    if (%at < 0) {
        return;                              // already cleared
    }
    for (%i = %at; %i < %count - 1; %i++) {
        %j = %i + 1;
        Obj::set(%this, "text" @ %i, Obj::get(%this, "text" @ %j));
        Obj::set(%this, "tok" @ %i, Obj::get(%this, "tok" @ %j));
    }
    %last = %count - 1;
    Obj::set(%this, "text" @ %last, "");
    Obj::set(%this, "tok" @ %last, "");
    Obj::set(%this, "count", %last);

    %q = Obj::get(%this, "queue");
    if (!Queue::isEmpty(%q)) {
        %item = Queue::pop(%q);
        %secs = getWord(%item, 0);
        %color = getWord(%item, 1);
        if (%color == "-") {
            %color = "";
        }
        %skip = String::len(%secs) + String::len(getWord(%item, 1)) + 2;
        ToastBoard::place(%this, String::getSubStr(%item, %skip, 99999), %secs, %color);
    }
    else {
        ToastBoard::redraw(%this);
    }
}

function ToastBoard::redraw(%this)
{
    %n = Obj::get(%this, "n");
    %count = Obj::get(%this, "count");
    for (%i = 0; %i < %n; %i++) {
        if (%i < %count) {
            HudLabel::setText(Obj::get(%this, "label" @ %i), Obj::get(%this, "text" @ %i));
        }
        else {
            HudLabel::setText(Obj::get(%this, "label" @ %i), "");
        }
    }
}

function ToastBoard::clearAll(%this)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        Obj::set(%this, "text" @ %i, "");
        Obj::set(%this, "tok" @ %i, "");
    }
    Obj::set(%this, "count", 0);
    Queue::clear(Obj::get(%this, "queue"));
    ToastBoard::redraw(%this);
}

function ToastBoard::onDestroy(%this)
{
    Timer::cancelAll(%this);
    Queue::destroy(Obj::get(%this, "queue"));
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        Obj::destroy(Obj::get(%this, "label" @ %i));
    }
    Obj::destroy(Obj::get(%this, "panel"));
}

// ------------------------------------------------------------
// The simple way in
// ------------------------------------------------------------

function Toast::board()
{
    if (Obj::isLoaded("ToastApp")) {
        return Obj::find("ToastApp");
    }
    if (String::len($Toast::X) == 0)     { $Toast::X = 170; }
    if (String::len($Toast::Y) == 0)     { $Toast::Y = 40; }
    if (String::len($Toast::Width) == 0) { $Toast::Width = 300; }
    if (String::len($Toast::Lines) == 0) { $Toast::Lines = 4; }
    if (String::len($Toast::Center) == 0) { $Toast::Center = 1; }
    return Obj::named("ToastApp", "ToastBoard", $Toast::X, $Toast::Y, $Toast::Width, $Toast::Lines);
}

function Toast::show(%text, %seconds, %color)
{
    if (String::len(%seconds) == 0) {
        %seconds = 4;
    }
    if (%seconds < 0.1) {
        %seconds = 0.1;
    }
    ToastBoard::add(Toast::board(), %text, %seconds, %color);
}

function Toast::clear()
{
    ToastBoard::clearAll(Toast::board());
}

// how many are showing right now (not counting ones waiting)
function Toast::count()
{
    return Obj::get(Toast::board(), "count");
}
