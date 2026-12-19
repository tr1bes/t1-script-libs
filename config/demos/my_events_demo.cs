// my_events_demo.cs  -  kills that are about you: onMyKill, onMyTeamKill, onMyDeath, onMySuicide.
//
//   exec("demos\\my_events_demo.cs");
//   MyEventsDemo::run();
//
// No server needed: client 5 stands in for you, and the kills are fired by hand.

import("std.class");
import("std.events");

Class::create("MyEventsDemo");

function MyEventsDemo::init(%this)
{
    Obj::Event(%this, "onMyKill");
    Obj::Event(%this, "onMyTeamKill");
    Obj::Event(%this, "onMyDeath");
    Obj::Event(%this, "onMySuicide");
}

function MyEventsDemo::onMyKill(%this, %victim, %damageType) { echo("I killed " @ %victim @ " with " @ %damageType); }
function MyEventsDemo::onMyTeamKill(%this, %victim)          { echo("I team killed " @ %victim); }
function MyEventsDemo::onMyDeath(%this, %killer, %damageType){ echo(%killer @ " killed me with " @ %damageType); }
function MyEventsDemo::onMySuicide(%this)                    { echo("I killed myself"); }

function MyEventsDemo::run()
{
    Obj::named("MyEventsDemoApp", "MyEventsDemo");
    $GameEvents::Me = 5;
    GameEvents::fireClientKilled(5, 9, "Disc");      // I killed 9 with Disc
    GameEvents::fireClientKilled(9, 5, "Plasma");    // 9 killed me with Plasma
    GameEvents::fireClientTeamKilled(5, 7);          // I team killed 7
    GameEvents::fireClientTeamKilled(7, 5);          // 7 killed me with Team
    GameEvents::fireClientSuicided(5);               // I killed myself
    GameEvents::fireClientKilled(8, 9, "Disc");      // (nothing: not about me)
    $GameEvents::Me = "";
}
