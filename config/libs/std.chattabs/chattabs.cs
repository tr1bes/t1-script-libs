// chattabs.cs  -  tabs on the game's own chat box: All, Chat, Team, Server and any you add, with unread counts.
//
//   import("std.chattabs");
//   ChatTabs::show();                                 // tabs appear on top of the chat box; it hears the chat by itself
//   ChatTabs::addTab("Mentions", "", "alex");         // a tab of its own: name, message types ("" for any), text it must contain
//   ChatTabs::addTab("Team talk", "3");               // only team chat
//   ChatTabs::select("Team");  ChatTabs::hide();      // pick a tab / take the tabs away and give the chat box back
//   ChatTabs::clear();                                // forget every line
//   ChatTabs::feed(2, "Ana: hello");                  // hand it a line by hand (type, text), for tests
//   ChatTabs::count("Team");  ChatTabs::unread("Team");
//
// The strip of tabs sits just above the chat box and follows it when it is moved or resized (std.hudsize).
// The first tab, All, is the game's own chat box, untouched. Any other tab hides it and draws its lines in
// the same rectangle: a line wraps to fit, the newest is at the bottom and the list follows it unless you
// have scrolled up, and there is a scroll bar. A tab you are not looking at counts new lines in its name, like
// "Team (3)", and the count clears when you open it.
//
// The tabs it starts with: All, Chat (players talking and team chat), Team (team chat only) and Server (system,
// game and command messages). The type numbers are the game's own: 0 system, 1 game, 2 chat, 3 team chat,
// 4 command; any other number shows only in All. It keeps the last 300 lines.
// Needs your HUD manager script (the one with Hud::New), like std.hud.

$ChatTabs::Cap = 300;
$ChatTabs::N = 0;
$ChatTabs::Gen = 0;

function ChatTabs::show()
{
    ChatTabs::make();
    HudPanel::show($ChatTabs::Strip);
    if ($ChatTabs::Back != 0) { HudPanel::toBack($ChatTabs::Strip); }
    $ChatTabs::On = 1;
    cursorOn(MainWindow);
    ChatTabs::select($ChatTabs::Cur);
}

// take the tabs away and give the game's chat box back
function ChatTabs::hide()
{
    $ChatTabs::On = 0;
    if (String::len($ChatTabs::Strip) > 0) {
        HudPanel::hide($ChatTabs::Strip);
    }
    Control::SetVisible("chatDisplayHud", true);
}

// the chat box's rectangle, as "x y w h"
function ChatTabs::chatRect()
{
    %pos = Control::getPosition("chatDisplayHud");
    %c = Control::getId("chatDisplayHud");
    if (String::len(%pos) == 0 || %c == -1) {
        return "10 100 300 100";
    }
    return getWord(%pos, 0) @ " " @ getWord(%pos, 1) @ " " @ getWord(%c.extent, 0) @ " " @ getWord(%c.extent, 1);
}

// build the strip, the first list and the hook, once
function ChatTabs::make()
{
    if ($ChatTabs::Built == 1) {
        return;
    }
    $ChatTabs::Built = 1;
    %r = ChatTabs::chatRect();
    ChatTabs::setRect(%r);
    %sy = $ChatTabs::Cy - 22;
    if (%sy < 0) { %sy = 0; }
    $ChatTabs::PH = 22;
    %strip = Obj::named("ChatTabsStrip", "HudPanel", ChatTabs::panelX(), %sy, 400, 22, 0);
    $ChatTabs::Strip = %strip;
    $ChatTabs::NextX = 0;
    $ChatTabs::TN = 0;
    $ChatTabs::Cur = 0;
    ChatTabs::addTab("All", "", "");
    ChatTabs::addTab("Chat", "2 3", "");
    ChatTabs::addTab("Team", "3", "");
    ChatTabs::addTab("Server", "0 1 4", "");
    ChatTabs::fitChat();
    ChatTabs::buildView();
    ChatTabs::layoutTabs();
    Control::getId(Obj::get($ChatTabs::Strip, "name")).position = ChatTabs::panelX() @ " " @ %sy;
    $ChatTabs::LastRect = %r;
    $ChatTabs::Still = 0;
    Hook::before("onClientMessage", "ChatTabs::message");
    if ($ChatTabs::Ticking != 1) {
        $ChatTabs::Ticking = 1;
        schedule("ChatTabs::tick();", 0.5);
    }
}

