// stats_sheet.cs  -  the stat sheet as a framed window, one text column per stat.
//
//   exec("examples\\stats_sheet.cs");
//   StatSheet::run();          make it (or bring it back after the x), and fill it
//   StatSheet::fake();         made-up players with long names and big numbers
//   StatSheet::measure();      print each column: header width, widest cell, room
//
// The numbers come from std.stats (PlayerStats::get), which counts them from the game's
// events, and the teams from std.roster. Players of each team are in a block, best score
// first, and your own name is highlighted.
//
// Why one label per column: the font is not fixed width, so spaces cannot line things up.
// Every column is its own text label at its own x position, and every label has the same
// lines in the same order, so the rows line up. A column is a header, a width in pixels
// and what to show. Change a width and the window changes with it. A good width is the
// widest cell that column can hold (StatSheet::measure() prints it), plus the gap (8) and
// a few pixels to spare.
//
//   StatSheet::column("Header", pixels, "what");
//     what: "name", "kd" (kills/deaths), or the name of a std.stats number (score, kills,
//     deaths, teamkills, suicides, grabs, caps, returns, assists, pickups, carrierkills,
//     or one of your own made with PlayerStats::add)

import("std.class");
import("std.events");
import("std.stats");
import("std.hud");
import("std.roster");
import("std.map");
import("std.list");
import("std.textfit");

$StatSheet::Lines = 24;                 // lines in the window: a header, a gap, three teams
$StatSheet::Gap = 8;                    // space kept on the right of every column

// ------------------------------------------------------------
// The columns
// ------------------------------------------------------------

function StatSheet::column(%head, %px, %what)
{
    %i = $StatSheet::ColCount + 0;
    $StatSheet::Head[%i] = %head;
    $StatSheet::Px[%i] = %px;
    $StatSheet::What[%i] = %what;
    $StatSheet::ColCount = %i + 1;
}

function StatSheet::columns()
{
    $StatSheet::ColCount = 0;
    StatSheet::column("Name",     190, "name");
    StatSheet::column("Score",     58, "score");
    StatSheet::column("K/D",       76, "kd");
    StatSheet::column("CKs",       44, "carrierkills");
    StatSheet::column("Returns",   68, "returns");
    StatSheet::column("Caps",      46, "caps");
    StatSheet::column("Assists",   68, "assists");
    StatSheet::column("Grabs",     54, "grabs");
    StatSheet::column("Pickups",   68, "pickups");
    StatSheet::column("TK",        40, "teamkills");
}

StatSheet::columns();

// where column %i starts, inside the window
function StatSheet::colX(%i)
{
    %x = 14;
    for (%c = 0; %c < %i; %c++) {
        %x = %x + $StatSheet::Px[%c];
    }
    return %x;
}

function StatSheet::width()
{
    return StatSheet::colX($StatSheet::ColCount) + 14;
}

// the plain text for column %i of one player
function StatSheet::cell(%i, %name)
{
    %what = $StatSheet::What[%i];
    if (%what == "name") {
        return %name;
    }
    if (%what == "kd") {
        return PlayerStats::get(%name, "kills") @ "/" @ PlayerStats::get(%name, "deaths");
    }
    return PlayerStats::get(%name, %what);
}

// ------------------------------------------------------------
// The window
// ------------------------------------------------------------

function StatSheet::make()
{
    %lh = $HudKit::lineHeight;
    %w = StatSheet::width();
    %h = 28 + $StatSheet::Lines * %lh + 14;
    if (String::len($StatSheet::X) == 0) {
        $StatSheet::X = 20;
    }
    if (String::len($StatSheet::Y) == 0) {
        $StatSheet::Y = 40;
    }
    %p = Obj::named("StatSheetPanel", "HudPanel", $StatSheet::X, $StatSheet::Y, %w, %h, 2);
    HudPanel::setTitle(%p, "Stats");
    for (%i = 0; %i < $StatSheet::ColCount; %i++) {
        Obj::named("StatSheetC" @ %i, "HudLabel", %p, StatSheet::colX(%i), 28, $StatSheet::Px[%i] - 2, $StatSheet::Lines * %lh);
    }
    return %p;
}

// one cell as text: fitted to its column, escaped, and colored
function StatSheet::cellText(%i, %text, %color)
{
    %text = Text::fit(%text, $StatSheet::Px[%i] - $StatSheet::Gap);
    return HudText::color(%color) @ HudText::escape(%text);
}

// the players of one team, best score first, left in $StatSheet::TeamName[0..n-1]
function StatSheet::team(%team)
{
    %names = Roster::onTeam(%team);
    %scores = Map::create();
    %n = List::size(%names);
    for (%i = 0; %i < %n; %i++) {
        %name = List::get(%names, %i);
        Map::set(%scores, %name, PlayerStats::get(%name, "score"));
    }
    Map::sortByValue(%scores);
    for (%r = 0; %r < %n; %r++) {
        $StatSheet::TeamName[%r] = Map::keyAt(%scores, %r);
    }
    List::destroy(%names);
    Map::destroy(%scores);
    return %n;
}

