// grid.cs  -  part of std.hud: HudGrid: a table with a header row, sorting, a picked row and a scroll bar.
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudGrid: a table with a header row, sorting, a picked row and a scroll bar
// ------------------------------------------------------------
//   %g = Obj::named("Players", "HudGrid", %panel, 10, 30, 300, 12);   // 12 rows show at once
//   HudGrid::addColumn(%g, "Name", 160);
//   HudGrid::addColumn(%g, "Score", 60, "right");
//   HudGrid::addRow(%g, "Link", 12);
//   HudGrid::onSelect(%g, "MyMod::picked", arg);                        // MyMod::picked(arg, row)
// Click a heading to sort by it (again to reverse it), click a row to pick it, drag the bar or click
// above or below it to scroll. In a panel opened with KeyMenu::claimPanel, up and down move the picked
// row and left and right go a page. Add every column before the first row: the rows are made after
// the headings, and a heading made later would sit on top of the row buttons and swallow their clicks.
// Only the rows that show have controls; the data is kept in $HudGrid::Cell and drawn from there.
// Rows are numbered in the order they were added and keep that number when the grid is sorted.
Class::create("HudGrid");

function HudGrid::init(%this, %panel, %x, %y, %w, %rows)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitGrid" @ %this;
    }
    if (%rows < 1) {
        %rows = 10;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "panel", %panel);
    Obj::set(%this, "x", %x);
    Obj::set(%this, "y", %y);
    Obj::set(%this, "w", %w);
    Obj::set(%this, "rows", %rows);
    Obj::set(%this, "cols", 0);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "at", -1);              // the picked row's place on screen order, -1 for none
    Obj::set(%this, "sel", -1);             // the picked row's number
    Obj::set(%this, "sortCol", -1);
    if ($HudKit::GridIn[%this] != 1) {
        $HudKit::GridIn[%this] = 1;
        $HudKit::Grid[$HudKit::GridN + 0] = %this;
        $HudKit::GridN = $HudKit::GridN + 1;
    }
    if ($HudKit::SliderTick != 1) {
        $HudKit::SliderTick = 1;
        schedule("HudSlider::tick();", 0.03);
    }
    HudKit::keyItem(%panel, %this, "HudGrid::page", "HudGrid::mark", "HudGrid::upDown");
}

// a column: its heading, its width in pixels and "left" (the default), "center" or "right".
// Adding a column with a heading that is already there changes that column instead.
function HudGrid::addColumn(%this, %title, %w, %align)
{
    %c = HudGrid::find(%this, %title);
    if (%c == -1) {
        %c = Obj::get(%this, "cols");
        Obj::set(%this, "cols", %c + 1);
    }
    if (String::len(%align) == 0) {
        %align = "left";
    }
    $HudGrid::Head[%this @ "_" @ %c] = %title;
    $HudGrid::ColW[%this @ "_" @ %c] = %w;
    $HudGrid::Align[%this @ "_" @ %c] = %align;
    return %c;
}

// the column with heading %title, or -1
function HudGrid::find(%this, %title)
{
    %n = Obj::get(%this, "cols");
    for (%i = 0; %i < %n; %i++) {
        if ($HudGrid::Head[%this @ "_" @ %i] == %title) {
            return %i;
        }
    }
    return -1;
}

// a column given by its heading or its number
function HudGrid::col(%this, %c)
{
    %i = HudGrid::find(%this, %c);
    if (%i == -1) {
        return %c;
    }
    return %i;
}

// a row at the bottom, one value per column (up to 8). Returns its row number.
function HudGrid::addRow(%this, %a0, %a1, %a2, %a3, %a4, %a5, %a6, %a7)
{
    %r = Obj::get(%this, "n");
    Obj::set(%this, "n", %r + 1);
    Obj::set(%this, "dirty", 1);
    $HudGrid::All[%this @ "_" @ %r] = %r;
    %k = %this @ "_" @ %r @ "_";
    $HudGrid::Cell[%k @ 0] = %a0;
    $HudGrid::Cell[%k @ 1] = %a1;
    $HudGrid::Cell[%k @ 2] = %a2;
    $HudGrid::Cell[%k @ 3] = %a3;
    $HudGrid::Cell[%k @ 4] = %a4;
    $HudGrid::Cell[%k @ 5] = %a5;
    $HudGrid::Cell[%k @ 6] = %a6;
    $HudGrid::Cell[%k @ 7] = %a7;
    HudGrid::later(%this);
    return %r;
}

