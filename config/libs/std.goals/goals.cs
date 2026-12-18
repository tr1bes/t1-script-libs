// goals.cs  -  get told when a stat reaches a number.
//
//   import("std.goals");
//
//   Goal::add("fragger", "kills", 10, "MyMod::onGoal");   anyone who reaches 10 kills
//   Goal::me("capper", "caps", 2, "MyMod::onGoal");       only you
//
//   function MyMod::onGoal(%goal, %name, %value)
//   {
//       echo(%name @ " reached " @ %value @ " (" @ %goal @ ")");
//   }
//
//   Goal::remove("fragger");
//   Goal::clear();            remove every goal
//   Goal::list();             print them
//   Goal::count();
//
// A goal fires once per player per match, and starts again when std.stats resets.
// The goal name is any one word. Defining a goal with the same name again replaces
// it, so it is safe to run your script again. Do not add or remove goals from
// inside the function a goal calls. The stat can be any std.stats stat, including
// your own.

function Goal::index(%name)
{
    %n = Goal::count();
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Goal::Name[%i], %name)) {
            return %i;
        }
    }
    return -1;
}

function Goal::count()
{
    if (String::len($Goal::N) == 0) {
        return 0;
    }
    return $Goal::N;
}

function Goal::define(%name, %stat, %target, %fn, %mineOnly)
{
    %i = Goal::index(%name);
    if (%i < 0) {
        %i = Goal::count();
        $Goal::N = %i + 1;
        $Goal::Fired[%i] = Map::create();
    }
    $Goal::Name[%i] = %name;
    $Goal::Stat[%i] = %stat;
    $Goal::Target[%i] = %target;
    $Goal::Fn[%i] = %fn;
    $Goal::Mine[%i] = %mineOnly;
    return %i;
}

function Goal::add(%name, %stat, %target, %fn)
{
    return Goal::define(%name, %stat, %target, %fn, 0);
}

function Goal::me(%name, %stat, %target, %fn)
{
    return Goal::define(%name, %stat, %target, %fn, 1);
}

function Goal::remove(%name)
{
    %i = Goal::index(%name);
    if (%i < 0) {
        return 0;
    }
    %last = Goal::count() - 1;
    Map::destroy($Goal::Fired[%i]);
    if (%i != %last) {
        // move the last goal into the gap
        $Goal::Name[%i] = $Goal::Name[%last];
        $Goal::Stat[%i] = $Goal::Stat[%last];
        $Goal::Target[%i] = $Goal::Target[%last];
        $Goal::Fn[%i] = $Goal::Fn[%last];
        $Goal::Mine[%i] = $Goal::Mine[%last];
        $Goal::Fired[%i] = $Goal::Fired[%last];
    }
    $Goal::Name[%last] = "";
    $Goal::Fired[%last] = "";
    $Goal::N = %last;
    return 1;
}

function Goal::clear()
{
    while (Goal::count() > 0) {
        Goal::remove($Goal::Name[0]);
    }
}

function Goal::list()
{
    %n = Goal::count();
    echo("Goals (" @ %n @ "):");
    for (%i = 0; %i < %n; %i++) {
        %who = "anyone";
        if ($Goal::Mine[%i] == 1) {
            %who = "you";
        }
        echo("  " @ $Goal::Name[%i] @ ": " @ %who @ " reaching " @ $Goal::Target[%i] @ " " @ $Goal::Stat[%i] @ " -> " @ $Goal::Fn[%i]);
    }
}

// ------------------------------------------------------------
// Watching the stats
// ------------------------------------------------------------

Class::create("GoalTracker");

function GoalTracker::init(%this)
{
    Obj::Event(%this, "onStatChanged");
    Obj::Event(%this, "onStatsReset");
}

function GoalTracker::onStatChanged(%this, %name, %stat)
{
    %n = Goal::count();
    if (%n == 0) {
        return;
    }
    %me = Client::GetName(getManagerId());
    %value = PlayerStats::get(%name, %stat);
    for (%i = 0; %i < %n; %i++) {
        if (Str::eq($Goal::Stat[%i], %stat) && %value >= $Goal::Target[%i]) {
            if ($Goal::Mine[%i] != 1 || Str::eq(%name, %me)) {
                if (!Map::has($Goal::Fired[%i], %name)) {
                    Map::set($Goal::Fired[%i], %name, 1);
                    Fn::call($Goal::Fn[%i], $Goal::Name[%i], %name, %value);
                }
            }
        }
    }
}

// a new match: every goal can fire again
function GoalTracker::onStatsReset(%this)
{
    %n = Goal::count();
    for (%i = 0; %i < %n; %i++) {
        Map::clear($Goal::Fired[%i]);
    }
}

Obj::named("GoalTrackerApp", "GoalTracker");
