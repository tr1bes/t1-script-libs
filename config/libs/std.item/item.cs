// item.cs  -  ask about and use the items you carry.
//
//   import("std.item");
//
//   Item::count("Repair Kit")     how many you carry
//   Item::has("Repair Kit")       1 if you carry at least one
//   Item::useIf("Repair Kit")     use one if you have one: gives 1 if it did, otherwise 0
//   Item::known("Repair Kit")     1 if the game knows an item by that name
//
// These are thin helpers over the game's own getItemCount, getItemType and use, so the
// names are the ones the inventory station shows. An unknown name counts as 0.

function Item::known(%desc)
{
    if (getItemType(%desc) == -1) {
        return 0;
    }
    return 1;
}

function Item::count(%desc)
{
    if (!Item::known(%desc)) {
        return 0;
    }
    return getItemCount(%desc);
}

function Item::has(%desc)
{
    if (Item::count(%desc) > 0) {
        return 1;
    }
    return 0;
}

function Item::useIf(%desc)
{
    if (Item::count(%desc) > 0) {
        use(%desc);
        return 1;
    }
    return 0;
}
