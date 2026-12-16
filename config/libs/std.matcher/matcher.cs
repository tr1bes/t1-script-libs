// matcher.cs  -  mixin that turns server text into method calls.
// Load after tclass.cs.
//
//   Matcher::add("FlagWatch", "{player} took the {team} flag", "onTaken");
//
// Something has to hand it each incoming line of server text:
//   Matcher::feed(%message);
// Wire that one call to whatever hook your scripts already use to see
// messages (a before/after hook on the message function works).
//
// Pattern rules:
//   * words are split on spaces; literal words must match, any letter case
//   * {name} captures one or more words, up to the next literal word
//   * a {name} at the very end captures the rest of the line
//   * two {names} in a row are not supported
//   * up to 4 captures are passed to the method, in order

Mixin::create("Matcher");

function Matcher::add(%class, %pattern, %method)
{
    if (Str::isEmpty($Matcher::Count)) {
        $Matcher::Count = 0;
    }

    // adding the same rule again (hot reload) replaces it
    for (%i = 0; %i < $Matcher::Count; %i++) {
        if ($Matcher::Class[%i] == %class && $Matcher::Pat[%i] == %pattern) {
            $Matcher::Method[%i] = %method;
            return;
        }
    }

    %n = $Matcher::Count;
    $Matcher::Class[%n]  = %class;
    $Matcher::Pat[%n]    = %pattern;
    $Matcher::Method[%n] = %method;
    $Matcher::Count = %n + 1;
}

// Does %msg fit %pat? On success the captures are in $Matcher::Cap[0..3].
function Matcher::match(%pat, %msg)
{
    %pn = Str::wordCount(%pat);
    %mn = Str::wordCount(%msg);
    %mi = 0;
    %caps = 0;
    $Matcher::Cap[0] = "";
    $Matcher::Cap[1] = "";
    $Matcher::Cap[2] = "";
    $Matcher::Cap[3] = "";

    for (%p = 0; %p < %pn; %p++) {
        %w = getWord(%pat, %p);

        if (String::getSubStr(%w, 0, 1) == "{") {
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
                $Matcher::Cap[%caps] = %cap;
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
function Matcher::feed(%msg)
{
    for (%r = 0; %r < $Matcher::Count; %r++) {
        if (Matcher::match($Matcher::Pat[%r], %msg)) {
            // copy captures now; a handler may trigger another feed
            %c0 = $Matcher::Cap[0];
            %c1 = $Matcher::Cap[1];
            %c2 = $Matcher::Cap[2];
            %c3 = $Matcher::Cap[3];

            %target = $Matcher::Class[%r];
            %method = $Matcher::Method[%r];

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
