// hub.cs  -  one key that opens a short list of your panels.
//
//   import("std.hub");
//
//   Hub::openKey("F7");                          // this key opens and closes the list
//   Hub::add("My panel", "MyMod::openPanel");    // add your own: a label and a function to call
//
// Up and down choose, space opens the panel, escape closes the list.
//
// These panels are in the list by themselves, as long as their library is loaded:
//   Scripts (std.scripts), Settings (std.settings, once something has added a toggle or slider)
//   and When rules (std.when).
// Nothing is required: a library that is not loaded is simply not shown, and the list is
// built each time it opens, so a library you import later shows up too.
//
// Hub::add("label", "Function")   adds an item (the same label again replaces its function)
// Hub::remove("label")            takes an item away, also a built-in one
// Hub::open()  Hub::close()  Hub::flip()  Hub::openKey("F7")
//
// The panel you pick opens after the list closes, so it can use the keys itself. Needs the
// HUD manager, like std.menu.

function Hub::find(%label)
{
    for (%i = 0; %i < $Hub::N; %i++) {
        if (Str::eq($Hub::Label[%i], %label)) {
            return %i;
        }
    }
    return -1;
}

function Hub::add(%label, %fn)
{
    %i = Hub::find(%label);
    if (%i == -1) {
        %i = $Hub::N + 0;
        $Hub::N = %i + 1;
    }
    $Hub::Label[%i] = %label;
    $Hub::Fn[%i] = %fn;
    $Hub::Gone[%i] = 0;
    return %i;
}

function Hub::remove(%label)
{
    %i = Hub::find(%label);
    if (%i == -1) {
        $Hub::Skipped = $Hub::Skipped @ "|" @ %label @ "|";      // a built-in one: remember not to show it
        return 0;
    }
    $Hub::Gone[%i] = 1;
    return 1;
}

// the panels the libraries already have
function Hub::shown(%label)
{
    if (String::findSubStr($Hub::Skipped, "|" @ %label @ "|") != -1) {
        return 0;
    }
    return 1;
}

function Hub::builtin(%m)
{
    if (isFunction("Scripts::open") && Hub::shown("Scripts")) {
        KeyMenu::add(%m, "Scripts", "Hub::go", "Scripts::open");
    }
    if (isFunction("Settings::open") && $Settings::N > 0 && Hub::shown("Settings")) {
        KeyMenu::add(%m, "Settings", "Hub::go", "Settings::open");
    }
    if (isFunction("When::panel") && Hub::shown("When rules")) {
        KeyMenu::add(%m, "When rules", "Hub::go", "When::panel");
    }
}

function Hub::menu()
{
    %m = Obj::named("HubMenu", "KeyMenu", 40, 60, 300, 8);
    KeyMenu::title(%m, "Panels   space: open");
    return %m;
}

function Hub::go(%fn, %label)
{
    Fn::call(%fn);
}

function Hub::open()
{
    %m = Hub::menu();
    KeyMenu::clear(%m);
    Hub::builtin(%m);
    for (%i = 0; %i < $Hub::N; %i++) {
        if ($Hub::Gone[%i] != 1) {
            KeyMenu::add(%m, $Hub::Label[%i], "Hub::go", $Hub::Fn[%i]);
        }
    }
    if (Obj::get(%m, "n") == 0) {
        KeyMenu::add(%m, "(no panels loaded)", "", "");
    }
    KeyMenu::open(%m);
}

function Hub::close()
{
    KeyMenu::close();
}

function Hub::flip()
{
    if (KeyMenu::isOpen()) {
        KeyMenu::close();
    }
    else {
        Hub::open();
    }
}

function Hub::openKey(%key)
{
    KeyMenu::bindKey(%key, "Hub::flip();");
}
