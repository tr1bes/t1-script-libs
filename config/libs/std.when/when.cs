// when.cs  -  "when this happens, do that" in one line.
//
//   import("std.when");
//
//   When::onMyKill("sound", "crash");
//   When::onMyDeath("toast", "{killer} got you with {weapon}");
//   When::onFlagCap("toast", "{player} captured the {team} flag");
//   When::onMessage("{shooter} lands [ {meters} meter ] mid-air on {victim}", "toast", "{shooter}: {meters}m");
//   When::onChange("$pref::AutoKit::On", "toast", "Auto kit is now {new}");
//   When::every(120, "toast", "Press F10 for scripts");
//   When::onMap("Raindance", "run", "MyMod::sniper");
//
// Each call is a rule: a trigger, an action and some text. It returns the rule's number.
//
// Actions (the second word):
//   "toast"   show the text on screen (std.toast, which needs the HUD manager)
//   "sound"   play a sound; the text is its name, for example "crash"
//   "run"     call a function; the text is its name, and it gets the values listed for the
//             trigger below, in that order
//
// In the text of a toast, {name} is replaced with a value from the trigger:
//
//   trigger                                        values (in the order "run" gets them)
//   When::onMyKill(action, text)                   {victim} {weapon}
//   When::onMyDeath(action, text)                  {killer} {weapon}
//   When::onMyTeamKill(action, text)               {victim}
//   When::onMySuicide(action, text)                (none)
//   When::onFlagTaken(action, text)                {player} {team}     {team} is the team whose flag it is
//   When::onFlagCap / onFlagReturn / onFlagDrop    {player} {team}
//   When::onMatchStart(action, text)               (none)
//   When::onJoin(action, text)  /  onLeave         {player}
//   When::onMap("Name", action, text)              {map} {type}        "*" for any map
//   When::onMessage("pattern", action, text)       your own {names} (up to four), as in std.listen
//   When::onChange("$variable", action, text)      {name} {old} {new}
//   When::every(seconds, action, text)             (none)
//
// Managing rules:
//   When::list()        print every rule with its number
//   When::off(3)        switch rule 3 off          When::on(3)   switch it on again
//   When::remove(3)     delete rule 3              When::clear() delete every rule
//   When::count()       how many rules there are
//
// The rules panel (keys, no mouse needed):
//   When::panel()          open it; up and down choose a rule, space turns it on or off,
//                          delete removes it, escape closes it
//   When::panelKey("F8")   a key that opens and closes it (call once from your script)
//
// Adding a rule that is exactly the same as one you have (same trigger, action and text) does
// nothing, so running your script again is safe. Rules are not saved: put the lines in a
// script that runs at every start.
//
// Set $When::NameFn = "MyMod::name" to turn a client number into a name yourself (it is
// given the number). That is how the demo works with no server.

Class::create("WhenTracker");

// ------------------------------------------------------------
// Names
// ------------------------------------------------------------

function When::name(%cl)
{
    if (String::len(%cl) == 0 || %cl == 0) {
        return "no one";
    }
    if (String::len($When::NameFn) > 0) {
        return Fn::call($When::NameFn, %cl);
    }
    %n = Client::getName(%cl);
    if (String::len(%n) == 0) {
        return "player " @ %cl;
    }
    return %n;
}

function When::teamName(%t)
{
    %n = getTeamName(%t);
    if (String::len(%n) == 0) {
        return "team " @ %t;
    }
    return %n;
}

// ------------------------------------------------------------
// Filling in {names}
// ------------------------------------------------------------

function When::slot(%k, %name, %value)
{
    $When::Name[%k] = %name;
    $When::Val[%k] = %value;
}

function When::slotsClear()
{
    for (%k = 0; %k < 4; %k++) {
        $When::Name[%k] = "";
        $When::Val[%k] = "";
    }
}

// every %token in %text becomes %value, and the value itself is never searched again
function When::replace(%text, %token, %value)
{
    %out = "";
    for (%guard = 0; %guard < 20; %guard++) {
        %p = String::findSubStr(%text, %token);
        if (%p == -1) {
            return %out @ %text;
        }
        %out = %out @ String::getSubStr(%text, 0, %p) @ %value;
        %text = String::getSubStr(%text, %p + String::len(%token), 10000);
    }
    return %out @ %text;
}