// change one value; a row number past the end adds empty rows up to it
function HudGrid::setCell(%this, %row, %col, %text)
{
    %n = Obj::get(%this, "n");
    Obj::set(%this, "dirty", 1);
    for (%r = %n; %r <= %row; %r++) {
        $HudGrid::All[%this @ "_" @ %r] = %r;
        for (%c = 0; %c < 8; %c++) {
            $HudGrid::Cell[%this @ "_" @ %r @ "_" @ %c] = "";
        }
    }
    if (%row >= %n) {
        Obj::set(%this, "n", %row + 1);
    }
    $HudGrid::Cell[%this @ "_" @ %row @ "_" @ HudGrid::col(%this, %col)] = %text;
    HudGrid::later(%this);
}

function HudGrid::getCell(%this, %row, %col)
{
    return $HudGrid::Cell[%this @ "_" @ %row @ "_" @ HudGrid::col(%this, %col)];
}

function HudGrid::count(%this)
{
    return Obj::get(%this, "n");
}

// remove every row (the columns stay)
function HudGrid::clear(%this)
{
    Obj::set(%this, "n", 0);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "at", -1);
    Obj::set(%this, "sel", -1);
    Obj::set(%this, "sortCol", -1);
    Obj::set(%this, "dirty", 1);
    HudGrid::later(%this);
}

