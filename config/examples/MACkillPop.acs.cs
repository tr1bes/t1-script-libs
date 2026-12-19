// MACkillPop.acs.cs  -  a custom sound when you land a mid-air on the enemy flag carrier.
//
// Put this file in Modules, in place of the old MACkillPop.acs.cs.
//
//   $MACK::CarrierSound  played when your mid-air hits the enemy carrying your flag
//   $MACK::Sound         played for every other mid-air of yours ("" for no sound)
//
// To try it without a server (the first line pretends "Dummy" holds your flag):
//   $Match::Last[Team::Friendly()] = "Dummy";
//   Listen::feed(Client::getName(getManagerId()) @ " lands [ 57 meter ] mid-air on Dummy!");    the carrier sound
//   Listen::feed("You just hit a [ 49 meter ] mid-air on -|DF|- Link!");     the other wording

import("std.class");
import("std.match");
import("std.listen");
import("std.quiet");

$MACK::CarrierSound = "MACkill";
$MACK::Sound = "mk.getoverhere";

Class::create("MACK");

// the server says:   NAME lands [ 57 meter ] mid-air on VICTIM!
Listen::on("MACK", "{shooter} lands [ {meters} meter ] mid-air on {victim}", "onMidAir");

// another server words it from your side: "You just hit a [ 49 meter ] mid-air on -|DF|- Link!"
Listen::on("MACK", "You just hit a [ {meters} meter ] mid-air on {victim}", "onYourMidAir");

function MACK::onYourMidAir(%this, %meters, %victim)
{
    MACK::onMidAir(%this, Client::getName(getManagerId()), %meters, %victim);
}

function MACK::onMidAir(%this, %shooter, %meters, %victim)
{
    if (%shooter != Client::getName(getManagerId())) {
        return;                                   // somebody else's mid-air
    }
    %tilde = String::findSubStr(%victim, "~");                           // the server adds ~sound.wav
    if (%tilde != -1) {
        %victim = String::getSubStr(%victim, 0, %tilde);
    }
    %victim = String::getSubStr(%victim, 0, String::len(%victim) - 1);   // cut the "!"
    %sound = $MACK::Sound;
    if (%victim == Match::lastCarrier(Team::Friendly())) {
        %sound = $MACK::CarrierSound;
    }
    if (String::len(%sound) > 0) {
        Quiet::next("buysell");                    // drop the server's own buy/sell sound this once
        localSound(%sound);
    }
}


Obj::named("MACKApp", "MACK");
