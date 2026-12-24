// controls_test.cs  -  checks the HUD controls in the running game (they need the real GUI, so this is not part
// of selftest.cs). Every control a library provides should have checks here.
//
//   exec("tests\\controls_test.cs");
//   ControlsTest::run();
//
// It builds a hidden test panel and drives each control through its own functions (set, get, step, click
// handlers and callbacks): no mouse or keys are needed. The drawer is timed, so the answer comes about three
// seconds later. It can be run again in the same game: each run makes its own controls (named with the run
// number) and hides the test panels afterwards. A good run ends with:  Controls: N run, N passed, 0 failed
// Send me any FAIL lines.

$ControlsTest::Run = 0;
$ControlsTest::Fail = 0;

function ControlsTest::check(%name, %ok)
{
    $ControlsTest::Run++;
    if (%ok) {
        echo("  ok   " @ %name);
    }
    else {
        $ControlsTest::Fail++;
        echo("  FAIL " @ %name);
    }
}

// callbacks: remember what was called
function ControlsTest::cb(%arg, %a, %b, %c)
{
    $ControlsTest::Calls++;
    $ControlsTest::Arg = %arg;
    $ControlsTest::A = %a;
    $ControlsTest::B = %b;
    $ControlsTest::C = %c;
}

function ControlsTest::reset()
{
    $ControlsTest::Calls = 0;
    $ControlsTest::Arg = "";
    $ControlsTest::A = "";
    $ControlsTest::B = "";
    $ControlsTest::C = "";
}

function ControlsTest::run()
{
    $ControlsTest::Run = 0;
    $ControlsTest::Fail = 0;
    $ControlsTest::Gen = $ControlsTest::Gen + 1;         // new names every run, so a second run starts from fresh controls
    import("std.hud");
    import("std.hudlayout");
    import("std.palette");
    import("std.hudmenubar");
    import("std.huddock");
    import("std.hudwindow");
    import("std.hudchart");
    import("std.hudaccordion");
    import("std.toast");
    import("std.chattabs");
    import("std.hudmove");
    import("std.hudsize");
    import("std.hudtheme");
    import("std.hudstudio");
    %p = Obj::named("CtlTestPanel" @ $ControlsTest::Gen, "HudPanel", 20, 40, 300, 330, 2);
    HudPanel::setTitle(%p, "Control tests");
    ControlsTest::basics(%p);
    ControlsTest::inputs(%p);
    ControlsTest::pickers(%p);
    ControlsTest::tables(%p);
    ControlsTest::more(%p);
    ControlsTest::windows(%p);
    ControlsTest::chat();
    ControlsTest::move();
    ControlsTest::size();
    ControlsTest::theme();
    ControlsTest::studio();
    ControlsTest::parts();
    HudPanel::hide(%p);
    schedule("ControlsTest::finish();", 3);
}

// ---- panel, label, buttons, tabs, stack ----
function ControlsTest::basics(%p)
{
    echo("basics");
    // a title set while the panel is small is fitted again when the panel grows
    %tp = Obj::named("CtlTitlePanel" @ $ControlsTest::Gen, "HudPanel", 340, 40, 100, 80, 2);
    HudPanel::setTitle(%tp, "Model Viewer");
    ControlsTest::check("title cut on a small panel", Obj::get(%tp, "titleShown") != "Model Viewer");
    HudPanel::setSize(%tp, 300, 80);
    ControlsTest::check("title fitted again on resize", Obj::get(%tp, "titleShown") == "Model Viewer");
    ControlsTest::check("title box grows with the title", getWord(Control::getId(Obj::get(%tp, "name") @ "Tab").extent, 0) > 60);
    HudPanel::hide(%tp);
    %l = Obj::named("CtlLabel" @ $ControlsTest::Gen, "HudLabel", %p, 10, 30, 100, 16);
    HudLabel::setText(%l, "hello");
    ControlsTest::check("label text", HudLabel::getText(%l) == "hello");
    HudLabel::clear(%l);
    ControlsTest::check("label clear", HudLabel::getText(%l) == "");
    ControlsTest::check("text escape", HudText::escape("a<b") != "a<b");

    ControlsTest::reset();
    %b = Obj::named("CtlButton" @ $ControlsTest::Gen, "HudButton", %p, 10, 50, 80, 16);
    HudButton::setLabel(%b, "Go");
    HudButton::onClick(%b, "ControlsTest::cb", "btn");
    ControlsTest::check("button label", HudButton::getLabel(%b) == "Go");
    HudButton::click(%b);
    ControlsTest::check("button click", $ControlsTest::Calls == 1 && $ControlsTest::Arg == "btn");

    ControlsTest::reset();
    %x = Obj::named("CtlBox" @ $ControlsTest::Gen, "HudBoxButton", %p, 100, 50, 80, "Box");
    HudBoxButton::onClick(%x, "ControlsTest::cb", "box");
    HudBoxButton::click(%x, "Box");
    ControlsTest::check("box button click", $ControlsTest::Calls == 1 && $ControlsTest::Arg == "box" && $ControlsTest::A == "Box");
    HudBoxButton::setLabel(%x, "Other");
    ControlsTest::check("box button label", HudBoxButton::getLabel(%x) == "Other");

    ControlsTest::reset();
    %t = Obj::named("CtlTabs" @ $ControlsTest::Gen, "HudTabs", %p, 10, 72);
    %a = HudTabs::add(%t, "One");
    %c = HudTabs::add(%t, "Two");
    HudTabs::onSelect(%t, "ControlsTest::cb", "tabs");
    ControlsTest::check("tabs first current", HudTabs::current(%t) == "One");
    HudTabs::select(%t, "Two");
    ControlsTest::check("tabs select", HudTabs::current(%t) == "Two" && $ControlsTest::A == "Two");
    ControlsTest::check("tabs areas differ", %a != %c);

    %s = Obj::named("CtlStack" @ $ControlsTest::Gen, "HudStack", 10, 30, "down");
    ControlsTest::check("stack down first", HudStack::next(%s, 100, 20) == "10 30");
    ControlsTest::check("stack down second", HudStack::next(%s, 100, 20) == "10 56");
    %r = Obj::named("CtlRow" @ $ControlsTest::Gen, "HudStack", 10, 30, "across");
    HudStack::next(%r, 50, 20);
    ControlsTest::check("stack across", HudStack::next(%r, 50, 20) == "66 30");
    %f = Obj::named("CtlFlow" @ $ControlsTest::Gen, "HudStack", 0, 0, "flow", 120);
    HudStack::next(%f, 70, 20);
    ControlsTest::check("stack flow wraps", HudStack::next(%f, 70, 20) == "0 26");
}