function When::fill(%text)
{
    for (%k = 0; %k < 4; %k++) {
        if (String::len($When::Name[%k]) > 0) {
            %text = When::replace(%text, "{" @ $When::Name[%k] @ "}", $When::Val[%k]);
        }
    }
    return %text;
}

// ------------------------------------------------------------
// The rules
// ------------------------------------------------------------

function When::count()
{
    %c = 0;
    for (%i = 0; %i < $When::N; %i++) {
        if (String::len($When::Kind[%i]) > 0) {
            %c++;
        }
    }
    return %c;
}

function When::app()
{
    return Obj::named("WhenApp", "WhenTracker");
}

function When::wireMessage()
{
    if ($When::MsgWired == 1) {
        return;
    }
    $When::MsgWired = 1;
    Listen::wire();                                  // the first Listen call hooks the server's text
    Hook::before("Listen::feed", "When::feed");
}

function When::wire(%kind, %arg, %i)
{
    if (%kind == "message") {
        When::wireMessage();
        return;
    }
    if (%kind == "change") {
        Watch::var(%arg, "When::changed", 0.5);
        return;
    }
    if (%kind == "every") {
        $When::Timer[%i] = Timer::every(When::app(), "onEvery", %arg, %i);
        return;
    }
    Obj::Event(When::app(), %kind);                  // the game event, hooked the first time a rule needs it
}

function When::add(%kind, %arg, %act, %text)
{
    if (%act != "toast" && %act != "sound" && %act != "run") {
        echo("When: unknown action '" @ %act @ "' (use toast, sound or run)");
        return -1;
    }
    for (%i = 0; %i < $When::N; %i++) {
        if (Str::eq($When::Kind[%i], %kind) && Str::eq($When::Arg[%i], %arg) && Str::eq($When::Act[%i], %act) && Str::eq($When::Text[%i], %text)) {
            $When::On[%i] = 1;
            return %i;
        }
    }
    %i = $When::N + 0;
    $When::Kind[%i] = %kind;
    $When::Arg[%i] = %arg;
    $When::Act[%i] = %act;
    $When::Text[%i] = %text;
    $When::On[%i] = 1;
    $When::N = %i + 1;
    When::wire(%kind, %arg, %i);
    return %i;
}

function When::on(%i)
{
    if (String::len($When::Kind[%i]) == 0) {
        return 0;
    }
    $When::On[%i] = 1;
    return 1;
}

function When::off(%i)
{
    if (String::len($When::Kind[%i]) == 0) {
        return 0;
    }
    $When::On[%i] = 0;
    return 1;
}

function When::remove(%i)
{
    if (String::len($When::Kind[%i]) == 0) {
        return 0;
    }
    if ($When::Kind[%i] == "every") {
        Timer::cancel($When::Timer[%i]);
    }
    $When::Kind[%i] = "";
    $When::On[%i] = 0;
    return 1;
}

function When::clear()
{
    for (%i = 0; %i < $When::N; %i++) {
        When::remove(%i);
    }
}

function When::list()
{
    echo("When rules (" @ When::count() @ "):");
    for (%i = 0; %i < $When::N; %i++) {
        if (String::len($When::Kind[%i]) > 0) {
            %s = "  " @ %i @ ": " @ $When::Kind[%i];
            if (String::len($When::Arg[%i]) > 0) {
                %s = %s @ " [" @ $When::Arg[%i] @ "]";
            }
            %s = %s @ "  " @ $When::Act[%i] @ " \"" @ $When::Text[%i] @ "\"";
            if ($When::On[%i] != 1) {
                %s = %s @ "  (off)";
            }
            echo(%s);
        }
    }
}

// ------------------------------------------------------------
// Doing the action
// ------------------------------------------------------------

function When::act(%i)
{
    %act = $When::Act[%i];
    if (%act == "toast") {
        Toast::show(When::fill($When::Text[%i]));
        return;
    }
    if (%act == "sound") {
        localSound($When::Text[%i]);
        return;
    }
    Fn::call($When::Text[%i], $When::Val[0], $When::Val[1], $When::Val[2], $When::Val[3]);
}

