// BreakReminder.acs.cs  -  after two hours of play, dim the screen and ask if you want a break.
// Yes puts you in observer mode; No lets you play on and asks again in two hours.
// Needs the libraries (import is in autoexec) and the HUD manager.

import("std.break");

Break::every(120);
