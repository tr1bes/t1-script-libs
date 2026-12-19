// timer.cs  -  delayed calls, repeating calls and cooldowns.
//
// Timers call a METHOD on an INSTANCE, so they fit the class style:
//
//   %id = Timer::after(%obj, "onWarn", 5);       // once, in 5 seconds
//   %id = Timer::every(%obj, "onTick", 1);       // every second
//   %id = Timer::after(%obj, "onWarn", 5, "hi"); // one optional argument
//   Timer::cancel(%id);
//   Timer::cancelAll(%obj);
//   Timer::isActive(%id);
//   Timer::run("MyMod::tick", 0.1);     // a plain function, every 0.1 s, for good
//   Timer::stop("MyMod::tick");
//
// The method is found with Obj::send, so it can be on the class, one of
// its mixins or a parent class:   function MyClass::onWarn(%this, %arg)
//
// Cooldowns:
//
//   if (Cooldown::try(%obj, "greet", 30)) {  // 1 and starts, or 0 if waiting
//       echo("hello");
//   }
//   Cooldown::start(%obj, "greet", 30);
//   Cooldown::ready(%obj, "greet");
//
// Notes
//   - A cancelled timer is not taken off the schedule: it does nothing when its
//     time comes.
//   - A timer whose instance has been destroyed stops by itself.
//   - Shortest allowed delay is 0.1 seconds.
//   - Timers started before you first connect are scheduled again when you connect
//     (see Timer::rearm at the bottom), so a script can start a timer at load time.

function Timer::add(%obj, %method, %seconds, %arg, %repeat)
{
    if (String::len($Timer::Next) == 0) {
        $Timer::Next = 0;
    }
    if (%seconds < 0.1) {
        %seconds = 0.1;
    }
    $Timer::Next++;
    %id = $Timer::Next;

    $Timer::Obj[%id] = %obj;
    $Timer::Method[%id] = %method;
    $Timer::Arg[%id] = %arg;
    $Timer::Secs[%id] = %seconds;
    $Timer::Repeat[%id] = %repeat;
    $Timer::Active[%id] = 1;
    $Timer::Gen[%id] = 0;

    Schedule::Add("Timer::fire(" @ %id @ ", 0);", %seconds);
    return %id;
}

function Timer::after(%obj, %method, %seconds, %arg)
{
    return Timer::add(%obj, %method, %seconds, %arg, 0);
}

function Timer::every(%obj, %method, %seconds, %arg)
{
    return Timer::add(%obj, %method, %seconds, %arg, 1);
}

// Internal: runs when a scheduled time arrives.
function Timer::fire(%id, %gen)
{
    if ($Timer::Active[%id] != 1 || %gen != $Timer::Gen[%id]) {
        return;
    }

    %fn = $Timer::Fn[%id];
    %obj = $Timer::Obj[%id];
    if (String::len(%fn) == 0 && String::len(Obj::className(%obj)) == 0) {
        $Timer::Active[%id] = 0;       // instance destroyed: stop quietly
        return;
    }

    // Plan the next run BEFORE calling the method, so the method can
    // cancel its own timer.
    if ($Timer::Repeat[%id] == 1) {
        Schedule::Add("Timer::fire(" @ %id @ ", " @ %gen @ ");", $Timer::Secs[%id]);
    }
    else {
        $Timer::Active[%id] = 0;
    }

    if (String::len(%fn) > 0) {
        Fn::call(%fn, $Timer::Arg[%id]);
    }
    else {
        Obj::send(%obj, $Timer::Method[%id], $Timer::Arg[%id]);
    }
}

// Call a plain function every so often, for as long as the game runs:
//   Timer::run("AutoKit::tick", 0.1);
// Running it again for the same function does nothing, so it is safe to reload a script.
// Timer::stop("AutoKit::tick") ends it.
function Timer::run(%fn, %seconds, %arg)
{
    for (%id = 1; %id <= $Timer::Next; %id++) {
        if ($Timer::Active[%id] == 1 && Str::eq($Timer::Fn[%id], %fn)) {
            return %id;
        }
    }
    %id = Timer::add("", "", %seconds, %arg, 1);
    $Timer::Fn[%id] = %fn;
    return %id;
}

function Timer::stop(%fn)
{
    for (%id = 1; %id <= $Timer::Next; %id++) {
        if (Str::eq($Timer::Fn[%id], %fn)) {
            $Timer::Active[%id] = 0;
        }
    }
}

function Timer::cancel(%id)
{
    $Timer::Active[%id] = 0;
}

function Timer::isActive(%id)
{
    if ($Timer::Active[%id] == 1) {
        return 1;
    }
    return 0;
}

function Timer::cancelAll(%obj)
{
    for (%i = 1; %i <= $Timer::Next; %i++) {
        if ($Timer::Obj[%i] == %obj) {
            $Timer::Active[%i] = 0;
        }
    }
}

// ------------------------------------------------------------
// Cooldowns
// ------------------------------------------------------------

function Cooldown::start(%obj, %name, %seconds)
{
    if (String::len($Cooldown::Next) == 0) {
        $Cooldown::Next = 0;
    }
    $Cooldown::Next++;
    %token = $Cooldown::Next;
    %key = %obj @ "_" @ %name;

    $Cooldown::On[%key] = 1;
    $Cooldown::Token[%key] = %token;     // newest start wins
    $Cooldown::Key[%token] = %key;
    Schedule::Add("Cooldown::clear(" @ %token @ ");", %seconds);
}

// Internal: runs when a cooldown ends. An older start is ignored.
function Cooldown::clear(%token)
{
    %key = $Cooldown::Key[%token];
    if ($Cooldown::Token[%key] == %token) {
        $Cooldown::On[%key] = 0;
    }
}

function Cooldown::ready(%obj, %name)
{
    if ($Cooldown::On[%obj @ "_" @ %name] == 1) {
        return 0;
    }
    return 1;
}

// 1 and starts the cooldown if it was ready, otherwise 0.
function Cooldown::try(%obj, %name, %seconds)
{
    if (Cooldown::ready(%obj, %name) == 0) {
        return 0;
    }
    Cooldown::start(%obj, %name, %seconds);
    return 1;
}

// Scheduled calls made before your first connection are lost when you connect (this is
// why old scripts start their loops from eventConnected). So on every connect each
// timer still running is scheduled again. Its generation number goes up, which makes any
// copy that survived do nothing, so a timer never fires twice.
function Timer::rearm()
{
    for (%id = 1; %id <= $Timer::Next; %id++) {
        if ($Timer::Active[%id] == 1) {
            $Timer::Gen[%id] = $Timer::Gen[%id] + 1;
            Schedule::Add("Timer::fire(" @ %id @ ", " @ $Timer::Gen[%id] @ ");", $Timer::Secs[%id]);
        }
    }
}

Event::Attach(eventConnected, "Timer::rearm();");