// ---- slider, toggle, radio, input, select, list, stepper, segment ----
function ControlsTest::inputs(%p)
{
    echo("inputs");
    ControlsTest::reset();
    %s = Obj::named("CtlSlider" @ $ControlsTest::Gen, "HudSlider", %p, 10, 30, 150, "0 10");
    HudSlider::set(%s, 4);
    ControlsTest::check("slider set", HudSlider::get(%s) == 4);
    HudSlider::set(%s, 20);
    ControlsTest::check("slider clamps high", HudSlider::get(%s) == 10);
    HudSlider::set(%s, -5);
    ControlsTest::check("slider clamps low", HudSlider::get(%s) == 0);
    HudSlider::onChange(%s, "ControlsTest::cb", "sl");
    HudSlider::step(%s, 1);
    ControlsTest::check("slider step up", HudSlider::get(%s) > 0 && $ControlsTest::Calls >= 1);
    HudPanel::hide(%p);
    %gen = $HudKit::TickGen;
    HudPanel::show(%p);
    ControlsTest::check("showing a panel restarts the drag tick", $HudKit::TickGen == %gen + 1);
    HudPanel::show(%p);
    ControlsTest::check("showing it again does not", $HudKit::TickGen == %gen + 1);

    ControlsTest::reset();
    %t = Obj::named("CtlToggle" @ $ControlsTest::Gen, "HudToggle", %p, 10, 50, "Sound");
    HudToggle::onChange(%t, "ControlsTest::cb", "tg");
    ControlsTest::check("toggle starts off", HudToggle::get(%t) == 0);
    HudToggle::flip(%t);
    ControlsTest::check("toggle flip", HudToggle::get(%t) == 1 && $ControlsTest::A == 1);
    HudToggle::step(%t, -1);
    ControlsTest::check("toggle step off", HudToggle::get(%t) == 0);
    HudToggle::set(%t, 1);
    ControlsTest::check("toggle set", HudToggle::get(%t) == 1);

    ControlsTest::reset();
    %r = Obj::named("CtlRadio" @ $ControlsTest::Gen, "HudRadio", %p, 10, 70, 100);
    HudRadio::add(%r, "Red"); HudRadio::add(%r, "Green"); HudRadio::add(%r, "Blue");
    HudRadio::onChange(%r, "ControlsTest::cb", "rd");
    ControlsTest::check("radio first chosen", HudRadio::get(%r) == 0 && HudRadio::getLabel(%r) == "Red");
    HudRadio::clickAt(%r, 2);
    ControlsTest::check("radio click", HudRadio::get(%r) == 2 && HudRadio::getLabel(%r) == "Blue" && $ControlsTest::B == "Blue");
    HudRadio::step(%r, -1);
    ControlsTest::check("radio step", HudRadio::get(%r) == 1);
    HudRadio::set(%r, 0);
    ControlsTest::check("radio set", HudRadio::get(%r) == 0);

    ControlsTest::reset();
    %i = Obj::named("CtlInput" @ $ControlsTest::Gen, "HudInput", %p, 10, 130, 120);
    HudInput::set(%i, "abc");
    ControlsTest::check("input set and get", HudInput::get(%i) == "abc");
    HudInput::onChange(%i, "ControlsTest::cb", "in");
    HudInput::onEnter(%i, "ControlsTest::cb", "en");
    Control::setValue(Obj::get(%i, "name"), "abcd");
    HudInput::keyed(%i);
    ControlsTest::check("input change fires", $ControlsTest::Calls == 1 && $ControlsTest::A == "abcd" && $ControlsTest::Arg == "in");
    HudInput::keyed(%i);
    ControlsTest::check("input same text is quiet", $ControlsTest::Calls == 1);
    HudInput::setMax(%i, 4);
    HudInput::setNumbers(%i, 1);
    ControlsTest::check("input max and numbers", Control::getId(Obj::get(%i, "name")).maxStrLen == 4 && Control::getId(Obj::get(%i, "name")).numbersOnly == "True");

    ControlsTest::reset();
    %d = Obj::named("CtlSelect" @ $ControlsTest::Gen, "HudSelect", %p, 10, 160, 150, "Mode");
    HudSelect::add(%d, "Day"); HudSelect::add(%d, "Night"); HudSelect::add(%d, "Auto");
    HudSelect::onChange(%d, "ControlsTest::cb", "sel");
    ControlsTest::check("select first", HudSelect::get(%d) == "Day" && HudSelect::getIndex(%d) == 0);
    HudSelect::set(%d, "Night");
    ControlsTest::check("select set by text", HudSelect::getIndex(%d) == 1 && $ControlsTest::Calls == 0);
    HudSelect::step(%d, 1);
    ControlsTest::check("select step", HudSelect::get(%d) == "Auto" && $ControlsTest::B == 2);
    HudSelect::step(%d, 1);
    ControlsTest::check("select stops at end", HudSelect::get(%d) == "Auto");
    HudSelect::picked(%d, 0);
    ControlsTest::check("select picked", HudSelect::get(%d) == "Day" && $ControlsTest::A == "Day");

    ControlsTest::reset();
    %l = Obj::named("CtlList" @ $ControlsTest::Gen, "HudList", %p, 10, 190, 150, 70);
    HudList::add(%l, "Ana"); HudList::add(%l, "Bo"); HudList::add(%l, "Cy");
    HudList::onPick(%l, "ControlsTest::cb", "ls");
    ControlsTest::check("list count", HudList::count(%l) == 3);
    HudList::select(%l, 1);
    ControlsTest::check("list select", HudList::getIndex(%l) == 1 && HudList::get(%l) == "Bo");
    HudGrid::pick(Obj::get(%l, "grid"), 2);
    ControlsTest::check("list picked fires", $ControlsTest::A == "Cy" && $ControlsTest::B == 2);
    HudList::clear(%l);
    ControlsTest::check("list clear", HudList::count(%l) == 0 && HudList::getIndex(%l) == -1);

    ControlsTest::reset();
    %st = Obj::named("CtlStep" @ $ControlsTest::Gen, "HudStepper", %p, 10, 270, 100);
    HudStepper::setRange(%st, 0, 3, 1);
    HudStepper::onChange(%st, "ControlsTest::cb", "st");
    HudStepper::set(%st, 5);
    ControlsTest::check("stepper clamps", HudStepper::get(%st) == 3 && $ControlsTest::Calls == 0);
    HudStepper::step(%st, -1);
    ControlsTest::check("stepper minus fires", HudStepper::get(%st) == 2 && $ControlsTest::A == 2);
    HudStepper::clicked(%st @ " 1", "");
    HudStepper::clicked(%st @ " 1", "");
    ControlsTest::check("stepper stops at max", HudStepper::get(%st) == 3 && $ControlsTest::Calls == 2);

    ControlsTest::reset();
    %sg = Obj::named("CtlSeg" @ $ControlsTest::Gen, "HudSegment", %p, 130, 270, 50);
    HudSegment::add(%sg, "A"); HudSegment::add(%sg, "B"); HudSegment::add(%sg, "C");
    HudSegment::onChange(%sg, "ControlsTest::cb", "sg");
    HudSegment::step(%sg, -1);
    ControlsTest::check("segment stays at start", HudSegment::get(%sg) == 0 && $ControlsTest::Calls == 0);
    HudSegment::step(%sg, 1);
    ControlsTest::check("segment step", HudSegment::get(%sg) == 1 && $ControlsTest::B == "B");
    HudSegment::clickAt(%sg @ " 2", "");
    ControlsTest::check("segment click", HudSegment::get(%sg) == 2 && HudSegment::getLabel(%sg) == "C");
    HudSegment::set(%sg, "A");
    ControlsTest::check("segment set by label", HudSegment::get(%sg) == 0);
}

// ---- pad, dial, color, bar, graph, click map, split, chart ----
function ControlsTest::pickers(%p)
{
    echo("pickers");
    ControlsTest::reset();
    %pad = Obj::named("CtlPad" @ $ControlsTest::Gen, "HudPad", %p, 10, 30, 100, 100);
    HudPad::setRange(%pad, "0 10", "0 10");
    HudPad::onChange(%pad, "ControlsTest::cb", "pad");
    HudPad::set(%pad, 5, 7);
    ControlsTest::check("pad set", HudPad::getX(%pad) == 5 && HudPad::getY(%pad) == 7);
    %x = HudPad::getX(%pad);
    HudPad::step(%pad, 1);
    ControlsTest::check("pad step right", HudPad::getX(%pad) > %x && $ControlsTest::Calls >= 1);

    ControlsTest::reset();
    %dl = Obj::named("CtlDial" @ $ControlsTest::Gen, "HudDial", %p, 130, 30, "0 100");
    HudDial::setLabel(%dl, "Vol");
    HudDial::onChange(%dl, "ControlsTest::cb", "dl");
    HudDial::set(%dl, 50);
    ControlsTest::check("dial set", HudDial::get(%dl) == 50);
    HudDial::step(%dl, 1);
    ControlsTest::check("dial step up", HudDial::get(%dl) > 50 && $ControlsTest::Calls >= 1);
    HudDial::set(%dl, 500);
    ControlsTest::check("dial clamps", HudDial::get(%dl) == 100);

    ControlsTest::reset();
    %c = Obj::named("CtlColor" @ $ControlsTest::Gen, "HudColor", %p, 10, 140);
    HudColor::onChange(%c, "ControlsTest::cb", "co");
    HudColor::set(%c, "#ff0000");
    ControlsTest::check("color hex", HudColor::hex(%c) == "ff0000" || HudColor::hex(%c) == "FF0000");
    ControlsTest::check("color get", getWord(HudColor::get(%c), 0) == 1 && getWord(HudColor::get(%c), 1) == 0);
    ControlsTest::check("color rgb", HudColor::rgb(0, 1, 1) != "");
    HudColor::step(%c, 1);
    ControlsTest::check("color step changes it", HudColor::hex(%c) != "ff0000" && HudColor::hex(%c) != "FF0000");

    %b = Obj::named("CtlBar" @ $ControlsTest::Gen, "HudBar", %p, 10, 250, 120, 12);
    HudBar::set(%b, 60);
    ControlsTest::check("bar set and get", HudBar::get(%b) == 60);
    HudBar::setRange(%b, "0 10");
    HudBar::set(%b, 50);
    ControlsTest::check("bar clamps", HudBar::get(%b) == 10);
    HudBar::warn(%b, 0.3, "#e03020");
    HudBar::setColor(%b, "#2c9912");
    HudBar::set(%b, 2);
    ControlsTest::check("bar warn and color run", HudBar::get(%b) == 2);

    %g = Obj::named("CtlGraph" @ $ControlsTest::Gen, "HudGraph", %p, 150, 140, 120, 50);
    HudGraph::setLabel(%g, "FPS");
    HudGraph::add(%g, 10); HudGraph::add(%g, 20);
    ControlsTest::check("graph counts", Obj::get(%g, "count") == 2);
    HudGraph::setRange(%g, "0 50");
    ControlsTest::check("graph range", Obj::get(%g, "range") == "0 50");
    HudGraph::clear(%g);
    ControlsTest::check("graph clear", Obj::get(%g, "count") == 0);

    ControlsTest::reset();
    %m = Obj::named("CtlMap" @ $ControlsTest::Gen, "HudClickMap", %p, 150, 200, 64, 48);
    HudClickMap::setCells(%m, 4, 3);
    HudClickMap::onClick(%m, "ControlsTest::cb", "mp");
    HudClickMap::clickAt(%m, 2, 1);
    ControlsTest::check("click map click", $ControlsTest::A == 2 && $ControlsTest::B == 1);

    ControlsTest::reset();
    %sp = Obj::named("CtlSplit" @ $ControlsTest::Gen, "HudSplit", %p, 150, 260, "100 40", "side");
    ControlsTest::check("split panes differ", HudSplit::pane(%sp, 1) != HudSplit::pane(%sp, 2));
    HudSplit::setMin(%sp, 20, 20);
    HudSplit::onResize(%sp, "ControlsTest::cb", "sp");
    HudSplit::setSize(%sp, 40);
    ControlsTest::check("split size", HudSplit::getSize(%sp) == 40);

    %ch = Obj::named("CtlChart" @ $ControlsTest::Gen, "HudChart", %p, 10, 280, 200, 100);
    HudChart::addSeries(%ch, "A");
    HudChart::addSeries(%ch, "B");
    HudChart::push(%ch, "40 80");
    HudChart::push(%ch, "60 20");
    ControlsTest::check("chart top fits", Obj::get(%ch, "hi") == 100);
    HudChart::flip(%ch, 1);
    ControlsTest::check("chart hide line", Obj::get(%ch, "on1") == 0);
    ControlsTest::check("chart niceTop", HudChart::niceTop(87) == 100 && HudChart::niceTop(3) == 5 && HudChart::niceTop(0.3) == 0.5);
    HudChart::setRange(%ch, "0 10");
    ControlsTest::check("chart range", Obj::get(%ch, "hi") == 10);
    HudChart::clear(%ch);
    ControlsTest::check("chart clear", Obj::get(%ch, "cnt0") == 0);
}

