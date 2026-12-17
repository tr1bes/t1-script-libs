// stats_hud_demo.cs  -  a small ranked kills/deaths panel.
//
// Uses std.class, std.lifecycle, std.events, std.map and std.hud. Events are
// hooked with Obj::Event inside init, so no Class::use is needed. It needs your
// HUD manager script (the one with Hud::New) to be loaded first.
//
//   exec("stats_hud_demo.cs");
//   StatsHudDemo::fake();     // see the panel with made-up players, no server needed
//   StatsHudDemo::run();      // run it for real; it follows the game's events
//
// The panel lists players by kills, highest first, as  name  kills/deaths.
// Your own name is highlighted. Kills come from onClientKilled and deaths from
// onClientDied, because the game fires onClientDied for every death (kills,
// team kills and suicides). The list resets when a match starts or you connect.
//
// Safe to run again while you fix it: the functions are redefined every time (so
// your changes apply to the running panel), and Obj::named makes sure the panel
// and its label are created and added to playGui only once. Run
// StatsHudDemo::stop() then StatsHudDemo::run() if you change how the panel is
// built (its size or position).
//
// If you load this from autoexec (before the game screen exists) do not call
// StatsHud::attach; the HUD manager adds the panel when the play screen opens.

exec("libs\\lib.cs");
import("std.class");
import("std.lifecycle");
import("std.events");
import("std.map");
import("std.hud");

$StatsHud::Rows = 8;

Class::create("StatsHud");

// Obj::new("StatsHud", x, y)
function StatsHud::init(%this, %x, %y)
{
    // Safe-mode maps: player names can contain spaces and brackets.
    Obj::set(%this, "kills", Map::create());
    Obj::set(%this, "deaths", Map::create());

    %panel = Obj::named("StatsHudPanel", "HudPanel", %x, %y, 200, 130, 1);
    %label = Obj::named("StatsHudText", "HudLabel", %panel, 6, 4, 188, 124);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "label", %label);

    // Hook the game events. With no function named, the method that is named after
    // the event is called; reset is named explicitly and used for three events.
    Obj::Event(%this, "onConnect", "StatsHud::reset");
    Obj::Event(%this, "onMatchStart", "StatsHud::reset");
    Obj::Event(%this, "onMissionChange", "StatsHud::reset");
    Obj::Event(%this, "onClientJoin");
    Obj::Event(%this, "onClientKilled");
    Obj::Event(%this, "onClientDied");

    StatsHud::refresh(%this);
}

function StatsHud::onDestroy(%this)
{
    Map::destroy(Obj::get(%this, "kills"));
    Map::destroy(Obj::get(%this, "deaths"));
    Obj::destroy(Obj::get(%this, "label"));
    Obj::destroy(Obj::get(%this, "panel"));
}

// Add the panel to the play screen now (only when created during a game).
function StatsHud::attach(%this)
{
    HudPanel::attach(Obj::get(%this, "panel"));
}

// Make sure a player is on the list, even with no kills yet.
function StatsHud::ensure(%this, %cl)
{
    %name = Client::getName(%cl);
    %kills = Obj::get(%this, "kills");
    if (!Map::has(%kills, %name)) {
        Map::set(%kills, %name, 0);
    }
}

// Start over with everyone who is in the game right now.
function StatsHud::reset(%this)
{
    Map::clear(Obj::get(%this, "kills"));
    Map::clear(Obj::get(%this, "deaths"));
    for (%cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl)) {
        StatsHud::ensure(%this, %cl);
    }
    StatsHud::refresh(%this);
}

// Redraw the panel text.
function StatsHud::refresh(%this)
{
    %kills = Obj::get(%this, "kills");
    %deaths = Obj::get(%this, "deaths");
    %me = Client::GetName(getManagerId());

    Map::sortByValue(%kills);

    %text = HudText::color(2) @ "Player    K/D\n";
    %n = Map::size(%kills);
    if (%n > $StatsHud::Rows) {
        %n = $StatsHud::Rows;
    }
    for (%i = 0; %i < %n; %i++) {
        %name = Map::keyAt(%kills, %i);
        %k = Map::valueAt(%kills, %i);
        %d = Map::getOr(%deaths, %name, 0);

        if (Str::eq(%name, %me)) {
            %color = 3;
        }
        else {
            %color = 1;
        }
        %text = %text @ HudText::color(%color) @ HudText::escape(%name) @ "  " @ %k @ "/" @ %d @ "\n";
    }
    HudLabel::setText(Obj::get(%this, "label"), %text);
}

// ---- events -------------------------------------------------------------

function StatsHud::onClientJoin(%this, %cl)
{
    StatsHud::ensure(%this, %cl);
    StatsHud::refresh(%this);
}

function StatsHud::onClientKilled(%this, %killer, %victim, %damageType)
{
    StatsHud::ensure(%this, %killer);
    Map::incr(Obj::get(%this, "kills"), Client::getName(%killer));
    // no redraw here: onClientDied always follows
}

function StatsHud::onClientDied(%this, %victim)
{
    StatsHud::ensure(%this, %victim);
    Map::incr(Obj::get(%this, "deaths"), Client::getName(%victim));
    StatsHud::refresh(%this);
}

// ---- demo helpers -------------------------------------------------------

function StatsHudDemo::run()
{
    if (Obj::isLoaded("StatsHudApp")) {
        return Obj::find("StatsHudApp");
    }
    %s = Obj::named("StatsHudApp", "StatsHud", 440, 8);
    StatsHud::attach(%s);
    return %s;
}

// Fill the panel with made-up players (no server needed).
function StatsHudDemo::fake()
{
    %s = StatsHudDemo::run();
    %k = Obj::get(%s, "kills");
    %d = Obj::get(%s, "deaths");

    Map::set(%k, "Zed", 5);        Map::set(%d, "Zed", 2);
    Map::set(%k, "Ana", 7);        Map::set(%d, "Ana", 1);
    Map::set(%k, "Bob", 3);        Map::set(%d, "Bob", 4);
    Map::set(%k, "[TR] Cat", 1);   Map::set(%d, "[TR] Cat", 0);
    StatsHud::refresh(%s);
    // expected, top to bottom: Ana 7/1, Zed 5/2, Bob 3/4, [TR] Cat 1/0
}

function StatsHudDemo::stop()
{
    if (Obj::isLoaded("StatsHudApp")) {
        Obj::destroy(Obj::find("StatsHudApp"));
    }
}
