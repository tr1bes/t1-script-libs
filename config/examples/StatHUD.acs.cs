// StatHUD.acs.cs  -  the stat sheet, rewritten with the libraries.
//
// It looks the same as the original (the same centerprint, columns, team blocks
// and highlighted name) and reads the same $Collector:: numbers. Only the work
// around them is done by the libraries:
//
//   original                                  now
//   ----------------------------------------  ---------------------------------------
//   8 Event::Attach lines + 4 handlers        one list of events, one redraw function
//   Stack "playerlist", getClientByName       Roster::onTeam(team)
//   Stack::Freeze / Reset / GetNext           (not needed)
//   hand-written bubble sort                  Map::sortByValue
//   16 headerPixelSize lines, 12-argument     one line per column (header, width, what
//   TabList(...) call                         to show) in StatHUD::columns()
//   pixel widths with Font::getStringPixel..  Text::width and Text::fit
//   idle timestamps (computed, never shown)   dropped
//
// Load it from autoexec.cs AFTER lib.cs (the import system) and your Collector.
//
//   exec("examples\\StatHUD.acs.cs");
//
// Your key binds keep working: StatHUD::Show() and StatHUD::Hide() are still here,
// and so is $StatHUD::StatSheetVisible.
//
// To try it without a server:
//   StatHUD::fake();        three made-up players and their numbers
//   StatHUD::Show();        shows the sheet, or prints it if $StatHUD::Echo = 1;
//   StatHUD::Hide();

import("std.class");
import("std.events");
import("std.roster");
import("std.map");
import("std.list");
import("std.textfit");

// ------------------------------------------------------------
// The columns. One line each: header, width (in tab stops), what to show.
//   "name"   the player's name
//   "kd"     kills/deaths (add a weapon to get just that weapon: "Disc")
//   others   a plain number from $Collector::<what>[name]
// ------------------------------------------------------------

function StatHUD::column(%head, %tabs, %what, %weapon)
{
    %i = $StatHUD::ColCount;
    $StatHUD::Head[%i] = %head;
    $StatHUD::Tabs[%i] = %tabs;
    $StatHUD::What[%i] = %what;
    $StatHUD::Weapon[%i] = %weapon;
    $StatHUD::ColCount = %i + 1;
}

function StatHUD::columns()
{
    $StatHUD::ColCount = 0;
    StatHUD::column("Name",    17, "name");
    StatHUD::column("Rating",   6, "Score");
    StatHUD::column("K/D",      4, "kd");
    StatHUD::column("CKs",      4, "CarrierKills");
    StatHUD::column("Returns",  5, "Returns");
    StatHUD::column("Caps",     4, "Caps");
    StatHUD::column("Assists",  5, "Assists");
    StatHUD::column("Grabs",    4, "Grabs");
    StatHUD::column("Pickups",  5, "Pickups");
    StatHUD::column("Disc",     4, "kd", "Disc");
    StatHUD::column("Nade",     4, "kd", "Explosive");
    StatHUD::column("Chain",    4, "kd", "Chaingun");
}

StatHUD::columns();

// ------------------------------------------------------------
// Building the text
// ------------------------------------------------------------

function StatHUD::number(%n)
{
    if (String::len(%n) == 0) {
        return 0;
    }
    return %n;
}

function StatHUD::pair(%kills, %deaths)
{
    return StatHUD::number(%kills) @ "/" @ StatHUD::number(%deaths);
}

// the number behind one plain column
function StatHUD::value(%what, %name)
{
    if (%what == "Score")        { return $Collector::Score[%name]; }
    if (%what == "CarrierKills") { return $Collector::CarrierKills[%name]; }
    if (%what == "Returns")      { return $Collector::Returns[%name]; }
    if (%what == "Caps")         { return $Collector::Caps[%name]; }
    if (%what == "Assists")      { return $Collector::Assists[%name]; }
    if (%what == "Grabs")        { return $Collector::Grabs[%name]; }
    if (%what == "Pickups")      { return $Collector::Pickups[%name]; }
    return "";
}

// what to print in column %i for this player
function StatHUD::cell(%i, %name)
{
    %what = $StatHUD::What[%i];
    %weapon = $StatHUD::Weapon[%i];
    if (%what == "name") {
        return %name;
    }
    if (%what == "kd") {
        if (String::len(%weapon) == 0) {
            return StatHUD::pair($Collector::Kills[%name], $Collector::Deaths[%name]);
        }
        return StatHUD::pair($Collector::Kills[%name, %weapon], $Collector::Deaths[%name, %weapon]);
    }
    if (%what == "Score") {
        return StatHUD::value(%what, %name);
    }
    return StatHUD::number(StatHUD::value(%what, %name));
}

