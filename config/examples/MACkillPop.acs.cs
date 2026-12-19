// MACkillPop.acs.cs  -  a custom sound when you land a mid-air on the enemy flag carrier.
//
// Put this file in Modules, in place of the old MACkillPop.acs.cs.
//
//   $MACK::CarrierSound  played when your mid-air hits the enemy carrying your flag
//   $MACK::Sound         played for every other mid-air of yours ("" for no sound)
//
// To try it without a server (the first line pretends "Dummy" holds your flag):
//   $Match::Last[Team::Friendly()] = "Dummy";
//   Matcher::feed($PCFG::Name @ " lands [ 57 meter ] mid-air on Dummy!");    the carrier sound

import("std.class");
import("std.match");
import("std.matcher");

$MACK::CarrierSound = "MACkill";
$MACK::Sound = "mk.getoverhere";

Class::create("MACK");

// the server says:   NAME lands [ 57 meter ] mid-air on VICTIM!
Matcher::add("MACK", "{shooter} lands [ {meters} meter ] mid-air on {victim}", "onMidAir");

function MACK::onMidAir(%this, %shooter, %meters, %victim)
{
    if (%shooter != $PCFG::Name) {
        return;                                   // somebody else's mid-air
    }
    %victim = String::getSubStr(%victim, 0, String::len(%victim) - 1);   // cut the "!"
    %sound = $MACK::Sound;
    if (%victim == Match::lastCarrier(Team::Friendly())) {
        %sound = $MACK::CarrierSound;
    }
    if (String::len(%sound) > 0) {
        Schedule::Cancel("localSound(\"C_BuySell\");");      // the game's own buy/sell sound
        localSound(%sound);
    }
}

Obj::named("MACKApp", "MACK");
