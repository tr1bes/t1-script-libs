// break_demo.cs  -  the "take a break?" box.
//
//   exec("demos\break_demo.cs");
//   BreakDemo::run();
//
// Dims the screen and shows the question in a framed box in the middle. Click No (or the x)
// to close it. Click Yes to be put in observer mode, as the game's Options > Change Teams >
// Observer would. It needs to be in a game you are on a team in, and the HUD manager.
// It also starts the reminder: after 120 minutes it would ask again by itself.

import("std.break");

function BreakDemo::run()
{
    Break::every(120);
    Break::ask();
}
