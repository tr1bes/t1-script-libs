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
//   - T1 cannot take back a schedule(), so a cancelled timer simply does
//     nothing when its time comes.
//   - A timer whose instance has been destroyed stops by itself.
//   - Shortest allowed delay is 0.1 seconds.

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

    schedule("Timer::fire(" @ %id @ ");", %seconds);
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
function Timer::fire(%id)
{
    if ($Timer::Active[%id] != 1) {
        return;
    }

    %obj = $Timer::Obj[%id];
    if (String::len(Obj::className(%obj)) == 0) {
        $Timer::Active[%id] = 0;       // instance destroyed: stop quietly
        return;
    }

    // Plan the next run BEFORE calling the method, so the method can
    // cancel its own timer.
    if ($Timer::Repeat[%id] == 1) {
        schedule("Timer::fire(" @ %id @ ");", $Timer::Secs[%id]);
    }
    else {
        $Timer::Active[%id] = 0;
    }

    Obj::send(%obj, $Timer::Method[%id], $Timer::Arg[%id]);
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
    schedule("Cooldown::clear(" @ %token @ ");", %seconds);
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
