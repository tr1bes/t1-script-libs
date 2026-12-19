// keys_probe.cs  -  which key binds work, with no menu involved.
//
//   exec("tests\\keys_probe.cs");
//   KeysProbe::on();
//
// Then press these keys in the game and write down which ones print a line:
//   f  g  h  j  k  l   and   space  and  escape  and  up  down
// When you are done:
//   KeysProbe::off();
//
// f and g are bound by plain bindCommand lines, h and j go through eval, and
// k, l, space, escape, up and down are bound like the menu does it. Each key
// prints "probe: <name>" when it is pressed.

function KeysProbe::on()
{
    EditActionMap("stdKeysProbe.sae");
    PushActionMap("stdKeysProbe.sae");

    bindCommand(keyboard0, make, "f", TO, "echo(probe_f);");
    bindCommand(keyboard0, break, "f", TO, "doNothing();");
    bindCommand(keyboard0, make, "g", TO, "echo(probe_g);");
    bindCommand(keyboard0, break, "g", TO, "doNothing();");

    eval("bindCommand(keyboard0, make, \"h\", TO, \"echo(probe_h);\");");
    eval("bindCommand(keyboard0, break, \"h\", TO, \"doNothing();\");");
    eval("bindCommand(keyboard0, make, \"j\", TO, \"echo(probe_j);\");");
    eval("bindCommand(keyboard0, break, \"j\", TO, \"doNothing();\");");

    bindCommand(keyboard0, make, "k", TO, "echo(probe_k);");
    bindCommand(keyboard0, break, "k", TO, "doNothing();");
    bindCommand(keyboard0, make, "l", TO, "echo(probe_l);");
    bindCommand(keyboard0, break, "l", TO, "doNothing();");

    bindCommand(keyboard0, make, "space", TO, "echo(probe_space);");
    bindCommand(keyboard0, break, "space", TO, "doNothing();");
    bindCommand(keyboard0, make, "escape", TO, "echo(probe_escape);");
    bindCommand(keyboard0, break, "escape", TO, "doNothing();");
    bindCommand(keyboard0, make, "up", TO, "echo(probe_up);");
    bindCommand(keyboard0, break, "up", TO, "doNothing();");
    bindCommand(keyboard0, make, "down", TO, "echo(probe_down);");
    bindCommand(keyboard0, break, "down", TO, "doNothing();");
    echo("keys_probe: on. Press f g h j k l space escape up down, then KeysProbe::off();");
}

function KeysProbe::off()
{
    PopActionMap("stdKeysProbe.sae");
    echo("keys_probe: off");
}

function doNothing()
{
    return 0;
}
