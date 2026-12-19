// menu_probe.cs  -  finds out why the menu panel or its keys fail.
//
//   exec("tests\\menu_probe.cs");
//   MenuProbe::run();
//
// Send me everything it prints, including the red error lines.

import("std.menu");

function MenuProbe::bindDirect()
{
    bindCommand(keyboard0, make, "F11", TO, "echo(probe_direct_make);");
}

function MenuProbe::bindDirectBreak()
{
    bindCommand(keyboard0, break, "F11", TO, "echo(probe_direct_break);");
}

function MenuProbe::bindEval()
{
    eval("bindCommand(keyboard0, make, \"F11\", TO, \"echo(probe_eval);\");");
}

function MenuProbe::bindEvalPlain()
{
    eval("bindCommand(keyboard, make, \"F11\", TO, \"echo(probe_eval_plain);\");");
}

function MenuProbe::bindInMap()
{
    EditActionMap("stdProbeMap.sae");
    PushActionMap("stdProbeMap.sae");
    bindCommand(keyboard0, make, "F10", TO, "echo(probe_in_map);");
    PopActionMap("stdProbeMap.sae");
}

function MenuProbe::panel(%name, %shaded)
{
    %p = Obj::named(%name, "HudPanel", 200, 100, 180, 100, %shaded);
    echo("  " @ %name @ " -> object " @ %p @ ", GUI id " @ Control::getId(%name));
}

function MenuProbe::run()
{
    echo("menu_probe: std.menu version " @ $KeyMenu::Version);
    echo("Hud::New exists: " @ isFunction("Hud::New") @ "   line height: " @ $HudKit::lineHeight);

    echo("1. direct Hud::New, shaded");
    Hud::New("ProbeDirect", 200, 100, 180, 100, "HudKit::noop", "HudKit::noop", "shaded");
    echo("  GUI id " @ Control::getId("ProbeDirect"));

    echo("2. HudPanel, not shaded");
    MenuProbe::panel("ProbePlain", 0);
    echo("3. HudPanel, shaded");
    MenuProbe::panel("ProbeShaded", 1);

    echo("4. bindCommand direct, make");
    MenuProbe::bindDirect();
    echo("5. bindCommand direct, break");
    MenuProbe::bindDirectBreak();
    echo("6. bindCommand through eval, keyboard0");
    MenuProbe::bindEval();
    echo("7. bindCommand through eval, keyboard");
    MenuProbe::bindEvalPlain();
    echo("8. bindCommand inside an action map");
    MenuProbe::bindInMap();
    echo("menu_probe: done");
}