// ---- grid, tree, palette, menu bar ----
function ControlsTest::tables(%p)
{
    echo("tables");
    %g = Obj::named("CtlGrid" @ $ControlsTest::Gen, "HudGrid", %p, 10, 30, 270, 6);
    HudGrid::addColumn(%g, "Name", 150, "left");
    HudGrid::addColumn(%g, "Score", 80, "right");
    for (%i = 1; %i <= 30; %i++) { HudGrid::addRow(%g, "P" @ %i, (%i * 7) % 31); }
    HudGrid::refresh(%g);
    ControlsTest::check("grid count", HudGrid::count(%g) == 30 && HudGrid::shown(%g) == 30);
    HudGrid::sort(%g, "Score", "down");
    HudGrid::shown(%g);
    ControlsTest::check("grid sort down", HudGrid::getCell(%g, $HudGrid::Order[%g @ "_0"], "Score") == 30);
    HudGrid::sort(%g, "Name", "up");
    HudGrid::shown(%g);
    ControlsTest::check("grid sort name", HudGrid::getCell(%g, $HudGrid::Order[%g @ "_0"], "Name") == "P1");
    HudGrid::headClick(%g @ " 1", "");
    ControlsTest::check("grid heading click sorts", Obj::get(%g, "sortCol") == 1);
    HudGrid::headClick(%g @ " 1", "");
    ControlsTest::check("grid heading click reverses", Obj::get(%g, "sortDir") == "up");
    HudGrid::select(%g, 5);
    %at = Obj::get(%g, "at");
    HudGrid::upDown(%g, 1);
    ControlsTest::check("grid down key", HudGrid::selected(%g) >= 0 && Obj::get(%g, "at") == %at + 1);
    HudGrid::page(%g, 1);
    ControlsTest::check("grid page key", Obj::get(%g, "at") > %at + 1);
    HudGrid::scrollTo(%g, 12);
    ControlsTest::check("grid scrollTo", Obj::get(%g, "top") == 12);
    HudGrid::scrollTo(%g, 99);
    ControlsTest::check("grid scroll clamps", Obj::get(%g, "top") == 24);
    HudGrid::setFilter(%g, "P2");
    ControlsTest::check("grid filter", HudGrid::shown(%g) == 11);
    HudGrid::select(%g, 3);
    ControlsTest::check("grid hidden row not selectable", HudGrid::selected(%g) == -1);
    HudGrid::setFilter(%g, "");
    ControlsTest::check("grid filter off", HudGrid::shown(%g) == 30);
    HudGrid::clear(%g);
    ControlsTest::check("grid clear", HudGrid::shown(%g) == 0 && HudGrid::count(%g) == 0);

    %t = Obj::named("CtlTree" @ $ControlsTest::Gen, "HudTree", %p, 10, 160, 270, 4);
    HudTree::addColumn(%t, "Name", 170);
    HudTree::addColumn(%t, "Size", 80, "right");
    %m = HudTree::add(%t, "", "Modules", "");
    %c2 = HudTree::add(%t, "", "Config", "");
    HudTree::add(%t, %m, "Hud.cs", 120);
    HudTree::add(%t, %m, "Zip.cs", 40);
    HudTree::add(%t, %c2, "play.gui", 90);
    HudTree::setRollup(%t, 1);
    HudTree::openAll(%t);
    HudTree::refresh(%t);
    ControlsTest::check("tree rows", HudGrid::shown(Obj::get(%t, "grid")) == 5);
    ControlsTest::check("tree rollup", HudTree::value(%t, %m, 1) == 160);
    HudTree::sort(%t, 1, "down");
    ControlsTest::check("tree sort down", $HudTree::Vis[%t @ "_0"] == %m);
    HudTree::sort(%t, 1, "up");
    ControlsTest::check("tree sort up", $HudTree::Vis[%t @ "_0"] == %c2);
    HudTree::setFilter(%t, "zip");
    HudTree::refresh(%t);
    ControlsTest::check("tree filter keeps parents", HudGrid::shown(Obj::get(%t, "grid")) == 2);
    HudTree::setFilter(%t, "nomatch");
    HudTree::refresh(%t);
    ControlsTest::check("tree filter none", HudGrid::shown(Obj::get(%t, "grid")) == 0);
    HudTree::setFilter(%t, "");
    HudTree::closeAll(%t);
    HudTree::refresh(%t);
    ControlsTest::check("tree closeAll", HudGrid::shown(Obj::get(%t, "grid")) == 2);
    HudTree::select(%t, 2);
    ControlsTest::check("tree select opens parents", HudTree::selected(%t) == 2 && HudGrid::shown(Obj::get(%t, "grid")) == 4);

    ControlsTest::reset();
    Palette::clear();
    Palette::add("Reload the HUD", "ControlsTest::cb", "reload", "HUD");
    Palette::add("Night mode", "ControlsTest::cb", "night", "Mode");
    Palette::add("Respawn", "ControlsTest::cb", "respawn", "Game");
    HudGrid::refresh($Palette::Grid);
    ControlsTest::check("palette rows", HudGrid::shown($Palette::Grid) == 3);
    Palette::typed("", "re");
    ControlsTest::check("palette filter", HudGrid::shown($Palette::Grid) == 2 && HudGrid::selected($Palette::Grid) == 0);
    Palette::entered("", "re");
    ControlsTest::check("palette Enter runs first", $ControlsTest::Arg == "reload");
    Palette::open();
    ControlsTest::check("palette opens", $Palette::Open == 1);
    Palette::toggle();
    ControlsTest::check("palette toggles shut", $Palette::Open == 0);

    ControlsTest::reset();
    ControlsTest::check("menubar part", HudMenuBar::part("File/Recent/Map", 1) == "Recent" && HudMenuBar::part("File/Recent/Map", 2) == "Map" && HudMenuBar::part("File/Recent", 2) == "");
    %mb = Obj::named("CtlBar2" @ $ControlsTest::Gen, "HudMenuBar", %p, 10, 300);
    HudMenuBar::add(%mb, "File/Open", "ControlsTest::cb", "open");
    HudMenuBar::add(%mb, "File/Recent/One", "ControlsTest::cb", "one");
    HudMenuBar::add(%mb, "File/Quit", "ControlsTest::cb", "quit");
    ControlsTest::check("menubar one menu, three items", $HudMenuBar::KidN[%mb @ "_r"] == 1 && $HudMenuBar::KidN[%mb @ "_1"] == 3);
    HudMenuBar::headClick(%mb @ " 1", "");
    ControlsTest::check("menubar opens", Obj::get(%mb, "open") == 1);
    HudMenuBar::rowClick(%mb @ " 1", 1);
    ControlsTest::check("menubar submenu opens", Obj::get(%mb, "open") == 2);
    HudMenuBar::rowClick(%mb @ " 3", 0);
    ControlsTest::check("menubar leaf runs and closes", $ControlsTest::Arg == "one" && Obj::get(%mb, "open") == 0);
    HudMenuBar::headClick(%mb @ " 1", "");
    HudMenuBar::headClick(%mb @ " 1", "");
    ControlsTest::check("menubar name click toggles", Obj::get(%mb, "open") == 0);
}

// ---- accordion, toast ----
function ControlsTest::more(%p)
{
    echo("accordion and toast");
    %ac = Obj::named("CtlAcc" @ $ControlsTest::Gen, "HudAccordion", %p, 10, 300, 200);
    HudAccordion::add(%ac, "One", 10);
    HudAccordion::add(%ac, "Two", 10);
    ControlsTest::check("accordion starts shut", HudAccordion::isOpen(%ac, "One") == 0);
    HudAccordion::open(%ac, "One");
    ControlsTest::check("accordion open", HudAccordion::isOpen(%ac, "One") == 1);
    HudAccordion::setSingle(%ac, 1);
    HudAccordion::open(%ac, "Two");
    ControlsTest::check("accordion single", HudAccordion::isOpen(%ac, "One") == 0 && HudAccordion::isOpen(%ac, "Two") == 1);
    HudAccordion::toggle(%ac, "Two");
    ControlsTest::check("accordion toggle", HudAccordion::isOpen(%ac, "Two") == 0);

    Toast::clear();
    Toast::show("test", 1);
    ControlsTest::check("toast shows", Toast::count() == 1);
    Toast::clear();
    ControlsTest::check("toast clear", Toast::count() == 0);
}