function StatSheet::redraw()
{
    if (Control::getId("StatSheetPanel") == -1) {
        return;
    }
    %me = Client::GetName(getManagerId());
    // each column's text is built line by line, in the same order for every column
    for (%c = 0; %c < $StatSheet::ColCount; %c++) {
        $StatSheet::Text[%c] = StatSheet::cellText(%c, $StatSheet::Head[%c], 2) @ "\n\n";
    }
    %lines = 2;
    for (%team = -1; %team <= 1; %team++) {
        %n = StatSheet::team(%team);
        for (%r = 0; %r < %n && %lines < $StatSheet::Lines - 1; %r++) {
            %name = $StatSheet::TeamName[%r];
            if (Str::eq(%name, %me)) {
                %color = 3;
            }
            else {
                %color = 1;
            }
            for (%c = 0; %c < $StatSheet::ColCount; %c++) {
                $StatSheet::Text[%c] = $StatSheet::Text[%c] @ StatSheet::cellText(%c, StatSheet::cell(%c, %name), %color) @ "\n";
            }
            %lines++;
        }
        if (%n > 0 && %lines < $StatSheet::Lines) {
            for (%c = 0; %c < $StatSheet::ColCount; %c++) {
                $StatSheet::Text[%c] = $StatSheet::Text[%c] @ "\n";
            }
            %lines++;
        }
    }
    for (%c = 0; %c < $StatSheet::ColCount; %c++) {
        HudLabel::setText(Obj::named("StatSheetC" @ %c), $StatSheet::Text[%c]);
    }
}

// ------------------------------------------------------------
// Keeping it up to date: redraw whenever a number changes (std.stats says so)
// ------------------------------------------------------------

Class::create("StatSheetApp");

function StatSheetApp::init(%this)
{
    Obj::Event(%this, "onStatChanged", "StatSheetApp::redraw");
    Obj::Event(%this, "onStatsReset", "StatSheetApp::redraw");
    Obj::Event(%this, "onRosterChanged", "StatSheetApp::redraw");
}

function StatSheetApp::redraw(%this, %a, %b)
{
    StatSheet::redraw();
}

// make the window (once), show it, and fill it
function StatSheet::run()
{
    %p = StatSheet::make();
    Obj::named("StatSheetAppInstance", "StatSheetApp");
    HudPanel::expand(%p);
    HudPanel::show(%p);
    StatSheet::redraw();
}

// ------------------------------------------------------------
// Testing column widths and alignment
// ------------------------------------------------------------

// For every column: how wide its header is, the widest cell right now, and the room the
// column has. "CUT" means a cell is wider than its room and will be shortened.
function StatSheet::measure()
{
    for (%c = 0; %c < $StatSheet::ColCount; %c++) {
        %room = $StatSheet::Px[%c] - $StatSheet::Gap;
        %widest = Text::width($StatSheet::Head[%c]);
        for (%team = -1; %team <= 1; %team++) {
            %list = Roster::onTeam(%team);
            %n = List::size(%list);
            for (%i = 0; %i < %n; %i++) {
                %w = Text::width(StatSheet::cell(%c, List::get(%list, %i)));
                if (%w > %widest) {
                    %widest = %w;
                }
            }
            List::destroy(%list);
        }
        %flag = "";
        if (%widest > %room) {
            %flag = "   CUT";
        }
        echo("  " @ $StatSheet::Head[%c] @ ": header " @ Text::width($StatSheet::Head[%c]) @ " px, widest " @ %widest @ " px, room " @ %room @ " px" @ %flag);
    }
    echo("  window width " @ StatSheet::width() @ " px");
}

// made-up players on two teams, with long names and big numbers to try the widths
function StatSheet::fake()
{
    PlayerStats::reset();
    Map::set(Roster::map(), "Ana", 0);
    Map::set(Roster::map(), "Zed", 0);
    Map::set(Roster::map(), "[TR] Cat", 1);
    Map::set(Roster::map(), "Bartholomew_The_Long_Named", 1);
    Map::set(Roster::map(), "i", -1);

    PlayerStats::add("Ana", "score", 1480);
    PlayerStats::add("Ana", "kills", 112);       PlayerStats::add("Ana", "deaths", 31);
    PlayerStats::add("Ana", "caps", 12);         PlayerStats::add("Ana", "grabs", 24);
    PlayerStats::add("Ana", "carrierkills", 9);  PlayerStats::add("Ana", "teamkills", 2);

    PlayerStats::add("Zed", "score", 1190);
    PlayerStats::add("Zed", "kills", 8);         PlayerStats::add("Zed", "deaths", 6);
    PlayerStats::add("Zed", "returns", 33);      PlayerStats::add("Zed", "pickups", 105);

    PlayerStats::add("[TR] Cat", "score", 900);
    PlayerStats::add("[TR] Cat", "kills", 4);    PlayerStats::add("[TR] Cat", "deaths", 7);
    PlayerStats::add("[TR] Cat", "assists", 15);

    PlayerStats::add("Bartholomew_The_Long_Named", "score", 2210);
    PlayerStats::add("Bartholomew_The_Long_Named", "kills", 1234);
    PlayerStats::add("Bartholomew_The_Long_Named", "deaths", 987);

    PlayerStats::add("i", "score", 5);
    StatSheet::redraw();
}