// run every rule of this kind whose argument fits. The values are in $When::Name / $When::Val.
function When::fire(%kind, %arg)
{
    %n0 = $When::Name[0];  %n1 = $When::Name[1];  %n2 = $When::Name[2];  %n3 = $When::Name[3];
    %v0 = $When::Val[0];   %v1 = $When::Val[1];   %v2 = $When::Val[2];   %v3 = $When::Val[3];
    %count = $When::N + 0;
    for (%i = 0; %i < %count; %i++) {
        if ($When::On[%i] == 1 && Str::eq($When::Kind[%i], %kind)) {
            if ($When::Arg[%i] == "*" || Str::eq($When::Arg[%i], %arg)) {
                // a rule that runs other code may have changed them: put them back first
                $When::Name[0] = %n0;  $When::Name[1] = %n1;  $When::Name[2] = %n2;  $When::Name[3] = %n3;
                $When::Val[0] = %v0;   $When::Val[1] = %v1;   $When::Val[2] = %v2;   $When::Val[3] = %v3;
                When::act(%i);
            }
        }
    }
}

// ------------------------------------------------------------
// Triggers
// ------------------------------------------------------------

function When::onMyKill(%act, %text)      { return When::add("onMyKill", "", %act, %text); }
function When::onMyDeath(%act, %text)     { return When::add("onMyDeath", "", %act, %text); }
function When::onMyTeamKill(%act, %text)  { return When::add("onMyTeamKill", "", %act, %text); }
function When::onMySuicide(%act, %text)   { return When::add("onMySuicide", "", %act, %text); }
function When::onFlagTaken(%act, %text)   { return When::add("onFlagGrab", "", %act, %text); }
function When::onFlagCap(%act, %text)     { return When::add("onFlagCap", "", %act, %text); }
function When::onFlagReturn(%act, %text)  { return When::add("onFlagReturn", "", %act, %text); }
function When::onFlagDrop(%act, %text)    { return When::add("onFlagDrop", "", %act, %text); }
function When::onMatchStart(%act, %text)  { return When::add("onMatchStart", "", %act, %text); }
function When::onJoin(%act, %text)        { return When::add("onClientJoin", "", %act, %text); }
function When::onLeave(%act, %text)       { return When::add("onClientDrop", "", %act, %text); }
function When::onMap(%map, %act, %text)   { return When::add("onMapLoaded", %map, %act, %text); }
function When::onMessage(%pattern, %act, %text) { return When::add("message", %pattern, %act, %text); }
function When::onChange(%var, %act, %text) { return When::add("change", %var, %act, %text); }

function When::every(%seconds, %act, %text)
{
    if (%seconds < 0.1) {
        %seconds = 0.1;
    }
    return When::add("every", %seconds, %act, %text);
}

// ------------------------------------------------------------
// The game's events arrive here
// ------------------------------------------------------------

function WhenTracker::onMyKill(%this, %victim, %weapon)
{
    When::slotsClear();
    When::slot(0, "victim", When::name(%victim));
    When::slot(1, "weapon", %weapon);
    When::fire("onMyKill", "");
}

function WhenTracker::onMyDeath(%this, %killer, %weapon)
{
    When::slotsClear();
    When::slot(0, "killer", When::name(%killer));
    When::slot(1, "weapon", %weapon);
    When::fire("onMyDeath", "");
}

function WhenTracker::onMyTeamKill(%this, %victim)
{
    When::slotsClear();
    When::slot(0, "victim", When::name(%victim));
    When::fire("onMyTeamKill", "");
}

function WhenTracker::onMySuicide(%this)
{
    When::slotsClear();
    When::fire("onMySuicide", "");
}

function When::flag(%kind, %flagTeam, %cl)
{
    When::slotsClear();
    When::slot(0, "player", When::name(%cl));
    When::slot(1, "team", When::teamName(%flagTeam));
    When::fire(%kind, "");
}

function WhenTracker::onFlagGrab(%this, %flagTeam, %cl)   { When::flag("onFlagGrab", %flagTeam, %cl); }
function WhenTracker::onFlagCap(%this, %flagTeam, %cl)    { When::flag("onFlagCap", %flagTeam, %cl); }
function WhenTracker::onFlagReturn(%this, %flagTeam, %cl) { When::flag("onFlagReturn", %flagTeam, %cl); }
function WhenTracker::onFlagDrop(%this, %flagTeam, %cl)   { When::flag("onFlagDrop", %flagTeam, %cl); }

function WhenTracker::onMatchStart(%this)
{
    When::slotsClear();
    When::fire("onMatchStart", "");
}

function WhenTracker::onClientJoin(%this, %cl)
{
    When::slotsClear();
    When::slot(0, "player", When::name(%cl));
    When::fire("onClientJoin", "");
}

function WhenTracker::onClientDrop(%this, %cl)
{
    When::slotsClear();
    When::slot(0, "player", When::name(%cl));
    When::fire("onClientDrop", "");
}