// where the panel goes: over the chat box, moved left if the tabs would run off the screen
function ChatTabs::panelX()
{
    %x = $ChatTabs::Cx;
    %max = getWord(playGui.extent, 0) - $ChatTabs::NextX;
    if (%x > %max) { %x = %max; }
    if (%x < 0) { %x = 0; }
    return %x;
}

// make the chat box wide enough that every tab sits over it (moving it left if it would run off the screen)
function ChatTabs::fitChat()
{
    %need = $ChatTabs::NextX;
    if ($ChatTabs::Cw >= %need) {
        return;
    }
    %c = Control::getId("chatDisplayHud");
    %x = $ChatTabs::Cx;
    %max = getWord(playGui.extent, 0) - %need;
    if (%x > %max) { %x = %max; }
    if (%x < 0) { %x = 0; }
    %c.position = %x @ " " @ $ChatTabs::Cy;
    %c.extent = %need @ " " @ $ChatTabs::Ch;
    %r = ChatTabs::chatRect();
    ChatTabs::setRect(%r);
    $ChatTabs::LastRect = %r;
}

// stretch the tabs so together they are as wide as the chat box
function ChatTabs::layoutTabs()
{
    %n = $ChatTabs::TN;
    %free = $ChatTabs::Cw - 2 * (%n - 1);
    %base = 0;
    for (%t = 0; %t < %n; %t++) {
        %base = %base + $ChatTabs::TMin[%t];
    }
    %extra = floor((%free - %base) / %n);
    if (%extra < 0) { %extra = 0; }
    %x = 0;
    for (%t = 0; %t < %n; %t++) {
        %w = $ChatTabs::TMin[%t] + %extra;
        if (%t == %n - 1) {
            %w = $ChatTabs::Cw - %x;                  // the last tab takes what is left
        }
        HudBoxButton::resize($ChatTabs::TBtn[%t], %x, %w);
        %x = %x + %w + 2;
    }
}

function ChatTabs::setRect(%r)
{
    $ChatTabs::Cx = getWord(%r, 0);
    $ChatTabs::Cy = getWord(%r, 1);
    $ChatTabs::Cw = getWord(%r, 2);
    $ChatTabs::Ch = getWord(%r, 3);
    $ChatTabs::Applied = %r;
}

// the list for every tab but All, in the same panel as the tabs, under them. The panel is sent to the
// back, so the game's own chat box stays on top of it. A new list is made when the box changes size
// (the old one is hidden): a grid cannot change how many rows it has.
function ChatTabs::buildView()
{
    if (String::len($ChatTabs::Sec) > 0) {
        ChatTabs::gridShow(0);
    }
    $ChatTabs::Gen = $ChatTabs::Gen + 1;
    %w = $ChatTabs::Cw;
    if (%w < 120) { %w = 120; }
    %rows = floor(($ChatTabs::Ch - 8) / 16);
    if (%rows < 2) { %rows = 2; }
    %gx = $ChatTabs::Cx - ChatTabs::panelX();
    %pw = %gx + %w;
    if ($ChatTabs::NextX > %pw) { %pw = $ChatTabs::NextX; }
    $ChatTabs::PH = 22 + %rows * 16 + 8;
    HudPanel::setSize($ChatTabs::Strip, %pw, $ChatTabs::PH);
    $ChatTabs::SecX = %gx;
    $ChatTabs::Sec = Obj::named("ChatTabsSec" @ $ChatTabs::Gen, "HudSection", $ChatTabs::Strip, %gx, 22, %w, %rows * 16 + 8);
    %g = Obj::named("ChatTabsGrid" @ $ChatTabs::Gen, "HudGrid", $ChatTabs::Sec, 2, -19, %w - 4, %rows);
    Obj::set(%g, "noHead", 1);
    HudGrid::addColumn(%g, "", %w - 4 - 11, "left");
    HudGrid::setSortable(%g, 0);
    $ChatTabs::Grid = %g;
    $ChatTabs::Rows = %rows;
    $ChatTabs::Avail = %w - 4 - 11 - 8;
    ChatTabs::gridShow(0);
}

