// loop_demo.cs  -  see what the importer does with a circular import.
//
//   exec("examples\\loop_demo.cs");
//   LoopDemo::run();
//
// demo.a needs demo.b and demo.b needs demo.a (a loop). demo.c needs demo.d and
// demo.d needs nothing (fine). The four tiny libraries are in examples\loop_demo\.

function LoopDemo::addPath()
{
    if ($LoopDemo::PathAdded != 1) {
        $LoopDemo::PathAdded = 1;
        Library::path("examples\\loop_demo\\");
    }
}

LoopDemo::addPath();

function LoopDemo::run()
{
    echo("--- a loop: demo.a <-> demo.b ---");
    %ok = import("demo.a");
    // expect these lines from the importer, in this order:
    //   import: circular import of 'demo.a'
    //   import: 'demo.b' needs 'demo.a', which could not be loaded
    //   import: 'demo.b' could not be loaded
    //   import: 'demo.a' needs 'demo.b', which could not be loaded
    //   import: 'demo.a' could not be loaded
    echo("import returned " @ %ok);                                // expect: 0
    echo("a loaded: " @ Library::isLoaded("demo.a"));              // expect: (empty or 0)
    echo("b loaded: " @ Library::isLoaded("demo.b"));              // expect: (empty or 0)

    echo("--- no loop: demo.c needs demo.d ---");
    %ok = import("demo.c");
    echo("import returned " @ %ok);                                // expect: 1
    echo("c loaded: " @ Library::isLoaded("demo.c"));              // expect: 1
    echo("d loaded: " @ Library::isLoaded("demo.d"));              // expect: 1 (loaded first)
}
