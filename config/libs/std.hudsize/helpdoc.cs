// helpdoc.cs  -  the function descriptions std.help shows for std.hudsize.
// Made by tools/docs/build.py from the function sections of docs/START-HERE.md. Do not edit by hand.

Help::addLib("std.hudsize", "std.hudsize: resize the default HUDs");
Help::add("std.hudsize", "HudSize::add", "HudSize::add(name, minW, minH)", "Add a HUD by its control name. The smallest width and height keep it from being dragged away to nothing. If the HUD has a saved size, it gets that size at once. Safe to call again.");
Help::line("HudSize::add(\"chatDisplayHud\", 150, 40);");
Help::add("std.hudsize", "HudSize::addAll", "HudSize::addAll(minW, minH)", "Add every HUD there is: each control in playGui that has a name and a real size, the game's own ones and HUDs made with Hud::New (like CtfHUD::Container). Grips, unnamed controls, the 1 pixel ones the game uses for hooks, and the HUDs that are one fixed picture (healthHud, jetPackHud, clockHud, compassHud, sensorHUD, reticleCompass, weaponHud, crosshairHud) are left out. Leave out more with HudSize::skip(\"name\") before addAll; HudSize::add still works on any of them. HUDs the game makes later are added when a match starts. A HUD with controls inside it has them moved and sized along with it; their text keeps its size.");
Help::line("HudSize::addAll(30, 16);");
Help::add("std.hudsize", "HudSize::openKey", "HudSize::openKey(key)", "A key that switches edit mode on and off. Needs std.menu.");
Help::line("HudSize::openKey(\"f7\");");
Help::add("std.hudsize", "HudSize::set", "HudSize::set(name, width, height)", "Make a HUD this size from a script. It is kept between its smallest size and the screen, and remembered.");
Help::line("HudSize::set(\"chatDisplayHud\", 400, 90);");
Help::add("std.hudsize", "HudSize::reset", "HudSize::reset(name)", "Back to the size the HUD had when it was added, and forget the saved size.");
Help::line("HudSize::reset(\"chatDisplayHud\");");
Help::add("std.hudsize", "HudSize::get", "HudSize::get(name)", "The HUD's size as \"width height\".");
Help::line("%size = HudSize::get(\"chatDisplayHud\");");