// show or hide the list (the tabs stay)
function ChatTabs::gridShow(%on)
{
    HudSection::place($ChatTabs::Sec, $ChatTabs::SecX, 22, %on);
}

// a tab: its name, the message types it takes ("" for any) and text a line must have ("" for none)
function ChatTabs::addTab(%name, %types, %contains)
{
    ChatTabs::make();
    for (%t = 0; %t < $ChatTabs::TN; %t++) {
        if ($ChatTabs::TName[%t] == %name) {
            return %t;
        }
    }
    %t = $ChatTabs::TN;
    $ChatTabs::TN = %t + 1;
    $ChatTabs::TName[%t] = %name;
    $ChatTabs::TTypes[%t] = %types;
    $ChatTabs::TContains[%t] = %contains;
    $ChatTabs::TUnread[%t] = 0;
    $ChatTabs::TCount[%t] = 0;
    %w = Text::width(%name @ " (99)") + 14;
    %b = Obj::named("ChatTabsBtn" @ %t, "HudBoxButton", $ChatTabs::Strip, $ChatTabs::NextX, 1, %w, %name);
    HudBoxButton::onClick(%b, "ChatTabs::clicked", %t);
    $ChatTabs::TBtn[%t] = %b;
    $ChatTabs::TMin[%t] = %w;
    $ChatTabs::NextX = $ChatTabs::NextX + %w + 2;
    if ($ChatTabs::NextX > $ChatTabs::Cw) {
        HudPanel::setSize($ChatTabs::Strip, $ChatTabs::NextX, $ChatTabs::PH);
    }
    if ($ChatTabs::Built == 1 && String::len($ChatTabs::Grid) > 0) {
        %sy = $ChatTabs::Cy - 22;
        if (%sy < 0) { %sy = 0; }
        Control::getId(Obj::get($ChatTabs::Strip, "name")).position = ChatTabs::panelX() @ " " @ %sy;
        ChatTabs::fitChat();
        ChatTabs::buildView();
        ChatTabs::layoutTabs();
        if ($ChatTabs::Cur > 0) {
            ChatTabs::gridShow(1);
            ChatTabs::refill();
        }
    }
    for (%i = 0; %i < $ChatTabs::N; %i++) {
        if (ChatTabs::matches(%t, $ChatTabs::Type[%i], $ChatTabs::Text[%i])) {
            $ChatTabs::TCount[%t]++;
        }
    }
    return %t;
}

function ChatTabs::clicked(%t, %label)
{
    ChatTabs::select(%t);
}

// show a tab by its name or number: All is the game's chat box, any other hides it and fills the list
function ChatTabs::select(%which)
{
    ChatTabs::make();
    %t = -1;
    for (%i = 0; %i < $ChatTabs::TN; %i++) {
        if ($ChatTabs::TName[%i] == %which) {
            %t = %i;
        }
    }
    if (%t == -1 && %which >= 0 && %which < $ChatTabs::TN) {
        %t = %which + 0;
    }
    if (%t == -1) {
        return;
    }
    $ChatTabs::Cur = %t;
    $ChatTabs::TUnread[%t] = 0;
    for (%i = 0; %i < $ChatTabs::TN; %i++) {
        ChatTabs::label(%i);
        HudBoxButton::setOn($ChatTabs::TBtn[%i], %i == %t);
    }
    if ($ChatTabs::On != 1) {
        return;
    }
    if (%t == 0) {
        ChatTabs::gridShow(0);
        Control::SetVisible("chatDisplayHud", true);
    }
    else {
        Control::SetVisible("chatDisplayHud", false);
        ChatTabs::gridShow(1);
        ChatTabs::refill();
    }
}

