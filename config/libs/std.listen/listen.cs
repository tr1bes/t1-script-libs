// listen.cs  -  mixin that turns server text into method calls.
// Load after tclass.cs.
//
//   Listen::on("FlagWatch", "{player} took the {team} flag", "onTaken");
//
// It hears the server's text by itself: the first Listen::on puts a hook on
// onClientMessage (std.hook) and passes it every normal message. You do not wire
// anything. You can still hand it a line by hand to test:
//   Listen::feed("Zed took the Red flag");
//
// Pattern rules:
//   * words are split on spaces; literal words must match, any letter case
//   * {name} captures one or more words, up to the next literal word
//   * a {name} at the very end captures the rest of the line
//   * two {names} in a row are not supported
//   * up to 4 captures are passed to the method, in order

Mixin::create("Listen");

function Listen::on(%class, %pattern, %method)
{
    Listen::wire();

    if (Str::isEmpty($Listen::Count)) {
        $Listen::Count = 0;
    }

    // adding the same rule again (hot reload) replaces it
    for (%i = 0; %i < $Listen::Count; %i++) {
        if ($Listen::Class[%i] == %class && $Listen::Pat[%i] == %pattern) {
            $Listen::Method[%i] = %method;
            return;
        }
    }

    %n = $Listen::Count;
    $Listen::Class[%n]  = %class;
    $Listen::Pat[%n]    = %pattern;
    $Listen::Method[%n] = %method;
    $Listen::Count = %n + 1;
}

// Does %msg fit %pat? On success the captures are in $Listen::Cap[0..3].
function Listen::match(%pat, %msg)
{
    %pn = Str::wordCount(%pat);
    %mn = Str::wordCount(%msg);
    %mi = 0;
    %caps = 0;
    $Listen::Cap[0] = "";
    $Listen::Cap[1] = "";
    $Listen::Cap[2] = "";
    $Listen::Cap[3] = "";

    for (%p = 0; %p < %pn; %p++) {
        %w = getWord(%pat, %p);

        if (String::starts(%w, "{")) {
            // placeholder: needs at least one word
            if (%mi >= %mn) {
                return 0;
            }

            %stop = "";
            if (%p + 1 < %pn) {
                %stop = getWord(%pat, %p + 1);
            }

            %cap = getWord(%msg, %mi);
            %mi++;

            if (Str::isEmpty(%stop)) {
                // last placeholder takes the rest of the line
                while (%mi < %mn) {
                    %cap = %cap @ " " @ getWord(%msg, %mi);
                    %mi++;
                }
            }
            else {
                // take words until the next literal word shows up
                while (%mi < %mn && !Str::eq(getWord(%msg, %mi), %stop)) {
                    %cap = %cap @ " " @ getWord(%msg, %mi);
                    %mi++;
                }
            }

            if (%caps < 4) {
                $Listen::Cap[%caps] = %cap;
            }
            %caps++;
        }
        else {
            // literal word must match
            if (%mi >= %mn) {
                return 0;
            }
            if (!Str::eq(getWord(%msg, %mi), %w)) {
                return 0;
            }
            %mi++;
        }
    }

    // the whole message must be used up
    if (%mi < %mn) {
        return 0;
    }
    return 1;
}

// Hand every incoming line of server text to this.
function Listen::feed(%msg)
{
    for (%r = 0; %r < $Listen::Count; %r++) {
        if (Listen::match($Listen::Pat[%r], %msg)) {
            // copy captures now; a handler may trigger another feed
            %c0 = $Listen::Cap[0];
            %c1 = $Listen::Cap[1];
            %c2 = $Listen::Cap[2];
            %c3 = $Listen::Cap[3];

            %target = $Listen::Class[%r];
            %method = $Listen::Method[%r];

            %n = $Obj::Count;
            for (%i = 0; %i < %n; %i++) {
                %id = $Obj::Id[%i];
                if (Class::isA($Obj::Class[%id], %target)) {
                    Obj::send(%id, %method, %c0, %c1, %c2, %c3);
                }
            }
        }
    }
}

// ------------------------------------------------------------
// Hearing the server's text: hooked by the first Listen::on
// ------------------------------------------------------------

// every message from the server passes here first (the parameters match onClientMessage)
function Listen::message(%cl, %msg, %type)
{
    if (%type == 0) {
        Listen::feed(%msg);
    }
}

function Listen::wire()
{
    if ($Listen::wired == 1) {
        return;
    }
    $Listen::wired = 1;
    Hook::before("onClientMessage", "Listen::message");
}
