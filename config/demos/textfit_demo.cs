// textfit_demo.cs  -  measure and fit text.
//
//   exec("demos\\textfit_demo.cs");
//   TextFitDemo::run();
//
// Pixel widths depend on the font, so this prints comparisons instead of numbers.

import("std.textfit");

function TextFitDemo::run()
{
    %long = "[TR] A very long player name";
    echo(Text::width("abc") > 0);                          // 1
    echo(Text::width(%long) > Text::width("abc"));         // 1

    %cut = Text::fit(%long, 90);
    echo(%cut);                                            // starts with "[TR] A very" and ends with "..."
    echo(Text::width(%cut) <= 90);                         // 1
    echo(Text::fit("Ana", 90));                            // Ana   (already fits, unchanged)
    echo(Text::fit(%long, 90, "~"));                       // same text cut, ending with ~

    %wrapped = Text::wrap("one two three four five six seven eight nine ten", 80);
    echo(%wrapped);                                        // several lines, none wider than 80 pixels
}