// ---- modal, drawer, dock ----
function ControlsTest::windows(%p)
{
    echo("windows");
    ControlsTest::reset();
    $ControlsTest::M = Obj::named("CtlModal" @ $ControlsTest::Gen, "HudModal", 280, 120, "Test");
    HudModal::addButton($ControlsTest::M, "Go", "ControlsTest::cb", "go");
    HudModal::show($ControlsTest::M);
    ControlsTest::check("modal shows", HudModal::isOpen($ControlsTest::M) == 1);
    HudModal::buttonClick($ControlsTest::M @ " 0", "");
    ControlsTest::check("modal button runs and closes", $ControlsTest::Arg == "go" && HudModal::isOpen($ControlsTest::M) == 0);
    HudModal::show($ControlsTest::M);
    HudModal::backClick($ControlsTest::M);
    ControlsTest::check("modal ignores backdrop by default", HudModal::isOpen($ControlsTest::M) == 1);
    HudModal::setDismiss($ControlsTest::M, 1);
    HudModal::onClose($ControlsTest::M, "ControlsTest::cb", "closed");
    HudModal::backClick($ControlsTest::M);
    ControlsTest::check("modal dismiss", HudModal::isOpen($ControlsTest::M) == 0 && $ControlsTest::Arg == "closed");

    $ControlsTest::D = Obj::named("CtlDrawer" @ $ControlsTest::Gen, "HudDrawer", "left", 150);
    HudDrawer::open($ControlsTest::D);
    schedule("ControlsTest::drawerOpen();", 1.2);

    %a1 = Obj::named("CtlDkA" @ $ControlsTest::Gen, "HudPanel", 50, 50, 200, 200, 2);
    %a2 = Obj::named("CtlDkB" @ $ControlsTest::Gen, "HudPanel", 50, 50, 200, 120, 2);
    %a3 = Obj::named("CtlDkC" @ $ControlsTest::Gen, "HudPanel", 50, 50, 200, 200, 2);
    %dk = Obj::named("CtlDock" @ $ControlsTest::Gen, "HudDock", 20, 20, 600, 440);
    HudDock::add(%dk, %a1, "left", 160);
    HudDock::add(%dk, %a2, "bottom", 100);
    HudDock::add(%dk, %a3, "center", 0);
    ControlsTest::check("dock left", Control::getPosition("CtlDkA" @ $ControlsTest::Gen) == "20 20");
    ControlsTest::check("dock bottom", Control::getPosition("CtlDkB" @ $ControlsTest::Gen) == "20 360");
    ControlsTest::check("dock center", Control::getPosition("CtlDkC" @ $ControlsTest::Gen) == "180 20");
    HudDock::setSize(%dk, %a1, 200);
    ControlsTest::check("dock resize shifts center", Control::getPosition("CtlDkC" @ $ControlsTest::Gen) == "220 20");
    HudDock::undock(%dk, %a1);
    ControlsTest::check("dock undock", HudDock::isDocked(%dk, %a1) == 0 && Control::getPosition("CtlDkC" @ $ControlsTest::Gen) == "20 20");
    HudPanel::hide(%a1);
    HudPanel::hide(%a2);
    HudPanel::hide(%a3);
}

// ---- chat tabs ----
function ControlsTest::chat()
{
    ControlsTest::check("chat line counter starts as a number", String::len($ChatTabs::N) > 0);
    ChatTabs::show();
    ChatTabs::clear();
    ChatTabs::addTab("Mentions", "", "alex");
    ChatTabs::feed(2, "Ana: hello Alex how are you doing today, this line is long enough that it has to wrap onto more than one row of the list, so we keep going with a lot more words to be sure it needs three or four rows even in a wide chat box, and then some more words after that to be really certain about it");
    ChatTabs::feed(3, "Bob: team only");
    ChatTabs::feed(0, "Server: welcome");
    ChatTabs::feed(1, "Game: flag taken");
    ControlsTest::check("chat counts", ChatTabs::count("All") == 4 && ChatTabs::count("Chat") == 2 && ChatTabs::count("Team") == 1 && ChatTabs::count("Server") == 2);
    ControlsTest::check("chat unread", ChatTabs::unread("Team") == 1 && ChatTabs::unread("Server") == 2);
    %last = $ChatTabs::TBtn[$ChatTabs::TN - 1];
    ControlsTest::check("chat tabs span the chat box", Obj::get(%last, "x") + Obj::get(%last, "w") == $ChatTabs::Cw);
    ChatTabs::select("Team");
    ControlsTest::check("chat tab opened clears unread", ChatTabs::unread("Team") == 0);
    ControlsTest::check("chat team list has one row", HudGrid::count($ChatTabs::Grid) == 1);
    ChatTabs::select("Chat");
    ControlsTest::check("chat tab lists chat and team", HudGrid::count($ChatTabs::Grid) >= 3);
    ControlsTest::check("chat long line wrapped", HudGrid::count($ChatTabs::Grid) > 3);
    ChatTabs::select("Mentions");
    ControlsTest::check("chat contains tab (any case)", HudGrid::count($ChatTabs::Grid) > 1 && ChatTabs::count("Mentions") == 1);
    ChatTabs::feed(2, "Cy: hi");
    ControlsTest::check("chat live line is counted", ChatTabs::count("Chat") == 3 && ChatTabs::unread("Server") == 2);
    ChatTabs::select("All");
    ControlsTest::check("chat All tab hides the list", $ChatTabs::Cur == 0);
    ChatTabs::clear();
    ControlsTest::check("chat clear", ChatTabs::count("All") == 0 && ChatTabs::unread("Chat") == 0);
    // move the game's chat box: the tabs must follow it (checked in finish, a moment later)
    %c = Control::getId("chatDisplayHud");
    $ControlsTest::ChatPos = %c.position;
    %c.position = getWord(%c.position, 0) @ " " @ (getWord(%c.position, 1) + 40);
    $ControlsTest::ChatWant = (getWord(%c.position, 1) - 22);
    // make it taller, as the U key does: the list must grow with it
    $ControlsTest::ChatExt = %c.extent;
    %h = getWord(%c.extent, 1) + 96;
    %c.extent = getWord(%c.extent, 0) @ " " @ %h;
    $ControlsTest::ChatRows = floor((%h - 8) / 16);
}

function ControlsTest::chatDone()
{
    %strip = Control::getId(Obj::get($ChatTabs::Strip, "name"));
    ControlsTest::check("chat tabs follow the chat box", getWord(%strip.position, 1) == $ControlsTest::ChatWant);
    ControlsTest::check("chat list grows with the chat box", $ChatTabs::Rows == $ControlsTest::ChatRows);
    Control::getId("chatDisplayHud").position = $ControlsTest::ChatPos;
    Control::getId("chatDisplayHud").extent = $ControlsTest::ChatExt;
    ChatTabs::select("All");
    ChatTabs::hide();
    ControlsTest::check("chat hide", $ChatTabs::On == 0);
}

// ---- resizing (hudsize) ----
function ControlsTest::size()
{
    ControlsTest::check("size knows its own controls", HudSize::owner("chatDisplayHudSizeMark3") == "chatDisplayHud" && HudSize::owner("chatDisplayHudSizeGrip") == "chatDisplayHud" && HudSize::owner("XSizeMarker") == "" && HudSize::owner("XSizeGripper") == "" && HudSize::owner("SizeGrip") == "");
    // copies saved in play.gui.cs by an earlier game: not for a HUD built now, so they go
    newObject("SzOldSizeMark0", FearGui::FGControl, 0, 0, 1, 1);
    addToSet(playGui, Control::getId("SzOldSizeMark0"));
    newObject("SzOldSizeGrip", FearGui::HudCtrl, 0, 0, 12, 12);
    addToSet(playGui, Control::getId("SzOldSizeGrip"));
    newObject("SzKeepSizeMarker", FearGui::FGControl, 0, 0, 1, 1);
    addToSet(playGui, Control::getId("SzKeepSizeMarker"));
    HudSize::stale(0);
    ControlsTest::check("size deletes old copies", Control::getId("SzOldSizeMark0") == -1 && Control::getId("SzOldSizeGrip") == -1 && Control::getId("SzKeepSizeMarker") != -1);
    deleteObject(Control::getId("SzKeepSizeMarker"));
    // a HUD of its own: its grip is kept, then deleted at exit, then made again
    newObject("SzTestHud", FearGui::FGControl, 100, 300, 120, 50);
    addToSet(playGui, Control::getId("SzTestHud"));
    HudSize::add("SzTestHud", 40, 20);
    %i = HudSize::find("SzTestHud");
    ControlsTest::check("size makes a grip", $HudSize::Built[%i] == 1 && Control::getId("SzTestHudSizeGrip") != -1 && Control::getId("SzTestHudSizeMark11") != -1);
    ControlsTest::check("size grip hidden outside edit mode", Control::getVisible("SzTestHudSizeGrip") != 1 && Control::getVisible("SzTestHudSizeGrip") != "True");
    HudSize::stale(0);
    ControlsTest::check("size keeps the grips it made", Control::getId("SzTestHudSizeGrip") != -1);
    HudSize::atExit();
    ControlsTest::check("size deletes its grips at exit", Control::getId("SzTestHudSizeGrip") == -1 && Control::getId("SzTestHudSizeMark0") == -1 && $HudSize::Built[%i] == 0);
    HudSize::build();
    ControlsTest::check("size makes them again", Control::getId("SzTestHudSizeGrip") != -1 && $HudSize::Built[%i] == 1);
    // clean up: the test HUD and its grips go, and HudSize forgets it
    HudSize::atExit();
    deleteObject(Control::getId("SzTestHud"));
    $HudSize::Name[%i] = "";
}

