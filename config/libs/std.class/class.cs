// tclass.cs  -  classes, instances and mixins in plain Tribes 1 script.
// No plugin needed. Load this first.
//
// Style rules, all taken from how real T1 scripts are written:
//   * strings compare with == and !=
//   * case-insensitive compare uses String::ICompare(a, b) == 0
//   * "is this empty?" uses String::len(x) == 0, so a value of 0 is never
//     mistaken for ""
//   * arrays are just names: $A::b[%key] is the variable $A::b<key>
//
// The only engine-dependent pieces are the helpers at the top and Fn::call.
// Run probe.cs to check them on your build.

// ------------------------------------------------------------
// Small helpers
// ------------------------------------------------------------

function Str::isEmpty(%s)
{
    return String::len(%s) == 0;
}

// case-insensitive equality (CHECK: see probe.cs for ICompare's return value)
function Str::eq(%a, %b)
{
    return String::ICompare(%a, %b) == 0;
}

// number of space-separated words.
// getWord() returns -1 (not "") past the end on Tribes 1.40, so words are
// counted by looking for spaces instead.
function Str::wordCount(%s)
{
    %n = 0;
    while (String::len(%s) > 0 && %n < 256) {
        %sp = String::findSubStr(%s, " ");
        if (%sp < 0) {
            %n++;
            return %n;
        }
        if (%sp > 0) {
            %n++;
        }
        %s = String::getSubStr(%s, %sp + 1, 9999);
    }
    return %n;
}

// ------------------------------------------------------------
// Finding out whether a function exists
// ------------------------------------------------------------
// Tribes 1.40 has isFunction, so methods are found automatically.

function Fn::exists(%name)
{
    return isFunction(%name);
}

// ------------------------------------------------------------
// Calling a function by a name that is only known at run time
// ------------------------------------------------------------
// Arguments go through globals so quotes inside them cannot break eval.
// Trailing empty arguments are left off, so functions are never called
// with more arguments than they were given.
// CHECK: eval must be able to assign a function result to a global.
function Fn::call(%fn, %a0, %a1, %a2, %a3, %a4, %a5)
{
    $Fn::a0 = %a0;
    $Fn::a1 = %a1;
    $Fn::a2 = %a2;
    $Fn::a3 = %a3;
    $Fn::a4 = %a4;
    $Fn::a5 = %a5;

    %last = 0;
    if (String::len(%a5) > 0) {
        %last = 5;
    }
    else if (String::len(%a4) > 0) {
        %last = 4;
    }
    else if (String::len(%a3) > 0) {
        %last = 3;
    }
    else if (String::len(%a2) > 0) {
        %last = 2;
    }
    else if (String::len(%a1) > 0) {
        %last = 1;
    }

    %args = "$Fn::a0";
    for (%i = 1; %i <= %last; %i++) {
        %args = %args @ ",$Fn::a" @ %i;
    }

    $Fn::ret = "";
    eval("$Fn::ret = " @ %fn @ "(" @ %args @ ");");
    return $Fn::ret;
}

// ------------------------------------------------------------
// Classes
// ------------------------------------------------------------

// Class::create("Vehicle");
// Safe to run again (hot reload): resets the mixin list, keeps instances.
function Class::create(%name)
{
    $Class::Exists[%name] = 1;
    $Class::Parent[%name] = "";
    $Class::MixinNum[%name] = 0;
}

// Class::extend("Hoverbike", "Vehicle");
function Class::extend(%name, %parent)
{
    if ($Class::Exists[%parent] != 1) {
        echo("Class::extend: parent '" @ %parent @ "' does not exist yet");
    }
    Class::create(%name);
    $Class::Parent[%name] = %parent;
}

