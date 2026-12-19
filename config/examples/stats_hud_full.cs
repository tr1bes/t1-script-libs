// stats_hud_full.cs  -  the full version of the ranked kills/deaths panel.
// (stats_hud.cs is the short one; start there.)
//
// Uses std.class, std.events, std.map and std.hud. Events are
// hooked with Obj::Event inside init, so no Class::use is needed. It needs your
// HUD manager script (the one with Hud::New) to be loaded first.
//
//   exec("examples\\stats_hud_full.cs");
//   StatsHudFullDemo::fake();     // see the panel with made-up players, no server needed
//   StatsHudFullDemo::run();      // run it for real; it follows the game's events
//
// The panel lists players by kills, highest first, as  name  kills/deaths.
// Your own name is highlighted. Kills come from onClientKilled and deaths from
// onClientDied, because the game fires onClientDied for every death (kills,
// team kills and suicides). The list resets when a match starts or you connect.
//
// Safe to run again while you fix it: the functions are redefined every time (so
// your changes apply to the running panel), and Obj::named makes sure the panel
// and its label are created and added to playGui only once. Run
// StatsHudFullDemo::stop() then StatsHudFullDemo::run() if you change how the panel is
// built (its size or position).
//
// If you load this from autoexec (before the game screen exists) do not call
// StatsHudFull::attach; the HUD manager adds the panel when the play screen opens.

import("std.class");
import("std.events");
import("std.map");
import("std.hud");

$StatsHudFull::Rows = 8;

Class::create("StatsHudFull");

// Obj::new("StatsHudFull", x, y)
function StatsHudFull::init(%this, %x, %y)
{
    // Safe-mode maps: player names can contain spaces and brackets.
    Obj::set(%this, "kills", Map::create());
    Obj::set(%this, "deaths", Map::create());

    Obj::set(%this, "box", Obj::named("StatsHudFullBox", "HudBox", %x, %y, 240, 160));
    HudBox::setTitle(Obj::get(%this, "box"), "Kills / deaths");
    // a second column of text, so the numbers line up (spaces do not: the font is not fixed width)
    Obj::set(%this, "kd", Obj::named("StatsHudFullKD", "HudLabel", Obj::get(Obj::get(%this, "box"), "panel"), 170, 28, 56, 118));

    // Hook the game events. With no function named, the method that is named after
    // the event is called; reset is named explicitly and used for three events.
    Obj::Event(%this, "onConnect", "StatsHudFull::reset");
    Obj::Event(%this, "onMatchStart", "StatsHudFull::reset");
    Obj::Event(%this, "onMissionChange", "StatsHudFull::reset");
    Obj::Event(%this, "onClientJoin");
    Obj::Event(%this, "onClientKilled");
    Obj::Event(%this, "onClientDied");

    StatsHudFull::refresh(%this);
}

function StatsHudFull::onDestroy(%this)
{
    Map::destroy(Obj::get(%this, "kills"));
    Map::destroy(Obj::get(%this, "deaths"));
    Obj::destroy(Obj::get(%this, "box"));
}

// Add the panel to the play screen now (only when created during a game).
function StatsHudFull::attach(%this)
{
    HudBox::attach(Obj::get(%this, "box"));
}

// Make sure a player is on the list, even with no kills yet.
function StatsHudFull::ensure(%this, %cl)
{
    %name = Client::getName(%cl);
    %kills = Obj::get(%this, "kills");
    if (!Map::has(%kills, %name)) {
        Map::set(%kills, %name, 0);
    }
}

// Start over with everyone who is in the game right now.
function StatsHudFull::reset(%this)
{
    Map::clear(Obj::get(%this, "kills"));
    Map::clear(Obj::get(%this, "deaths"));
    for (%cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl)) {
        StatsHudFull::ensure(%this, %cl);
    }
    StatsHudFull::refresh(%this);
}

// Redraw the panel text.
function StatsHudFull::refresh(%this)
{
    %kills = Obj::get(%this, "kills");
    %deaths = Obj::get(%this, "deaths");
    %me = Client::GetName(getManagerId());

    Map::sortByValue(%kills);

    %text = HudText::color(2) @ "Player\n";
    %kd = HudText::color(2) @ "K/D\n";
    %n = Map::size(%kills);
    if (%n > $StatsHudFull::Rows) {
        %n = $StatsHudFull::Rows;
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
        %text = %text @ HudText::color(%color) @ HudText::escape(%name) @ "\n";
        %kd = %kd @ HudText::color(%color) @ %k @ "/" @ %d @ "\n";
    }
    HudBox::setText(Obj::get(%this, "box"), %text);
    HudLabel::setText(Obj::get(%this, "kd"), %kd);
}

// ---- events -------------------------------------------------------------

function StatsHudFull::onClientJoin(%this, %cl)
{
    StatsHudFull::ensure(%this, %cl);
    StatsHudFull::refresh(%this);
}

function StatsHudFull::onClientKilled(%this, %killer, %victim, %damageType)
{
    StatsHudFull::ensure(%this, %killer);
    Map::incr(Obj::get(%this, "kills"), Client::getName(%killer));
    // no redraw here: onClientDied always follows
}

function StatsHudFull::onClientDied(%this, %victim)
{
    StatsHudFull::ensure(%this, %victim);
    Map::incr(Obj::get(%this, "deaths"), Client::getName(%victim));
    StatsHudFull::refresh(%this);
}

// ---- demo helpers -------------------------------------------------------

function StatsHudFullDemo::run()
{
    if (Obj::isLoaded("StatsHudFullApp")) {
        // running it again starts over: clear the list (then add the players who are
        // connected now) and bring back a box closed with the x
        %s = Obj::find("StatsHudFullApp");
        StatsHudFull::reset(%s);
        HudBox::show(Obj::get(%s, "box"));
        return %s;
    }
    %s = Obj::named("StatsHudFullApp", "StatsHudFull", 440, 8);
    StatsHudFull::attach(%s);
    return %s;
}

// Fill the panel with made-up players (no server needed).
function StatsHudFullDemo::fake()
{
    %s = StatsHudFullDemo::run();
    %k = Obj::get(%s, "kills");
    %d = Obj::get(%s, "deaths");

    Map::set(%k, "Zed", 5);        Map::set(%d, "Zed", 2);
    Map::set(%k, "Ana", 7);        Map::set(%d, "Ana", 1);
    Map::set(%k, "Bob", 3);        Map::set(%d, "Bob", 4);
    Map::set(%k, "[TR] Cat", 1);   Map::set(%d, "[TR] Cat", 0);
    StatsHudFull::refresh(%s);
    // expected, top to bottom: Ana 7/1, Zed 5/2, Bob 3/4, [TR] Cat 1/0
}

function StatsHudFullDemo::stop()
{
    if (Obj::isLoaded("StatsHudFullApp")) {
        Obj::destroy(Obj::find("StatsHudFullApp"));
    }
}
