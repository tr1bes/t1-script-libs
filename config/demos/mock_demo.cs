// mock_demo.cs  -  stand in for a function, then put it back.
//
//   exec("demos\\mock_demo.cs");
//   MockDemo::run();

import("std.mock");

function MockDemo::team(%cl)
{
    return 0;
}

function MockDemo::fakeTeam(%cl)
{
    return %cl + 100;
}

function MockDemo::run()
{
    echo(MockDemo::team(5));                              // 0   the real function

    Mock::returns("MockDemo::team", 1, "cl");
    echo(MockDemo::team(5));                              // 1   answered without running
    echo(Mock::calls("MockDemo::team"));                  // 1

    Mock::with("MockDemo::team", "MockDemo::fakeTeam", "cl");
    echo(MockDemo::team(5));                              // 105 answered by your own function
    Mock::list();

    Mock::restoreAll();
    echo(MockDemo::team(5));                              // 0   the real function again
}