function WhenTracker::onMapLoaded(%this, %name, %type)
{
    When::slotsClear();
    When::slot(0, "map", %name);
    When::slot(1, "type", %type);
    When::fire("onMapLoaded", %name);
}

function WhenTracker::onEvery(%this, %i)
{
    if ($When::On[%i] == 1 && $When::Kind[%i] == "every") {
        When::slotsClear();
        When::act(%i);
    }
}

function When::changed(%name, %old, %new)
{
    When::slotsClear();
    When::slot(0, "name", %name);
    When::slot(1, "old", %old);
    When::slot(2, "new", %new);
    When::fire("change", %name);
}

// ------------------------------------------------------------
// Server text (a hook on Listen::feed, so it sees the same lines std.listen does)
// ------------------------------------------------------------

// the names inside {braces} in a pattern, in order, in the first slots
function When::capNames(%pattern)
{
    When::slotsClear();
    %k = 0;
    %n = Str::wordCount(%pattern);
    for (%w = 0; %w < %n; %w++) {
        %word = getWord(%pattern, %w);
        if (String::starts(%word, "{") && %k < 4) {
            $When::Name[%k] = String::getSubStr(%word, 1, String::len(%word) - 2);
            %k++;
        }
    }
}

function When::feed(%msg)
{
    %count = $When::N + 0;
    for (%i = 0; %i < %count; %i++) {
        if ($When::On[%i] == 1 && $When::Kind[%i] == "message") {
            if (Listen::match($When::Arg[%i], %msg)) {
                %c0 = $Listen::Cap[0];
                %c1 = $Listen::Cap[1];
                %c2 = $Listen::Cap[2];
                %c3 = $Listen::Cap[3];
                When::capNames($When::Arg[%i]);
                $When::Val[0] = %c0;
                $When::Val[1] = %c1;
                $When::Val[2] = %c2;
                $When::Val[3] = %c3;
                When::act(%i);
            }
        }
    }
}

Obj::named("WhenApp", "WhenTracker");

// ------------------------------------------------------------
// The rules panel: a key menu with one line per rule
// ------------------------------------------------------------

function When::label(%i)
{
    if ($When::On[%i] == 1) {
        %s = "[x] ";
    }
    else {
        %s = "[ ] ";
    }
    %s = %s @ %i @ ": " @ $When::Kind[%i];
    if (String::len($When::Arg[%i]) > 0) {
        %s = %s @ " [" @ $When::Arg[%i] @ "]";
    }
    return %s @ "  " @ $When::Act[%i] @ " " @ $When::Text[%i];
}

function When::menu()
{
    %m = Obj::named("WhenMenu", "KeyMenu", 40, 60, 640, 14);
    KeyMenu::title(%m, "When rules   space: on/off   delete: remove   esc: close");
    KeyMenu::keepOpen(%m, 1);
    KeyMenu::onDelete(%m, "When::menuRemove");
    return %m;
}

// rebuild the lines, keeping the choice where it was
function When::menuFill(%m, %sel)
{
    KeyMenu::clear(%m);
    for (%i = 0; %i < $When::N; %i++) {
        if (String::len($When::Kind[%i]) > 0) {
            KeyMenu::add(%m, When::label(%i), "When::menuToggle", %i);
        }
    }
    if (Obj::get(%m, "n") == 0) {
        KeyMenu::add(%m, "(no rules yet)", "", "");
    }
    KeyMenu::select(%m, %sel);
}

function When::menuToggle(%i, %label)
{
    if (String::len(%i) == 0) {
        return;
    }
    if ($When::On[%i] == 1) {
        When::off(%i);
    }
    else {
        When::on(%i);
    }
    %m = When::menu();
    When::menuFill(%m, Obj::get(%m, "sel"));
}

function When::menuRemove(%i, %label)
{
    if (String::len(%i) == 0) {
        return;
    }
    When::remove(%i);
    %m = When::menu();
    When::menuFill(%m, Obj::get(%m, "sel"));
}

function When::panel()
{
    %m = When::menu();
    When::menuFill(%m, 0);
    KeyMenu::open(%m);
}

function When::panelFlip()
{
    if (KeyMenu::isOpen()) {
        KeyMenu::close();
    }
    else {
        When::panel();
    }
}

function When::panelKey(%key)
{
    KeyMenu::bindKey(%key, "When::panelFlip();");
}