// ---- layout editor (hudmove) ----
function ControlsTest::move()
{
    newObject("MoveTestHud", FearGui::FGControl, 100, 100, 80, 40);
    addToSet(playGui, Control::getId("MoveTestHud"));
    newObject("MoveTestHud2", FearGui::FGControl, 300, 100, 60, 40);
    addToSet(playGui, Control::getId("MoveTestHud2"));
    Control::getId("MoveTestHud").position = "100 100";
    Control::getId("MoveTestHud2").position = "300 100";
    HudMove::add("MoveTestHud");
    HudMove::add("MoveTestHud2");
    HudMove::reset("MoveTestHud");
    HudMove::reset("MoveTestHud2");
    HudMove::setGrid(8);
    ControlsTest::check("move grid snaps", HudMove::onGrid(13) == 16 && HudMove::onGrid(11) == 8);
    HudMove::setGrid(0);
    ControlsTest::check("move grid off", HudMove::onGrid(13) == 13);
    HudMove::setGrid(8);
    ControlsTest::check("move edge near side", HudMove::snapEdge(97, 50, "100 200") == "100 100");
    ControlsTest::check("move edge far side", HudMove::snapEdge(145, 50, "200") == "150 200");
    ControlsTest::check("move edge too far", HudMove::snapEdge(300, 50, "100") == "300 -1");
    HudMove::set("MoveTestHud", 40, 60);
    ControlsTest::check("move set and get", HudMove::get("MoveTestHud") == "40 60");
    ControlsTest::check("move remembered", HudMove::saved("MoveTestHud") == "40 60");
    HudMove::reset("MoveTestHud");
    ControlsTest::check("move reset", HudMove::get("MoveTestHud") == "100 100" && HudMove::saved("MoveTestHud") == "");
    HudMove::set("MoveTestHud", 5000, 5000);
    ControlsTest::check("move kept on screen", getWord(HudMove::get("MoveTestHud"), 0) == getWord(playGui.extent, 0) - 80 && getWord(HudMove::get("MoveTestHud"), 1) == getWord(playGui.extent, 1) - 40);
    HudMove::set("MoveTestHud", 100, 100);
    // a drag, as the game does it: the grip is somewhere new and the timer notices
    %i = HudMove::find("MoveTestHud");
    Control::getId("MoveTestHudMoveGrip").position = "203 77";
    HudMove::gripTick(%i);
    ControlsTest::check("move drag snaps to the grid", HudMove::get("MoveTestHud") == "200 80");
    Control::getId("MoveTestHudMoveGrip").position = "222 100";
    HudMove::gripTick(%i);
    ControlsTest::check("move drag catches a neighbor edge", getWord(HudMove::get("MoveTestHud"), 0) == 220 && $HudMove::GX == 300);
    // layouts
    HudMove::set("MoveTestHud", 16, 24);
    HudMove::saveLayout("TestL");
    HudMove::set("MoveTestHud", 64, 64);
    ControlsTest::check("move layout used", HudMove::useLayout("TestL") == 1 && HudMove::get("MoveTestHud") == "16 24");
    ControlsTest::check("move layout listed", String::findSubStr(HudMove::layouts(), "TestL") != -1);
    HudMove::deleteLayout("TestL");
    ControlsTest::check("move layout deleted", HudMove::useLayout("TestL") == 0 && String::findSubStr(HudMove::layouts(), "TestL") == -1);
    // old copies: grips saved in play.gui.cs come back at the next start and must be deleted
    ControlsTest::check("move knows its own controls", HudMove::owner("MoveTestHudMoveGrip") == "MoveTestHud" && HudMove::owner("XMoveName") == "X" && HudMove::owner("HudMoveGuideV") == "-" && HudMove::owner("MoveGripper") == "" && HudMove::owner("MoveTestHud") == "");
    newObject("ZzOldMoveGrip", FearGui::HudCtrl, 0, 0, 12, 12);
    addToSet(playGui, Control::getId("ZzOldMoveGrip"));
    HudMove::stale(0);
    ControlsTest::check("move deletes old copies", Control::getId("ZzOldMoveGrip") == -1 && Control::getId("MoveTestHudMoveGrip") != -1 && Control::getId("HudMoveGuideV") != -1);
    HudMove::atExit();
    ControlsTest::check("move deletes its grips at exit", Control::getId("MoveTestHudMoveGrip") == -1 && Control::getId("MoveTestHud2MoveMark") == -1 && Control::getId("HudMoveGuideV") == -1 && $HudMove::Built[HudMove::find("MoveTestHud")] == 0);
    HudMove::build();
    ControlsTest::check("move makes them again", Control::getId("MoveTestHudMoveGrip") != -1 && Control::getId("HudMoveGuideH") != -1);
    // the Studio's layout screen (it holds std.hudmove's editor)
    HudStudio::open();
    HudStudio::show("Layout");
    %k = -1;
    for (%i = 0; %i < $HudStudio::LayN; %i++) {
        if ($HudStudio::LayHud[%i] == "MoveTestHud") { %k = %i; }
    }
    ControlsTest::check("layout map has the test HUD", %k != -1);
    ControlsTest::check("layout map skips the studio", $HudStudio::LayN >= 2 && HudStudio::layLeave("HudStudio") == 1);
    ControlsTest::check("layout shows its properties", $HudKit::Folded[Obj::get($HudStudio::PropLayout, "name")] == 0 && $HudKit::Folded[Obj::get($HudStudio::PropColor, "name")] == 1 && HudList::getIndex($HudStudio::ScreenList) == -1);
    ControlsTest::check("layout HUD drop-down lists the HUDs", HudSelect::count($HudStudio::LayHudSel) == $HudStudio::LayN);
    // pop-ups and menu catchers are not HUDs: edit mode must not give them grips
    HudSelect::open($HudStudio::ThemeSel);
    HudSelect::close($HudStudio::ThemeSel);
    HudMove::addAll();
    %bad = "";
    for (%i = 0; %i < $HudMove::N; %i++) {
        if ($HudKit::Layer[$HudMove::Name[%i]] == 1) { %bad = %bad @ " " @ $HudMove::Name[%i]; }
    }
    %pop = Obj::get($HudStudio::ThemeSel, "name") @ "Pop" @ Obj::get($HudStudio::ThemeSel, "gen");
    ControlsTest::check("move addAll leaves out pop-ups and menu catchers", String::len(%bad) == 0 && $HudKit::Layer[%pop] == 1 && Control::getId(%pop) != -1);
    HudStudio::layGrid("", 2, "16");
    ControlsTest::check("grid 16 draws lines on the map", $HudStudio::LayGN > 4 && Control::getId("HudStudioLayG" @ $HudStudio::LayGen @ "_0") != -1 && String::findSubStr(HudLabel::getText($HudStudio::LayGridInfo), "16") != -1);
    ControlsTest::check("an empty spot of the map does not drag the window", Control::getId("HsLyBgStop") != -1 && Control::getId("HsMcBgStop") != -1);
    HudStudio::laySnapClick("", "");
    ControlsTest::check("Snap to grid off: no snapping, lines stay", HudMove::getGrid() == 0 && $HudStudio::LaySnap == 0 && $HudStudio::LayGN > 4 && String::findSubStr(HudLabel::getText($HudStudio::LayGridInfo), "off") != -1 && String::len(HudBoxButton::getLabel($HudStudio::LaySnapBox)) == 0);
    HudStudio::layGrid("", 2, "32");
    ControlsTest::check("choosing a grid size turns snapping on", HudMove::getGrid() == 32 && $HudStudio::LaySnap == 1 && HudBoxButton::getLabel($HudStudio::LaySnapBox) == "x");
    HudStudio::laySnapClick("", "");
    HudStudio::laySnapClick("", "");
    ControlsTest::check("Snap to grid back on keeps the size", HudMove::getGrid() == 32);
    HudStudio::layGrid("", 1, "16");
    HudMove::set("MoveTestHud", 0, 0);
    HudStudio::layRefresh();
    Control::getId("HudStudioLayH" @ $HudStudio::LayGen @ "_" @ %k).position = "70 50";
    HudStudio::layPoll(%k);
    ControlsTest::check("layout drag moves the HUD on the grid", HudMove::get("MoveTestHud") != "0 0" && getWord(HudMove::get("MoveTestHud"), 0) % 16 == 0);
    ControlsTest::check("a dragged box is chosen and marked", $HudStudio::LaySel == %k && $HudStudio::HiOn == 1 && HudSelect::get($HudStudio::LayHudSel) == "MoveTestHud" && String::findSubStr(HudLabel::getText($HudStudio::LayPos), HudMove::get("MoveTestHud")) != -1);
    %at = HudStudio::layAt(%k);
    ControlsTest::check("the blue box sits round the chosen box", Control::getPosition("HudStudioHi" @ $HudStudio::HiGen @ "_0") == (getWord(%at, 0) - 3) @ " " @ (getWord(%at, 1) - 3));
    HudStudio::layHudPick("", "", 0);
    ControlsTest::check("picking a HUD in the drop-down chooses it", $HudStudio::LaySel == 0 && $HudStudio::LaySelName == $HudStudio::LayHud[0]);
    HudStudio::layHudPick("", "", %k);
    HudInput::set($HudStudio::LayName, "");
    HudStudio::laySave("", "");
    ControlsTest::check("layout save without a name asks for one", String::findSubStr(HudLabel::getText($HudStudio::LStatus), "name") != -1);
    HudInput::set($HudStudio::LayName, "TestBar");
    HudStudio::laySave("", "");
    ControlsTest::check("layout saves", String::findSubStr(HudMove::layouts(), "TestBar") != -1);
    ControlsTest::check("layout save says so", HudLabel::getText($HudStudio::LStatus) == "Saved the layout TestBar");
    HudStudio::layReset("", "");
    ControlsTest::check("layout reset", HudMove::get("MoveTestHud") != "" && String::findSubStr(HudLabel::getText($HudStudio::LStatus), "back") != -1);
    HudStudio::layLoad("", "");
    ControlsTest::check("layout load says so", HudLabel::getText($HudStudio::LStatus) == "Loaded the layout TestBar");
    HudStudio::layScan("", "");
    ControlsTest::check("rescan keeps the chosen HUD", $HudStudio::LaySelName == "MoveTestHud" && $HudStudio::HiOn == 1 && String::findSubStr(HudLabel::getText($HudStudio::LStatus), "Found") != -1);
    HudStudio::layDelete("", "");
    ControlsTest::check("layout deletes", String::findSubStr(HudMove::layouts(), "TestBar") == -1);
    HudStudio::chipClick("knob", "");
    ControlsTest::check("chips work on the layout screen", $HudStudio::Token == "knob" && $HudKit::Folded[Obj::get($HudStudio::PropLayout, "name")] == 0);
    HudStudio::themePick("", "tangerine", 0);
    ControlsTest::check("picking a theme fills the name", HudInput::get($HudStudio::Name) == "tangerine");
    HudStudio::layoutClick("", "");
    ControlsTest::check("the Layout button goes back to the screen you were coloring", $HudStudio::Screen == "Match");
    HudStudio::layoutClick("", "");
    ControlsTest::check("the Layout button opens the Layout screen", $HudStudio::Screen == "Layout");
    HudStudio::screenPick("", "Match", 0);
    ControlsTest::check("the screens list switches screens", $HudStudio::Screen == "Match" && $HudKit::Folded[Obj::get($HudStudio::Sec["Layout"], "name")] == 1 && $HudKit::Folded[Obj::get($HudStudio::Sec["Match"], "name")] == 0 && $HudKit::Folded[Obj::get($HudStudio::PropColor, "name")] == 0 && $HudStudio::HiOn == 0);
    HudStudio::close();
    ControlsTest::check("move saved file never empty", String::len($HudMove::LayoutsFile) > 0 && getWord($HudMove::LayoutsFile, 0) == "L");
    HudMove::setGrid(8);
    HudMove::resetAll();
    HudMove::keep("MoveTestHud", "", "");
    HudMove::keep("MoveTestHud2", "", "");
    // take the test HUDs away, with their grips, so they do not show up in edit mode
    HudMove::forget("MoveTestHud");
    HudMove::forget("MoveTestHud2");
    deleteObject(Control::getId("MoveTestHud"));
    deleteObject(Control::getId("MoveTestHud2"));
    ControlsTest::check("move forget removes a HUD", HudMove::find("MoveTestHud") == -1 && Control::getId("MoveTestHudMoveGrip") == -1);
}