// Class::use("Hoverbike", "Logger");
function Class::use(%class, %mixin)
{
    if ($Mixin::Exists[%mixin] != 1) {
        echo("Class::use: mixin '" @ %mixin @ "' is not loaded (exec its file first)");
        return 0;
    }
    if (Class::hasMixin(%class, %mixin)) {
        return 0;
    }

    %n = $Class::MixinNum[%class];
    $Class::MixinOf[%class @ "_" @ %n] = %mixin;
    $Class::MixinNum[%class] = %n + 1;

    // let the mixin set itself up
    if (Fn::exists(%mixin @ "::onUse")) {
        Fn::call(%mixin @ "::onUse", %class);
    }
    return 1;
}

// Does this exact class list the mixin (parents not counted)?
function Class::hasMixin(%class, %mixin)
{
    for (%i = 0; %i < $Class::MixinNum[%class]; %i++) {
        if ($Class::MixinOf[%class @ "_" @ %i] == %mixin) {
            return 1;
        }
    }
    return 0;
}

// Does this class, or any parent, use the mixin?
function Class::uses(%class, %mixin)
{
    while (!Str::isEmpty(%class)) {
        if (Class::hasMixin(%class, %mixin)) {
            return 1;
        }
        %class = $Class::Parent[%class];
    }
    return 0;
}

// Is %class the same as, or a child of, %target?
function Class::isA(%class, %target)
{
    while (!Str::isEmpty(%class)) {
        if (%class == %target) {
            return 1;
        }
        %class = $Class::Parent[%class];
    }
    return 0;
}

// Work out which function answers a method call.
// Order: the class's own function, its mixins (newest first), then the parent.
// Returns the full function name, or "" if nobody defines it.
// %skipOwn = 1 skips the class's own function (used for super calls).
function Class::find(%class, %method, %skipOwn)
{
    while (!Str::isEmpty(%class)) {
        if (!%skipOwn) {
            %fn = %class @ "::" @ %method;
            if (Fn::exists(%fn)) {
                return %fn;
            }
        }
        %skipOwn = 0;

        for (%i = $Class::MixinNum[%class] - 1; %i >= 0; %i--) {
            %fn = $Class::MixinOf[%class @ "_" @ %i] @ "::" @ %method;
            if (Fn::exists(%fn)) {
                return %fn;
            }
        }
        %class = $Class::Parent[%class];
    }
    return "";
}

// ------------------------------------------------------------
// Instances
// ------------------------------------------------------------

// %obj = Obj::new("Hoverbike", "Zed");
// Up to 5 constructor arguments, passed to Class::init.
function Obj::new(%class, %a0, %a1, %a2, %a3, %a4)
{
    if ($Class::Exists[%class] != 1) {
        echo("Obj::new: unknown class '" @ %class @ "'");
        return 0;
    }
    if (Str::isEmpty($Obj::Next)) {
        $Obj::Next = 1000;
    }
    if (Str::isEmpty($Obj::Count)) {
        $Obj::Count = 0;
    }

    $Obj::Next++;
    %id = $Obj::Next;

    $Obj::Class[%id] = %class;
    $Obj::Id[$Obj::Count] = %id;
    $Obj::Slot[%id] = $Obj::Count;
    $Obj::Count++;

    Obj::send(%id, "init", %a0, %a1, %a2, %a3, %a4);
    return %id;
}

function Obj::destroy(%this)
{
    if (Str::isEmpty($Obj::Class[%this])) {
        return 0;
    }

    Obj::send(%this, "onDestroy");

    // take it out of the instance list (swap with the last one)
    %slot  = $Obj::Slot[%this];
    %last  = $Obj::Count - 1;
    %moved = $Obj::Id[%last];
    $Obj::Id[%slot] = %moved;
    $Obj::Slot[%moved] = %slot;
    $Obj::Count = %last;

    // clear its fields
    %list = $Obj::Names[%this];
    %n = Str::wordCount(%list);
    for (%i = 0; %i < %n; %i++) {
        %key = %this @ "_" @ getWord(%list, %i);
        $Obj::Field[%key] = "";
        $Obj::Seen[%key] = "";
    }
    $Obj::Names[%this] = "";
    $Obj::Class[%this] = "";
    $Obj::Slot[%this] = "";
    return 1;
}