// 1 if the line belongs in the tab
function ChatTabs::matches(%t, %type, %text)
{
    %types = $ChatTabs::TTypes[%t];
    if (String::len(%types) > 0) {
        %ok = 0;
        for (%i = 0; getWord(%types, %i) != -1; %i++) {
            if (getWord(%types, %i) == %type) {
                %ok = 1;
            }
        }
        if (%ok == 0) {
            return 0;
        }
    }
    %need = $ChatTabs::TContains[%t];
    if (String::len(%need) > 0 && !ChatTabs::has(%text, %need)) {
        return 0;
    }
    return 1;
}

// 1 if the text has the words in it (capitals do not matter)
function ChatTabs::has(%text, %need)
{
    %nl = String::len(%need);
    for (%i = 0; %i <= String::len(%text) - %nl; %i++) {
        if (String::getSubStr(%text, %i, %nl) == %need) {
            return 1;
        }
    }
    return 0;
}

// the game gives every message to this first (its parameters match onClientMessage)
function ChatTabs::message(%cl, %msg, %type)
{
    %i = String::findSubStr(%msg, "~");
    if (%i != -1) {
        %msg = String::getSubStr(%msg, 0, %i);          // the sound tag is not text
    }
    if (String::len(%msg) > 0) {
        if (%cl != 0 && (%type == 2 || %type == 3)) {
            %msg = Client::getName(%cl) @ ": " @ %msg;        // the game gives the text without who said it
        }
        ChatTabs::feed(%type, %msg);
    }
}

// one line: keep it, count it in every tab it belongs in, and draw it if its tab is the one showing
function ChatTabs::feed(%type, %text)
{
    ChatTabs::make();
    if ($ChatTabs::N >= $ChatTabs::Cap) {
        ChatTabs::trim();
    }
    %n = $ChatTabs::N;
    $ChatTabs::Type[%n] = %type;
    $ChatTabs::Text[%n] = %text;
    $ChatTabs::N = %n + 1;
    for (%t = 0; %t < $ChatTabs::TN; %t++) {
        if (ChatTabs::matches(%t, %type, %text)) {
            $ChatTabs::TCount[%t]++;
            if (%t == $ChatTabs::Cur) {
                if (%t > 0) {
                    ChatTabs::addRows(%text);
                }
            }
            else {
                $ChatTabs::TUnread[%t] = $ChatTabs::TUnread[%t] + 1;
                ChatTabs::label(%t);
            }
        }
    }
}

// the line as rows that fit the list: it breaks between words, and later rows start with two spaces
function ChatTabs::addRows(%text)
{
    %g = $ChatTabs::Grid;
    %follow = Obj::get(%g, "top") + $ChatTabs::Rows >= HudGrid::count(%g);
    %row = "";
    for (%i = 0; getWord(%text, %i) != -1; %i++) {
        %w = getWord(%text, %i);
        %try = %w;
        if (String::len(%row) > 0) {
            %try = %row @ " " @ %w;
        }
        if (Text::width(%try) > $ChatTabs::Avail && String::len(%row) > 0) {
            HudGrid::addRow(%g, %row);
            %row = "  " @ %w;
        }
        else {
            %row = %try;
        }
        if (Text::width(%row) > $ChatTabs::Avail) {       // one very long word
            HudGrid::addRow(%g, Text::fit(%row, $ChatTabs::Avail, ""));
            %row = "";
        }
    }
    if (String::len(%row) > 0) {
        HudGrid::addRow(%g, %row);
    }
    if (%follow) {
        HudGrid::scrollTo(%g, HudGrid::count(%g));
    }
}

// fill the list for the tab showing (when the tab changes)
function ChatTabs::refill()
{
    %t = $ChatTabs::Cur;
    HudGrid::clear($ChatTabs::Grid);
    if (%t == 0) {
        return;
    }
    for (%i = 0; %i < $ChatTabs::N; %i++) {
        if (ChatTabs::matches(%t, $ChatTabs::Type[%i], $ChatTabs::Text[%i])) {
            ChatTabs::addRows($ChatTabs::Text[%i]);
        }
    }
    HudGrid::scrollTo($ChatTabs::Grid, HudGrid::count($ChatTabs::Grid));
}