// ---- theme (hudtheme) ----
function ControlsTest::theme()
{
    %orig = $HudTheme::Cur;
    %tp = Obj::named("CtlThemePanel" @ $ControlsTest::Gen, "HudPanel", 30, 50, 260, 200, 2);
    %b = Obj::named("CtlThemeBtn" @ $ControlsTest::Gen, "HudBoxButton", %tp, 10, 30, 80, "Box");
    HudBoxButton::setOn(%b, 1);
    %sl = Obj::named("CtlThemeSlider" @ $ControlsTest::Gen, "HudSlider", %tp, 10, 60, 120, "0 10");
    %tg = Obj::named("CtlThemeToggle" @ $ControlsTest::Gen, "HudToggle", %tp, 10, 90, "Sound");
    %box = Obj::get(%b, "box");
    %n = HudTheme::set("frame", "#3070d0");
    ControlsTest::check("theme frame repaints controls", %n > 0 && HudKit::sameColor(Control::getId(%box).borderColor, HudKit::color("#3070d0")));
    ControlsTest::check("theme frame repaints a panel outline", HudKit::sameColor(Control::getId(Obj::get(%tp, "outline")).borderColor, HudKit::color("#3070d0")));
    ControlsTest::check("theme get and std.hud variable", HudTheme::get("frame") == "3070d0" && HudKit::hex(HudKit::edgeColor()) == "3070d0");
    ControlsTest::check("theme on repaints a chosen button", HudTheme::set("on", "#206040") > 0 && HudKit::sameColor(Control::getId(%box).fillColor, HudKit::color("#206040")));
    ControlsTest::check("theme field repaints tracks", HudTheme::set("field", "#101830") > 0 && HudKit::hex(HudKit::fieldColor()) == "101830");
    ControlsTest::check("surface differs from field", !HudKit::sameColor(HudKit::surfaceColor(), HudKit::fieldColor()));
    HudKit::box(Obj::get(%tp, "name"), "CtlThemeSurf" @ $ControlsTest::Gen, 150, 100, 40, 20, HudKit::surfaceColor(), "");
    HudTheme::set("field", "#182028");
    ControlsTest::check("theme field repaints the surface too", HudKit::sameColor(Control::getId("CtlThemeSurf" @ $ControlsTest::Gen).fillColor, HudKit::surfaceColor()));
    HudTheme::set("frame", "#40a060");
    ControlsTest::check("theme frame repaints the surface too", HudKit::sameColor(Control::getId("CtlThemeSurf" @ $ControlsTest::Gen).fillColor, HudKit::surfaceColor()));
    HudTheme::set("frame", "#3070d0");
    HudKit::swapFill(Control::getId(Obj::get(%tp, "name")), HudKit::surfaceColor(), "1 0 0");
    ControlsTest::check("swapFill changes a fill", HudKit::sameColor(Control::getId("CtlThemeSurf" @ $ControlsTest::Gen).fillColor, "1 0 0"));
    ControlsTest::check("theme knob repaints knobs", HudTheme::set("knob", "#ffeecc") > 0 && HudKit::hex(HudKit::knobColor()) == "ffeecc");
    ControlsTest::check("theme knob repaints the slider knob", HudKit::sameColor(Control::getId(Obj::get(%sl, "name") @ "K").borderColor, HudKit::color("#ffeecc")));
    ControlsTest::check("theme same color changes nothing", HudTheme::set("knob", "#ffeecc") == 0);
    %b2 = Obj::named("CtlThemeBtn2" @ $ControlsTest::Gen, "HudBoxButton", %tp, 100, 30, 80, "New");
    ControlsTest::check("theme new controls use the colors", HudKit::sameColor(Control::getId(Obj::get(%b2, "box")).borderColor, HudKit::color("#3070d0")));
    ControlsTest::check("theme unknown place", HudTheme::set("nothing", "#ffffff") == 0);
    ControlsTest::check("theme preset", HudTheme::use("slate") == 1 && HudTheme::get("frame") == "6aa0d0" && HudTheme::get("knob") == "e0ecf8");
    ControlsTest::check("theme preset that is not there", HudTheme::use("nonesuch") == 0);
    ControlsTest::check("theme saves a preset", HudTheme::save("TestTheme") == 1 && String::findSubStr(HudTheme::presets(), "TestTheme") != -1);
    ControlsTest::check("theme built in names are kept", HudTheme::save("green") == 0);
    HudTheme::use("tangerine");
    ControlsTest::check("theme own preset comes back", HudTheme::use("TestTheme") == 1 && HudTheme::get("frame") == "6aa0d0");
    HudTheme::delete("TestTheme");
    ControlsTest::check("theme preset deleted", String::findSubStr(HudTheme::presets(), "TestTheme") == -1 && HudTheme::use("TestTheme") == 0);
    ControlsTest::check("theme file never empty", getWord($HudTheme::SavedFile, 0) == "T" && String::len(getWord($HudTheme::SavedFile, 4)) == 6);
    HudPanel::hide(%tp);
    // put the colors back the way they were
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%orig, %i));
    }
}

function ControlsTest::drawerOpen()
{
    ControlsTest::check("drawer slid open", Obj::get($ControlsTest::D, "at") == 0 && HudDrawer::isOpen($ControlsTest::D) == 1);
    HudDrawer::close($ControlsTest::D);
}

function ControlsTest::finish()
{
    ControlsTest::chatDone();
    ControlsTest::check("drawer slid shut", Obj::get($ControlsTest::D, "at") == HudDrawer::offAt($ControlsTest::D) && HudDrawer::isOpen($ControlsTest::D) == 0);
    echo("Controls: " @ $ControlsTest::Run @ " run, " @ ($ControlsTest::Run - $ControlsTest::Fail) @ " passed, " @ $ControlsTest::Fail @ " failed");
}

