// tree.cs  -  part of std.hud: HudTree: a table whose rows fold under their parents (built on HudGrid).
// import("std.hud") loads every file of the library; see hud.cs for how the pieces fit.

// ------------------------------------------------------------
// HudTree: a table whose rows fold under their parents
// ------------------------------------------------------------
//   %t = Obj::named("Scripts", "HudTree", %panel, 10, 30, 340, 12);     // 12 rows show at once
//   HudTree::addColumn(%t, "Name", 220);                                // the first column holds the tree
//   HudTree::addColumn(%t, "Size", 90, "right");
//   %dir  = HudTree::add(%t, "", "Modules", "");                        // "" for the top level
//   %file = HudTree::add(%t, %dir, "Hud.cs", "12 KB");                  // a row under it
//   HudTree::open(%t, %dir);
//   HudTree::onSelect(%t, "MyMod::picked", arg);                        // MyMod::picked(arg, node)
// It is a HudGrid underneath (its scroll bar, its look and its keys), refilled with the rows that
// show whenever one is folded or unfolded. A row with rows under it shows "+" (folded) or "-"
// (open) before its text, and each level is indented. Click a row with rows under it to fold or
// unfold it; click any row to pick it. With the keys, up and down move, right unfolds (or goes to
// the first row under it), left folds (or goes to the parent row). The headings only name the
// columns: they do not sort. Nodes are numbered 0, 1, 2 in the order they were added.
Class::create("HudTree");

function HudTree::init(%this, %panel, %x, %y, %w, %rows)
{
    %name = Obj::newKey();
    if (String::len(%name) == 0) {
        %name = "HudKitTree" @ %this;
    }
    Obj::set(%this, "name", %name);
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    %g = Obj::named(%name @ "Grid", "HudGrid", %panel, %x, %y, %w, %rows);
    Obj::set(%this, "grid", %g);
    HudGrid::setSortable(%g, 0);
    HudGrid::onSelect(%g, "HudTree::picked", %this);
    HudGrid::onClickRow(%g, "HudTree::clicked", %this);
    HudGrid::onStepKeys(%g, "HudTree::key", %this);
}

// a column, as HudGrid::addColumn. The first one holds the tree (the indent and the + or -).
function HudTree::addColumn(%this, %title, %w, %align)
{
    return HudGrid::addColumn(Obj::get(%this, "grid"), %title, %w, %align);
}

// a row under %parent ("" for the top level), with its text for each column (up to 6). It starts
// folded. Returns its number.
function HudTree::add(%this, %parent, %a0, %a1, %a2, %a3, %a4, %a5)
{
    %n = Obj::get(%this, "n");
    Obj::set(%this, "n", %n + 1);
    %p = "r";
    %depth = 0;
    if (String::len(%parent) > 0 && %parent != -1) {
        %p = %parent;
        %depth = $HudTree::Dep[%this @ "_" @ %parent] + 1;
    }
    %k = %this @ "_" @ %n;
    $HudTree::Par[%k] = %p;
    $HudTree::Dep[%k] = %depth;
    $HudTree::Open[%k] = 0;
    $HudTree::KidN[%k] = 0;
    $HudTree::Txt[%k @ "_0"] = %a0;
    $HudTree::Txt[%k @ "_1"] = %a1;
    $HudTree::Txt[%k @ "_2"] = %a2;
    $HudTree::Txt[%k @ "_3"] = %a3;
    $HudTree::Txt[%k @ "_4"] = %a4;
    $HudTree::Txt[%k @ "_5"] = %a5;
    %i = $HudTree::KidN[%this @ "_" @ %p] + 0;
    $HudTree::Kid[%this @ "_" @ %p @ "_" @ %i] = %n;
    $HudTree::KidN[%this @ "_" @ %p] = %i + 1;
    HudTree::later(%this);
    return %n;
}

// no rows (the columns stay)
function HudTree::clear(%this)
{
    Obj::set(%this, "n", 0);
    Obj::set(%this, "sel", -1);
    $HudTree::KidN[%this @ "_r"] = 0;
    HudTree::later(%this);
}

function HudTree::setText(%this, %node, %col, %text)
{
    $HudTree::Txt[%this @ "_" @ %node @ "_" @ %col] = %text;
    HudTree::later(%this);
}

function HudTree::getText(%this, %node, %col)
{
    return $HudTree::Txt[%this @ "_" @ %node @ "_" @ %col];
}

function HudTree::isOpen(%this, %node)
{
    return $HudTree::Open[%this @ "_" @ %node] == 1;
}

