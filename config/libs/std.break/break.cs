// break.cs  -  "you have been playing for two hours, take a break?" on a dimmed screen.
//
//   import("std.break");
//
//   Break::every(120);      // ask after 120 minutes of play, and again every 120 minutes
//   Break::ask();           // ask right now
//   Break::stop();          // stop asking
//
// The screen is dimmed and a framed box shows the question in the middle, with two buttons:
//   Yes   puts you in observer mode (the game's Options > Change Teams > Observer)
//   No    closes the box and you play on; it asks again after the same time
// The mouse is turned on while the box is open. Time counts from when this script loaded.
//
//   Break::observe()        what Yes does, in case you want it on your own button
//
// Your own wording: set $Break::Text (the question) and $Break::Title before the first ask.
// The default is "You have been playing for over 2 hours." with "Take a break?" under it.
// If the server does not let you change team (tournament mode in a running match), Yes does
// nothing but close the box. Needs the HUD manager, like std.hud.

Class::create("BreakApp");

function Break::app()
{
    return Obj::named("BreakApp", "BreakApp");
}

// the first line: how long you have played
function Break::line()
{
    if (String::len($Break::Text) > 0) {
        return $Break::Text;
    }
    %m = $Break::Minutes + 0;
    if (%m >= 120 && %m % 60 == 0) {
        return "You have been playing for over " @ floor(%m / 60) @ " hours.";
    }
    if (%m == 60) {
        return "You have been playing for over an hour.";
    }
    return "You have been playing for over " @ %m @ " minutes.";
}

// ------------------------------------------------------------
// The box
// ------------------------------------------------------------

// built once: a screen-sized dark panel, and on top a framed panel with the text and two buttons
function Break::panel()
{
    %dim = Obj::named("BreakDim", "HudPanel", 0, 0, 800, 600, 1);
    %p = Obj::named("BreakPanel", "HudPanel", 100, 100, 420, 150, 2);
    if ($Break::Built != 1) {
        $Break::Built = 1;
        HudPanel::setTitle(%p, "Break?");
        Obj::named("BreakLine1", "HudLabel", %p, 20, 40, 380, 16);
        Obj::named("BreakLine2", "HudLabel", %p, 20, 62, 380, 16);
        %yes = Obj::named("BreakYes", "HudBoxButton", %p, 110, 104, 90, "Yes");
        HudBoxButton::onClick(%yes, "Break::yes", "");
        %no = Obj::named("BreakNo", "HudBoxButton", %p, 220, 104, 90, "No");
        HudBoxButton::onClick(%no, "Break::no", "");
        HudPanel::onClose(%p, "Break::no", "");
    }
    return %p;
}

// a line of text in the middle of the box
function Break::say(%name, %text)
{
    %tw = Text::width(%text);
    %c = Control::getId(%name);
    %c.position = floor((420 - %tw) / 2) @ " " @ getWord(%c.position, 1);
    HudLabel::setText(Obj::named(%name), HudText::color(2) @ HudText::escape(%text));
}

function Break::ask()
{
    %p = Break::panel();
    %title = $Break::Title;
    if (String::len(%title) > 0) {
        HudPanel::setTitle(%p, %title);
    }
    Break::say("BreakLine1", Break::line());
    Break::say("BreakLine2", "Take a break?");
    %dim = Obj::named("BreakDim");
    HudPanel::fill(%dim);
    HudPanel::expand(%dim);
    HudPanel::show(%dim);
    HudPanel::attach(%dim);                 // under the box: attached first
    HudPanel::expand(%p);
    HudPanel::center(%p);
    HudPanel::show(%p);
    HudPanel::attach(%p);
    cursorOn(MainWindow);
    $Break::Open = 1;
}

function Break::close()
{
    HudPanel::hide(Obj::named("BreakPanel"));
    HudPanel::hide(Obj::named("BreakDim"));
    if ($Break::Open == 1) {
        cursorOff(MainWindow);
    }
    $Break::Open = 0;
}

function Break::no(%arg, %label)
{
    Break::close();
}

function Break::yes(%arg, %label)
{
    Break::close();
    Break::observe();
}

// ------------------------------------------------------------
// Observer: the same three steps the game's own menu takes
// ------------------------------------------------------------

function Break::observe()
{
    remoteEval(2048, "SelectClient", getManagerId());     // Options, for yourself
    remoteEval(2048, "menuSelect", "changeteams");
    remoteEval(2048, "menuSelect", "-2");                  // Observer
    schedule("Break::cleanMenu();", 1);
}

// the server's menu pops up on your screen while the steps run; take it down
function Break::cleanMenu()
{
    if (isObject("CurServerMenu")) {
        deleteObject("CurServerMenu");
    }
}

// ------------------------------------------------------------
// The timer
// ------------------------------------------------------------

function BreakApp::onTime(%this, %arg)
{
    Break::ask();
}

function Break::every(%minutes)
{
    Break::stop();
    $Break::Minutes = %minutes;
    $Break::Timer = Timer::every(Break::app(), "onTime", %minutes * 60, 0);
}

function Break::stop()
{
    if (String::len($Break::Timer) > 0) {
        Timer::cancel($Break::Timer);
        $Break::Timer = "";
    }
}