// HudGrid::onSelect(%g, "MyMod::picked", arg): MyMod::picked(arg, row) runs when a click or a key picks a row
function HudGrid::onSelect(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// the picked row's number, or -1
function HudGrid::selected(%this)
{
    return Obj::get(%this, "sel");
}

// pick a row by its number (-1 for none) and scroll to it. This does not call the onSelect function.
function HudGrid::select(%this, %row)
{
    %p = HudGrid::placeOf(%this, %row);
    Obj::set(%this, "at", %p);
    Obj::set(%this, "sel", -1);
    if (%p >= 0) {
        Obj::set(%this, "sel", %row);
        HudGrid::show(%this, %p);
    }
    HudGrid::refresh(%this);
}

// where row %row is in the shown order, or -1
function HudGrid::placeOf(%this, %row)
{
    %n = HudGrid::vn(%this);
    for (%p = 0; %p < %n; %p++) {
        if ($HudGrid::Order[%this @ "_" @ %p] == %row) {
            return %p;
        }
    }
    return -1;
}

// scroll so that the row at place %top is the first one showing
function HudGrid::scrollTo(%this, %top)
{
    Obj::set(%this, "top", %top);
    HudGrid::refresh(%this);
}

// sort by a column (heading or number), "up" (a to z, lowest first) or "down". A column that holds only
// numbers sorts as numbers. The picked row stays picked.
function HudGrid::sort(%this, %col, %dir)
{
    %c = HudGrid::col(%this, %col);
    if (%dir != "down") {
        %dir = "up";
    }
    %mode = 0;
    if (HudGrid::numbers(%this, %c)) {
        %mode = 2;
    }
    %n = Obj::get(%this, "n");
    for (%i = 1; %i < %n; %i++) {           // insertion sort: equal rows keep their order
        %key = $HudGrid::All[%this @ "_" @ %i];
        %kv = $HudGrid::Cell[%this @ "_" @ %key @ "_" @ %c];
        %j = %i - 1;
        %go = 1;
        for (%k = 0; %k <= %i && %go == 1; %k++) {
            if (%j < 0) {
                %go = 0;
            }
            else {
                %cur = $HudGrid::All[%this @ "_" @ %j];
                %cv = $HudGrid::Cell[%this @ "_" @ %cur @ "_" @ %c];
                if (%dir == "down") {
                    %first = List::goesBefore(%cv, %kv, %mode);
                }
                else {
                    %first = List::goesBefore(%kv, %cv, %mode);
                }
                if (%first == 1) {
                    $HudGrid::All[%this @ "_" @ (%j + 1)] = %cur;
                    %j--;
                }
                else {
                    %go = 0;
                }
            }
        }
        $HudGrid::All[%this @ "_" @ (%j + 1)] = %key;
    }
    Obj::set(%this, "dirty", 1);
    Obj::set(%this, "sortCol", %c);
    Obj::set(%this, "sortDir", %dir);
    if (Obj::get(%this, "sel") >= 0) {
        Obj::set(%this, "at", HudGrid::placeOf(%this, Obj::get(%this, "sel")));
    }
    HudGrid::later(%this);
}

// 1 if every value in column %c that is not empty is a number
function HudGrid::numbers(%this, %c)
{
    %n = Obj::get(%this, "n");
    for (%r = 0; %r < %n; %r++) {
        %v = $HudGrid::Cell[%this @ "_" @ %r @ "_" @ %c];
        if (String::len(%v) > 0 && (%v + 0) @ "" != %v) {
            return 0;
        }
    }
    return 1;
}

// ---- the filter ----
// HudGrid::setFilter(%g, "ana") shows only the rows with that text in any column (capitals do not
// matter); "" shows them all. HudGrid::addFilter(%g) puts a text box above the grid that does this as
// you type (leave 22 pixels free above the grid's y; on a grid with no heading it sits just inside it). Sorting, picking and the scroll bar all work on
// the rows that show. Row numbers do not change, so onSelect and getCell still mean the same row.
function HudGrid::setFilter(%this, %text)
{
    Obj::set(%this, "filter", %text);
    Obj::set(%this, "top", 0);
    Obj::set(%this, "dirty", 1);
    HudGrid::later(%this);
}

function HudGrid::getFilter(%this)
{
    return Obj::get(%this, "filter");
}

// how many rows show with the filter on
function HudGrid::shown(%this)
{
    return HudGrid::vn(%this);
}

// the text box that sets the filter as you type
function HudGrid::addFilter(%this)
{
    %fy = Obj::get(%this, "y") - 22;
    if (Obj::get(%this, "noHead") == 1) {           // no heading row: the box sits right on top of the rows
        %fy = Obj::get(%this, "y") + 1;
    }
    %f = Obj::named(Obj::get(%this, "name") @ "Filter", "HudInput", Obj::get(%this, "panel"), Obj::get(%this, "x"), %fy, Obj::get(%this, "w"));
    HudInput::onChange(%f, "HudGrid::filterTyped", %this);
    Obj::set(%this, "filterBox", %f);
    return %f;
}

function HudGrid::filterTyped(%this, %text)
{
    HudGrid::setFilter(%this, %text);
}

// the number of rows that show; the shown order is rebuilt from the full order when something changed
function HudGrid::vn(%this)
{
    if (Obj::get(%this, "dirty") == 1) {
        Obj::set(%this, "dirty", 0);
        %n = Obj::get(%this, "n");
        %v = 0;
        for (%p = 0; %p < %n; %p++) {
            %row = $HudGrid::All[%this @ "_" @ %p];
            if (HudGrid::matches(%this, %row)) {
                $HudGrid::Order[%this @ "_" @ %v] = %row;
                %v++;
            }
        }
        Obj::set(%this, "vn", %v);
        Obj::set(%this, "at", -1);
        for (%p = 0; %p < %v; %p++) {
            if ($HudGrid::Order[%this @ "_" @ %p] == Obj::get(%this, "sel") && Obj::get(%this, "sel") >= 0) {
                Obj::set(%this, "at", %p);
            }
        }
    }
    return Obj::get(%this, "vn") + 0;
}

function HudGrid::matches(%this, %row)
{
    %f = Obj::get(%this, "filter");
    %fl = String::len(%f);
    if (%fl == 0) {
        return 1;
    }
    for (%c = 0; %c < Obj::get(%this, "cols"); %c++) {
        %cell = $HudGrid::Cell[%this @ "_" @ %row @ "_" @ %c];
        for (%i = 0; %i <= String::len(%cell) - %fl; %i++) {
            if (String::getSubStr(%cell, %i, %fl) == %f) {     // == ignores capitals
                return 1;
            }
        }
    }
    return 0;
}

// a change from a script draws once, a moment later, so filling 50 rows does not draw 50 times
function HudGrid::later(%this)
{
    if (Obj::get(%this, "pending") != 1) {
        Obj::set(%this, "pending", 1);
        schedule("HudGrid::refresh(" @ %this @ ");", 0.1);
    }
}

// the controls, made the first time the grid is drawn (by then the columns are known).
// The order matters: the box, the bar for the picked row, the text, then the buttons on top.
function HudGrid::build(%this)
{
    if (Obj::get(%this, "built") == 1 || !HudKit::check()) {
        return;
    }
    Obj::set(%this, "built", 1);
    %name = Obj::get(%this, "name");
    %panel = Obj::get(%this, "panel");
    %pn = Obj::get(%panel, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %rows = Obj::get(%this, "rows");
    %cols = Obj::get(%this, "cols");
    %edge = HudKit::edgeColor();
    %cx = %x;
    for (%c = 0; %c < %cols; %c++) {
        %cw = $HudGrid::ColW[%this @ "_" @ %c];
        $HudGrid::X[%this @ "_" @ %c] = %cx;
        if (Obj::get(%this, "noHead") != 1) {         // a list with no header has no title buttons
            %b = Obj::named(%name @ "H" @ %c, "HudBoxButton", %panel, %cx, %y, %cw, $HudGrid::Head[%this @ "_" @ %c]);
            HudBoxButton::onClick(%b, "HudGrid::headClick", %this @ " " @ %c);
            Obj::set(%this, "h" @ %c, %b);
        }
        %cx = %cx + %cw;
    }
    if ($HudKit::LabelMade[%name @ "B"] != 1) {
        $HudKit::LabelMade[%name @ "B"] = 1;
        %body = Obj::get(%this, "body");            // a fill for the body: Obj::set(%grid, "body", "r g b") before the rows are shown
        if (String::len(%body) == 0) {
            %body = "0 0 0";
        }
        HudKit::box(%pn, %name @ "B", %x, %y + 21, %w, %rows * 16 + 4, %body, %edge);
        HudKit::box(%pn, %name @ "S", %x + 1, %y + 23, 0, 0, HudKit::onColor(), "");
    }
    for (%r = 0; %r < %rows; %r++) {
        for (%c = 0; %c < %cols; %c++) {
            %l = Obj::named(%name @ "R" @ %r @ "C" @ %c, "HudLabel", %panel, $HudGrid::X[%this @ "_" @ %c] + 3, %y + 23 + %r * 16, $HudGrid::ColW[%this @ "_" @ %c] - 6, 16);
            Obj::set(%this, "L" @ %r @ "_" @ %c, %l);
        }
    }
    if ($HudKit::LabelMade[%name @ "Row"] != 1) {
        $HudKit::LabelMade[%name @ "Row"] = 1;
        for (%r = 0; %r < %rows; %r++) {
            %b = newObject(%name @ "Row" @ %r, FearGui::FGUniversalButton, %x + 1, %y + 23 + %r * 16, %w - 12, 16);
            HudKit::addChild(%pn, %name @ "Row" @ %r);
            %b.active = "True";
            %b.consoleCommand = "HudGrid::clickRow(" @ %this @ ", " @ %r @ ");";
        }
        // the scroll bar: a track, a thumb, click strips, and on top an empty HudCtrl to drag
        %sx = %x + %w - 11;
        HudKit::box(%pn, %name @ "T", %sx, %y + 21, 11, %rows * 16 + 4, HudKit::fieldColor(), %edge);
        HudKit::box(%pn, %name @ "K", %sx, %y + 22, 11, 12, %edge, HudKit::knobColor());
        for (%r = 0; %r < %rows; %r++) {
            %b = newObject(%name @ "P" @ %r, FearGui::FGUniversalButton, %sx, %y + 23 + %r * 16, 11, 16);
            HudKit::addChild(%pn, %name @ "P" @ %r);
            %b.active = "True";
            %b.consoleCommand = "HudGrid::trackAt(" @ %this @ ", " @ %r @ ");";
        }
        newObject(%name @ "G", FearGui::HudCtrl, %sx, %y + 22, 11, 12);
        HudKit::addChild(%pn, %name @ "G");
    }
}

// draw the rows that show, the picked row, the headings and the scroll bar
function HudGrid::refresh(%this)
{
    Obj::set(%this, "pending", 0);
    HudGrid::build(%this);
    if (Obj::get(%this, "built") != 1) {
        return;
    }
    %name = Obj::get(%this, "name");
    %x = Obj::get(%this, "x");
    %y = Obj::get(%this, "y");
    %w = Obj::get(%this, "w");
    %rows = Obj::get(%this, "rows");
    %cols = Obj::get(%this, "cols");
    %n = HudGrid::vn(%this);
    %most = %n - %rows;
    if (%most < 0) { %most = 0; }
    %top = Obj::get(%this, "top");
    if (%top > %most) { %top = %most; }
    if (%top < 0) { %top = 0; }
    Obj::set(%this, "top", %top);
    for (%r = 0; %r < %rows; %r++) {
        %p = %top + %r;
        for (%c = 0; %c < %cols; %c++) {
            %l = Obj::get(%this, "L" @ %r @ "_" @ %c);
            %t = "";
            if (%p < %n) {
                %t = $HudGrid::Cell[%this @ "_" @ $HudGrid::Order[%this @ "_" @ %p] @ "_" @ %c];
            }
            HudGrid::drawCell(%this, %l, %c, %y + 23 + %r * 16, %t);
        }
    }
    %at = Obj::get(%this, "at");
    %s = Control::getId(%name @ "S");
    if (%at >= %top && %at < %top + %rows && %at >= 0 && %at < %n) {
        %s.position = (%x + 1) @ " " @ (%y + 23 + (%at - %top) * 16);
        %s.extent = (%w - 12) @ " 16";
    }
    else {
        %s.extent = "0 0";
    }
    for (%c = 0; %c < %cols; %c++) {
        HudGrid::drawHead(%this, %c);
    }
    HudGrid::placeBar(%this);
}

// a heading: the sorted one is filled and has " ^" (up) or " v" (down) after it when that fits
function HudGrid::drawHead(%this, %c)
{
    if (Obj::get(%this, "noHead") == 1) {
        return;
    }
    %head = $HudGrid::Head[%this @ "_" @ %c];
    %room = $HudGrid::ColW[%this @ "_" @ %c] - 6;
    %on = 0;
    if (%c == Obj::get(%this, "sortCol")) {
        %on = 1;
        %mark = "^";
        if (Obj::get(%this, "sortDir") == "down") {
            %mark = "v";
        }
        if (Text::width(%head @ " " @ %mark) <= %room) {
            %head = %head @ " " @ %mark;
        }
        else if (Text::width(%head @ %mark) <= %room) {
            %head = %head @ %mark;
        }
    }
    %head = Text::fit(%head, %room, "...");
    %b = Obj::get(%this, "h" @ %c);
    if (HudBoxButton::getLabel(%b) != %head) {
        HudBoxButton::setLabel(%b, %head);
    }
    if (Obj::get(%b, "on") != %on) {
        Obj::set(%b, "on", %on);
        HudBoxButton::setOn(%b, %on);
    }
}

// one cell: the text cut to fit ("..."), and placed for the column's alignment. Text that has not
// changed is not set again.
function HudGrid::drawCell(%this, %l, %c, %ly, %t)
{
    %cw = $HudGrid::ColW[%this @ "_" @ %c];
    %cx = $HudGrid::X[%this @ "_" @ %c];
    %t = Text::fit(%t, %cw - 6, "...");
    %lx = %cx + 3;
    %align = $HudGrid::Align[%this @ "_" @ %c];
    if (%align == "right") {
        %lx = %cx + %cw - 3 - Text::width(%t);
    }
    if (%align == "center") {
        %lx = %cx + floor((%cw - Text::width(%t)) / 2);
    }
    if (Obj::get(%l, "x") != %lx) {
        Obj::set(%l, "x", %lx);
        Control::getId(Obj::get(%l, "name")).position = %lx @ " " @ %ly;
    }
    %text = HudText::color(1) @ HudText::escape(%t);
    if (HudLabel::getText(%l) != %text) {
        HudLabel::setText(%l, %text);
    }
}

// the scroll bar's thumb: its size shows how much of the list shows, its place where
function HudGrid::placeBar(%this)
{
    %name = Obj::get(%this, "name");
    %y = Obj::get(%this, "y");
    %rows = Obj::get(%this, "rows");
    %n = HudGrid::vn(%this);
    %sx = Obj::get(%this, "x") + Obj::get(%this, "w") - 11;
    %th = %rows * 16 + 2;
    %kh = %th;
    if (%n > %rows) {
        %kh = floor(%th * %rows / %n);
    }
    if (%kh < 12) { %kh = 12; }
    %most = %n - %rows;
    %ky = %y + 22;
    if (%most > 0) {
        %ky = %y + 22 + floor((%th - %kh) * Obj::get(%this, "top") / %most + 0.5);
    }
    Obj::set(%this, "kh", %kh);
    Obj::set(%this, "ky", %ky);
    %k = Control::getId(%name @ "K");
    %k.position = %sx @ " " @ %ky;
    %k.extent = "11 " @ %kh;
    if (Obj::get(%this, "drag") != 1) {     // while dragged, the mouse places the handle
        %g = Control::getId(%name @ "G");
        %g.position = %sx @ " " @ %ky;
        %g.extent = "11 " @ %kh;
        Obj::set(%this, "grab", %sx @ " " @ %ky);
    }
}

// the scroll bar's handle was dragged to %pos: scroll to match, keeping the handle on the bar
function HudGrid::dragged(%this, %pos)
{
    %y = Obj::get(%this, "y");
    %sx = Obj::get(%this, "x") + Obj::get(%this, "w") - 11;
    %th = Obj::get(%this, "rows") * 16 + 2;
    %kh = Obj::get(%this, "kh");
    %most = HudGrid::vn(%this) - Obj::get(%this, "rows");
    %gy = getWord(%pos, 1);
    if (%gy < %y + 22) { %gy = %y + 22; }
    if (%gy > %y + 22 + %th - %kh) { %gy = %y + 22 + %th - %kh; }
    if (%gy != getWord(%pos, 1) || getWord(%pos, 0) != %sx) {
        Control::getId(Obj::get(%this, "name") @ "G").position = %sx @ " " @ %gy;
    }
    Obj::set(%this, "grab", %sx @ " " @ %gy);
    %top = 0;
    if (%most > 0 && %th > %kh) {
        %top = floor((%gy - %y - 22) / (%th - %kh) * %most + 0.5);
    }
    if (%top != Obj::get(%this, "top")) {
        Obj::set(%this, "drag", 1);
        HudGrid::scrollTo(%this, %top);
        Obj::set(%this, "drag", 0);
    }
    HudKit::keyPick(%this);
}

// a click on the scroll bar above or below the thumb: a page up or down
function HudGrid::trackAt(%this, %r)
{
    %cy = Obj::get(%this, "y") + 23 + %r * 16 + 8;
    %by = Obj::get(%this, "rows");
    if (%cy < Obj::get(%this, "ky")) {
        %by = 0 - %by;
    }
    HudGrid::scrollTo(%this, Obj::get(%this, "top") + %by);
    HudKit::keyPick(%this);
}

// a click on a heading: sort by it, or reverse it if it is already the sort. Numbers start highest first.
function HudGrid::headClick(%arg, %label)
{
    %this = getWord(%arg, 0);
    %c = getWord(%arg, 1);
    %hf = Obj::get(%this, "headFn");
    if (String::len(%hf) > 0) {                 // a HudTree sorts its own rows
        Fn::call(%hf, Obj::get(%this, "headArg"), %c);
        return;
    }
    if (Obj::get(%this, "fixed") == 1) {
        return;                             // HudGrid::setSortable(%g, 0): the headings only name the columns
    }
    %dir = "up";
    if (Obj::get(%this, "sortCol") == %c) {
        if (Obj::get(%this, "sortDir") == "up") {
            %dir = "down";
        }
    }
    else if (HudGrid::numbers(%this, %c)) {
        %dir = "down";
    }
    HudGrid::sort(%this, %c, %dir);
    HudGrid::refresh(%this);
    HudKit::keyPick(%this);
}

// a click on the row showing at line %r
function HudGrid::clickRow(%this, %r)
{
    %p = Obj::get(%this, "top") + %r;
    if (%p < HudGrid::vn(%this)) {
        HudGrid::pick(%this, %p);
        %fn = Obj::get(%this, "clickFn");
        if (String::len(%fn) > 0) {
            Fn::call(%fn, Obj::get(%this, "clickArg"), $HudGrid::Order[%this @ "_" @ %p]);
        }
    }
    HudKit::keyPick(%this);
}

// HudGrid::onClickRow(%g, "MyMod::clicked", arg): MyMod::clicked(arg, row) runs when a row is clicked with
// the mouse, after it is picked (onSelect runs for the keys too)
function HudGrid::onClickRow(%this, %fn, %arg)
{
    Obj::set(%this, "clickFn", %fn);
    Obj::set(%this, "clickArg", %arg);
}

// 0 makes the headings plain names: a click on one no longer sorts
function HudGrid::setSortable(%this, %on)
{
    if (%on == 0) {
        Obj::set(%this, "fixed", 1);
    }
    else {
        Obj::set(%this, "fixed", 0);
    }
}

// HudGrid::onStepKeys(%g, "MyMod::key", arg): the left and right keys call MyMod::key(arg, -1 or 1) instead of
// going a page
function HudGrid::onStepKeys(%this, %fn, %arg)
{
    Obj::set(%this, "stepFn", %fn);
    Obj::set(%this, "stepArg", %arg);
}

// scroll just enough that place %p shows
function HudGrid::show(%this, %p)
{
    %top = Obj::get(%this, "top");
    %rows = Obj::get(%this, "rows");
    if (%p < %top) {
        Obj::set(%this, "top", %p);
    }
    if (%p >= %top + %rows) {
        Obj::set(%this, "top", %p - %rows + 1);
    }
}

// pick the row at place %p, show it, and tell the onSelect function
function HudGrid::pick(%this, %p)
{
    %row = $HudGrid::Order[%this @ "_" @ %p];
    Obj::set(%this, "at", %p);
    Obj::set(%this, "sel", %row);
    HudGrid::show(%this, %p);
    HudGrid::refresh(%this);
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), %row);
    }
}