// ---- theme studio (hudstudio) ----
function ControlsTest::studio()
{
    %orig = $HudTheme::Cur;
    HudStudio::open();
    ControlsTest::check("studio opens and builds", $HudStudio::Made == 1 && $HudStudio::Shown == 1 && $HudStudio::N == 1 && $HudStudio::Pos == 0);
    ControlsTest::check("studio fits the screen", $HudStudio::W <= getWord(playGui.extent, 0) && $HudStudio::H <= getWord(playGui.extent, 1) && $HudStudio::W >= 620);
    ControlsTest::check("studio opens on Match with nothing chosen", $HudStudio::Screen == "Match" && HudList::get($HudStudio::ScreenList) == "Match" && HudLabel::getText($HudStudio::PName) == "<f2>Nothing chosen" && HudInput::get($HudStudio::Name) == "");
    HudStudio::show("Scoreboard");
    ControlsTest::check("studio shows a screen", $HudStudio::Screen == "Scoreboard" && $HudKit::Folded[Obj::get($HudStudio::Sec["Scoreboard"], "name")] == 0 && $HudKit::Folded[Obj::get($HudStudio::Sec["Match"], "name")] == 1);
    HudStudio::show("Parts");
    ControlsTest::check("an unknown screen changes nothing", $HudStudio::Screen == "Scoreboard");
    HudStudio::show("Controls");
    ControlsTest::check("the Controls screen has a card for every kind", Control::getId("HsCtTabsCard") != -1 && Control::getId("HsCtBarCard") != -1 && Control::getId("HsCtPageStop") != -1);
    HudStudio::pick("HsPtSlider", 0, 0);
    ControlsTest::check("a part picks its color place", $HudStudio::Token == "knob" && $HudStudio::Sel == "HsPtSlider");
    ControlsTest::check("a picked part is marked with the blue box", $HudStudio::HiOn == 1 && Control::getPosition("HudStudioHi" @ $HudStudio::HiGen @ "_0") == ($HudStudio::MX["HsPtSlider"] - 3) @ " " @ ($HudStudio::MY["HsPtSlider"] - 3));
    ControlsTest::check("properties show the picked part", HudLabel::getText($HudStudio::PName) == "<f2>Slider" && HudLabel::getText($HudStudio::PKind) == "<f2>Kind: HudSlider" && HudLabel::getText($HudStudio::PTok) == "<f2>Color: knob");
    HudStudio::pick("HsPtBarK", 0, 0);
    ControlsTest::check("bars can be picked too", $HudStudio::Token == "frame" && HudLabel::getText($HudStudio::PName) == "<f2>Bars");
    HudStudio::show("Match");
    ControlsTest::check("another screen clears the choice", $HudStudio::HiOn == 0 && String::len($HudStudio::Sel) == 0 && HudLabel::getText($HudStudio::PName) == "<f2>Nothing chosen");
    HudStudio::pick("HsMcChatK", 0, 0);
    ControlsTest::check("a HUD box of the Match screen can be picked", $HudStudio::Sel == "HsMcChatK" && HudLabel::getText($HudStudio::PName) == "<f2>Chat");
    HudStudio::pick("HsMcItem1", 0, 0);
    ControlsTest::check("studio part picks its color place", $HudStudio::Token == "on");
    HudStudio::pick("knob", 0, 0);
    ControlsTest::check("a color place name still picks it", $HudStudio::Token == "knob");
    HudStudio::select("on");
    %on = HudTheme::get("on");
    HudStudio::colorChange("", "", "#102030");
    ControlsTest::check("studio color change is a step", HudTheme::get("on") == "102030" && $HudStudio::Pos == 1 && $HudStudio::N == 2);
    HudStudio::colorChange("", "", "#203040");
    ControlsTest::check("studio drag steps merge", HudTheme::get("on") == "203040" && $HudStudio::Pos == 1);
    HudStudio::undo();
    ControlsTest::check("studio undo", HudTheme::get("on") == %on && $HudStudio::Pos == 0);
    HudStudio::redo();
    ControlsTest::check("studio redo", HudTheme::get("on") == "203040" && $HudStudio::Pos == 1);
    HudStudio::compare();
    ControlsTest::check("studio Original shows the start colors", HudTheme::get("on") == %on && $HudStudio::Cmp == 1);
    HudStudio::compare();
    ControlsTest::check("studio Mine brings yours back", HudTheme::get("on") == "203040" && $HudStudio::Cmp == 0);
    HudStudio::revert();
    ControlsTest::check("studio revert", HudTheme::get("on") == %on && $HudStudio::Pos == 2);
    HudStudio::undo();
    ControlsTest::check("studio undo of a revert", HudTheme::get("on") == "203040");
    HudInput::set($HudStudio::Name, "");
    HudStudio::save("", "");
    ControlsTest::check("theme save without a name asks for one", String::findSubStr(HudLabel::getText($HudStudio::LStatus), "name") != -1 && HudSelect::count($HudStudio::ThemeSel) == 3);
    HudInput::set($HudStudio::Name, "StudioTest");
    HudStudio::save("", "");
    ControlsTest::check("studio saves a theme", String::findSubStr(HudTheme::presets(), "StudioTest") != -1 && HudSelect::count($HudStudio::ThemeSel) == 4);
    HudStudio::themePick("", "tangerine", 0);
    ControlsTest::check("studio theme list puts a theme on", HudTheme::get("frame") == "f08020");
    ControlsTest::check("theme drop-down shows the theme", HudSelect::get($HudStudio::ThemeSel) == "tangerine");
    HudStudio::select("frame");
    HudStudio::colorChange("", "", "#123456");
    ControlsTest::check("changing a color keeps the theme name in the drop-down", HudSelect::get($HudStudio::ThemeSel) == "tangerine" && HudTheme::name() == "tangerine");
    HudStudio::themePick("", "slate", 2);
    ControlsTest::check("picking another theme names it", HudSelect::get($HudStudio::ThemeSel) == "slate" && $HudTheme::Name == "slate");
    HudStudio::undo();
    ControlsTest::check("undo brings the theme name back too", HudSelect::get($HudStudio::ThemeSel) == "tangerine");
    $HudTheme::Name = "";
    HudStudio::themeShow();
    ControlsTest::check("with no theme set the closest one is named", HudTheme::name() == "tangerine" && HudSelect::get($HudStudio::ThemeSel) == "tangerine");
    ControlsTest::check("the closest preset", HudTheme::nearest("2c990f 004514 0f0f0f e6e6e6") == "green" && HudTheme::nearest("6aa0d1 1a3550 0a1018 e0ecf8") == "slate" && HudTheme::nearest("8c4714 964a0e 0f0f0f e6e6e6") == "tangerine");
    HudStudio::undo();
    HudInput::set($HudStudio::Name, "StudioTest");
    HudStudio::delete("", "");
    ControlsTest::check("studio deletes a theme", String::findSubStr(HudTheme::presets(), "StudioTest") == -1 && HudSelect::count($HudStudio::ThemeSel) == 3);
    HudStudio::export();
    ControlsTest::check("studio export asks for a name", $HudStudio::DlgShown == 1 && HudInput::get($HudStudio::DlgName) == "StudioTest");
    HudStudio::exportCancel();
    HudInput::set($HudStudio::Name, "");
    HudStudio::export();
    ControlsTest::check("studio export suggests the theme that is set", HudInput::get($HudStudio::DlgName) == HudTheme::name());
    $HudStudio::Out = "";
    HudStudio::exportCancel();
    ControlsTest::check("studio export Cancel writes nothing", $HudStudio::DlgShown == 0 && String::len($HudStudio::Out) == 0);
    HudStudio::export();
    HudInput::set($HudStudio::DlgName, "bad name?");
    HudStudio::exportOk();
    ControlsTest::check("studio export refuses a bad name", $HudStudio::DlgShown == 1 && String::len($HudStudio::Out) == 0);
    HudInput::set($HudStudio::DlgName, "studiotest");
    HudStudio::exportOk();
    ControlsTest::check("studio export OK writes the theme", $HudStudio::DlgShown == 0 && getWord($HudStudio::Out, 0) == "T" && getWord($HudStudio::Out, 1) == "studiotest" && getWord($HudStudio::Out, 2) == HudTheme::get("frame"));
    HudStudio::close();
    ControlsTest::check("studio closes", $HudStudio::Shown == 0);
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%orig, %i));
    }
}