function HudTree::open(%this, %node)
{
    $HudTree::Open[%this @ "_" @ %node] = 1;
    HudTree::later(%this);
}

function HudTree::close(%this, %node)
{
    $HudTree::Open[%this @ "_" @ %node] = 0;
    HudTree::later(%this);
}

function HudTree::toggle(%this, %node)
{
    $HudTree::Open[%this @ "_" @ %node] = 1 - ($HudTree::Open[%this @ "_" @ %node] + 0);
    HudTree::later(%this);
}

// unfold or fold every row that has rows under it
function HudTree::openAll(%this)
{
    HudTree::setAll(%this, 1);
}

function HudTree::closeAll(%this)
{
    HudTree::setAll(%this, 0);
}

function HudTree::setAll(%this, %open)
{
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        $HudTree::Open[%this @ "_" @ %i] = %open;
    }
    HudTree::later(%this);
}

// the picked row's number, or -1
function HudTree::selected(%this)
{
    return Obj::get(%this, "sel");
}

// pick a row by its number: the rows above it unfold, and it scrolls into view. This does not call
// the onSelect function.
function HudTree::select(%this, %node)
{
    Obj::set(%this, "sel", %node);
    %p = $HudTree::Par[%this @ "_" @ %node];
    for (%k = 0; %k < 64 && String::len(%p) > 0 && %p != "r"; %k++) {
        $HudTree::Open[%this @ "_" @ %p] = 1;
        %p = $HudTree::Par[%this @ "_" @ %p];
    }
    HudTree::refresh(%this);
}

// HudTree::onSelect(%t, "MyMod::picked", arg): MyMod::picked(arg, node) runs when a click or a key picks a row
function HudTree::onSelect(%this, %fn, %arg)
{
    Obj::set(%this, "fn", %fn);
    Obj::set(%this, "arg", %arg);
}

// ---- tree table: sort, roll-up sums and a filter ----
// HudTree::setSortable(%t, 1) lets a click on a heading sort the rows under each parent by that column
// (HudTree::sort(%t, col, "up" or "down") does it from a script). Rows keep their parents; only the order among
// brothers changes. A column of numbers sorts as numbers.
// HudTree::setRollup(%t, 2) makes a row that has rows under it show the sum of what is under it in that column
// (numbers only; the column number counts from 0, and the first column cannot be rolled up).
// HudTree::setFilter(%t, "txt") shows only the rows with that text in any column, with their parents above them
// opened so you can see where they sit; "" shows the tree as before. HudTree::addFilter(%t) puts a text box
// above the tree that does this as you type (leave 22 pixels above y).
function HudTree::setSortable(%this, %on)
{
    %g = Obj::get(%this, "grid");
    if (%on == 1) {
        Obj::set(%g, "headFn", "HudTree::headed");
        Obj::set(%g, "headArg", %this);
    }
    else {
        Obj::set(%g, "headFn", "");
    }
}

function HudTree::setRollup(%this, %col)
{
    $HudTree::Roll[%this @ "_" @ %col] = 1;
    HudTree::later(%this);
}

function HudTree::setFilter(%this, %text)
{
    Obj::set(%this, "filter", %text);
    HudTree::later(%this);
}

function HudTree::getFilter(%this)
{
    return Obj::get(%this, "filter");
}

function HudTree::addFilter(%this)
{
    %f = HudGrid::addFilter(Obj::get(%this, "grid"));
    HudInput::onChange(%f, "HudTree::filterTyped", %this);
    return %f;
}

function HudTree::filterTyped(%this, %text)
{
    HudTree::setFilter(%this, %text);
}

// a click on a heading: sort by it, or reverse it if it is already the sort
function HudTree::headed(%this, %c)
{
    %dir = "up";
    if (Obj::get(%this, "sortCol") == %c && Obj::get(%this, "sortDir") == "up") {
        %dir = "down";
    }
    HudTree::sort(%this, %c, %dir);
    HudKit::keyPick(Obj::get(%this, "grid"));
}

// the value a row sorts and shows by in a column: its own text, or the sum under it for a rolled-up column
function HudTree::value(%this, %n, %c)
{
    if ($HudTree::Roll[%this @ "_" @ %c] == 1 && $HudTree::KidN[%this @ "_" @ %n] > 0) {
        return HudTree::sum(%this, %n, %c);
    }
    return $HudTree::Txt[%this @ "_" @ %n @ "_" @ %c];
}