// up and down keys: the next row up or down. 0 past the first or last row, so the panel picks
// the item before or after the grid.
function HudGrid::upDown(%this, %dir)
{
    %n = HudGrid::vn(%this);
    %at = Obj::get(%this, "at");
    %p = %at + %dir;
    if (%at < 0) {
        %p = Obj::get(%this, "top");
    }
    if (%n == 0 || %p < 0 || %p >= %n) {
        return 0;
    }
    HudGrid::pick(%this, %p);
    return 1;
}

// left and right keys: a page up or down
function HudGrid::page(%this, %dir)
{
    %f = Obj::get(%this, "stepFn");
    if (String::len(%f) > 0) {
        Fn::call(%f, Obj::get(%this, "stepArg"), %dir);
        return;
    }
    %n = HudGrid::vn(%this);
    if (%n == 0) {
        return;
    }
    %rows = Obj::get(%this, "rows");
    %at = Obj::get(%this, "at");
    if (%at < 0) {
        %at = Obj::get(%this, "top");
    }
    %p = %at + %dir * %rows;
    if (%p < 0) { %p = 0; }
    if (%p > %n - 1) { %p = %n - 1; }
    Obj::set(%this, "top", Obj::get(%this, "top") + %dir * %rows);
    HudGrid::pick(%this, %p);
}

// picked by the keys: nothing extra is drawn, the picked row's bar shows it (a box's edge color set
// after it is made did not change on screen)
function HudGrid::mark(%this, %on)
{
    Obj::set(%this, "mark", %on);
}