// ---- a part's own colors (std.hud, std.hudtheme) and the Studio's My HUDs ----
function ControlsTest::parts()
{
    %orig = $HudTheme::Cur;
    %g = $ControlsTest::Gen;
    %hn = "PtHud" @ %g;
    %bn = "PtBtn" @ %g;
    %hp = Obj::named(%hn, "HudPanel", 40, 60, 260, 160, 2);
    HudPanel::setTitle(%hp, "Parts");
    %b = Obj::named(%bn, "HudBoxButton", %hp, 16, 30, 90, "Go");
    %tg = Obj::named("PtTog" @ %g, "HudToggle", %hp, 16, 60, "Sound");
    %bar = Obj::named("PtBar" @ %g, "HudBar", %hp, 16, 90, 120, 10);
    // who made what
    ControlsTest::check("class knows a key and what made it", $Obj::Known[%bn] == 1 && $Obj::ClassOf[%bn] == "HudBoxButton" && $Obj::MadeIn[%bn @ "Text"] == %bn && $Obj::Making == "");
    ControlsTest::check("part of a game control", HudKit::top(%bn @ "Box") == %bn && HudKit::top(%bn @ "Text") == %bn && HudKit::top(%hn @ "Outline") == %hn && HudKit::top("NoSuchThing" @ %g) == "");
    // own colors
    %box = Control::getId(Obj::get(%b, "box"));
    ControlsTest::check("part own color", HudTheme::setPart(%bn, "frame", "#c03020") == 1 && HudTheme::part(%bn, "frame") == "c03020" && HudKit::sameColor(%box.borderColor, HudKit::color("#c03020")));
    ControlsTest::check("part own color leaves the rest", HudKit::sameColor(Control::getId(%hn @ "Outline").borderColor, HudKit::edgeColor()));
    HudTheme::set("frame", "#3070d0");
    ControlsTest::check("theme change keeps a part's own color", HudKit::sameColor(%box.borderColor, HudKit::color("#c03020")) && HudKit::sameColor(Control::getId(%hn @ "Outline").borderColor, HudKit::color("#3070d0")));
    HudTheme::setPart(%bn, "on", "#20a0a0");
    HudBoxButton::setOn(%b, 1);
    ControlsTest::check("part own on color when chosen", HudKit::sameColor(%box.fillColor, HudKit::color("#20a0a0")));
    HudBoxButton::setOn(%b, 0);
    ControlsTest::check("part off is black again", HudKit::sameColor(%box.fillColor, "0 0 0"));
    HudTheme::setPart(%bn, "frame", "");
    ControlsTest::check("part back to the theme", HudTheme::part(%bn, "frame") == "" && HudKit::sameColor(%box.borderColor, HudKit::color("#3070d0")));
    HudTheme::setPart("PtTog" @ %g, "on", "#a040c0");
    HudToggle::set(%tg, 1);
    ControlsTest::check("part own on color of a switch", HudKit::sameColor(Control::getId("PtTog" @ %g @ "T").fillColor, HudKit::color("#a040c0")));
    HudTheme::setPart(%hn, "frame", "#e0c020");
    ControlsTest::check("part own frame of a HUD", HudKit::sameColor(Control::getId(%hn @ "Outline").borderColor, HudKit::color("#e0c020")) && HudKit::sameColor(Control::getId(%hn @ "Tab").borderColor, HudKit::color("#e0c020")) && HudKit::sameColor(%box.borderColor, HudKit::color("#3070d0")));
    // a control made after its own color was set gets it at once
    HudTheme::setPart("PtLate" @ %g, "frame", "#40e080");
    %late = Obj::named("PtLate" @ %g, "HudBoxButton", %hp, 120, 30, 80, "Late");
    ControlsTest::check("part own color on a new control", HudKit::sameColor(Control::getId(Obj::get(%late, "box")).borderColor, HudKit::color("#40e080")));
    ControlsTest::check("part colors are kept", String::findSubStr(HudTheme::parts(), %bn @ " on 20a0a0") != -1 && getWord($HudTheme::SavedParts, 0) == "P" && String::findSubStr($HudTheme::SavedParts, "PtLate" @ %g @ " frame 40e080") != -1);
    ControlsTest::check("part unknown place", HudTheme::setPart(%bn, "nothing", "#ffffff") == 0);
    // a bar follows the theme after a change (it used to keep the color it was made with)
    HudBar::set(%bar, 50);
    HudTheme::set("frame", "#50b0e0");
    HudBar::set(%bar, 60);
    ControlsTest::check("bar follows the theme", HudKit::sameColor(Control::getId("PtBar" @ %g).fillColor, HudKit::color("#50b0e0")));
    // My HUDs in the Studio
    %back = Control::getId(%hn).position;
    HudStudio::open();
    HudStudio::parts();
    ControlsTest::check("my huds steps aside", $HudStudio::Parts == 1 && HudStudio::shown("HudStudio") == 0 && HudStudio::shown("HudStudioSide") == 1 && HudLabel::getText($HudStudio::PPName) == "<f2>Nothing chosen");
    %found = 0;
    %ours = 0;
    for (%i = 0; %i < HudSelect::count($HudStudio::PHudSel); %i++) {
        if (Obj::get($HudStudio::PHudSel, "t" @ %i) == %hn) { %found = 1; }
        if (String::findSubStr(Obj::get($HudStudio::PHudSel, "t" @ %i), "HudStudio") == 0) { %ours = 1; }
    }
    ControlsTest::check("my huds asks for a part first", HudLabel::getText($HudStudio::PAbout) == "<f2>Select a part to color");
    ControlsTest::check("my huds lists the HUDs", %found == 1 && %ours == 0 && HudSelect::getIndex($HudStudio::PHudSel) == -1);
    HudPanel::hide(%hp);
    ControlsTest::check("my huds brings a HUD to the middle", HudStudio::partsHud(%hn) == 1 && Control::getId(%hn).position != %back && HudStudio::shown(%hn) == 1 && HudStudio::shown("HudStudioPick") == 1);
    %k = $HudStudio::PIdx[%bn];
    ControlsTest::check("my huds finds the parts", %k > 0 && String::len($HudStudio::PIdx["PtTog" @ %g]) > 0 && $HudStudio::PIdx[%bn @ "Text"] == "" && $HudStudio::PkN == $HudStudio::PN && $HudStudio::PR[%k] - $HudStudio::PL[%k] == 90);
    HudStudio::partPick(%k);
    ControlsTest::check("my huds picks a part", HudStudio::partKey() == %bn && $HudStudio::HiOn == 1 && HudLabel::getText($HudStudio::PPName) == "<f2>" @ %bn && HudLabel::getText($HudStudio::PPKind) == "<f2>Kind: HudBoxButton");
    HudStudio::partSelect("frame");
    ControlsTest::check("my huds shows the theme's color", HudLabel::getText($HudStudio::PPTok) == "<f2>frame: theme (" @ HudTheme::name() @ ")");
    ControlsTest::check("my huds says what the place is on this part", HudLabel::getText($HudStudio::PAbout) == "<f2>this part's outline");
    ControlsTest::check("my huds leaves a gap round the part", getWord(Control::getId("HudStudioHi" @ $HudStudio::HiGen @ "_0").position, 0) == $HudStudio::PL[%k] - 5 && $HudStudio::HiW == $HudStudio::PR[%k] - $HudStudio::PL[%k] + 4);
    HudStudio::partColor("", "", "#2040e0");
    ControlsTest::check("my huds gives a part its own color", HudTheme::part(%bn, "frame") == "2040e0" && HudKit::sameColor(%box.borderColor, HudKit::color("#2040e0")) && $HudStudio::PUP == 1 && HudLabel::getText($HudStudio::PPTok) == "<f2>frame: own #2040e0");
    HudStudio::partUndo();
    ControlsTest::check("my huds undo", HudTheme::part(%bn, "frame") == "" && $HudStudio::PUP == 0);
    HudStudio::partRedo();
    ControlsTest::check("my huds redo", HudTheme::part(%bn, "frame") == "2040e0" && $HudStudio::PUP == 1);
    HudStudio::partTheme();
    ControlsTest::check("my huds back to the theme color", HudTheme::part(%bn, "frame") == "" && HudKit::sameColor(%box.borderColor, HudKit::edgeColor()) && $HudStudio::PUP == 2);
    ControlsTest::check("my huds knows what a part shows", HudStudio::partUses(%k, "on") == 1 && HudStudio::partUses(%k, "knob") == 0);
    HudStudio::partPick(0);
    ControlsTest::check("my huds picks the HUD's frame", HudStudio::partKey() == %hn && HudLabel::getText($HudStudio::PPKind) == "<f2>Kind: the HUD's frame" && HudLabel::getText($HudStudio::PAbout) == "<f2>HUD outline and tab");
    HudStudio::partsDone();
    ControlsTest::check("my huds done puts it all back", $HudStudio::Parts == 0 && Control::getId(%hn).position == %back && HudStudio::shown(%hn) == 0 && HudStudio::shown("HudStudioSide") == 0 && HudStudio::shown("HudStudioPick") == 0 && HudStudio::shown("HudStudio") == 1);
    HudStudio::parts();
    HudStudio::partsHud(%hn);
    HudStudio::close();
    ControlsTest::check("closing the Studio ends My HUDs too", $HudStudio::Parts == 0 && $HudStudio::Shown == 0 && Control::getId(%hn).position == %back && HudStudio::shown("HudStudioSide") == 0);
    // clean up: no own colors left over from the test
    HudTheme::setPart(%bn, "on", "");
    HudTheme::setPart("PtTog" @ %g, "on", "");
    HudTheme::setPart(%hn, "frame", "");
    HudTheme::setPart("PtLate" @ %g, "frame", "");
    ControlsTest::check("part colors cleaned up", String::findSubStr(HudTheme::parts(), "Pt") == -1);
    for (%i = 0; %i < 4; %i++) {
        HudTheme::set(getWord($HudTheme::Tokens, %i), getWord(%orig, %i));
    }
}