function HudTree::sum(%this, %n, %c)
{
    %total = 0;
    %kids = $HudTree::KidN[%this @ "_" @ %n] + 0;
    for (%i = 0; %i < %kids; %i++) {
        %kid = $HudTree::Kid[%this @ "_" @ %n @ "_" @ %i];
        if ($HudTree::KidN[%this @ "_" @ %kid] > 0) {
            %total = %total + HudTree::sum(%this, %kid, %c);
        }
        else {
            %total = %total + $HudTree::Txt[%this @ "_" @ %kid @ "_" @ %c];
        }
    }
    return %total;
}

function HudTree::sort(%this, %col, %dir)
{
    if (%dir != "down") {
        %dir = "up";
    }
    %numbers = 1;
    %n = Obj::get(%this, "n");
    for (%i = 0; %i < %n; %i++) {
        %v = $HudTree::Txt[%this @ "_" @ %i @ "_" @ %col];
        if (String::len(%v) > 0 && (%v + 0) @ "" != %v) {
            %numbers = 0;
        }
    }
    if ($HudTree::Roll[%this @ "_" @ %col] == 1) {
        %numbers = 1;
    }
    HudTree::sortKids(%this, "r", %col, %dir, %numbers);
    for (%i = 0; %i < %n; %i++) {
        HudTree::sortKids(%this, %i, %col, %dir, %numbers);
    }
    Obj::set(%this, "sortCol", %col);
    Obj::set(%this, "sortDir", %dir);
    HudTree::refresh(%this);
}

// insertion sort of the rows under %p: equal rows keep their order
function HudTree::sortKids(%this, %p, %col, %dir, %numbers)
{
    %k = %this @ "_" @ %p @ "_";
    %cnt = $HudTree::KidN[%this @ "_" @ %p] + 0;
    for (%i = 1; %i < %cnt; %i++) {
        %key = $HudTree::Kid[%k @ %i];
        %kv = HudTree::value(%this, %key, %col);
        %j = %i - 1;
        %go = 1;
        for (%t = 0; %t <= %i && %go == 1; %t++) {
            if (%j < 0) {
                %go = 0;
            }
            else {
                %cur = $HudTree::Kid[%k @ %j];
                %cv = HudTree::value(%this, %cur, %col);
                %first = 0;
                if (%numbers == 1) {
                    if (%dir == "up" && %kv < %cv) { %first = 1; }
                    if (%dir == "down" && %kv > %cv) { %first = 1; }
                }
                else if (%dir == "up") {
                    %first = List::goesBefore(%kv, %cv, 0);
                }
                else {
                    %first = List::goesBefore(%cv, %kv, 0);
                }
                if (%first == 1) {
                    $HudTree::Kid[%k @ (%j + 1)] = %cur;
                    %j--;
                }
                else {
                    %go = 0;
                }
            }
        }
        $HudTree::Kid[%k @ (%j + 1)] = %key;
    }
}

// 1 if the text is in any column of this row
function HudTree::textMatch(%this, %n, %f)
{
    %fl = String::len(%f);
    for (%c = 0; %c < 6; %c++) {
        %cell = HudTree::value(%this, %n, %c);
        for (%i = 0; %i <= String::len(%cell) - %fl; %i++) {
            if (String::getSubStr(%cell, %i, %fl) == %f) {      // == ignores capitals
                return 1;
            }
        }
    }
    return 0;
}

// mark which rows the filter keeps: a row that matches, or has one under it that does
function HudTree::mark(%this, %n, %f)
{
    %keep = HudTree::textMatch(%this, %n, %f);
    %kids = $HudTree::KidN[%this @ "_" @ %n] + 0;
    for (%i = 0; %i < %kids; %i++) {
        if (HudTree::mark(%this, $HudTree::Kid[%this @ "_" @ %n @ "_" @ %i], %f) == 1) {
            %keep = 1;
        }
    }
    $HudTree::Keep[%this @ "_" @ %n] = %keep;
    return %keep;
}

// a change from a script refills once, a moment later
function HudTree::later(%this)
{
    if (Obj::get(%this, "pending") != 1) {
        Obj::set(%this, "pending", 1);
        schedule("HudTree::refresh(" @ %this @ ");", 0.1);
    }
}

