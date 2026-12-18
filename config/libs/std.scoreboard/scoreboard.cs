// scoreboard.cs  -  a ranked player panel that keeps itself up to date.
//
//   import("std.scoreboard");
//
//   $Board = Scoreboard::create("MyBoard", 440, 8, "kills deaths caps");
//
// draws a panel like this, best player first:
//
//   Name        K   D   C
//   Ana         7   2   1
//   Zed         5   3   0
//   [TR] Cat    1   0   0
//
//   Scoreboard::create("Key", x, y, "stat stat stat")   make one (safe to run again)
//   Scoreboard::sortBy(%board, "deaths")                rank by a different stat
//   Scoreboard::show(%board)   Scoreboard::hide(%board)
//   Scoreboard::redraw(%board)                          draw it now
//
// The columns are any stats from std.stats, including your own. The first one is
// what it ranks by unless you call sortBy. It shows the top eight players and
// colours your own name. It redraws by itself shortly after any number changes.
// Needs your HUD manager script (the one with Hud::New), like std.hud.
//
// Each column is its own text area, so the numbers line up whatever the font.

Class::create("Scoreboard");

function Scoreboard::create(%key, %x, %y, %columns)
{
    return Obj::named(%key, "Scoreboard", %x, %y, %columns);
}

function Scoreboard::init(%this, %x, %y, %columns)
{
    %key = Obj::newKey();                      // read first: the pieces below use keys too
    if (String::len(%key) == 0) {
        %key = "ScoreboardKit" @ %this;
    }
    if (String::len(%columns) == 0) {
        %columns = "kills deaths";
    }
    %n = Str::wordCount(%columns);
    %w = 110 + %n * 40;
    %h = 14 * 9 + 8;                           // a header and eight players

    %panel = Obj::named(%key @ "Panel", "HudPanel", %x, %y, %w, %h, 1);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "columns", %columns);
    Obj::set(%this, "sort", getWord(%columns, 0));
    Obj::set(%this, "rows", 8);
    Obj::set(%this, "pending", 0);

    Obj::set(%this, "nameLabel", Obj::named(%key @ "Name", "HudLabel", %panel, 4, 3, 106, %h - 6));
    for (%i = 0; %i < %n; %i++) {
        %cx = 110 + %i * 40;
        Obj::set(%this, "col" @ %i, Obj::named(%key @ "C" @ %i, "HudLabel", %panel, %cx, 3, 40, %h - 6));
    }

    Obj::Event(%this, "onStatChanged", "Scoreboard::dirty");
    Obj::Event(%this, "onStatsReset", "Scoreboard::dirty");

    if ($HudKit::PlayOpen == 1) {              // same rule HudBox uses
        HudPanel::attach(%panel);
    }
    Scoreboard::redraw(%this);
}

// short column titles
function Scoreboard::title(%stat)
{
    if (Str::eq(%stat, "kills")) { return "K"; }
    if (Str::eq(%stat, "deaths")) { return "D"; }
    if (Str::eq(%stat, "teamkills")) { return "TK"; }
    if (Str::eq(%stat, "suicides")) { return "S"; }
    if (Str::eq(%stat, "grabs")) { return "G"; }
    if (Str::eq(%stat, "caps")) { return "C"; }
    if (Str::eq(%stat, "returns")) { return "R"; }
    return String::getSubStr(%stat, 0, 4);
}

// a stat changed: redraw once, shortly, however many changes arrive together
function Scoreboard::dirty(%this, %a, %b)
{
    if (Obj::get(%this, "pending") == 1) {
        return;
    }
    Obj::set(%this, "pending", 1);
    Timer::after(%this, "redraw", 0.1);
}

function Scoreboard::redraw(%this)
{
    Obj::set(%this, "pending", 0);
    %columns = Obj::get(%this, "columns");
    %n = Str::wordCount(%columns);
    %shown = Stats::players();
    if (%shown > Obj::get(%this, "rows")) {
        %shown = Obj::get(%this, "rows");
    }
    %me = Client::GetName(getManagerId());
    Stats::sort(Obj::get(%this, "sort"));

    // names
    %text = HudText::color(3) @ "Name\n";
    for (%i = 0; %i < %shown; %i++) {
        %name = Stats::nameAt(%i);
        %text = %text @ Scoreboard::colour(%name, %me) @ HudText::escape(%name) @ "\n";
    }
    HudLabel::setText(Obj::get(%this, "nameLabel"), %text);

    // one column per stat, centred
    for (%c = 0; %c < %n; %c++) {
        %stat = getWord(%columns, %c);
        %text = "<jc>" @ HudText::color(3) @ Scoreboard::title(%stat) @ "\n";
        for (%i = 0; %i < %shown; %i++) {
            %name = Stats::nameAt(%i);
            %text = %text @ Scoreboard::colour(%name, %me) @ Stats::valueAt(%stat, %i) @ "\n";
        }
        HudLabel::setText(Obj::get(%this, "col" @ %c), %text);
    }
}

// your own name is highlighted
function Scoreboard::colour(%name, %me)
{
    if (Str::eq(%name, %me)) {
        return HudText::color(2);
    }
    return HudText::color(1);
}

function Scoreboard::sortBy(%this, %stat)
{
    Obj::set(%this, "sort", %stat);
    Scoreboard::redraw(%this);
}

function Scoreboard::show(%this)
{
    HudPanel::show(Obj::get(%this, "panel"));
}

function Scoreboard::hide(%this)
{
    HudPanel::hide(Obj::get(%this, "panel"));
}

function Scoreboard::onDestroy(%this)
{
    Obj::destroy(Obj::get(%this, "nameLabel"));
    %n = Str::wordCount(Obj::get(%this, "columns"));
    for (%i = 0; %i < %n; %i++) {
        Obj::destroy(Obj::get(%this, "col" @ %i));
    }
    Obj::destroy(Obj::get(%this, "panel"));
}
