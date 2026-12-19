// help_demo.cs  -  look things up from inside the game.
//
//   exec("demos\\help_demo.cs");
//   HelpDemo::run();

import("std.help");

function HelpDemo::run()
{
    Help::libs();                    // every library with a one-line title
    Help::lib("std.pile");           // its functions
    Help::fn("Pile::push");          // what one does, with an example
    Help::find("cooldown");          // search by word
}
