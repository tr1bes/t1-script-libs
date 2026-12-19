// probe_engine.cs  -  checks two engine features that std.hook would need.
// Run it in a separate file from tests\probe.cs: if your build does not understand
// something here, only this file stops, not the main probe.
//
//   exec("tests\\probe_engine.cs");
//   ProbeEngine::run();
//
// Send me the PASS / FAIL lines and any console errors.

function ProbeEngine::check(%name, %ok)
{
    if (%ok) {
        echo("PASS  " @ %name);
    }
    else {
        echo("FAIL  " @ %name);
    }
}

// plain names, like your attachtest.cs
function PeTarget(%a)
{
    return %a;
}

function PeBefore(%a)
{
    %a = 5;
}

function PeAfter(%a)
{
    return_chained %ret * 2;
}

function PeHalt(%a)
{
    halt "stopped";
}

// names with ::
function Pe::target(%a)
{
    return %a;
}

function Pe::before(%a)
{
    %a = 5;
}

function ProbeEngine::run()
{
    echo("--- attach with plain names, from an eval string ---");
    ProbeEngine::check("target works alone", PeTarget(1) == 1);
    eval("PeBefore.attach(PeTarget, before);");
    ProbeEngine::check("before hook changed the argument", PeTarget(1) == 5);
    eval("PeBefore.detach();");
    ProbeEngine::check("detach removes it", PeTarget(1) == 1);

    eval("PeAfter.attach(PeTarget, after);");
    ProbeEngine::check("after hook changed the result (1 * 2)", PeTarget(1) == 2);
    eval("PeAfter.detach();");

    eval("PeHalt.attach(PeTarget, before);");
    ProbeEngine::check("halt stopped the call", PeTarget(1) == "stopped");
    eval("PeHalt.detach();");
    ProbeEngine::check("target works again", PeTarget(1) == 1);

    echo("--- attach with names that contain :: ---");
    eval("Pe::before.attach(Pe::target, before);");
    ProbeEngine::check("Pe::before attached to Pe::target", Pe::target(1) == 5);
    eval("Pe::before.detach();");
    ProbeEngine::check("detach of a :: name", Pe::target(1) == 1);

    echo("--- attach with names built from text ---");
    %hook = "Pe::before";
    %target = "Pe::target";
    eval(%hook @ ".attach(" @ %target @ ", before);");
    ProbeEngine::check("attached from variables", Pe::target(1) == 5);
    eval(%hook @ ".detach();");
    ProbeEngine::check("detached from variables", Pe::target(1) == 1);

    echo("--- reading a variable by name (std.watch uses eval for this) ---");
    $ProbeEngine::Value = "hello";
    %name = "$ProbeEngine::Value";
    eval("$ProbeEngine::Tmp = " @ %name @ ";");
    ProbeEngine::check("eval can read a variable by name", $ProbeEngine::Tmp == "hello");
}