// Fields. Field names are plain words. For array-like data build the name:
//   Obj::set(%this, "carrier" @ %team, %player);
function Obj::set(%this, %field, %value)
{
    %key = %this @ "_" @ %field;
    if ($Obj::Seen[%key] != 1) {
        $Obj::Seen[%key] = 1;
        $Obj::Names[%this] = $Obj::Names[%this] @ " " @ %field;
    }
    $Obj::Field[%key] = %value;
    return %value;
}

function Obj::get(%this, %field)
{
    return $Obj::Field[%this @ "_" @ %field];
}

// Call a method on an instance. Missing methods are silently skipped.
// Every method receives the instance id as its first argument.
//   Obj::send(%obj, "boost", 5);
function Obj::send(%this, %method, %a0, %a1, %a2, %a3, %a4)
{
    %fn = Class::find($Obj::Class[%this], %method, 0);
    if (Str::isEmpty(%fn)) {
        return "";
    }
    return Fn::call(%fn, %this, %a0, %a1, %a2, %a3, %a4);
}

// Call the next implementation up the chain from %class.
//   function Hoverbike::boost(%this, %amt) {
//       Obj::super("Hoverbike", %this, "boost", %amt * 2);
//   }
function Obj::super(%class, %this, %method, %a0, %a1, %a2, %a3, %a4)
{
    %fn = Class::find(%class, %method, 1);
    if (Str::isEmpty(%fn)) {
        return "";
    }
    return Fn::call(%fn, %this, %a0, %a1, %a2, %a3, %a4);
}

function Obj::className(%this)
{
    return $Obj::Class[%this];
}

// ------------------------------------------------------------
// Mixins
// ------------------------------------------------------------

function Mixin::create(%name)
{
    $Mixin::Exists[%name] = 1;
}

// Call a method on every live instance whose class uses the mixin.
// Do not destroy instances from inside a broadcast handler.
function Mixin::broadcast(%mixin, %method, %a0, %a1, %a2, %a3, %a4)
{
    %n = $Obj::Count;
    for (%i = 0; %i < %n; %i++) {
        %id = $Obj::Id[%i];
        if (Class::uses($Obj::Class[%id], %mixin)) {
            Obj::send(%id, %method, %a0, %a1, %a2, %a3, %a4);
        }
    }
}

// ------------------------------------------------------------
// Named objects: one instance per key, safe to run again
// ------------------------------------------------------------
//
//   %hud = Obj::named("MyHud", "HudPanel", 440, 8, 200, 130, 1);
//
// The first time, this makes the object (like Obj::new) and remembers it under
// the key "MyHud". Run the script again and you get the SAME object back, with
// no second copy and no constructor call. This is the library's "Loaded" flag.
//
//   Obj::isLoaded("MyHud")    1 if that object exists, otherwise 0
//   Obj::find("MyHud")        its id, or "" if it is not loaded
//
// Destroy the object (Obj::destroy) and the key is free again.
// Keys should be letters and digits only (they can end up in variable and GUI
// object names).

function Obj::named(%key, %class, %a0, %a1, %a2, %a3, %a4)
{
    if (Obj::isLoaded(%key)) {
        return $Obj::Named[%key];
    }
    $Obj::NewKey = %key;
    %obj = Obj::new(%class, %a0, %a1, %a2, %a3, %a4);
    $Obj::NewKey = "";
    $Obj::Named[%key] = %obj;
    return %obj;
}

function Obj::isLoaded(%key)
{
    %obj = $Obj::Named[%key];
    if (String::len(%obj) == 0) {
        return 0;
    }
    if (String::len(Obj::className(%obj)) == 0) {
        return 0;
    }
    return 1;
}

function Obj::find(%key)
{
    if (Obj::isLoaded(%key)) {
        return $Obj::Named[%key];
    }
    return "";
}

// For a constructor (Class::init) that was started by Obj::named: the key it
// was given, or "". Read it FIRST in init, before creating other objects.
function Obj::newKey()
{
    return $Obj::NewKey;
}
