// FlagToast.acs.cs  -  a toast on screen when a flag is captured.
// Needs the libraries (import is in autoexec) and the HUD manager, because toast uses a HUD box.
// Safe to run again: the same rule is never added twice.

import("std.when");

// the toast box is 300 wide by default and cuts long text; this must be set before the first toast
$Toast::Width = 440;
$Toast::Lines = 1;       // one line is enough here

// {player} is who captured it, {team} is the team whose flag it was
//When::onFlagCap("toast", "{player} captured the {team} flag");

When::onFlagCap("run", "FlagToast::onCap");

function FlagToast::onCap(%player, %team)
{
    Toast::show(%player @ " captured the " @ %team @ " flag");
    Toast::show("Nice one!", 3);
}