// tab an item over so it fills its column
function StatHUD::tabItem(%i, %text)
{
    %sw = Text::width(" ") * 3;                      // how wide a tab is (as in SimGui::TextFormat)
    %colpx = $StatHUD::Tabs[%i] * %sw;
    if (%i == 0) {
        %text = Text::fit(%text, %colpx - %sw);      // a long name is cut instead of breaking the columns
    }
    %diff = %colpx - Text::width(%text);
    %tabs = floor((%diff + %sw - 1) / %sw);
    if (%i == 0) {
        %text = String::escapeFormatting(%text);     // the name may contain < characters
    }
    return %text @ String::Dup("\t", %tabs);
}

// one line: the header (%name empty) or one player
function StatHUD::line(%name)
{
    %text = "\t\t\t\t";
    if (String::len(%name) > 0 && Str::eq(%name, Client::GetName(getManagerId()))) {
        %text = %text @ "<f3>";                      // highlight our own name
    }
    else {
        %text = %text @ "<f1>";
    }
    for (%i = 0; %i < $StatHUD::ColCount; %i++) {
        if (String::len(%name) == 0) {
            %text = %text @ StatHUD::tabItem(%i, $StatHUD::Head[%i]);
        }
        else {
            %text = %text @ StatHUD::tabItem(%i, StatHUD::cell(%i, %name));
        }
    }
    return %text @ "\n";
}

// the rows for one team, best rating first
function StatHUD::team(%team)
{
    %names = Roster::onTeam(%team);
    %scores = Map::create();
    %n = List::size(%names);
    for (%i = 0; %i < %n; %i++) {
        %name = List::get(%names, %i);
        Map::set(%scores, %name, StatHUD::number($Collector::Score[%name]));
    }
    Map::sortByValue(%scores);

    %text = "";
    for (%i = 0; %i < %n; %i++) {
        %text = %text @ StatHUD::line(Map::keyAt(%scores, %i));
    }
    List::destroy(%names);
    Map::destroy(%scores);
    return %text;
}

// the whole sheet as text
function StatHUD::text()
{
    %text = StatHUD::line("") @ "\n";
    for (%team = -1; %team <= 1; %team++) {
        %text = %text @ StatHUD::team(%team) @ "\n";
    }
    return %text;
}

// ------------------------------------------------------------
// Showing it. These two keep the names your key binds already use.
// ------------------------------------------------------------

function StatHUD::Show()
{
    $StatHUD::StatSheetVisible = true;
    %text = StatHUD::text();
    if ($StatHUD::Echo == 1) {
        echo(%text);
        return;
    }
    remoteCP(2048, %text, 100);
}

function StatHUD::Hide()
{
    $StatHUD::StatSheetVisible = false;
    if ($StatHUD::Echo != 1) {
        remoteCP(2048, '', 0);
    }
}

// ------------------------------------------------------------
// Keeping it up to date while it is showing
// ------------------------------------------------------------

Class::create("StatHudApp");

function StatHudApp::init(%this)
{
    Obj::Event(%this, "onClientDied", "StatHudApp::redraw");
    Obj::Event(%this, "onClientKilled", "StatHudApp::redraw");
    Obj::Event(%this, "onClientTeamKilled", "StatHudApp::redraw");
    Obj::Event(%this, "onClientSuicided", "StatHudApp::redraw");
    Obj::Event(%this, "onFlagUpdate", "StatHudApp::redraw");
    Obj::Event(%this, "onRosterChanged", "StatHudApp::redraw");     // someone joined, left or changed team
}

function StatHudApp::redraw(%this)
{
    if ($StatHUD::StatSheetVisible) {
        StatHUD::Show();
    }
}

Obj::named("StatHudAppInstance", "StatHudApp");

// ------------------------------------------------------------
// Testing without a server
// ------------------------------------------------------------

// three made-up players on two teams, with numbers like the Collector's
function StatHUD::fake()
{
    Map::set(Roster::map(), "Ana", 0);
    Map::set(Roster::map(), "Zed", 0);
    Map::set(Roster::map(), "[TR] Cat", 1);

    $Collector::Score["Ana"] = 1480;
    $Collector::Kills["Ana"] = 12;      $Collector::Deaths["Ana"] = 3;
    $Collector::Caps["Ana"] = 2;        $Collector::Grabs["Ana"] = 4;
    $Collector::Kills["Ana", "Disc"] = 9;   $Collector::Deaths["Ana", "Disc"] = 2;

    $Collector::Score["Zed"] = 1190;
    $Collector::Kills["Zed"] = 8;       $Collector::Deaths["Zed"] = 6;
    $Collector::Returns["Zed"] = 3;

    $Collector::Score["[TR] Cat"] = 900;
    $Collector::Kills["[TR] Cat"] = 4;  $Collector::Deaths["[TR] Cat"] = 7;
    $Collector::Assists["[TR] Cat"] = 5;
}