// the tab's button: its name, and the unread count if there is one
function ChatTabs::label(%t)
{
    %s = $ChatTabs::TName[%t];
    if ($ChatTabs::TUnread[%t] > 0) {
        %s = %s @ " (" @ $ChatTabs::TUnread[%t] @ ")";
    }
    HudBoxButton::setLabel($ChatTabs::TBtn[%t], %s);
}

// the list is full: forget the oldest 100 lines
function ChatTabs::trim()
{
    %drop = 100;
    for (%i = %drop; %i < $ChatTabs::N; %i++) {
        $ChatTabs::Type[%i - %drop] = $ChatTabs::Type[%i];
        $ChatTabs::Text[%i - %drop] = $ChatTabs::Text[%i];
    }
    $ChatTabs::N = $ChatTabs::N - %drop;
    for (%t = 0; %t < $ChatTabs::TN; %t++) {
        $ChatTabs::TCount[%t] = 0;
        for (%i = 0; %i < $ChatTabs::N; %i++) {
            if (ChatTabs::matches(%t, $ChatTabs::Type[%i], $ChatTabs::Text[%i])) {
                $ChatTabs::TCount[%t]++;
            }
        }
    }
    if ($ChatTabs::Cur > 0) {
        ChatTabs::refill();
    }
}

// forget every line
function ChatTabs::clear()
{
    ChatTabs::make();
    $ChatTabs::N = 0;
    for (%t = 0; %t < $ChatTabs::TN; %t++) {
        $ChatTabs::TUnread[%t] = 0;
        $ChatTabs::TCount[%t] = 0;
        ChatTabs::label(%t);
    }
    HudGrid::clear($ChatTabs::Grid);
}

// how many lines a tab holds, and how many are new since you looked
function ChatTabs::count(%name)
{
    for (%t = 0; %t < $ChatTabs::TN; %t++) {
        if ($ChatTabs::TName[%t] == %name) {
            return $ChatTabs::TCount[%t];
        }
    }
    return -1;
}

function ChatTabs::unread(%name)
{
    for (%t = 0; %t < $ChatTabs::TN; %t++) {
        if ($ChatTabs::TName[%t] == %name) {
            return $ChatTabs::TUnread[%t];
        }
    }
    return -1;
}

// four times a second: follow the chat box. A move is followed at once; a new size, once it has stopped changing
// (the list is rebuilt for a new size, so it waits until you let go).
function ChatTabs::tick()
{
    if ($ChatTabs::On == 1) {
        ChatTabs::follow();
        if ($ChatTabs::Cur > 0) {
            Control::SetVisible("chatDisplayHud", false);        // the game shows its chat box again when it is resized
        }
    }
    schedule("ChatTabs::tick();", 0.25);
}

function ChatTabs::follow()
{
    %r = ChatTabs::chatRect();
    if (%r == $ChatTabs::Applied) {
        $ChatTabs::LastRect = %r;
        return;
    }
    %sizeChanged = getWord(%r, 2) != $ChatTabs::Cw || getWord(%r, 3) != $ChatTabs::Ch;
    if (%sizeChanged && %r != $ChatTabs::LastRect) {
        $ChatTabs::LastRect = %r;                    // still changing: look again next time
        return;
    }
    $ChatTabs::LastRect = %r;
    ChatTabs::setRect(%r);
    if (%sizeChanged) {
        ChatTabs::fitChat();
        ChatTabs::buildView();
        ChatTabs::layoutTabs();
        if ($ChatTabs::Cur > 0) {
            ChatTabs::gridShow(1);
            ChatTabs::refill();
        }
    }
    %sy = $ChatTabs::Cy - 22;
    if (%sy < 0) { %sy = 0; }
    Control::getId(Obj::get($ChatTabs::Strip, "name")).position = ChatTabs::panelX() @ " " @ %sy;
}
