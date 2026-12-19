// test_demo.cs  -  how to write tests.
//
//   exec("demos\\test_demo.cs");
//   TestDemo::run();
//
// Expected (one check fails on purpose, to show what a failure looks like):
//   FAIL  [Maths/on purpose] this one fails: expected [6] got [5]
//   Tests: 3 run, 2 passed, 1 failed  (5 checks, 1 failed)

import("std.test");

function Maths::add(%a, %b)
{
    return %a + %b;
}

function Maths::testAdd()
{
    Assert::equal(Maths::add(2, 3), 5, "2 + 3");
    Assert::equal(Maths::add(-1, 1), 0, "-1 + 1");
}

function Maths::testCompare()
{
    Assert::greater(Maths::add(2, 3), 4, "bigger than 4");
    Assert::true(Maths::add(1, 0), "1 + 0 is true");
}

function Maths::testOnPurpose()
{
    Assert::equal(Maths::add(2, 3), 6, "this one fails");
}

function TestDemo::run()
{
    Test::clear();
    Test::add("Maths", "adding", "Maths::testAdd");
    Test::add("Maths", "comparing", "Maths::testCompare");
    Test::add("Maths", "on purpose", "Maths::testOnPurpose");
    Test::run();
}
