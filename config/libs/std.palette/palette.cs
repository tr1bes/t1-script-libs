// palette.cs  -  a command palette: press a key, type a few letters, press Enter.
//
//   import("std.palette");
//   Palette::add("Reload HUD", "MyMod::reload");                 // MyMod::reload(arg)
//   Palette::add("Set night mode", "MyMod::mode", "night", "Mode");   // text, function, arg, group
//   Palette::bind("p");                                          // the key that opens it
//   Palette::open();  Palette::close();  Palette::toggle();      // or open it from your own code
//   Palette::clear();                                            // forget every command
//
// The box lists your commands. Click the text box and type: only the commands with those letters
// in their name or group show (capitals do not matter) and the first one is picked. Enter runs the
// picked command and closes the palette; clicking a line runs that line. Esc gives the keys back to
// the game; the palette stays open until you run something or call Palette::close().
//
// Needs std.hud (a drawn list and text box) and std.menu (for the key).

function Palette::make()
{
    %p = Obj::named("PaletteApp", "HudPanel", 240, 60, 340, 200, 2);
    HudPanel::setTitle(%p, "Command palette");
    %g = Obj::named("PaletteGrid", "HudGrid", %p, 14, 31, 312, 8);
    if (Obj::get(%g, "cols") == 0) {
        Obj::set(%g, "noHead", 1);
        HudGrid::addColumn(%g, "Command", 215, "left");
        HudGrid::addColumn(%g, "Group", 86, "right");
        HudGrid::setSortable(%g, 0);
        %f = HudGrid::addFilter(%g);
        HudInput::onChange(%f, "Palette::typed", "");
        HudInput::onEnter(%f, "Palette::entered", "");
        HudGrid::onClickRow(%g, "Palette::clicked", "");
    }
    $Palette::Panel = %p;
    $Palette::Grid = %g;
    $Palette::Box = Obj::get(%g, "filterBox");
}

// add a command: the text shown, the function to run (called as Function(arg)), its argument and an
// optional group name shown at the right
function Palette::add(%text, %fn, %arg, %group)
{
    Palette::make();
    %n = $Palette::N + 0;
    $Palette::Fn[%n] = %fn;
    $Palette::Arg[%n] = %arg;
    $Palette::N = %n + 1;
    HudGrid::addRow($Palette::Grid, %text, %group);
}

function Palette::clear()
{
    Palette::make();
    $Palette::N = 0;
    HudGrid::clear($Palette::Grid);
}

function Palette::open()
{
    Palette::make();
    HudInput::set($Palette::Box, "");
    HudGrid::setFilter($Palette::Grid, "");
    Palette::pickFirst();
    HudPanel::show($Palette::Panel);
    cursorOn(MainWindow);
    $Palette::Open = 1;
}

function Palette::close()
{
    if ($Palette::Open == 1) {
        $Palette::Open = 0;
        HudPanel::hide($Palette::Panel);
        cursorOff(MainWindow);
    }
}

function Palette::toggle()
{
    if ($Palette::Open == 1) {
        Palette::close();
    }
    else {
        Palette::open();
    }
}

// bind a key that opens and closes it
function Palette::bind(%key)
{
    KeyMenu::bindKey(%key, "Palette::toggle();");
}

// the first command that shows becomes the picked one
function Palette::pickFirst()
{
    %g = $Palette::Grid;
    if (HudGrid::shown(%g) > 0) {
        HudGrid::select(%g, $HudGrid::Order[%g @ "_0"]);
    }
    else {
        HudGrid::select(%g, -1);
    }
}

function Palette::typed(%arg, %text)
{
    HudGrid::setFilter($Palette::Grid, %text);
    Palette::pickFirst();
}

function Palette::entered(%arg, %text)
{
    %row = HudGrid::selected($Palette::Grid);
    if (%row >= 0) {
        Palette::run(%row);
    }
}

function Palette::clicked(%arg, %row)
{
    Palette::run(%row);
}

function Palette::run(%row)
{
    %fn = $Palette::Fn[%row];
    %arg = $Palette::Arg[%row];
    Palette::close();
    if (String::len(%fn) > 0) {
        Fn::call(%fn, %arg);
    }
}