// refill the grid with the rows that show (a row under a folded one is left out), and keep the
// picked row picked and the scroll where it was
function HudTree::refresh(%this)
{
    Obj::set(%this, "pending", 0);
    %g = Obj::get(%this, "grid");
    %top = Obj::get(%g, "top");
    HudGrid::clear(%g);
    Obj::set(%this, "vn", 0);
    %f = Obj::get(%this, "filter");
    if (String::len(%f) > 0) {
        %kids = $HudTree::KidN[%this @ "_r"] + 0;
        for (%i = 0; %i < %kids; %i++) {
            HudTree::mark(%this, $HudTree::Kid[%this @ "_r_" @ %i], %f);
        }
    }
    HudTree::walk(%this, "r");
    if (String::len(Obj::get(%this, "sortCol")) > 0) {
        Obj::set(%g, "sortCol", Obj::get(%this, "sortCol"));
        Obj::set(%g, "sortDir", Obj::get(%this, "sortDir"));
    }
    Obj::set(%g, "top", %top);
    HudGrid::select(%g, HudTree::rowOf(%this, Obj::get(%this, "sel")));
}

// add the rows under %p, and under each open one of them
function HudTree::walk(%this, %p)
{
    %g = Obj::get(%this, "grid");
    %kids = $HudTree::KidN[%this @ "_" @ %p] + 0;
    for (%i = 0; %i < %kids; %i++) {
        %n = $HudTree::Kid[%this @ "_" @ %p @ "_" @ %i];
        %k = %this @ "_" @ %n;
        %filtered = String::len(Obj::get(%this, "filter")) > 0;
        if (!(%filtered && $HudTree::Keep[%k] != 1)) {
            %v = Obj::get(%this, "vn");
            $HudTree::Vis[%this @ "_" @ %v] = %n;
            Obj::set(%this, "vn", %v + 1);
            HudGrid::addRow(%g, HudTree::label(%this, %n), HudTree::value(%this, %n, 1), HudTree::value(%this, %n, 2), HudTree::value(%this, %n, 3), HudTree::value(%this, %n, 4), HudTree::value(%this, %n, 5));
            if ($HudTree::Open[%k] == 1 || %filtered) {
                HudTree::walk(%this, %n);
            }
        }
    }
}

// the first column's text: the indent, the + or - and the text
function HudTree::label(%this, %node)
{
    %k = %this @ "_" @ %node;
    %s = "";
    for (%d = 0; %d < $HudTree::Dep[%k]; %d++) {
        %s = %s @ "   ";
    }
    if ($HudTree::KidN[%k] > 0) {
        if ($HudTree::Open[%k] == 1 || String::len(Obj::get(%this, "filter")) > 0) {
            %s = %s @ "- ";
        }
        else {
            %s = %s @ "+ ";
        }
    }
    else {
        %s = %s @ "  ";
    }
    return %s @ $HudTree::Txt[%k @ "_0"];
}

// the row (place in the shown list) of a node, or -1 if it is not showing
function HudTree::rowOf(%this, %node)
{
    %vn = Obj::get(%this, "vn");
    for (%i = 0; %i < %vn; %i++) {
        if ($HudTree::Vis[%this @ "_" @ %i] == %node) {
            return %i;
        }
    }
    return -1;
}

// the grid's row picked (by a click or a key)
function HudTree::picked(%this, %row)
{
    %node = $HudTree::Vis[%this @ "_" @ %row];
    Obj::set(%this, "sel", %node);
    %fn = Obj::get(%this, "fn");
    if (String::len(%fn) > 0) {
        Fn::call(%fn, Obj::get(%this, "arg"), %node);
    }
}

// the grid's row clicked with the mouse: a row with rows under it folds or unfolds
function HudTree::clicked(%this, %row)
{
    %node = $HudTree::Vis[%this @ "_" @ %row];
    if ($HudTree::KidN[%this @ "_" @ %node] > 0) {
        HudTree::toggle(%this, %node);
        HudTree::refresh(%this);
    }
}

// left and right keys
function HudTree::key(%this, %dir)
{
    %node = Obj::get(%this, "sel");
    if (%node == -1) {
        return;
    }
    %k = %this @ "_" @ %node;
    %g = Obj::get(%this, "grid");
    %row = HudTree::rowOf(%this, %node);
    if (%dir == 1 && $HudTree::KidN[%k] > 0) {
        if ($HudTree::Open[%k] != 1) {
            $HudTree::Open[%k] = 1;
            HudTree::refresh(%this);
        }
        else {
            HudGrid::pick(%g, %row + 1);        // the first row under it
        }
        return;
    }
    if (%dir == -1) {
        if ($HudTree::Open[%k] == 1) {
            $HudTree::Open[%k] = 0;
            HudTree::refresh(%this);
        }
        else if ($HudTree::Par[%k] != "r") {
            HudGrid::pick(%g, HudTree::rowOf(%this, $HudTree::Par[%k]));
        }
    }
}
