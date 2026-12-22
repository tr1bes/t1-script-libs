# T1 Script Libraries: start here

Everything you need to get going, one library at a time. Each library has a short explanation, and every function has what it does and a small example. You can read straight down or jump with the contents list.

## Quick start

Four steps. Each one is a few lines, and you can stop after any of them.

**1. Install once.** Copy the `config\` folder into your Tribes `config` folder and add `exec("libs\\lib.cs");` near the top of `autoexec.cs`. That is the only time you write it. After that, any script can just ask for what it needs:

```
import("std.events");
```

**2. React to the game.** `Obj::Event` says "when this happens, call my function":

```
Class::create("Greeter");

function Greeter::init(%this)
{
    Obj::Event(%this, "onConnect");        // run Greeter::onConnect when you connect
}

function Greeter::onConnect(%this)
{
    echo("Welcome to the server!");
}

Obj::new("Greeter");
```

**3. Count things.** A map is a list of name and number pairs:

```
import("std.map");
%kills = Map::create();
Map::incr(%kills, "Ana");          // Ana has 1
Map::incr(%kills, "Ana");          // Ana has 2
echo(Map::get(%kills, "Ana"));     // 2
```

**4. Show it on screen.** A `HudBox` is a box with text in it:

```
import("std.hud");
$Box = Obj::named("MyHud", "HudBox", 400, 8, 260, 80);
HudBox::setText($Box, "hello");
```

Real examples are in `examples\`: `hello_hud.cs` (about 10 lines) shows who killed whom, and `stats_hud.cs` (about 45 lines) is a ranked kills/deaths panel.

A note on the examples: `%name` variables only last for one function or one typed line. At the console use `$Name` globals, or put the lines in a function like `Demo::run()`.

## Contents

- [Quick start](#quick-start)
- [std.break: take a break?](#stdbreak-take-a-break)
  - [Break::every](#breakevery)
  - [Break::ask](#breakask)
  - [Break::stop](#breakstop)
  - [Break::observe](#breakobserve)
- [std.class: classes and objects](#stdclass-classes-and-objects)
  - [Class::create](#classcreate)
  - [Class::extend](#classextend)
  - [Obj::new](#objnew)
  - [Obj::set](#objset)
  - [Obj::get](#objget)
  - [Obj::send](#objsend)
  - [Obj::super](#objsuper)
  - [Obj::destroy](#objdestroy)
  - [Obj::className](#objclassname)
  - [Obj::named](#objnamed)
  - [Obj::isLoaded](#objisloaded)
  - [Obj::find](#objfind)
  - [Obj::Event](#objevent)
  - [Obj::EventOff](#objeventoff)
  - [EventHub::alias](#eventhubalias)
  - [Class::use](#classuse)
  - [Class::isA](#classisa)
  - [Fn::call](#fncall)
  - [Fn::exists](#fnexists)
  - [Str::eq](#streq)
  - [Str::isEmpty](#strisempty)
- [std.cmd: chat commands](#stdcmd-chat-commands)
  - [Cmd::add](#cmdadd)
  - [Cmd::remove](#cmdremove)
  - [Cmd::count and Cmd::list](#cmdcount-and-cmdlist)
- [std.confirm: a yes or no question](#stdconfirm-a-yes-or-no-question)
  - [Confirm::ask](#confirmask)
- [std.cycle: step through a list](#stdcycle-step-through-a-list)
  - [Cycle::add](#cycleadd)
  - [Cycle::create](#cyclecreate)
  - [Cycle::next](#cyclenext)
  - [Cycle::random](#cyclerandom)
  - [Cycle::peek](#cyclepeek)
  - [Cycle::count](#cyclecount)
  - [Cycle::reset](#cyclereset)
  - [Cycle::clear](#cycleclear)
- [std.events: the game's events](#stdevents-the-games-events)
  - [Connecting and the match](#connecting-and-the-match)
  - [Players and teams](#players-and-teams)
  - [Kills and deaths](#kills-and-deaths)
  - [Kills that are about you](#kills-that-are-about-you)
  - [Items and stations](#items-and-stations)
  - [Flags](#flags)
- [std.goals: be told when a stat reaches a number](#stdgoals-be-told-when-a-stat-reaches-a-number)
  - [Goal::add](#goaladd)
  - [Goal::me](#goalme)
  - [Goal::remove](#goalremove)
  - [Goal::clear](#goalclear)
  - [Goal::count](#goalcount)
  - [Goal::list](#goallist)
- [std.help: look up a function from inside the game](#stdhelp-look-up-a-function-from-inside-the-game)
  - [Help::libs](#helplibs)
  - [Help::lib](#helplib)
  - [Help::fn](#helpfn)
  - [Help::find](#helpfind)
- [std.hook: run your function before or after another](#stdhook-run-your-function-before-or-after-another)
  - [Hook::before](#hookbefore)
  - [Hook::after](#hookafter)
  - [Hook::remove](#hookremove)
  - [Hook::removeAll](#hookremoveall)
  - [Hook::clear](#hookclear)
  - [Hook::has](#hookhas)
  - [Hook::count](#hookcount)
  - [Hook::list](#hooklist)
- [std.hub: one key for all your panels](#stdhub-one-key-for-all-your-panels)
  - [Hub::openKey](#hubopenkey)
  - [Hub::add](#hubadd)
  - [Hub::remove](#hubremove)
  - [Hub::open](#hubopen)
  - [Hub::close](#hubclose)
  - [Hub::flip](#hubflip)
- [std.hud: boxes on screen](#stdhud-boxes-on-screen)
  - [Obj::named HudBox](#objnamed-hudbox)
  - [HudBox::setTitle](#hudboxsettitle)
  - [HudBox::setText](#hudboxsettext)
  - [HudBox::getText](#hudboxgettext)
  - [HudBox::clear](#hudboxclear)
  - [HudBox::show](#hudboxshow)
  - [HudBox::hide](#hudboxhide)
  - [HudBox::attach](#hudboxattach)
  - [HudText::color](#hudtextcolor)
  - [HudText::escape](#hudtextescape)
  - [HudText::image](#hudtextimage)
- [std.hud panels: a titled frame with buttons](#stdhud-panels-a-titled-frame-with-buttons)
  - [Obj::named HudPanel](#objnamed-hudpanel)
  - [HudPanel::setTitle](#hudpanelsettitle)
  - [HudPanel::center](#hudpanelcenter)
  - [HudPanel::fill](#hudpanelfill)
  - [HudPanel::toBack](#hudpaneltoback)
  - [HudPanel::setColor](#hudpanelsetcolor)
  - [HudPanel::collapse, expand and toggle](#hudpanelcollapse-expand-and-toggle)
  - [HudPanel::onClose](#hudpanelonclose)
  - [Obj::named HudButton](#objnamed-hudbutton)
  - [HudButton::setLabel](#hudbuttonsetlabel)
  - [HudButton::onClick](#hudbuttononclick)
  - [HudButton::align](#hudbuttonalign)
  - [Obj::named HudTabs](#objnamed-hudtabs)
  - [HudTabs::add](#hudtabsadd)
  - [HudTabs::select](#hudtabsselect)
  - [HudTabs::current](#hudtabscurrent)
  - [HudTabs::onSelect](#hudtabsonselect)
  - [Obj::named HudBoxButton](#objnamed-hudboxbutton)
  - [Obj::named HudSlider](#objnamed-hudslider)
  - [HudSlider::set and get](#hudsliderset-and-get)
  - [HudSlider::onChange](#hudslideronchange)
  - [HudSlider::setStep](#hudslidersetstep)
  - [Obj::named HudGrid](#objnamed-hudgrid)
  - [HudGrid::addColumn](#hudgridaddcolumn)
  - [HudGrid::addRow](#hudgridaddrow)
  - [HudGrid::setCell and getCell](#hudgridsetcell-and-getcell)
  - [HudGrid::sort](#hudgridsort)
  - [HudGrid::onSelect](#hudgridonselect)
  - [HudGrid::select and selected](#hudgridselect-and-selected)
  - [HudGrid::count and clear](#hudgridcount-and-clear)
  - [HudGrid::scrollTo](#hudgridscrollto)
  - [HudGrid::refresh](#hudgridrefresh)
  - [Obj::named HudToggle](#objnamed-hudtoggle)
  - [HudToggle::set and get](#hudtoggleset-and-get)
  - [Obj::named HudRadio](#objnamed-hudradio)
  - [HudRadio::add](#hudradioadd)
  - [HudRadio::set, get and getLabel](#hudradioset-get-and-getlabel)
  - [HudRadio::onChange](#hudradioonchange)
  - [Obj::named HudPad](#objnamed-hudpad)
  - [HudPad::setRange](#hudpadsetrange)
  - [HudPad::set, getX and getY](#hudpadset-getx-and-gety)
  - [HudPad::onChange](#hudpadonchange)
  - [Obj::named HudDial](#objnamed-huddial)
  - [HudDial::set and get](#huddialset-and-get)
  - [HudDial::setLabel](#huddialsetlabel)
  - [HudDial::onChange and setStep](#huddialonchange-and-setstep)
  - [Obj::named HudColor](#objnamed-hudcolor)
  - [HudColor::set, get and hex](#hudcolorset-get-and-hex)
  - [HudColor::onChange](#hudcoloronchange)
  - [Obj::named HudBar](#objnamed-hudbar)
  - [HudBar::set, get and setRange](#hudbarset-get-and-setrange)
  - [HudBar::setColor and warn](#hudbarsetcolor-and-warn)
  - [Obj::named HudInput](#objnamed-hudinput)
  - [HudInput::set and get](#hudinputset-and-get)
  - [HudInput::onChange and onEnter](#hudinputonchange-and-onenter)
  - [HudInput::setNumbers and setMax](#hudinputsetnumbers-and-setmax)
  - [Obj::named HudSelect](#objnamed-hudselect)
  - [HudSelect::add, set and get](#hudselectadd-set-and-get)
  - [HudSelect::onChange](#hudselectonchange)
  - [Obj::named HudList](#objnamed-hudlist)
  - [HudList::add, clear, get and count](#hudlistadd-clear-get-and-count)
  - [HudList::onPick](#hudlistonpick)
  - [Obj::named HudSegment](#objnamed-hudsegment)
  - [HudSegment::set, get and onChange](#hudsegmentset-get-and-onchange)
  - [Obj::named HudStepper](#objnamed-hudstepper)
  - [HudStepper::setRange, set, get and onChange](#hudsteppersetrange-set-get-and-onchange)
  - [Obj::named HudGraph](#objnamed-hudgraph)
  - [HudGraph::add](#hudgraphadd)
  - [HudGraph::setRange, setLabel and clear](#hudgraphsetrange-setlabel-and-clear)
  - [Obj::named HudClickMap](#objnamed-hudclickmap)
  - [HudClickMap::setCells and setImage](#hudclickmapsetcells-and-setimage)
  - [HudClickMap::pick, picked and onClick](#hudclickmappick-picked-and-onclick)
  - [Obj::named HudSplit](#objnamed-hudsplit)
  - [HudSplit::pane](#hudsplitpane)
  - [HudSplit::setSize, getSize and setMin](#hudsplitsetsize-getsize-and-setmin)
  - [HudSplit::onResize](#hudsplitonresize)
  - [HudSplit::setBounds](#hudsplitsetbounds)
  - [HudPanel::resizable](#hudpanelresizable)
  - [HudPanel::onResize](#hudpanelonresize)
  - [HudPanel::setSize](#hudpanelsetsize)
  - [HudLabel::setSize](#hudlabelsetsize)
  - [Obj::named HudTree](#objnamed-hudtree)
  - [HudTree::addColumn](#hudtreeaddcolumn)
  - [HudTree::add](#hudtreeadd)
  - [HudTree::open, close and toggle](#hudtreeopen-close-and-toggle)
  - [HudTree::onSelect](#hudtreeonselect)
  - [HudTree::select and selected](#hudtreeselect-and-selected)
  - [HudTree::setText and getText](#hudtreesettext-and-gettext)
  - [HudTree::clear and refresh](#hudtreeclear-and-refresh)
  - [HudTree::setSortable and sort](#hudtreesetsortable-and-sort)
  - [HudTree::setRollup](#hudtreesetrollup)
  - [HudTree::setFilter and addFilter](#hudtreesetfilter-and-addfilter)
  - [HudGrid::setSortable](#hudgridsetsortable)
  - [HudGrid::setFilter, addFilter and shown](#hudgridsetfilter-addfilter-and-shown)
  - [HudGrid::onClickRow](#hudgridonclickrow)
  - [HudGrid::onStepKeys](#hudgridonstepkeys)
  - [HudPanel::arrow](#hudpanelarrow)
  - [HudKit::keyItem](#hudkitkeyitem)
  - [Adding your own controls to a panel](#adding-your-own-controls-to-a-panel)
  - [HudKit::color](#hudkitcolor)
  - [HudKit::hex](#hudkithex)
  - [HudKit::picture](#hudkitpicture)
  - [HudKit::image](#hudkitimage)
  - [HudKit::overlay](#hudkitoverlay)
  - [HudKit::fit](#hudkitfit)
  - [HudKit::alpha](#hudkitalpha)
- [std.item: the items you carry](#stditem-the-items-you-carry)
  - [Item::count](#itemcount)
  - [Item::has](#itemhas)
  - [Item::useIf](#itemuseif)
  - [Item::known](#itemknown)
- [std.list: using lists](#stdlist-using-lists)
  - [List::create](#listcreate)
  - [List::add](#listadd)
  - [List::get](#listget)
  - [List::set](#listset)
  - [List::size](#listsize)
  - [List::indexOf](#listindexof)
  - [List::removeAt](#listremoveat)
  - [List::each](#listeach)
  - [List::clear](#listclear)
  - [List::destroy](#listdestroy)
  - [List::sort](#listsort)
  - [List::sortNum](#listsortnum)
  - [List::reverse](#listreverse)
  - [List::join](#listjoin)
  - [List::split](#listsplit)
  - [List::sum](#listsum)
  - [List::max](#listmax)
  - [List::min](#listmin)
- [std.listen: server text to method calls](#stdlisten-server-text-to-method-calls)
  - [Listen::on](#listenon)
  - [Listen::feed](#listenfeed)
- [std.map: names and numbers](#stdmap-names-and-numbers)
  - [Map::create](#mapcreate)
  - [Map::set](#mapset)
  - [Map::get](#mapget)
  - [Map::getOr](#mapgetor)
  - [Map::incr](#mapincr)
  - [Map::has](#maphas)
  - [Map::remove](#mapremove)
  - [Map::size](#mapsize)
  - [Map::keyAt](#mapkeyat)
  - [Map::valueAt](#mapvalueat)
  - [Map::sortByValue](#mapsortbyvalue)
  - [Map::each](#mapeach)
  - [Map::dump](#mapdump)
  - [Map::clear](#mapclear)
  - [Map::destroy](#mapdestroy)
- [std.match: where you are](#stdmatch-where-you-are)
  - [Match::map](#matchmap)
  - [Match::type](#matchtype)
  - [Match::server](#matchserver)
  - [Match::mod](#matchmod)
  - [Match::version](#matchversion)
  - [Match::info](#matchinfo)
  - [Match::clock](#matchclock)
  - [Match::carrier](#matchcarrier)
  - [Match::lastCarrier](#matchlastcarrier)
- [std.menu: a keyboard menu on screen](#stdmenu-a-keyboard-menu-on-screen)
  - [KeyMenu::create](#keymenucreate)
  - [KeyMenu::add](#keymenuadd)
  - [KeyMenu::addMenu](#keymenuaddmenu)
  - [KeyMenu::keepOpen](#keymenukeepopen)
  - [KeyMenu::onDelete](#keymenuondelete)
  - [KeyMenu::open](#keymenuopen)
  - [KeyMenu::claim](#keymenuclaim)
  - [KeyMenu::claimPanel](#keymenuclaimpanel)
  - [KeyMenu::release](#keymenurelease)
  - [KeyMenu::close](#keymenuclose)
  - [KeyMenu::back](#keymenuback)
  - [KeyMenu::toggle](#keymenutoggle)
  - [KeyMenu::openKey](#keymenuopenkey)
  - [KeyMenu::isOpen](#keymenuisopen)
  - [KeyMenu::select](#keymenuselect)
  - [KeyMenu::title](#keymenutitle)
  - [KeyMenu::setKey](#keymenusetkey)
  - [KeyMenu::bindKey](#keymenubindkey)
- [std.mock: stand in for a function while you test](#stdmock-stand-in-for-a-function-while-you-test)
  - [Mock::returns](#mockreturns)
  - [Mock::with](#mockwith)
  - [Mock::calls](#mockcalls)
  - [Mock::restore](#mockrestore)
  - [Mock::restoreAll](#mockrestoreall)
  - [Mock::list](#mocklist)
- [std.once: run something only one time](#stdonce-run-something-only-one-time)
  - [Once::map](#oncemap)
  - [Once::match](#oncematch)
  - [Once::session](#oncesession)
  - [Once::done](#oncedone)
  - [Once::forget](#onceforget)
- [std.phase: what stage the match is in](#stdphase-what-stage-the-match-is-in)
  - [Phase::now](#phasenow)
  - [Phase::is](#phaseis)
  - [Phase::since](#phasesince)
  - [Phase::set](#phaseset)
- [std.pile: a pile of items](#stdpile-a-pile-of-items)
  - [Pile::create](#pilecreate)
  - [Pile::push](#pilepush)
  - [Pile::pop](#pilepop)
  - [Pile::peek](#pilepeek)
  - [Pile::size](#pilesize)
  - [Pile::isEmpty](#pileisempty)
  - [Pile::clear](#pileclear)
  - [Pile::destroy](#piledestroy)
- [std.profiles: switch between sets of settings](#stdprofiles-switch-between-sets-of-settings)
  - [Profiles::set](#profilesset)
  - [Profiles::capture](#profilescapture)
  - [Profiles::apply](#profilesapply)
  - [Profiles::byMap](#profilesbymap)
  - [Profiles::noMap](#profilesnomap)
  - [Profiles::current](#profilescurrent)
  - [Profiles::exists](#profilesexists)
  - [Profiles::list](#profileslist)
  - [Profiles::remove](#profilesremove)
- [std.queue: a line of items](#stdqueue-a-line-of-items)
  - [Queue::create](#queuecreate)
  - [Queue::push](#queuepush)
  - [Queue::pop](#queuepop)
  - [Queue::peek](#queuepeek)
  - [Queue::size](#queuesize)
  - [Queue::isEmpty](#queueisempty)
  - [Queue::drain](#queuedrain)
  - [Queue::stopDrain](#queuestopdrain)
  - [Queue::clear](#queueclear)
  - [Queue::destroy](#queuedestroy)
- [std.quiet: keep a server's sound from playing](#stdquiet-keep-a-servers-sound-from-playing)
  - [Quiet::always](#quietalways)
  - [Quiet::next](#quietnext)
  - [Quiet::off](#quietoff)
  - [Quiet::watch](#quietwatch)
  - [Quiet::list](#quietlist)
  - [What it cannot do](#what-it-cannot-do)
- [std.roster: who is on the server](#stdroster-who-is-on-the-server)
  - [Roster::count](#rostercount)
  - [Roster::has](#rosterhas)
  - [Roster::team](#rosterteam)
  - [Roster::nameAt](#rosternameat)
  - [Roster::teamAt](#rosterteamat)
  - [Roster::onTeam](#rosteronteam)
  - [Roster::all](#rosterall)
  - [Roster::refresh](#rosterrefresh)
  - [Roster::dump](#rosterdump)
  - [Roster::name](#rostername)
  - [Roster::hasClient](#rosterhasclient)
  - [Roster::teamOfClient](#rosterteamofclient)
  - [Roster::clientOf](#rosterclientof)
  - [Roster::ids](#rosterids)
- [std.scoreboard: a ranked player panel](#stdscoreboard-a-ranked-player-panel)
  - [Scoreboard::create](#scoreboardcreate)
  - [Scoreboard::sortBy](#scoreboardsortby)
  - [Scoreboard::show](#scoreboardshow)
  - [Scoreboard::hide](#scoreboardhide)
  - [Scoreboard::redraw](#scoreboardredraw)
- [std.scripts: switch your scripts on or off](#stdscripts-switch-your-scripts-on-or-off)
  - [The window](#the-window)
  - [Scripts::openKey, open, close and flip](#scriptsopenkey-open-close-and-flip)
  - [Scripts::isOff and setOff](#scriptsisoff-and-setoff)
  - [Scripts::count and name](#scriptscount-and-name)
- [std.session: totals across matches](#stdsession-totals-across-matches)
  - [Session::get](#sessionget)
  - [Session::getOn](#sessiongeton)
  - [Session::matches](#sessionmatches)
  - [Session::players](#sessionplayers)
  - [Session::sort](#sessionsort)
  - [Session::nameAt](#sessionnameat)
  - [Session::valueAt](#sessionvalueat)
  - [Session::reset](#sessionreset)
  - [Session::dump](#sessiondump)
- [std.set: things with no duplicates](#stdset-things-with-no-duplicates)
  - [Set::create](#setcreate)
  - [Set::add](#setadd)
  - [Set::has](#sethas)
  - [Set::remove](#setremove)
  - [Set::size](#setsize)
  - [Set::nameAt](#setnameat)
  - [Set::each](#seteach)
  - [Set::union](#setunion)
  - [Set::intersect](#setintersect)
  - [Set::minus](#setminus)
  - [Set::copy](#setcopy)
  - [Set::clear](#setclear)
  - [Set::destroy](#setdestroy)
- [std.settings: a panel of checkboxes and sliders](#stdsettings-a-panel-of-checkboxes-and-sliders)
  - [Settings::toggle](#settingstoggle)
  - [Settings::slider](#settingsslider)
  - [Settings::on](#settingson)
  - [Settings::openKey, open, close and flip](#settingsopenkey-open-close-and-flip)
- [std.signal: your own events](#stdsignal-your-own-events)
  - [Signal::define](#signaldefine)
  - [Signal::emit](#signalemit)
- [std.stats: kills, deaths and flag counts](#stdstats-kills-deaths-and-flag-counts)
  - [PlayerStats::get](#playerstatsget)
  - [PlayerStats::players](#playerstatsplayers)
  - [PlayerStats::sort](#playerstatssort)
  - [PlayerStats::nameAt](#playerstatsnameat)
  - [PlayerStats::valueAt](#playerstatsvalueat)
  - [PlayerStats::add](#playerstatsadd)
  - [PlayerStats::reset](#playerstatsreset)
  - [PlayerStats::seed](#playerstatsseed)
  - [PlayerStats::stats](#playerstatsstats)
  - [PlayerStats::dump](#playerstatsdump)
- [std.test: checks and tests for your scripts](#stdtest-checks-and-tests-for-your-scripts)
  - [Assert::equal](#assertequal)
  - [Assert::exact](#assertexact)
  - [Assert::notEqual](#assertnotequal)
  - [Assert::true](#asserttrue)
  - [Assert::false](#assertfalse)
  - [Assert::greater](#assertgreater)
  - [Assert::near](#assertnear)
  - [Assert::contains](#assertcontains)
  - [Assert::fail](#assertfail)
  - [Assert::report](#assertreport)
  - [Test::add](#testadd)
  - [Test::run](#testrun)
  - [Test::setup](#testsetup)
  - [Test::verbose](#testverbose)
  - [Test::list](#testlist)
- [std.hudlayout: place controls without counting pixels](#stdhudlayout-place-controls-without-counting-pixels)
  - [Obj::named HudStack](#objnamed-hudstack)
  - [HudStack::next](#hudstacknext)
  - [HudStack::x and y](#hudstackx-and-y)
  - [HudStack::setGap](#hudstacksetgap)
  - [HudStack::skip](#hudstackskip)
  - [HudStack::wrap](#hudstackwrap)
  - [HudStack::size](#hudstacksize)
  - [HudStack::reset](#hudstackreset)
- [std.hudmove: move the HUDs and save layouts](#stdhudmove-move-the-huds-and-save-layouts)
  - [HudMove::add and addAll](#hudmoveadd-and-addall)
  - [HudMove::edit, flip and openKey](#hudmoveedit-flip-and-openkey)
  - [HudMove::toolbar](#hudmovetoolbar)
  - [HudMove::set, get, reset and resetAll](#hudmoveset-get-reset-and-resetall)
  - [HudMove::setGrid](#hudmovesetgrid)
  - [HudMove::saveLayout, useLayout, layouts and deleteLayout](#hudmovesavelayout-uselayout-layouts-and-deletelayout)
- [std.hudtheme: change the colors of every HUD](#stdhudtheme-change-the-colors-of-every-hud)
  - [HudTheme::set and get](#hudthemeset-and-get)
  - [HudTheme::use and presets](#hudthemeuse-and-presets)
  - [HudTheme::save and delete](#hudthemesave-and-delete)
  - [HudTheme::editor](#hudthemeeditor)
- [std.hudstudio: design the colors of every HUD](#stdhudstudio-design-the-colors-of-every-hud)
  - [HudStudio::open, close, flip and openKey](#hudstudioopen-close-flip-and-openkey)
  - [The workspace](#the-workspace)
  - [The inspector](#the-inspector)
  - [Undo, redo and Original](#undo-redo-and-original)
  - [Export and import](#export-and-import)
- [std.hudsize: resize the default HUDs](#stdhudsize-resize-the-default-huds)
  - [HudSize::add](#hudsizeadd)
  - [HudSize::addAll](#hudsizeaddall)
  - [HudSize::edit and flip](#hudsizeedit-and-flip)
  - [HudSize::openKey](#hudsizeopenkey)
  - [HudSize::set](#hudsizeset)
  - [HudSize::reset](#hudsizereset)
  - [HudSize::get](#hudsizeget)
- [std.textfit: make text fit](#stdtextfit-make-text-fit)
  - [Text::width](#textwidth)
  - [Text::fit](#textfit)
  - [Text::wrap](#textwrap)
  - [Text::setFont](#textsetfont)
  - [Text::font](#textfont)
- [std.timer: delays and cooldowns](#stdtimer-delays-and-cooldowns)
  - [Timer::after](#timerafter)
  - [Timer::every](#timerevery)
  - [Timer::cancel](#timercancel)
  - [Timer::cancelAll](#timercancelall)
  - [Timer::isActive](#timerisactive)
  - [Cooldown::try](#cooldowntry)
  - [Cooldown::start](#cooldownstart)
  - [Cooldown::ready](#cooldownready)
- [std.timer: running a plain function on a timer](#stdtimer-running-a-plain-function-on-a-timer)
  - [Timer::run](#timerrun)
  - [Timer::stop](#timerstop)
- [std.palette: a command palette](#stdpalette-a-command-palette)
  - [Palette::add](#paletteadd)
  - [Palette::bind](#palettebind)
  - [Palette::open, close and toggle](#paletteopen-close-and-toggle)
  - [Palette::clear](#paletteclear)
- [std.hudaccordion: sections you open and close](#stdhudaccordion-sections-you-open-and-close)
  - [Obj::named HudAccordion](#objnamed-hudaccordion)
  - [HudAccordion::add](#hudaccordionadd)
  - [HudAccordion::open, close and toggle](#hudaccordionopen-close-and-toggle)
  - [HudAccordion::setSingle](#hudaccordionsetsingle)
  - [HudAccordion::onToggle](#hudaccordionontoggle)
- [std.hudmenubar: a menu bar with drop-down menus](#stdhudmenubar-a-menu-bar-with-drop-down-menus)
  - [Obj::named HudMenuBar](#objnamed-hudmenubar)
  - [HudMenuBar::add](#hudmenubaradd)
  - [HudMenuBar::close](#hudmenubarclose)
- [std.chattabs: tabs on the chat](#stdchattabs-tabs-on-the-chat)
  - [ChatTabs::show and hide](#chattabsshow-and-hide)
  - [ChatTabs::addTab](#chattabsaddtab)
  - [ChatTabs::select](#chattabsselect)
  - [ChatTabs::count, unread and clear](#chattabscount-unread-and-clear)
- [std.huddock: panels that share the edges of the screen](#stdhuddock-panels-that-share-the-edges-of-the-screen)
  - [Obj::named HudDock](#objnamed-huddock)
  - [HudDock::add](#huddockadd)
  - [HudDock::allowSnap and setSnap](#huddockallowsnap-and-setsnap)
  - [HudDock::setSize, undock and isDocked](#huddocksetsize-undock-and-isdocked)
  - [HudDock::layout](#huddocklayout)
- [std.hudchart: a line chart with axes and a legend](#stdhudchart-a-line-chart-with-axes-and-a-legend)
  - [Obj::named HudChart](#objnamed-hudchart)
  - [HudChart::addSeries](#hudchartaddseries)
  - [HudChart::add and push](#hudchartadd-and-push)
  - [HudChart::setRange](#hudchartsetrange)
  - [HudChart::setXAxis](#hudchartsetxaxis)
  - [HudChart::clear](#hudchartclear)
  - [HudChart::setStep](#hudchartsetstep)
- [std.hudwindow: dialogs and drawers](#stdhudwindow-dialogs-and-drawers)
  - [Obj::named HudModal](#objnamed-hudmodal)
  - [HudModal::show and hide](#hudmodalshow-and-hide)
  - [HudModal::setText and setTitle](#hudmodalsettext-and-settitle)
  - [HudModal::addButton](#hudmodaladdbutton)
  - [HudModal::setDismiss and onClose](#hudmodalsetdismiss-and-onclose)
  - [HudModal::panel](#hudmodalpanel)
  - [Obj::named HudDrawer](#objnamed-huddrawer)
  - [HudDrawer::open, close and toggle](#huddraweropen-close-and-toggle)
  - [HudDrawer::panel](#huddrawerpanel)
- [std.toast: short messages on screen](#stdtoast-short-messages-on-screen)
  - [Toast::show](#toastshow)
  - [Toast::clear](#toastclear)
  - [Toast::count](#toastcount)
- [std.trace: watch a function being called](#stdtrace-watch-a-function-being-called)
  - [Trace::on](#traceon)
  - [Trace::off](#traceoff)
  - [Trace::offAll](#traceoffall)
  - [Trace::count](#tracecount)
  - [Trace::list](#tracelist)
- [std.watch: react when a variable changes](#stdwatch-react-when-a-variable-changes)
  - [Watch::var](#watchvar)
  - [Watch::stop](#watchstop)
  - [Watch::stopAll](#watchstopall)
  - [Watch::count](#watchcount)
  - [Watch::list](#watchlist)
- [std.when: do something when something happens](#stdwhen-do-something-when-something-happens)
  - [When::onMyKill](#whenonmykill)
  - [When::onMyDeath](#whenonmydeath)
  - [When::onMyTeamKill](#whenonmyteamkill)
  - [When::onMySuicide](#whenonmysuicide)
  - [When::onFlagTaken](#whenonflagtaken)
  - [When::onFlagCap](#whenonflagcap)
  - [When::onFlagReturn](#whenonflagreturn)
  - [When::onFlagDrop](#whenonflagdrop)
  - [When::onMatchStart](#whenonmatchstart)
  - [When::onJoin](#whenonjoin)
  - [When::onLeave](#whenonleave)
  - [When::onMap](#whenonmap)
  - [When::onMessage](#whenonmessage)
  - [When::onChange](#whenonchange)
  - [When::every](#whenevery)
  - [When::list](#whenlist)
  - [When::off](#whenoff)
  - [When::on](#whenon)
  - [When::panel](#whenpanel)
  - [When::panelKey](#whenpanelkey)
  - [When::remove](#whenremove)
  - [When::clear](#whenclear)
  - [When::count](#whencount)
- [The import system](#the-import-system)
  - [import](#import)
  - [Library::isLoaded](#libraryisloaded)
  - [Library::version](#libraryversion)
  - [Library::list](#librarylist)
  - [Library::reload](#libraryreload)
  - [Library::path](#librarypath)
  - [Library::declare](#librarydeclare)
  - [Library::requires](#libraryrequires)
  - [Library::provides](#libraryprovides)
  - [Library::files](#libraryfiles)

---

## std.break: take a break?

A reminder for long play sessions. The screen dims and a framed box in the middle asks "You have been playing for over 2 hours. Take a break?" with two buttons: **Yes** puts you in observer mode and **No** closes the box and you play on. It needs your HUD manager script, like `std.hud`, and turns the mouse on while the box is open.

```
import("std.break");
Break::every(120);
```

Time counts from when the script loaded. The first words come from the minutes you give (120 gives "over 2 hours", 60 gives "over an hour", 45 gives "over 45 minutes"); set `$Break::Text` for your own sentence and `$Break::Title` for the box title before the first ask.

### Break::every

`Break::every(120)`

Ask after this many minutes, and again every this many minutes. Calling it again starts the time over.

```
Break::every(120);
```

### Break::ask

`Break::ask()`

Show the box right now.

```
Break::ask();
```

### Break::stop

`Break::stop()`

Stop asking. A box that is already open stays until you click it.

```
Break::stop();
```

### Break::observe

`Break::observe()`

What Yes does: the three steps of the game's own Options, Change Teams, Observer menu. You can call it from your own button. If the server will not let you change team (tournament mode in a running match), nothing happens.

```
Break::observe();
```

To try it: `exec("demos\break_demo.cs"); BreakDemo::run();`.

## std.class: classes and objects

This is the base of everything. A **class** is a blueprint. An **object** (also called an instance) is one copy of it, which is just a number. You keep data in an object's fields and run functions on it.

Methods are ordinary functions named `Class::method`, and they get the object as their first argument, `%this`. Needs nothing else.

```
import("std.class");
```

### Class::create

`Class::create("Name")`

Define a class. Safe to run again after you edit your script.

```
Class::create("Vehicle");
```

### Class::extend

`Class::extend("Child", "Parent")`

Define a class that inherits from another. A method the child does not have is found on the parent.

```
Class::extend("Hoverbike", "Vehicle");
```

### Obj::new

`Obj::new("Class", arg1, arg2, ...)`

Make an object. If the class has a function `Class::init(%this, ...)`, it runs with your arguments (up to five). Returns the object's number.

```
function Vehicle::init(%this, %name)
{
    Obj::set(%this, "name", %name);
}

%v = Obj::new("Vehicle", "Zed");
```

### Obj::set

`Obj::set(%obj, "field", value)`

Store a value on an object. For array-like data build the name: `"carrier" @ %team`.

```
Obj::set(%v, "speed", 10);
```

### Obj::get

`Obj::get(%obj, "field")`

Read a value back (empty if it was never set).

```
echo(Obj::get(%v, "speed"));    // 10
```

### Obj::send

`Obj::send(%obj, "method", arg1, ...)`

Call a method by name. It finds `Class::method`, then the mixins, then the parent classes. A method that does not exist is skipped without an error. Up to five arguments.

```
Obj::send(%v, "boost", 5);       // runs Vehicle::boost(%v, 5)
```

### Obj::super

`Obj::super("Class", %this, "method", arg1, ...)`

Inside a child's method, run the parent's version of the same method.

```
function Hoverbike::boost(%this, %amt)
{
    Obj::super("Hoverbike", %this, "boost", %amt * 2);
}
```

### Obj::destroy

`Obj::destroy(%obj)`

Remove an object and its fields. Runs `Class::onDestroy(%this)` first if you wrote one. Also removes its event handlers.

```
Obj::destroy(%v);
```

### Obj::className

`Obj::className(%obj)`

The object's class name, or empty once it is destroyed.

```
echo(Obj::className(%v));       // Vehicle
```

### Obj::named

`Obj::named("key", "Class", arg1, ...)`

Make one object per key. The first call creates it like `Obj::new`. Later calls, even after you run your script again, give back the same object without running `init` again. This is how you avoid creating a HUD twice.

```
$Box = Obj::named("MyHud", "HudBox", 400, 8, 260, 80);
```

### Obj::isLoaded

`Obj::isLoaded("key")`

1 if an object was already made under that key and still exists.

```
if (!Obj::isLoaded("MyHud")) { echo("first run"); }
```

### Obj::find

`Obj::find("key")`

The object's number for a key, or empty if there is none.

```
%box = Obj::find("MyHud");
```

### Obj::Event

`Obj::Event(%obj, "event")  or  Obj::Event(%obj, "event", "Function")`

Say "when this game event happens, call this". With just the event name it calls the method of that name on your object. With a function name it calls that function with the object first. Usually written inside `init`. Safe to ask twice. The event names are listed under std.events.

```
function Greeter::init(%this)
{
    Obj::Event(%this, "onConnect");                  // calls Greeter::onConnect
    Obj::Event(%this, "onMatchStart", "Greeter::reset");
}
```

### Obj::EventOff

`Obj::EventOff(%obj, "event", "Function")`

Stop calling a function for an event. Use `""` for the default method, or `"*"` for every handler on that event.

```
Obj::EventOff(%this, "onMatchStart", "*");
```

### EventHub::alias

`EventHub::alias("alias", "event")`

Give an event a second name. `std.events` already makes `onMissionEnd` an alias of `onMissionChange`. With no function named, the handler is `YourClass::alias` on the object's own class; name a function if the method lives on a parent class. Define aliases before anything asks for them.

```
EventHub::alias("onRoundOver", "onMissionChange");
Obj::Event(%this, "onRoundOver");    // calls MyClass::onRoundOver
```

### Class::use

`Class::use("Class", "Mixin")`

Advanced. Add a mixin, a set of ready-made methods, to a class. `Class::use("X", "GameEvents")` makes every game event a method of X, so you only define the ones you want, with no `Obj::Event` lines.

```
Class::use("Greeter", "GameEvents");

function Greeter::onConnect(%this)
{
    echo("Welcome!");
}
```

### Class::isA

`Class::isA("Class", "Target")`

1 if the class is the target or inherits from it.

```
if (Class::isA("Hoverbike", "Vehicle")) { echo("yes"); }
```

### Fn::call

`Fn::call("Function", arg1, ...)`

Call a function by name. It is how the libraries run the callbacks you give them. Up to six arguments.

```
Fn::call("MyMod::show", "hello");
```

### Fn::exists

`Fn::exists("Function")`

1 if a function of that full name exists.

```
if (Fn::exists("Hud::New")) { echo("HUD manager loaded"); }
```

### Str::eq

`Str::eq(a, b)`

Compare two pieces of text ignoring upper and lower case.

```
if (Str::eq(%name, "ZED")) { echo("hi Zed"); }
```

### Str::isEmpty

`Str::isEmpty(text)`

1 if the text is empty. A `0` counts as not empty.

```
if (Str::isEmpty(%msg)) { return; }
```

A full example:

```
import("std.class");

Class::create("Vehicle");

function Vehicle::init(%this, %name)
{
    Obj::set(%this, "name", %name);
    Obj::set(%this, "speed", 0);
}

function Vehicle::boost(%this, %amt)
{
    Obj::set(%this, "speed", Obj::get(%this, "speed") + %amt);
}

Class::extend("Hoverbike", "Vehicle");

function Hoverbike::boost(%this, %amt)
{
    Obj::super("Hoverbike", %this, "boost", %amt * 2);
}

function Demo::run()
{
    %b = Obj::new("Hoverbike", "Zed");
    Obj::send(%b, "boost", 5);
    echo(Obj::get(%b, "speed"));      // 10
}
```

---

## std.cmd: chat commands

Type `!kit now` in chat and a function runs. The command is kept out of chat, so nobody else sees it. Words you have not registered are sent as normal chat.

```
import("std.cmd");
```

### Cmd::add

`Cmd::add("!kit", "MyMod::kit", "use a repair kit")`

Register a command. The word includes its `!` or `/`, so you choose the style. Case does not matter. Your function gets `(args, channel)`: everything after the command word, and the chat channel (0 is normal chat). Registering the same word again replaces it, so reloading is safe.

```
function MyMod::kit(%args, %channel)
{
    echo("kit command, args: " @ %args);
}
Cmd::add("!kit", "MyMod::kit", "use a repair kit");
```

### Cmd::remove

`Cmd::remove("!kit")`

Remove a command.

### Cmd::count and Cmd::list

`Cmd::count()` gives how many are registered; `Cmd::list()` prints them with their help text.

The first `Cmd::add` puts a hook on the game's `say()` function (see `std.hook`). Only one hook can sit on `say()`, so if another script already hooks it, `Cmd::add` tells you. To try it: `exec("demos\\cmd_demo.cs");`, then type `!hello` in chat.


---

## std.confirm: a yes or no question

A small box that asks a yes or no question. It is built on `std.menu`, so it uses the same keys: up and down move, space picks and escape closes the box without calling anything. It needs your HUD manager script, like `std.menu`.

```
import("std.confirm");
```

### Confirm::ask

`Confirm::ask("Question?", "YesFunction", "NoFunction", arg)`

Show the question with Yes and No. The chosen function is called with the optional argument, after the box has closed, so it may ask another question. The No function and the argument can be left out. Keep the question short, because it is the box title.

```
Confirm::ask("Reset all stats?", "MyMod::doReset", "MyMod::cancelled");
```

To place the box, set `$Confirm::X`, `$Confirm::Y` and `$Confirm::Width` before you ask (the defaults are 200, 120 and 260).

To try it: `exec("demos\\confirm_demo.cs"); ConfirmDemo::run();`.

---

## std.cycle: step through a list

Go through a list of things one at a time and start over at the end, or pick one at random without repeating until all have been used. Good for tips, taunts and rotating messages.

```
import("std.cycle");
```

A cycle has a name of your choice. Items are text and may have spaces. Asking a cycle that is empty or does not exist gives nothing (an empty string).

### Cycle::add

`Cycle::add("name", "item")`

Put an item at the end of the cycle. Returns how many items there are now.

```
Cycle::add("tips", "Press F10 for scripts");
Cycle::add("tips", "Press F9 for settings");
```

### Cycle::create

`Cycle::create("name", "one", "two", "three")`

Start the cycle again from the items you give (up to eight). Anything that was in it is removed.

```
Cycle::create("colors", "red", "green", "blue");
```

### Cycle::next

`Cycle::next("name")`

The next item in order. After the last one it gives the first again.

```
echo(Cycle::next("tips"));
```

### Cycle::random

`Cycle::random("name")`

A random item. None comes up twice until every item has been used, and a new round never starts with the item that ended the last one.

```
echo(Cycle::random("tips"));
```

### Cycle::peek

`Cycle::peek("name")`

The item `Cycle::next` would give, without moving on.

```
echo(Cycle::peek("tips"));
```

### Cycle::count

`Cycle::count("name")`

How many items are in the cycle.

```
echo(Cycle::count("tips"));
```

### Cycle::reset

`Cycle::reset("name")`

`Cycle::next` starts from the first item again, and `Cycle::random` forgets which items it used.

```
Cycle::reset("tips");
```

### Cycle::clear

`Cycle::clear("name")`

Remove every item.

```
Cycle::clear("tips");
```

To try it: `exec("demos\\cycle_demo.cs"); CycleDemo::run();`. The comments in that file show what is printed.

## std.events: the game's events

Run your function when something happens in the game. Import it, then hook an event with `Obj::Event` (see std.class).

```
import("std.events");
```

Every event is a name such as `onConnect`. Your function gets the object first, then the event's arguments below. `%cl`, `%killer` and `%victim` are client ids: use `Client::getName(%cl)` and `Client::getTeam(%cl)`.

#### Connecting and the match

| Event | Arguments | When |
|---|---|---|
| `onConnectionAccepted` | none | the server accepted you; data still loading |
| `onConnect` | none | data finished loading |
| `onMatchStart` | none | the match starts |
| `onMissionChange` | `%nextMission` | the mission changes or ends (also called `onMissionEnd`) |
| `onServerInfo` | `%version, %hostname, %mod, %info, %favKey` | server info arrives |
| `onMapLoaded` | `%missionName, %missionType` | mission info arrives |
| `onPlayGui` | none | the play screen loads |
| `onConnectionRejected` | `%message` | the server rejects you |
| `onConnectionLost` | `%message` | the connection drops |
| `onConnectionTimeout` | none | the connection times out |
| `onDisconnect` | none | you left the server for any reason. Does **not** run when the mission changes |
| `onExit` | none | the game exits |

#### Players and teams

| Event | Arguments | When |
|---|---|---|
| `onClientJoin` | `%cl` | a player joins |
| `onClientDrop` | `%cl` | a player leaves |
| `onClientChangeTeam` | `%cl, %newTeam` | a player changes team |
| `onClientScoreAdd` | `%cl, %scoreAdd` | a player's score goes up |
| `onTeamAdd` | `%team, %name` | a team appears |
| `onUpdateTime` | `%min, %sec` | every second. Only hooked when something asks for it, so it costs nothing otherwise |

#### Kills and deaths

| Event | Arguments | When |
|---|---|---|
| `onClientKilled` | `%killer, %victim, %damageType` | a kill (grenades and mines both say `Explosive`) |
| `onClientTeamKilled` | `%killer, %victim` | a team kill |
| `onClientSuicided` | `%victim` | a suicide |
| `onClientDied` | `%victim` | **every** death, after the events above. Count deaths here and kills in `onClientKilled` |

#### Kills that are about you

The same kills, but only when you are the one involved, so you never compare ids yourself.

| Event | Arguments | When |
|---|---|---|
| `onMyKill` | `%victim, %damageType` | you killed an enemy |
| `onMyTeamKill` | `%victim` | you killed a teammate |
| `onMyDeath` | `%killer, %damageType` | someone killed you (`%damageType` is `Team` for a team kill) |
| `onMySuicide` | none | you killed yourself |

To try them without a server, set `$GameEvents::Me` to the client id that counts as you, then call `GameEvents::fireClientKilled(7, 9, "Disc");`. **Set it back to `""` afterwards**, or your real kills will not be recognized.

#### Items and stations

| Event | Arguments | When |
|---|---|---|
| `onItemReceived`, `onItemDropped`, `onItemUsed` | as the game passes them | an item changes |
| `onEnterStation` | `%type` | you enter a station, for example `Inventory` |
| `onExitStation` | none | you leave a station |

#### Flags

| Event | Arguments | When |
|---|---|---|
| `onFlagGrab`, `onFlagPickup`, `onFlagDrop`, `onFlagReturn`, `onFlagStandoffReturn`, `onFlagCap`, `onFlagAssist` | `%flagTeam, %cl` | the flag changes hands. `%cl` is 0 on an automatic return |
| `onFlagUpdate` | `%cl` | a flag changed state (after a pickup, grab, drop, return or cap) |
| `onFlagTimerUpdate` | none | ticks while a flag lies dropped |
| `onFlagBonus` | `%cl` | a flag bonus is awarded |
| `onFlagCarrierKill` | `%killer` | someone killed a flag carrier |

`%flagTeam` is the team whose **flag** it is, not the team of the player. To find a carrier's team, use `Client::getTeam(%cl)`.

Example:

```
import("std.events");

Class::create("KillLog");

function KillLog::init(%this)
{
    Obj::Event(%this, "onClientKilled");
}

function KillLog::onClientKilled(%this, %killer, %victim, %how)
{
    echo(Client::getName(%killer) @ " killed " @ Client::getName(%victim) @ " with " @ %how);
}

Obj::named("KillLogApp", "KillLog");
```

Test without a server: `GameEvents::fireClientKilled(7, 9, "Disc");` or `GameEvents::fireConnect();`.

---

## std.goals: be told when a stat reaches a number

Give it a stat and a target, and it calls your function when a player reaches it. Each goal fires once per player per match, and starts fresh when `std.stats` resets.

```
import("std.goals");
```

Your function gets `(goalName, playerName, value)`. Do not add or remove goals from inside it.

### Goal::add

`Goal::add("name", "stat", target, "Function")`

Fire the function when anyone reaches the target. The goal name is one word. Adding a goal with the same name replaces it, so it is safe to run your script again.

```
function MyMod::onGoal(%goal, %name, %value)
{
    echo(%name @ " reached " @ %value);
}

Goal::add("fragger", "kills", 10, "MyMod::onGoal");
```

### Goal::me

`Goal::me("name", "stat", target, "Function")`

The same, but only for your own name.

```
Goal::me("capper", "caps", 2, "MyMod::onGoal");
```

### Goal::remove

`Goal::remove("name")`

Remove a goal. Gives 1, or 0 if there was none.

```
Goal::remove("fragger");
```

### Goal::clear

`Goal::clear()`

Remove every goal.

```
Goal::clear();
```

### Goal::count

`Goal::count()`

How many goals there are.

```
echo(Goal::count());
```

### Goal::list

`Goal::list()`

Print every goal.

```
Goal::list();
```

To try it without a server: `exec("demos\\goals_demo.cs"); GoalsDemo::run();`.

---

## std.help: look up a function from inside the game

Look up what a library function does without leaving the game. The text is the same description the documentation uses; each library folder holds its own `helpdoc.cs`, made when the documentation is built. A library folder with no `helpdoc.cs` is listed as `(no help yet)`, so a missing description is easy to spot.

```
import("std.help");
```

### Help::libs

`Help::libs()`

List every library with a one-line title.

```
Help::libs();
```

### Help::lib

`Help::lib("std.menu")`

List the functions in one library.

```
Help::lib("std.menu");
```

### Help::fn

`Help::fn("KeyMenu::open")`

Show what one function does, with its example.

```
Help::fn("KeyMenu::open");
```

### Help::find

`Help::find("cooldown")`

List every function whose name or description has the word. Letter case is ignored.

```
Help::find("cooldown");
```

To try it: `exec("demos\\help_demo.cs"); HelpDemo::run();`. To reload a library while you are editing it, use `Library::reload("std.menu");`, which is part of the import system.

---

## std.hook: run your function before or after another

Hooks let you run your own function just before or just after another function, change what it receives or returns, or stop it altogether. This is the game's own function extending, with bookkeeping on top: it checks your function exists, remembers every hook so you can list and remove them, and is safe to run again.

```
import("std.hook");
```

**You write the hook function, and it must have the same parameters as the function it hooks.**

- A **before** hook can change what the target receives by changing the parameter (`%n = 10;`).
- A **before** hook can stop the call and make it answer for itself with `halt "value";`. After hooks on that target are skipped.
- An **after** hook sees the result in `%ret` and can change it with `return_chained %ret + 1;`.
- A function marked `noextend` cannot be hooked.
- One function can hook one target. To use the same code on two targets, write two functions.

A hook slows every call to its target a little, so prefer rarely-called functions. If a hook does not fit its target, the game prints its own error and does not attach it. The library cannot see that error, so `Hook::list` will still show it; `Hook::remove` clears it.

### Hook::before

`Hook::before("Target::function", "MyMod::hook")`

Run your function before the target. Gives 1 when it is hooked, or 0 with a message if your function does not exist or is already hooked somewhere else. Hooking the same pair again attaches it afresh, so running your script again is safe.

```
function Demo::double(%n)
{
    return %n * 2;
}

function MyMod::ten(%n)
{
    %n = 10;              // the target now receives 10
}

Hook::before("Demo::double", "MyMod::ten");
echo(Demo::double(3));    // 20
```

### Hook::after

`Hook::after("Target::function", "MyMod::hook")`

Run your function after the target. Inside it, `%ret` is the result and `return_chained` changes it.

```
function MyMod::plusOne(%n)
{
    return_chained %ret + 1;
}

Hook::after("Demo::double", "MyMod::plusOne");
```

### Hook::remove

`Hook::remove("MyMod::hook")`

Take one hook off, by the name of its function. Gives 1, or 0 if it was not hooked.

```
Hook::remove("MyMod::ten");
```

### Hook::removeAll

`Hook::removeAll("Target::function")`

Take off every hook that this library put on one target. Gives how many it removed.

```
Hook::removeAll("Demo::double");
```

### Hook::clear

`Hook::clear()`

Take off every hook this library made.

```
Hook::clear();
```

### Hook::has

`Hook::has("MyMod::hook")`

1 if that function is hooked.

```
if (Hook::has("MyMod::ten")) { echo("hooked"); }
```

### Hook::count

`Hook::count()`

How many hooks there are.

```
echo(Hook::count());
```

### Hook::list

`Hook::list()`

Print every hook and what it is on.

```
Hook::list();
```

To stop a call, write a before hook that halts:

```
function MyMod::block(%n)
{
    halt "blocked";           // the target never runs, and the caller gets "blocked"
}

Hook::before("Demo::double", "MyMod::block");
```

To try everything without a game: `exec("demos\\hook_demo.cs"); HookDemo::run();`. The expected lines are in its comments.

---

## std.hub: one key for all your panels

One key opens a short list of your panels: Scripts, Settings and When rules show up by themselves when their library is loaded (Settings once a script has added a checkbox or slider), and you can add your own. Nothing else is added for you: a HUD only appears in the list if you call `Hub::add` for it. Up and down choose, space opens the panel, escape closes the list. It needs your HUD manager script, like `std.menu`.

```
import("std.hub");
```

### Hub::openKey

`Hub::openKey("F7")`

A key that opens and closes the list. Call it once from your script.

```
Hub::openKey("F7");
```

### Hub::add

`Hub::add("label", "Function")`

Add a panel to the list. The function is called with no arguments after the list closes. Adding the same label again only changes its function, so running your script again is safe.

```
Hub::add("My panel", "MyMod::openPanel");
```

### Hub::remove

`Hub::remove("label")`

Take a panel out of the list. This works for the built-in ones too, such as "Settings".

```
Hub::remove("Settings");
```

### Hub::open

`Hub::open()`

Show the list. It is built each time, so a library you imported since the last time shows up.

```
Hub::open();
```

### Hub::close

`Hub::close()`

Close the list.

```
Hub::close();
```

### Hub::flip

`Hub::flip()`

Open the list, or close it if it is open.

```
Hub::flip();
```

## std.hud: boxes on screen

A `HudBox` is a box on the play screen with text in it. It sits on top of the HUD manager script you already load (the one with `Hud::New`), and it adds itself to the play screen when you create it.

```
import("std.hud");
```

### Obj::named HudBox

`Obj::named("MyHud", "HudBox", x, y, width, height, shaded)`

Make the box. The key (`MyHud`) must be unique and use letters and digits only. `shaded` is 2 for the framed look (the default: green outline, title tab, and `-` and `x` boxes), 1 for a plain dark background or 0 for none. The width and height are those of the whole window; the text area is inside the frame, so the height needs 42 pixels more than the text. A framed box needs a width of at least 150. Running your script again gives back the same box instead of making a second one.

```
$Box = Obj::named("MyHud", "HudBox", 400, 8, 260, 80);
```

### HudBox::setTitle

`HudBox::setTitle(%box, text)`

Set the text on the title tab (framed boxes). The tab fits itself to the title; the box also has a `-` button that minimizes it and an `x` that closes it. A title too long for the box is cut with "...".

```
HudBox::setTitle($Box, "My HUD");
```

### HudBox::setText

`HudBox::setText(%box, text)`

Change the text. Color tags such as `HudText::color(2)` work.

```
HudBox::setText($Box, "hello");
```

### HudBox::getText

`HudBox::getText(%box)`

Read the text back.

```
echo(HudBox::getText($Box));
```

### HudBox::clear

`HudBox::clear(%box)`

Blank the text.

```
HudBox::clear($Box);
```

### HudBox::show

`HudBox::show(%box)`

Show the box.

```
HudBox::show($Box);
```

### HudBox::hide

`HudBox::hide(%box)`

Hide the box.

```
HudBox::hide($Box);
```

### HudBox::attach

`HudBox::attach(%box)`

Add the box to the play screen right now. You rarely need this, because a new box adds itself to the play screen when it is created. Safe to call any time.

```
HudBox::attach($Box);
```

### HudText::color

`HudText::color(number)`

A color tag to put in your text.

```
HudBox::setText($Box, HudText::color(2) @ "green text");
```

### HudText::escape

`HudText::escape(text)`

Make player-supplied text safe to show, so a name cannot break the formatting. Use it on player names.

```
HudBox::setText($Box, HudText::escape(Client::getName(%cl)));
```

### HudText::image

`HudText::image("path", x, y)`

A picture inside the text.

```
HudBox::setText($Box, HudText::image("flag.bmp", 3, 3) @ " Red");
```

Keep the box in a field when you build a bigger HUD with a class (see `examples\stats_hud.cs`):

```
Obj::set(%this, "box", Obj::named("MyHud", "HudBox", 400, 8, 260, 160));
```

Smaller pieces for more control are under Advanced in the full spec.

---

## std.hud panels: a titled frame with buttons

`HudPanel` is a box with a green outline and a title tab on top, like a folder tab. A small `-` box in the top right corner minimizes it, and the `x` box next to it closes it. `HudButton` is a clickable text line inside it. The confirm box, the keyboard menus, the settings panel and the script manager are all built from these. It needs your HUD manager script (the one with `Hud::New`), like `std.hud`.

```
import("std.hud");
```

Clicks need the mouse on the screen: run `cursorOn(MainWindow);` first (and `cursorOff(MainWindow);` to give the mouse back). Hover does not change the look of a button; the game has no hover for a plain control.

### Obj::named HudPanel

`Obj::named("MyPanel", "HudPanel", x, y, width, height, 2)`

Make a framed panel. The last number is 2 for the framed look (1 is a plain dark box, 0 has no background). Running your script again gives back the same panel.

```
$P = Obj::named("MyPanel", "HudPanel", 200, 100, 240, 90, 2);
HudPanel::setTitle($P, "My panel");
```

### HudPanel::setTitle

`HudPanel::setTitle(%panel, "text")`

Set the title on the tab. The tab fits itself to the title each time you change it; a title too long for the panel is cut with "...". A framed panel needs a width of at least 150. The content area starts 28 pixels from the top of the panel, below the tab.

### HudPanel::center

`HudPanel::center(%panel)`

Move the panel to the middle of the screen. Call it when you open the panel. Menus, the scripts list and the settings panel do this for you each time they open, so a panel you dragged comes back to the middle.

```
HudPanel::center($P);
```

### HudPanel::fill

`HudPanel::fill(%panel)`

Make the panel cover the whole screen, in the play screen's size. Call it each time you show it. A panel made with the shaded look (1) dims what is behind it, so a full-screen one makes a dimmed background.

```
HudPanel::fill($Dim);
```

### HudPanel::toBack

`HudPanel::toBack(%panel)`

Send the panel to the back of the play screen, so every other HUD draws over it and gets the clicks first. Good for a full-screen layer that must not cover or block anything. Call it when you show the panel.

```
HudPanel::toBack($Dim);
```

### HudPanel::setColor

`HudPanel::setColor(%panel, "0.2 0.7 1")`

Change the color of the outline and the tab border. The three numbers are red, green and blue, each 0 to 1.

### HudPanel::collapse, expand and toggle

`HudPanel::toggle(%panel)`

`HudPanel::collapse(%panel)` and `HudPanel::expand(%panel)` do each half. Minimize shrinks the panel to its title tab and hides everything else; expand brings it back at its original height. Clicking the `-` box does `toggle` for you.

### HudPanel::onClose

`HudPanel::onClose(%panel, "Function", arg)`

The `x` on the tab hides the panel. If you set a function with `onClose`, it is called afterward with `(arg)`, so you can free keys or turn the mouse off. `HudPanel::close(%panel)` does the same from your own code.

### Obj::named HudButton

`Obj::named("MyButton", "HudButton", %panel, x, y, width, height)`

A line of text that can be clicked. Then:

```
HudButton::setLabel(%b, "Click me");
HudButton::onClick(%b, "MyMod::clicked", "some arg");     // MyMod::clicked(%arg, %label)
HudButton::align(%b, "left");                              // or "center" or "right"
```

A click calls your function with the argument you gave and the label text.

### HudButton::setLabel

`HudButton::setLabel(%button, "text")`

Set the text of the button.

```
HudButton::setLabel(%b, "Click me");
```

### HudButton::onClick

`HudButton::onClick(%button, "Function", arg)`

A click calls `Function(arg, label)`: the argument you gave and the label text. The mouse must be on (`cursorOn(MainWindow)`).

```
HudButton::onClick(%b, "MyMod::clicked", "some arg");     // MyMod::clicked(%arg, %label)
```

### HudButton::align

`HudButton::align(%button, "left")`

Where the text sits in the button: `left`, `center` or `right`.

```
HudButton::align(%b, "left");
```

### Obj::named HudTabs

`Obj::named("MyTabs", "HudTabs", %panel, x, y)`

A row of bordered tabs along the top of a panel (the one you are on is filled green), starting at `x, y` inside it (a framed panel's content starts 28 pixels down, so `14, 28` is a good place). Each tab is its own area that shows when you click the tab, and hides when you click another. Add the tabs, then make the labels, buttons and lines for each tab with that tab where you would pass the panel:

```
%tabs = Obj::named("MyTabs", "HudTabs", %panel, 14, 28);
%rules = HudTabs::add(%tabs, "Rules");
%opts = HudTabs::add(%tabs, "Options");
%l = Obj::named("RulesText", "HudLabel", %rules, 14, 8, 300, 14);      // only on the Rules tab
%b = Obj::named("OptButton", "HudButton", %opts, 14, 8, 200, 16);     // only on the Options tab
```

A tab's area starts 26 pixels under the row and fills the rest of the panel, so the `x, y` of what you put on a tab count from the top left of that area. Inside a tab it is the same as a panel: a click, a label's text and a line's push all work, and what is on a tab you are not looking at keeps its state. Controls you put on the panel itself (not on a tab) show on every tab. The mouse must be on, as for any button.

### HudTabs::add

`HudTabs::add(%tabs, "label")`

Add a tab and return it, to give to labels, buttons and lines as their panel. The first tab you add shows at once. Adding the same label again gives back the same tab, so running your script again is safe.

```
%rules = HudTabs::add(%tabs, "Rules");
```

### HudTabs::select

`HudTabs::select(%tabs, "label")`

Show a tab, by its label or its number (1 is the first). A click on the tab does the same.

```
HudTabs::select(%tabs, "Options");
```

### HudTabs::current

`HudTabs::current(%tabs)`

The label of the tab that shows now.

```
echo(HudTabs::current(%tabs));
```

### HudTabs::onSelect

`HudTabs::onSelect(%tabs, "Function", arg)`

Call `Function(arg, label)` each time a tab is shown, for example to fill it with fresh numbers.

```
HudTabs::onSelect(%tabs, "MyMod::shown", "");
```

### Obj::named HudBoxButton

`Obj::named("MyButton", "HudBoxButton", %panel, x, y, width, "Label")`

A clickable box with a border and centered text, the look of a tab. It is 20 pixels high and the border is the panel's frame color. Then:

```
HudBoxButton::onClick(%b, "MyMod::clicked", "some arg");    // MyMod::clicked(%arg, %label)
HudBoxButton::setOn(%b, 1);                                      // 1 fills it green, 0 black
HudBoxButton::setLabel(%b, "New text");
```

### Obj::named HudSlider

`Obj::named("MySlider", "HudSlider", %panel, x, y, width, "min max")`

A slider with its number shown to the right. Drag the knob, or click along the track to jump there. The range is two numbers in one string and defaults to `"0 100"`; if both ends are whole numbers it gives whole numbers. It is drawn in the panel's frame color (green unless `$HudKit::FrameColor` is set). `%panel` may be a tab from `HudTabs::add`.

```
%s = Obj::named("MyVolume", "HudSlider", %panel, 20, 40, 150, "0 100");
HudSlider::set(%s, 40);
```

### HudSlider::set and get

`HudSlider::set(%slider, value)` and `HudSlider::get(%slider)`

Set the value (kept between the ends) or read it. Setting it does not call the `onChange` function.

```
echo(HudSlider::get(%s));
```

### HudSlider::onChange

`HudSlider::onChange(%slider, "Function", arg)`

Call `Function(arg, value)` each time the value changes by a drag, a click or a key.

```
HudSlider::onChange(%s, "MyMod::volume", "");

function MyMod::volume(%arg, %v)
{
    $pref::MyMod::Volume = %v;
}
```

### HudSlider::setStep

`HudSlider::setStep(%slider, step)`

How far one left or right arrow moves it. The default is a tenth of the range.

```
HudSlider::setStep(%s, 5);
```

### Obj::named HudGrid

`Obj::named("MyGrid", "HudGrid", %panel, x, y, width, rows)`

A table: a row of headings, then `rows` lines of 16 pixels, with a scroll bar on the right (it is 21 + rows * 16 + 4 pixels high). Click a heading to sort by it, and click it again to reverse it. Click a row to pick it. Drag the scroll bar, or click above or below it to go a page. In a panel opened with `KeyMenu::claimPanel`, up and down move the picked row and left and right go a page. Text that does not fit ends in `...`. It can hold any number of rows, but only the rows that show are drawn. Add every column before the first row.

```
%g = Obj::named("Players", "HudGrid", %panel, 10, 30, 340, 12);
HudGrid::addColumn(%g, "Name", 150);
HudGrid::addColumn(%g, "Score", 50, "right");
HudGrid::addRow(%g, "Link", 12);
HudGrid::addRow(%g, "Nova", 30);
```

### HudGrid::addColumn

`HudGrid::addColumn(%grid, "Heading", width, "left")`

A column with its heading and width in pixels. The last word is `"left"` (the default), `"center"` or `"right"`. The widths should add up to the grid's width less 12 (the scroll bar). Adding a heading that is already there changes that column, so running the script again is safe.

```
HudGrid::addColumn(%g, "Ping", 58, "right");
```

### HudGrid::addRow

`HudGrid::addRow(%grid, value1, value2, ...)`

A row at the bottom, one value per column (up to 8). It returns the row's number: rows are numbered 0, 1, 2 in the order they were added, and keep that number when the grid is sorted. A grid drawn from a script is drawn once, a moment after the last change, so adding many rows at once is quick.

```
%row = HudGrid::addRow(%g, "Link", 12);
```

### HudGrid::setCell and getCell

`HudGrid::setCell(%grid, row, column, text)` and `HudGrid::getCell(%grid, row, column)`

Change or read one value. The column is its heading or its number (0 is the first). Setting a row past the end adds empty rows up to it.

```
HudGrid::setCell(%g, 0, "Score", 13);
echo(HudGrid::getCell(%g, 0, "Name"));
```

### HudGrid::sort

`HudGrid::sort(%grid, column, "up")`

Sort by a column: `"up"` is a to z and lowest first, `"down"` the other way. A column that holds only numbers sorts as numbers. The sorted heading is filled in, with `^` or `v` after it when that fits. A click on a heading sorts too (numbers start highest first).

```
HudGrid::sort(%g, "Score", "down");
```

### HudGrid::onSelect

`HudGrid::onSelect(%grid, "Function", arg)`

Call `Function(arg, row)` when a click or a key picks a row.

```
HudGrid::onSelect(%g, "MyMod::picked", "");

function MyMod::picked(%arg, %row)
{
    echo("picked " @ HudGrid::getCell(Obj::find("Players"), %row, "Name"));
}
```

### HudGrid::select and selected

`HudGrid::select(%grid, row)` and `HudGrid::selected(%grid)`

Pick a row from your script (and scroll to it), or read the picked row's number (-1 for none). `select` does not call the `onSelect` function. `-1` picks none.

```
HudGrid::select(%g, 0);
```

### HudGrid::count and clear

`HudGrid::count(%grid)` and `HudGrid::clear(%grid)`

How many rows there are, and remove every row (the columns stay). Clear and add again to fill the grid anew.

```
HudGrid::clear(%g);
```

### HudGrid::scrollTo

`HudGrid::scrollTo(%grid, place)`

Scroll so the row at that place in the shown order is the first line (0 is the top). It stops at the ends.

```
HudGrid::scrollTo(%g, 0);
```

### HudGrid::refresh

`HudGrid::refresh(%grid)`

Draw the grid now instead of a moment later. You rarely need it.

```
HudGrid::refresh(%g);
```

### Obj::named HudToggle

`Obj::named("MyToggle", "HudToggle", %panel, x, y, "Label")`

A slide switch with a label. Click the switch or its label and the knob slides across; it is on when the track is filled. With the arrow keys (panel opened with `KeyMenu::claimPanel`), left turns it off and right turns it on.

```
%t = Obj::named("MySound", "HudToggle", %panel, 20, 40, "Sound");
HudToggle::onChange(%t, "MyMod::sound", "");

function MyMod::sound(%arg, %on)
{
    echo("sound is " @ %on);
}
```

### HudToggle::set and get

`HudToggle::set(%toggle, 1)` and `HudToggle::get(%toggle)`

Turn it on (1) or off (0) from a script, or read it. Setting it does not call the `onChange` function.

```
HudToggle::set(%t, 1);
```

### Obj::named HudRadio

`Obj::named("MyChoice", "HudRadio", %panel, x, y, width)`

A group of choices where one is chosen. Add the choices with `HudRadio::add`; each is a line 18 pixels high. Click a line to choose it. With the keys, up and down move the choice, and past the first or last one the panel picks the next control.

```
%r = Obj::named("MyColor", "HudRadio", %panel, 20, 40, 120);
HudRadio::add(%r, "Red");
HudRadio::add(%r, "Green");
HudRadio::add(%r, "Blue");
```

### HudRadio::add

`HudRadio::add(%radio, "Label")`

A choice at the bottom. It returns its number (0 for the first). The first choice added is chosen until another is. Adding a label that is already there does nothing, so running the script again is safe.

```
HudRadio::add(%r, "Blue");
```

### HudRadio::set, get and getLabel

`HudRadio::set(%radio, number)`, `HudRadio::get(%radio)` and `HudRadio::getLabel(%radio)`

Choose by number from a script, or read the chosen number or label. Setting it does not call the `onChange` function.

```
HudRadio::set(%r, 2);
echo(HudRadio::getLabel(%r));
```

### HudRadio::onChange

`HudRadio::onChange(%radio, "Function", arg)`

Call `Function(arg, number, label)` when a click or a key changes the choice.

```
HudRadio::onChange(%r, "MyMod::color", "");

function MyMod::color(%arg, %number, %label)
{
    echo("chose " @ %label);
}
```

### Obj::named HudPad

`Obj::named("MyPad", "HudPad", %panel, x, y, width, height)`

A square you drag one knob around to set two numbers at once, for example a color picker or an aim point. Click anywhere on it to jump there. The numbers show under it. The range is 0 to 100 each way until you set it with `HudPad::setRange`. With the keys, left and right change the first number and up and down the second (past the top or bottom the panel picks the next control).

```
%p = Obj::named("MyAim", "HudPad", %panel, 20, 40, 120, 120);
HudPad::setRange(%p, "0 360", "0 100");
```

### HudPad::setRange

`HudPad::setRange(%pad, "xmin xmax", "ymin ymax")`

The range across (left to right) and the range up and down (bottom to top). The knob goes to the middle. If all four ends are whole numbers the values are whole numbers. The keys move a tenth of each range.

```
HudPad::setRange(%p, "0 255", "0 255");
```

### HudPad::set, getX and getY

`HudPad::set(%pad, x, y)`, `HudPad::getX(%pad)` and `HudPad::getY(%pad)`

Move the knob from a script (kept in range), or read the two numbers. Setting it does not call the `onChange` function.

```
HudPad::set(%p, 180, 50);
echo(HudPad::getX(%p) @ " " @ HudPad::getY(%p));
```

### HudPad::onChange

`HudPad::onChange(%pad, "Function", arg)`

Call `Function(arg, x, y)` when a drag, a click or a key changes a number.

```
HudPad::onChange(%p, "MyMod::aim", "");

function MyMod::aim(%arg, %x, %y)
{
    echo("aim " @ %x @ " " @ %y);
}
```

### Obj::named HudDial

`Obj::named("MyDial", "HudDial", %panel, x, y, "min max")`

A small round knob, 44 pixels square, with a ring of dots that light up as it turns and the number in the middle. Press on it and move the mouse up to turn it up and down to turn it down (100 pixels go from one end to the other). With the keys, left and right turn it by a tenth of the range. The range defaults to `"0 100"`.

```
%d = Obj::named("MyVolume", "HudDial", %panel, 20, 40, "0 100");
HudDial::setLabel(%d, "Volume");
```

### HudDial::set and get

`HudDial::set(%dial, value)` and `HudDial::get(%dial)`

Set the value (kept between the ends) or read it. Setting it does not call the `onChange` function.

```
HudDial::set(%d, 50);
```

### HudDial::setLabel

`HudDial::setLabel(%dial, "Name")`

A name under the dial, centered on it.

```
HudDial::setLabel(%d, "Volume");
```

### HudDial::onChange and setStep

`HudDial::onChange(%dial, "Function", arg)` and `HudDial::setStep(%dial, step)`

Call `Function(arg, value)` each time the value changes. `setStep` is how far one left or right key turns it (a tenth of the range by default).

```
HudDial::onChange(%d, "MyMod::volume", "");
HudDial::setStep(%d, 5);
```

### Obj::named HudColor

`Obj::named("MyTint", "HudColor", %panel, x, y)`

A color picker: a plane of shades (white at the left, the full color at the right, black at the bottom), a strip of hues under it, a swatch and the hex color to the right. Drag a knob or click a cell. It is 170 wide and 116 high. With the keys, left and right change the hue and up and down the brightness.

```
%c = Obj::named("MyTint", "HudColor", %panel, 20, 40);
HudColor::set(%c, "#f08020");
```

### HudColor::set, get and hex

`HudColor::set(%color, "#f08020")`, `HudColor::get(%color)` and `HudColor::hex(%color)`

`set` takes a hex color (`#f08020` or `f08020`) or a Tribes color (`"0.94 0.5 0.12"`) and does not call the onChange function. `get` gives the Tribes `"r g b"` (each 0 to 1) that a control's `fillColor` wants, and `hex` gives `f08020`.

```
%rgb = HudColor::get(%c);
HudKit::box("MyPanel", "MySwatch", 20, 160, 30, 30, %rgb, "");
```

### HudColor::onChange

`HudColor::onChange(%color, "Function", arg)`

Call `Function(arg, "r g b", "hex")` each time the color changes.

```
HudColor::onChange(%c, "MyMod::tint", "");
```

### Obj::named HudBar

`Obj::named("MyFuel", "HudBar", %panel, x, y, width, height)`

A progress bar: it fills from the left over a dark track. It is the game's own bar control. The range is 0 to 100 to begin with.

```
%b = Obj::named("MyFuel", "HudBar", %panel, 20, 40, 150, 12);
HudBar::set(%b, 70);
```

### HudBar::set, get and setRange

`HudBar::set(%bar, value)`, `HudBar::get(%bar)` and `HudBar::setRange(%bar, "min max")`

The value is kept inside the range.

```
HudBar::setRange(%b, "0 200");
HudBar::set(%b, 150);
```

### HudBar::setColor and warn

`HudBar::setColor(%bar, color)` and `HudBar::warn(%bar, fraction, color)`

The fill color (hex like `#2c9912` or `"r g b"`), and a second color used when the bar is below that fraction (0 to 1) of its range. The game draws the fill a little darker than you set it.

```
HudBar::warn(%b, 0.3, "#e03020");
```

### Obj::named HudInput

`Obj::named("MyName", "HudInput", %panel, x, y, width)`

A text box in the theme's colors: the game's own text field inside a drawn frame. Click it to type; Esc gives the keys back to the game (Enter does not). While it is active it takes every key, so your key binds do not see them.

```
%t = Obj::named("MyName", "HudInput", %panel, 20, 40, 150);
HudInput::set(%t, "hello");
```

### HudInput::set and get

`HudInput::set(%input, "text")` and `HudInput::get(%input)`

Show this text, and read the text now in the box. `set` does not call the onChange function.

```
%text = HudInput::get(%t);
```

### HudInput::onChange and onEnter

`HudInput::onChange(%input, "Function", arg)` and `HudInput::onEnter(%input, "Function", arg)`

`Function(arg, text)` runs each time the text changes, or when Enter is pressed in the box. Clicking into the box does not count as Enter.

```
HudInput::onEnter(%t, "MyMod::done", "");
```

### HudInput::setNumbers and setMax

`HudInput::setNumbers(%input, 1)` and `HudInput::setMax(%input, 12)`

Digits only, and at most this many characters.

```
HudInput::setNumbers(%t, 1);
HudInput::setMax(%t, 5);
```

### Obj::named HudSelect

`Obj::named("MyMode", "HudSelect", %panel, x, y, width, "title")`

A drop-down drawn in the theme's colors: a box showing the choice, with an arrow cell at its right. Click it to open the list under it (click again to close). The title shows beside the choice. The list opens over everything below it and is not cut off at the panel's edge. Choices stay in the order you add them. Add them all before the first click. With the keys, left and right move to the previous and next choice.

```
%s = Obj::named("MyMode", "HudSelect", %panel, 20, 40, 200, "Mode");
HudSelect::add(%s, "Day");
HudSelect::add(%s, "Night");
```

### HudSelect::add, set and get

`HudSelect::add(%select, "text")`, `HudSelect::set(%select, "text" or index)`, `HudSelect::get(%select)` and `HudSelect::getIndex(%select)`

The index counts from 0 in the order you added the choices. `set` does not call the onChange function.

```
HudSelect::set(%s, "Night");
%mode = HudSelect::get(%s);
```

### HudSelect::onChange

`HudSelect::onChange(%select, "Function", arg)`

`Function(arg, text, index)` runs when a choice is picked.

```
HudSelect::onChange(%s, "MyMod::mode", "");
```

### Obj::named HudList

`Obj::named("MyPlayers", "HudList", %panel, x, y, width, height)`

A scrolling list drawn in the theme's colors: click a line to choose it. A scroll bar shows when there are more lines than fit. Lines stay in the order you add them.

```
%l = Obj::named("MyPlayers", "HudList", %panel, 20, 40, 200, 90);
HudList::add(%l, "Ana");
HudList::add(%l, "Bo");
```

### HudList::add, clear, get and count

`HudList::add(%list, "text")`, `HudList::clear(%list)`, `HudList::get(%list)` and `HudList::count(%list)`

`get` gives the chosen line.

```
%who = HudList::get(%l);
```

### HudList::onPick

`HudList::onPick(%list, "Function", arg)`

`Function(arg, text, index)` runs when a line that was not chosen before is clicked (the index counts from 0).

```
HudList::onPick(%l, "MyMod::picked", "");
```

### Obj::named HudSegment

`Obj::named("MyView", "HudSegment", %panel, x, y, buttonWidth)`

A row of joined buttons with one chosen, filled in the "on" color. The first one added is chosen to begin with. With the keys, left and right move the choice.

```
%g = Obj::named("MyView", "HudSegment", %panel, 20, 40, 60);
HudSegment::add(%g, "Day");
HudSegment::add(%g, "Night");
HudSegment::add(%g, "Auto");
```

### HudSegment::set, get and onChange

`HudSegment::set(%seg, number or "label")`, `HudSegment::get(%seg)`, `HudSegment::getLabel(%seg)` and `HudSegment::onChange(%seg, "Function", arg)`

`get` gives the number (from 0). `Function(arg, number, label)` runs when a button is clicked or the keys move the choice. `set` does not call it.

```
HudSegment::onChange(%g, "MyMod::view", "");
```

### Obj::named HudStepper

`Obj::named("MyCount", "HudStepper", %panel, x, y, width)`

A number with a `-` button and a `+` button. It starts at 0 with the range 0 to 100 and a step of 1. With the keys, left and right do the same as `-` and `+`.

```
%c = Obj::named("MyCount", "HudStepper", %panel, 20, 40, 100);
HudStepper::setRange(%c, 0, 10, 1);
```

### HudStepper::setRange, set, get and onChange

`HudStepper::setRange(%stepper, min, max, step)`, `HudStepper::set(%stepper, value)`, `HudStepper::get(%stepper)` and `HudStepper::onChange(%stepper, "Function", arg)`

The value stays inside the range. `Function(arg, value)` runs when the value changes from a click or a key. `set` does not call it.

```
HudStepper::onChange(%c, "MyMod::count", "");
```

### Obj::named HudGraph

`Obj::named("MyGraph", "HudGraph", %panel, x, y, width, height)`

A bar graph. Each number you add is a bar 2 pixels wide, 3 pixels apart, and the graph scrolls left as new ones arrive. Without a range the bottom is 0 and the top is the biggest number showing. The label, the newest number and the top show in the corner.

```
%g = Obj::named("MyFps", "HudGraph", %panel, 20, 40, 190, 80);
HudGraph::setLabel(%g, "FPS");
```

### HudGraph::add

`HudGraph::add(%graph, value)`

The newest number, at the right. Call it from a timer to get a live graph.

```
$Console::updateMetrics = true;
HudGraph::add(%g, floor(getWord($ConsoleWorld::FrameRate, 0)));
```

### HudGraph::setRange, setLabel and clear

`HudGraph::setRange(%graph, "min max")`, `HudGraph::setLabel(%graph, "Name")` and `HudGraph::clear(%graph)`

A fixed bottom and top (give `""` to fit the biggest number again), the name in the corner, and remove every bar. A fixed range shows small changes better.

```
HudGraph::setRange(%g, "400 800");
```

### Obj::named HudClickMap

`Obj::named("MyMap", "HudClickMap", %panel, x, y, width, height)`

Click a spot and get its cell. It draws a grid (16 pixel cells unless you change it) or a picture of yours under it, and a marker on the last cell picked. Call `HudClickMap::setCells` and `setImage` right after making it: the controls are built a moment later. With the keys the arrows move the marker.

```
%m = Obj::named("MyMap", "HudClickMap", %panel, 20, 40, 192, 128);
HudClickMap::setCells(%m, 12, 8);
HudClickMap::onClick(%m, "MyMod::spot", "");

function MyMod::spot(%arg, %column, %row)
{
    echo("cell " @ %column @ " " @ %row);
}
```

### HudClickMap::setCells and setImage

`HudClickMap::setCells(%map, columns, rows)` and `HudClickMap::setImage(%map, "IDBMP_TAG")`

How many cells across and down, and a picture (a bitmap resource tag) to show instead of the grid lines. Both only work before the controls are built, a moment after the map is made.

```
HudClickMap::setCells(%m, 8, 8);
```

### HudClickMap::pick, picked and onClick

`HudClickMap::pick(%map, column, row)`, `HudClickMap::picked(%map)` and `HudClickMap::onClick(%map, "Function", arg)`

Put the marker on a cell (-1 -1 for none), read the marked cell as `"column row"`, and call `Function(arg, column, row)` when a click or a key picks a cell. `pick` does not call the function.

```
HudClickMap::pick(%m, 3, 2);
```

### Obj::named HudSplit

`Obj::named("MySplit", "HudSplit", %panel, x, y, "width height", "side")`

Two areas with a divider you drag. The size is two numbers in one string, like a slider's range. `"side"` puts them left and right; `"stack"` puts them top and bottom. The areas are panes: give `HudSplit::pane(%split, 1)` or `(%split, 2)` to labels, buttons, grids and the other controls as their panel, and their x and y count from the pane's own top left corner. A control that sticks out past its pane is cut off at the pane's edge. The first pane starts 120 pixels wide (60 high when stacked). With the keys, left and right move the divider 20 pixels. Panes do not stretch what is in them: use `HudSplit::onResize` and set the sizes you want.

```
%s = Obj::named("MySplit", "HudSplit", %panel, 10, 30, "400 200", "side");
%left = HudSplit::pane(%s, 1);
%right = HudSplit::pane(%s, 2);
Obj::named("MyLeftText", "HudLabel", %left, 4, 4, 100, 40);
```

### HudSplit::pane

`HudSplit::pane(%split, 1)`

The first (left or top) or second (right or bottom) area, to use as the panel of other controls.

```
%right = HudSplit::pane(%s, 2);
```

### HudSplit::setSize, getSize and setMin

`HudSplit::setSize(%split, pixels)`, `HudSplit::getSize(%split)` and `HudSplit::setMin(%split, first, second)`

The first pane's width (or height when stacked), and the smallest each pane can be (40 pixels each by default). `setSize` keeps the size between the two smallest sizes.

```
HudSplit::setMin(%s, 60, 80);
HudSplit::setSize(%s, 200);
```

### HudSplit::onResize

`HudSplit::onResize(%split, "Function", arg)`

Call `Function(arg, firstSize, secondSize)` each time the divider moves, and once when the split is first placed. Set the sizes of what is in the panes here.

```
HudSplit::onResize(%s, "MyMod::fit", "");

function MyMod::fit(%arg, %a, %b)
{
    HudLabel::setSize(Obj::find("MyLeftText"), %a - 8, 40);
}
```

### HudSplit::setBounds

`HudSplit::setBounds(%split, x, y, width, height)`

Move and resize the whole split, for example from a panel's `onResize` function. The first pane keeps its size unless it no longer fits.

```
HudSplit::setBounds(%s, 10, 30, %w - 20, %h - 45);
```

### HudPanel::resizable

`HudPanel::resizable(%panel, minWidth, minHeight)`

Adds a small square in the bottom right corner of a titled panel (made with shaded 2). Drag it to make the panel bigger or smaller. The frame, the title boxes and the close and minimize boxes follow. What is inside does not move by itself: set `HudPanel::onResize` to resize your labels and splits. Leave the bottom right corner free of other controls, about 30 pixels, so a press lands on the square.

```
HudPanel::resizable(%panel, 260, 140);
HudPanel::onResize(%panel, "MyMod::fit", "");
```

### HudPanel::onResize

`HudPanel::onResize(%panel, "Function", arg)`

Call `Function(arg, width, height)` each time the panel's size changes, by the grip or by `HudPanel::setSize`.

```
function MyMod::fit(%arg, %w, %h)
{
    HudSplit::setBounds(Obj::find("MySplit"), 10, 30, %w - 20, %h - 45);
}
```

### HudPanel::setSize

`HudPanel::setSize(%panel, width, height)`

Make a panel this size from a script (kept between the smallest size and the screen's). The grip moves too.

```
HudPanel::setSize(%panel, 400, 240);
```

### HudLabel::setSize

`HudLabel::setSize(%label, width, height)`

Change a label's size. Its text wraps at the width, and what does not fit in the height is cut off.

```
HudLabel::setSize(%label, 150, 40);
```

### Obj::named HudTree

`Obj::named("MyTree", "HudTree", %panel, x, y, width, rows)`

A table whose rows fold under their parents, like a file list. It is a `HudGrid` underneath, so it has the same look, scroll bar and keys. The first column holds the tree: each row shows `+` (folded) or `-` (open) when it has rows under it, and each level is indented. Click a row that has rows under it to fold or unfold it, and click any row to pick it. With the keys (panel opened with `KeyMenu::claimPanel`), up and down move, right unfolds a row (or goes to the first row under it) and left folds it (or goes to its parent). The headings only name the columns: clicking one does not sort. Add the columns before the first row.

```
%t = Obj::named("MyFiles", "HudTree", %panel, 10, 30, 340, 12);
HudTree::addColumn(%t, "Name", 240);
HudTree::addColumn(%t, "Size", 90, "right");
%dir = HudTree::add(%t, "", "Modules", "");
HudTree::add(%t, %dir, "Hud.cs", "120 KB");
HudTree::open(%t, %dir);
```

### HudTree::addColumn

`HudTree::addColumn(%tree, "Heading", width, "left")`

A column, as `HudGrid::addColumn`. The first column holds the tree.

```
HudTree::addColumn(%t, "Size", 90, "right");
```

### HudTree::add

`HudTree::add(%tree, parent, text1, text2, ...)`

A row under `parent` (`""` for the top level), with its text for each column (up to 6). It starts folded. It returns the row's number: rows are numbered 0, 1, 2 in the order they were added, and keep that number however the tree is folded.

```
%dir = HudTree::add(%t, "", "Modules", "");
%file = HudTree::add(%t, %dir, "Hud.cs", "120 KB");
```

### HudTree::open, close and toggle

`HudTree::open(%tree, row)`, `HudTree::close(%tree, row)` and `HudTree::toggle(%tree, row)`

Unfold, fold or flip a row from a script. `HudTree::openAll(%tree)` and `HudTree::closeAll(%tree)` do every row. `HudTree::isOpen(%tree, row)` tells you.

```
HudTree::openAll(%t);
```

### HudTree::onSelect

`HudTree::onSelect(%tree, "Function", arg)`

Call `Function(arg, row)` when a click or a key picks a row (a click on a row that folds also folds it).

```
HudTree::onSelect(%t, "MyMod::picked", "");

function MyMod::picked(%arg, %row)
{
    echo("picked " @ HudTree::getText(Obj::find("MyFiles"), %row, 0));
}
```

### HudTree::select and selected

`HudTree::select(%tree, row)` and `HudTree::selected(%tree)`

Pick a row from a script (the rows above it unfold, and it scrolls into view), or read the picked row's number (-1 for none). `select` does not call the `onSelect` function.

```
HudTree::select(%t, %file);
```

### HudTree::setText and getText

`HudTree::setText(%tree, row, column, text)` and `HudTree::getText(%tree, row, column)`

Change or read one value. The column is its number (0 is the first).

```
HudTree::setText(%t, %file, 1, "130 KB");
```

### HudTree::clear and refresh

`HudTree::clear(%tree)` and `HudTree::refresh(%tree)`

Remove every row (the columns stay), and draw now instead of a moment later. You rarely need `refresh`.

```
HudTree::clear(%t);
```

### HudTree::setSortable and sort

`HudTree::setSortable(%tree, 1)` and `HudTree::sort(%tree, column, "up" or "down")`

Let a click on a heading sort the tree, or sort it from a script. Rows keep their parents: only the order among the rows under each parent changes. A column of numbers sorts as numbers. A second click on the same heading reverses it.

```
HudTree::setSortable(%t, 1);
HudTree::sort(%t, 1, "down");
```

### HudTree::setRollup

`HudTree::setRollup(%tree, column)`

A row that has rows under it shows the sum of what is under it in that column, added up through every level. The numbers are plain numbers, so use it for sizes, counts and scores. The column counts from 0, and the first column (the tree itself) cannot be rolled up. Sorting by a rolled-up column uses the sums.

```
HudTree::setRollup(%t, 1);
```

### HudTree::setFilter and addFilter

`HudTree::setFilter(%tree, "text")`, `HudTree::getFilter(%tree)` and `HudTree::addFilter(%tree)`

Show only the rows with that text in any column (capitals do not matter), with their parents above them opened so you can see where they sit. `""` brings the tree back as it was. `addFilter` puts a text box above the tree that does this as you type: leave 22 pixels free above the tree's y.

```
HudTree::addFilter(%t);
HudTree::setFilter(%t, "hud");
```

### HudGrid::setSortable

`HudGrid::setSortable(%grid, 0)`

Make the headings plain names: a click on one no longer sorts. `HudTree` does this. `1` turns sorting back on.

```
HudGrid::setSortable(%g, 0);
```

### HudGrid::setFilter, addFilter and shown

`HudGrid::setFilter(%grid, "text")`, `HudGrid::getFilter(%grid)`, `HudGrid::addFilter(%grid)` and `HudGrid::shown(%grid)`

Show only the rows that have this text in any column (capitals do not matter). `""` shows every row again. `addFilter` puts a text box above the grid that sets the filter as you type: leave 22 pixels free above the grid's y (a grid with no heading row puts the box just inside its top instead). Sorting, the picked row and the scroll bar work on the rows that show. Row numbers do not change, so `onSelect` and `getCell` still mean the same row. `shown` is how many rows show now; `count` is all of them.

```
HudGrid::addFilter(%g);
HudGrid::setFilter(%g, "ana");
```

### HudGrid::onClickRow

`HudGrid::onClickRow(%grid, "Function", arg)`

Call `Function(arg, row)` when a row is clicked with the mouse, after it is picked. The `onSelect` function runs for the keys too; this one does not.

```
HudGrid::onClickRow(%g, "MyMod::clicked", "");
```

### HudGrid::onStepKeys

`HudGrid::onStepKeys(%grid, "Function", arg)`

Make the left and right keys call `Function(arg, -1 or 1)` instead of going a page.

```
HudGrid::onStepKeys(%g, "MyMod::key", "");
```

### HudPanel::arrow

`HudPanel::arrow(%panel, "up")`

Moves through a panel's sliders, grids and the other controls with the keys: `"up"` and `"down"` pick one (the picked slider shows its number in the second color; in a grid they move the picked row, and go on to the next item past its first or last row), `"left"` and `"right"` move it. With tabs, only the shown tab's items are picked. You rarely call it yourself: open the panel with `KeyMenu::claimPanel` and the arrow keys call it.

```
HudPanel::arrow(%panel, "down");
```

### HudKit::keyItem

`HudKit::keyItem(%panel, %item, "StepFunction", "MarkFunction", "UpDownFunction")`

Adds your own control to a panel's arrow keys, the way a `HudSlider` adds itself. `StepFunction(%item, dir)` runs on left (dir -1) and right (dir 1); `MarkFunction(%item, on)` runs with 1 when the item is picked and 0 when it is not. The last one is for a control with rows of its own and can be left off: `UpDownFunction(%item, dir)` runs on up (-1) and down (1) while the item is picked, and returns 1 if it used the key or 0 to let the panel pick the next item. Adding the same item again does nothing.

```
HudKit::keyItem(%panel, "Speed", "MyMod::step", "MyMod::mark");
```

### Adding your own controls to a panel

Everything in a panel is a child of one container, so the game cleans it all up on exit. Add your own with `HudKit::addChild("MyPanelName", "ControlName")`. A minimized panel hides every child added this way. The panel's name is `Obj::get(%panel, "name")`.

### HudKit::color

`HudKit::color(%in)`

Turns a color into the Tribes `"r g b"` form (each from 0 to 1) that `fillColor` and `borderColor` want. Give hex (`"#f08020"` or `"f08020"`); a Tribes color passes through as it is. `$HudKit::FrameColor`, `$HudKit::OnColor` and `HudPanel::setColor` all take either form.

```
%o.fillColor = HudKit::color("#f08020");     // "0.941176 0.501961 0.12549"
$HudKit::OnColor = "#964a0e";                // the fill of a chosen tab or box button (green by default)
```

### HudKit::hex

`HudKit::hex(%rgb)`

The other way: a Tribes color as six hex digits.

```
echo(HudKit::hex("0.941176 0.501961 0.12549"));     // f08020
```

### HudKit::picture

`HudKit::picture(%panelName, %name, %tag)`

Adds a picture to a panel: a bitmap control named `%name` using the resource tag `%tag` (for example `IDBMP_MY_PIC`, set with a line like `IDBMP_MY_PIC = 00160040, "Modules/pic.png";`). It starts clear; show it with `HudKit::alpha`. Change the picture later with `HudKit::image`.

```
HudKit::picture("MyPanel", "MyFade", "IDBMP_MY_PIC");
```

### HudKit::image

`HudKit::image(%name, %tag)`

Changes the picture a bitmap control shows, for example from one color to another. `%tag` is a resource tag like the one you gave `HudKit::picture`. The alpha stays as it was.

```
HudKit::image("MyFade", "IDBMP_OTHER_PIC");
```

### HudKit::overlay

`HudKit::overlay(%name, %tag, %alpha)`

Shows a picture over the whole game view, behind every HUD, so your HUDs stay bright and keep their clicks. The first call makes it; call it again to change the picture or the alpha (0 to 1). Call it from a function that runs after the game has started, not while the script loads. `HudKit::overlayOff(%name)` hides it.

```
HudKit::overlay("Dim", "IDBMP_DIM_PIC", 0.4);
HudKit::overlayOff("Dim");
```

### HudKit::fit

`HudKit::fit(%name)`

Stretches a control over the whole play screen, at the screen's size right now. Call it again after a match starts, because the screen size can change.

```
HudKit::fit("MyFade");
```

### HudKit::alpha

`HudKit::alpha(%name, %value)`

Sets how see-through a picture control is: 0 is invisible, 1 is solid, 0.25 is a quarter. Give the control's name, the same one you gave `HudKit::addChild`. It works on a `FearGui::FGBitmapCtrl` (the fade pictures); a control that is not a picture ignores it.

```
HudKit::alpha("NightModeFade_black", 0.25);
```


---

## std.item: the items you carry

Ask about and use the items you carry. The names are the ones the inventory station shows.

```
import("std.item");
```

### Item::count

`Item::count("Repair Kit")`

How many you carry. An unknown name counts as 0.

### Item::has

`Item::has("Repair Kit")`

1 if you carry at least one.

### Item::useIf

`Item::useIf("Repair Kit")`

Use one if you have one. Gives 1 if it did, 0 if not.

```
if ($Health < 40) { Item::useIf("Repair Kit"); }
```

### Item::known

`Item::known("Repair Kit")`

1 if the game knows an item by that name.

To try it: `exec("demos\\item_demo.cs");`.


---

## std.list: using lists

An ordered list of values, counted from 0.

```
import("std.list");
```

### List::create

`List::create()`

Make an empty list. Returns its number.

```
%l = List::create();
```

### List::add

`List::add(%list, value)`

Add to the end. Returns the new item's position.

```
List::add(%l, "apple");
```

### List::get

`List::get(%list, position)`

Read an item. Empty if the position does not exist.

```
echo(List::get(%l, 0));    // apple
```

### List::set

`List::set(%list, position, value)`

Replace an item. Returns 1, or 0 if the position does not exist.

```
List::set(%l, 0, "pear");
```

### List::size

`List::size(%list)`

How many items.

```
echo(List::size(%l));
```

### List::indexOf

`List::indexOf(%list, value)`

Position of the first matching item, or -1.

```
if (List::indexOf(%l, "pear") >= 0) { echo("found"); }
```

### List::removeAt

`List::removeAt(%list, position)`

Remove an item. The items after it move up. Returns 1, or 0 if the position does not exist.

```
List::removeAt(%l, 0);
```

### List::each

`List::each(%list, "Function", extra)`

Call `Function(item, position, extra)` for every item.

```
function Demo::show(%item, %i, %extra)
{
    echo(%i @ ": " @ %item);
}

List::each(%l, "Demo::show");
```

### List::clear

`List::clear(%list)`

Remove every item.

```
List::clear(%l);
```

### List::destroy

`List::destroy(%list)`

Throw the list away completely.

```
List::destroy(%l);
```

### List::sort

`List::sort(%list)`

Put the items in text order, ignoring upper and lower case. Equal items keep their order.

```
List::sort(%l);
echo(List::join(%l, ", "));    // Apple, apple pie, banana
```

### List::sortNum

`List::sortNum(%list, ascending)`

Put number items in order, highest first. Pass 1 to put the lowest first.

```
List::sortNum(%n);        // 100 10 9 2
List::sortNum(%n, 1);     // 2 9 10 100
```

### List::reverse

`List::reverse(%list)`

Turn the list around.

```
List::reverse(%l);
```

### List::join

`List::join(%list, separator)`

All the items as one text. The separator is optional and defaults to a space.

```
echo(List::join(%l, ", "));    // Ana, Zed, Bob
```

### List::split

`List::split(text, separator)`

Cut a text into pieces and give back a new list of them. The separator is optional and defaults to a space.

```
%parts = List::split("red,green,blue", ",");
echo(List::size(%parts));    // 3
```

### List::sum

`List::sum(%list)`

Add up the items, which must be numbers.

```
echo(List::sum(%n));    // 121
```

### List::max

`List::max(%list)`

The biggest number, or empty for an empty list.

```
echo(List::max(%n));    // 100
```

### List::min

`List::min(%list)`

The smallest number, or empty for an empty list.

```
echo(List::min(%n));    // 2
```

To try them: `exec("demos\\list_demo.cs"); ListDemo::run();`. Sorting uses `ord` and `String::tolower`, which `tests\probe.cs` checks.

---

## std.listen: server text to method calls

Advanced. Turns lines of server text into method calls using patterns such as `{player} captured the {team} flag`. It hears the server's text by itself: the first `Listen::on` puts a hook on `onClientMessage` (`std.hook`), so you wire nothing.

```
import("std.listen");
```

### Listen::on

`Listen::on("Class", "pattern", "method")`

Add a rule. Every instance of the class gets `Class::method(%this, capture1, capture2, ...)` when a line fits the pattern. Adding the same class and pattern again replaces the rule, so reloading your script is safe. Add one rule per wording if servers phrase the same thing differently; several rules can point at the same method.

Pattern rules:

- Words are split on spaces; literal words must match, in any letter case.
- `{name}` captures one or more words, up to the next literal word.
- A `{name}` at the very end captures the rest of the line.
- Two `{names}` in a row are not supported.
- Up to four captures are passed to the method, in order.

```
Class::create("FlagWatch");
Listen::on("FlagWatch", "{player} captured the {team} flag", "onCapture");
function FlagWatch::onCapture(%this, %player, %team) { echo(%player @ " captured " @ %team); }
Obj::new("FlagWatch");
```

A line can carry a sound tag (`...!~wC_BuySell.wav`), and the tag is part of the text the pattern sees. If a last `{name}` ends with `!` or a tag, cut it in your method. To stop a server's sound from playing, see `std.quiet`.

### Listen::feed

`Listen::feed("message")`

Hand it one line of text by hand. Incoming server text is fed automatically, so this is for testing from the console with no server.

```
Listen::feed("Zed captured the Red flag");
```

---

## std.map: names and numbers

A map keeps a value for each key, such as a kill count for each player name. Keys ignore upper and lower case and can be any text. Entries stay in the order you added them until you sort.

```
import("std.map");
```

### Map::create

`Map::create()`

Make an empty map. Returns its number.

```
%kills = Map::create();
```

### Map::set

`Map::set(%map, key, value)`

Store a value. Replaces the old value for that key.

```
Map::set(%kills, "Ana", 3);
```

### Map::get

`Map::get(%map, key)`

Read a value, or empty if the key is missing.

```
echo(Map::get(%kills, "Ana"));    // 3
```

### Map::getOr

`Map::getOr(%map, key, default)`

Read a value, or your default if the key is missing.

```
echo(Map::getOr(%kills, "Bob", 0));    // 0
```

### Map::incr

`Map::incr(%map, key, by)`

Add to a value, starting from 0 when the key is new. `by` is optional and defaults to 1. Returns the new value. `Map::incr(%m, key, 0)` adds the key without changing anything.

```
Map::incr(%kills, "Ana");        // 4
Map::incr(%kills, "Zed", 5);      // Zed has 5
```

### Map::has

`Map::has(%map, key)`

1 if the key exists, otherwise 0.

```
if (Map::has(%kills, "Zed")) { echo("yes"); }
```

### Map::remove

`Map::remove(%map, key)`

Delete a key. Returns 1, or 0 if it was not there. The last entry moves into the gap, so do not rely on order afterwards.

```
Map::remove(%kills, "Zed");
```

### Map::size

`Map::size(%map)`

How many keys.

```
echo(Map::size(%kills));
```

### Map::keyAt

`Map::keyAt(%map, position)`

The key at a position, counted from 0. Together with `valueAt` this lets you loop over a map.

```
echo(Map::keyAt(%kills, 0));
```

### Map::valueAt

`Map::valueAt(%map, position)`

The value at a position.

```
echo(Map::valueAt(%kills, 0));
```

### Map::sortByValue

`Map::sortByValue(%map, ascending)`

Reorder by value, highest first. Pass 1 to put the lowest first.

```
Map::sortByValue(%kills);
for (%i = 0; %i < Map::size(%kills); %i++) {
    echo(Map::keyAt(%kills, %i) @ ": " @ Map::valueAt(%kills, %i));
}
```

### Map::each

`Map::each(%map, "Function", extra)`

Call `Function(key, value, extra)` for every entry. Do not add or remove keys inside it.

```
function Demo::line(%key, %value, %extra)
{
    echo(%key @ " = " @ %value);
}

Map::each(%kills, "Demo::line");
```

### Map::dump

`Map::dump(%map)`

Print every entry to the console. Handy for checking.

```
Map::dump(%kills);
```

### Map::clear

`Map::clear(%map)`

Remove every entry.

```
Map::clear(%kills);
```

### Map::destroy

`Map::destroy(%map)`

Throw the map away completely.

```
Map::destroy(%kills);
```

For maps with hundreds of entries there is a faster kind, `Map::createFast()`. See *Fast maps* under Advanced in the full spec.

---

## std.match: where you are

Remembers the server and map you are on. The values are empty until the server sends them, the map and type are cleared when the mission changes, and everything is cleared when you leave the server.

```
import("std.match");
```

### Match::map

`Match::map()`

The mission name.

```
echo(Match::map());
```

### Match::type

`Match::type()`

The mission type, for example CTF.

```
echo(Match::type());
```

### Match::server

`Match::server()`

The server's host name.

```
echo(Match::server());
```

### Match::mod

`Match::mod()`

The server's mod.

```
echo(Match::mod());
```

### Match::version

`Match::version()`

The server's version.

```
echo(Match::version());
```

### Match::info

`Match::info()`

The server's info text.

```
echo(Match::info());
```

### Match::clock

`Match::clock()`

The game clock as `mm:ss`, or empty until the first second has ticked. The once-a-second time event is hooked the first time you call this, and not before. The game's clock may count up or down; it is shown as the game reports it.

```
echo(Match::clock());    // 4:07
```

### Match::carrier

`Match::carrier(%flagTeam)`

The name of the player carrying that team's flag right now, or empty. The number is the team whose **flag** it is, so `Match::carrier(Team::Friendly())` is the enemy who has **your** flag.

```
echo(Match::carrier(Team::Friendly()));
```

### Match::lastCarrier

`Match::lastCarrier(%flagTeam)`

The same, but a dropped flag still names who dropped it, until the flag is returned, captured or taken again. Use it when a kill and the drop can arrive in either order, for example to check whether the player you just killed was the carrier. Both are cleared when the mission changes and when you leave the server.

```
echo(Match::lastCarrier(Team::Friendly()));
```

To try it without a server: `exec("demos\\match_demo.cs"); MatchDemo::run();`.

---

## std.menu: a keyboard menu on screen

A list menu that you move through with the keyboard. It needs your HUD manager script (the one with `Hud::New`), like `std.hud`.

```
import("std.menu");
```

While a menu is open, **up** and **down** move, **space** picks and **escape** goes back. The other keys keep working, because the menu's four keys are put on top of your own key bindings while it is open and taken off again when the last menu closes. Like any T1 key bind, each key gets a make line (pressed) and a break line (released); the break lines do nothing. Enter did not work as the picking key (its name is not `return`), so space is the default; change it with `KeyMenu::setKey("Select", "key")` before opening a menu. The mouse is turned on (`cursorOn(MainWindow)`) while a menu is open and off again when the last one closes, because the panels are clicked too.

To open a menu with a key, call this once from your script. Nothing goes in `config.cs`:

```
KeyMenu::openKey($Main, "m");
```

### KeyMenu::create

`KeyMenu::create("Key", "Title", x, y, width, rows)`

Make a menu. The key must be unique (letters and digits only). `rows` is how many items show at once and defaults to 8; a longer menu scrolls. Running your script again gives back the same menu with its items cleared, so you just add them again.

```
$Main = KeyMenu::create("MyMenu", "My menu", 200, 100, 180, 6);
```

### KeyMenu::add

`KeyMenu::add(%menu, "label", "Function", arg)`

Add an item. When it is picked the menu closes, then your function is called with `(arg, label)`, so it can open another menu if it wants. Long labels are cut to fit.

```
function MyMod::pick(%arg, %label)
{
    echo("picked " @ %label @ " (" @ %arg @ ")");
}

KeyMenu::add($Main, "Say hello", "MyMod::pick", "hi");
```

### KeyMenu::addMenu

`KeyMenu::addMenu(%menu, "label", %submenu)`

Add an item that opens a sub-menu. Escape comes back to the menu you came from.

```
KeyMenu::addMenu($Main, "Colors", $ColorMenu);
```

### KeyMenu::keepOpen

`KeyMenu::keepOpen(%menu, 1)`

Make the menu stay open after something is picked, which suits toggles. Use 0 to go back to closing.

```
KeyMenu::keepOpen($Main, 1);
```

### KeyMenu::onDelete

`KeyMenu::onDelete(%menu, "Function")`

Make the delete key do something for the chosen item. The function gets the item's argument and label, as with `KeyMenu::add`. The menu stays open, so redraw it from your function if the list changed.

```
KeyMenu::onDelete($Main, "MyMod::remove");
```

### KeyMenu::open

`KeyMenu::open(%menu)`

Show a menu and start listening for its keys.

```
KeyMenu::open($Main);
```

### KeyMenu::claim

`KeyMenu::claim("MyPanel::close")` or `KeyMenu::claim("MyPanel::close", "MyPanel::arrow")`

For a panel that is not a menu (a clickable window, like Scripts and Settings). Call it when your panel opens. It closes any menu or other claiming panel that was open, so only one is open at a time, turns the mouse on, and makes escape call your close function.

Give a second function to get the arrow keys too. While your panel is open, up, down, left and right call it with `"up"`, `"down"`, `"left"` or `"right"`. `KeyMenu::release` stops them. For a panel of `HudSlider`s use `KeyMenu::claimPanel`, which does this for you.

```
KeyMenu::claim("MyPanel::close", "MyPanel::arrow");

function MyPanel::arrow(%dir)
{
    if (%dir == "left") { MyPanel::change(-1); }
    if (%dir == "right") { MyPanel::change(1); }
}
```

### KeyMenu::claimPanel

`KeyMenu::claimPanel("MyPanel::close", %panel)`

`KeyMenu::claim` for a panel with `HudSlider`s (or items added with `HudKit::keyItem`): escape calls your close function, up and down pick a slider and left and right move it. The first one is picked when it opens. Release it with `KeyMenu::release`, as with `claim`.

```
KeyMenu::claimPanel("MyPanel::close", %panel);
```

### KeyMenu::release

`KeyMenu::release("MyPanel::close")`

The other half of `KeyMenu::claim`: call it when your panel closes, so the keys and the mouse are given back.

```
KeyMenu::release("MyPanel::close");
```

### KeyMenu::close

`KeyMenu::close()`

Close every open menu.

```
KeyMenu::close();
```

### KeyMenu::back

`KeyMenu::back()`

Close the open menu and show the one it was opened from, if any. This is what escape does.

```
KeyMenu::back();
```

### KeyMenu::toggle

`KeyMenu::toggle(%menu)`

Open the menu if none is open, otherwise close it.

```
KeyMenu::toggle($Main);
```

### KeyMenu::openKey

`KeyMenu::openKey(%menu, "key")`

Bind a key that opens the menu and closes it again. Call it once from your script; it has its own action map, so `config.cs` is left alone.

```
KeyMenu::openKey($Main, "m");
```

### KeyMenu::isOpen

`KeyMenu::isOpen()`

1 if any menu is open. `KeyMenu::current()` gives which one.

```
if (KeyMenu::isOpen()) { echo("a menu is open"); }
```

### KeyMenu::select

`KeyMenu::select(%menu, 3)`

Move the choice to item 3 (counting from 0). It is kept inside the list and scrolled into view.

```
KeyMenu::select($Main, 0);
```

### KeyMenu::title

`KeyMenu::title(%menu, "text")`

Change the title. `KeyMenu::clear(%menu)` removes every item.

```
KeyMenu::title($Main, "Options");
```

### KeyMenu::setKey

`KeyMenu::setKey("Select", "key")`

Change one of the four keys: `Up`, `Down`, `Select` or `Back`. Do it before the menu is opened.

```
KeyMenu::setKey("Select", "space");
```

You can also drive a menu without keys, which is handy for testing: `KeyMenu::keyUp();`, `KeyMenu::keyDown();` and `KeyMenu::keySelect();`.

To try it: `exec("demos\\menu_demo.cs"); MenuDemo::run();`. A box appears with a sub-menu, and the comments at the top of that file show what to press and what is printed.

### KeyMenu::bindKey

`KeyMenu::bindKey("m", "Command();")`

Bind any key to any command, for the whole game, not only while a menu is open. Call it from a script that loads at startup if you like: the game drops keys bound while it was loading when a mission starts, so the keys are bound again at every match start.

```
KeyMenu::bindKey("m", "echo(1);");
```

---

## std.mock: stand in for a function while you test

A mock replaces a function with a fixed answer, or with a function of your own, until you put it back. It is for tests: you can make `Client::getTeam` answer 1 without a server. It is built on `std.hook` (a "before" hook that stops the call and answers for it), so the real function is never changed and restoring is always safe.

```
import("std.mock");
```

Like `std.trace`, you give the names of the target's parameters (without the `%`), in order, and the hook is built from them with `eval`. The probe's section 12g checks that your game can do this.

### Mock::returns

`Mock::returns("Target::function", value, "cl")`

Make the function answer with a value without running. The last part lists its parameter names.

```
Mock::returns("Client::getTeam", 1, "cl");
```

### Mock::with

`Mock::with("Target::function", "MyTest::fake", "name stat")`

Make the function answer from one of your own functions, which gets the same arguments.

```
function MyTest::fake(%name, %stat)
{
    return 99;
}

Mock::with("PlayerStats::get", "MyTest::fake", "name stat");
```

### Mock::calls

`Mock::calls("Target::function")`

How many times the stand-in was called.

```
echo(Mock::calls("Client::getTeam"));
```

### Mock::restore

`Mock::restore("Target::function")`

Put one function back.

```
Mock::restore("Client::getTeam");
```

### Mock::restoreAll

`Mock::restoreAll()`

Put everything back. Call it at the end of a test.

```
Test::teardown("mysuite", "Mock::restoreAll");
```

### Mock::list

`Mock::list()`

Print what is mocked.

```
Mock::list();
```

To try it: `exec("demos\\mock_demo.cs"); MockDemo::run();`.

---

## std.once: run something only one time

Run a function the first time only, and skip it after that. You choose how long "once" lasts: until you leave the map, until the match restarts, or until you quit the game.

```
import("std.once");
```

Each call gives back 1 if the function ran and 0 if it had already run. The function is called with the one optional argument you give. The `map` scope starts fresh when you leave the map or disconnect. The `match` scope starts fresh when a match starts and when you leave the map. The `session` scope is never cleared.

### Once::map

`Once::map("key", "Function", arg)`

Run the function once per map. The key is any text you choose.

```
Once::map("welcome", "MyMod::welcome");
```

### Once::match

`Once::match("key", "Function", arg)`

Run the function once per match.

```
Once::match("announce", "MyMod::say", "good luck");
```

### Once::session

`Once::session("key", "Function", arg)`

Run the function once until you quit the game.

```
Once::session("tip", "MyMod::showTip");
```

### Once::done

`Once::done("map", "key")`

1 if that key has already run in that scope (`map`, `match` or `session`).

```
if (Once::done("map", "welcome")) { echo("already shown"); }
```

### Once::forget

`Once::forget("map", "key")`

Let one key run again.

```
Once::forget("map", "welcome");
```

To try it: `exec("demos\\once_demo.cs"); OnceDemo::run();`. It fires the map and match events by hand, and the comments in that file show what is printed.

---

## std.phase: what stage the match is in

Names the stage you are in, so a HUD can show itself while `playing` and hide otherwise, instead of every mod guessing from raw events.

```
import("std.phase");
```

| Phase | Meaning | Comes from |
|---|---|---|
| `unknown` | nothing seen yet (you loaded this while already in a game) | |
| `offline` | not on a server | `onDisconnect`, `onExit` |
| `loading` | connected, loading | `onConnect`, `onConnectionAccepted` |
| `warmup` | mission loaded, match not started | `onMapLoaded` |
| `playing` | the match is on | `onMatchStart` |
| `ended` | the mission is ending | `onMissionChange` (`onMissionEnd`) |

Every change is announced with the signal `onPhase`, which passes the new phase and the old one. If you join a match already running and the game never sends a match start, the phase stays `warmup` until the next mission.

### Phase::now

`Phase::now()`

The current phase.

```
echo(Phase::now());    // playing
```

### Phase::is

`Phase::is("phase")`

1 if you are in that phase.

```
if (Phase::is("playing")) { HudBox::show($Box); }
```

### Phase::since

`Phase::since()`

Seconds spent in the current phase, from `getSimTime`. It is 0 before the first change.

```
echo(Phase::since());
```

### Phase::set

`Phase::set("phase")`

Change the phase yourself, for example to correct it. Listeners are told, unless it is already that phase.

```
Phase::set("playing");
```

Listen for changes with `Obj::Event`:

```
function MyHud::init(%this)
{
    Obj::Event(%this, "onPhase");
}

function MyHud::onPhase(%this, %phase, %old)
{
    echo(%old @ " -> " @ %phase);
}
```

To try it without a server: `exec("demos\\phase_demo.cs"); PhaseDemo::run();`.

---

## std.pile: a pile of items

A pile (what is often called a stack) holds items so that the last item in is the first item out. The usual use is "go back": push where you are before moving on, and pop to return.

```
import("std.pile");
```

An empty item looks the same as an empty pile when you pop, so use `Pile::isEmpty` or `Pile::size` to tell them apart.

### Pile::create

`Pile::create()`

Make an empty pile. Returns its number.

```
%s = Pile::create();
```

### Pile::push

`Pile::push(%pile, item)`

Put an item on top. Returns how many are in the pile.

```
Pile::push(%s, "main menu");
```

### Pile::pop

`Pile::pop(%pile)`

Take the top item off. Gives nothing if the pile is empty.

```
echo(Pile::pop(%s));
```

### Pile::peek

`Pile::peek(%pile)`

Look at the top item and leave it there.

```
echo(Pile::peek(%s));
```

### Pile::size

`Pile::size(%pile)`

How many items.

```
echo(Pile::size(%s));
```

### Pile::isEmpty

`Pile::isEmpty(%pile)`

1 if there is nothing in it.

```
if (Pile::isEmpty(%s)) { echo("empty"); }
```

### Pile::clear

`Pile::clear(%pile)`

Remove every item.

```
Pile::clear(%s);
```

### Pile::destroy

`Pile::destroy(%pile)`

Throw the pile away.

```
Pile::destroy(%s);
```

To try it: `exec("demos\\pile_demo.cs"); PileDemo::run();`.

---

## std.profiles: switch between sets of settings

A profile is a name and a list of variables with the values they should have. Apply a profile to set them all in one call, or tell the library to apply one by itself when a map loads.

```
import("std.profiles");
```

A profile only sets the variables you put in it, so profiles can overlap. Use `$pref::` variables (see `std.settings`) to have the values remembered between games. Values are text or numbers and must not contain a double quote. Names, variables and map names are not case sensitive. Write your `Profiles::set` lines in a script that runs at every start: the profiles themselves are not saved, only the values the variables end up with.

### Profiles::set

`Profiles::set("profile", "$variable", value)`

Add a variable and its value to a profile. The profile is made the first time. Setting the same variable again replaces its value.

```
Profiles::set("sniper", "$pref::Sens", 0.3);
Profiles::set("sniper", "$pref::Zoom", "True");
```

### Profiles::capture

`Profiles::capture("profile", "$var1 $var2")`

Make a profile from what the variables hold right now. Give the names separated by spaces. Handy after you have tuned things by hand.

```
Profiles::capture("mine", "$pref::Sens $pref::Zoom");
```

### Profiles::apply

`Profiles::apply("profile")`

Set every variable in the profile. Returns how many were set, or 0 (and prints a message) if there is no such profile.

```
Profiles::apply("sniper");
```

### Profiles::byMap

`Profiles::byMap("MapName", "profile")`

Apply the profile by itself whenever that map loads. A second call for the same map replaces the first.

```
Profiles::byMap("Raindance", "sniper");
```

### Profiles::noMap

`Profiles::noMap("MapName")`

Remove the rule for a map.

```
Profiles::noMap("Raindance");
```

### Profiles::current

`Profiles::current()`

The name of the profile applied last, or nothing if none has been.

```
echo(Profiles::current());
```

### Profiles::exists

`Profiles::exists("profile")`

1 if there is a profile with that name, otherwise 0.

```
if (Profiles::exists("sniper")) { Profiles::apply("sniper"); }
```

### Profiles::list

`Profiles::list()`

Print every profile with its variables, the map rules and the current profile.

```
Profiles::list();
```

### Profiles::remove

`Profiles::remove("profile")`

Forget a profile, and the map rules that use it.

```
Profiles::remove("sniper");
```

To try it: `exec("demos\\profiles_demo.cs"); ProfilesDemo::run();`. The comments in that file show what is printed.

## std.queue: a line of items

A queue is a line: the first item in is the first item out. It can also hand items to a function one at a time, with a gap between them, which is handy when many things happen at once but you only want to show one every couple of seconds.

```
import("std.queue");
```

An empty item looks the same as an empty queue when you pop, so use `Queue::isEmpty` or `Queue::size` to tell them apart.

### Queue::create

`Queue::create()`

Make an empty queue. Returns its number.

```
%q = Queue::create();
```

### Queue::push

`Queue::push(%queue, item)`

Join the back of the line. Returns how many are waiting.

```
Queue::push(%q, "one");
```

### Queue::pop

`Queue::pop(%queue)`

Take the item at the front. Gives nothing if the queue is empty.

```
echo(Queue::pop(%q));    // one
```

### Queue::peek

`Queue::peek(%queue)`

Look at the front item and leave it there.

```
echo(Queue::peek(%q));
```

### Queue::size

`Queue::size(%queue)`

How many are waiting.

```
echo(Queue::size(%q));
```

### Queue::isEmpty

`Queue::isEmpty(%queue)`

1 if nothing is waiting.

```
if (Queue::isEmpty(%q)) { echo("nothing"); }
```

### Queue::drain

`Queue::drain(%queue, "Function", seconds)`

Call `Function(item)` for each item, at most one every so many seconds, and keep going whenever more items are pushed. The first item goes out at once if the line has been quiet. Do not destroy the queue from inside the function.

```
function MyMod::show(%item)
{
    echo(%item);
}

Queue::drain(%q, "MyMod::show", 2);
```

### Queue::stopDrain

`Queue::stopDrain(%queue)`

Stop handing items out. They stay in the queue.

```
Queue::stopDrain(%q);
```

### Queue::clear

`Queue::clear(%queue)`

Throw away everything waiting.

```
Queue::clear(%q);
```

### Queue::destroy

`Queue::destroy(%queue)`

Throw the queue away completely.

```
Queue::destroy(%q);
```

To try it: `exec("demos\\queue_demo.cs"); QueueDemo::run();`. The second part takes about nine seconds.

---

## std.quiet: keep a server's sound from playing

A server can tag a message with a sound, like `~wC_BuySell.wav`. The game plays that sound itself, so playing your own sound does not stop it. `std.quiet` looks at each message before the game does and drops a message that is only a sound.

```
import("std.quiet");
```

### Quiet::always

`Quiet::always("buysell")`

Never play a server sound whose name contains that word. Any part of the name works, in any letter case, with no spaces. It stays on until `Quiet::off`.

```
Quiet::always("buysell");
```

### Quiet::next

`Quiet::next("buysell")`

Drop only the next matching sound, so you can call it right before you play your own, as `MACkillPop` does. A word that no sound ever matches stays until one does.

```
Quiet::next("buysell");
localSound("crash");
```

### Quiet::off

`Quiet::off("buysell")`

Let that sound play again. It removes the word from both `always` and `next`.

```
Quiet::off("buysell");
```

### Quiet::watch

`Quiet::watch(1)`

Echo every sound tag the server sends, with what is muted at that moment, to find the name you need. `Quiet::watch(0)` turns it off.

```
Quiet::watch(1);
```

### Quiet::list

`Quiet::list()`

Print what is muted now: the `always` words and the `next` words.

```
Quiet::list();    // quiet: always [buysell] next []
```

### What it cannot do

A sound tag stuck to the end of a line of text (`...Link!~wc_buysell.wav` as one message) is **not** silenced. Cutting the tag off in a hook does not stop the game from playing it. Only a sound that comes as a message of its own is dropped.

To try it: `exec("demos\\quiet_demo.cs"); QuietDemo::run();`.


---

## std.roster: who is on the server

The players on the server right now and which team each is on. It is read from the game when the library loads and when you connect or a map or match starts, then kept up to date as players join, leave and change team. Names ignore upper and lower case.

```
import("std.roster");
```

Functions that give back a list (`Roster::all`, `Roster::onTeam`) make a new one for you. It comes from `std.list`, so read it with `List::size` and `List::get`, and `List::destroy` it when you are done.

### Roster::count

`Roster::count()`

How many players are on the server.

```
echo(Roster::count());
```

### Roster::has

`Roster::has("name")`

1 if that player is here.

```
if (Roster::has("Zed")) { echo("Zed is here"); }
```

### Roster::team

`Roster::team("name")`

The player's team, or empty if they are not here.

```
echo(Roster::team("Zed"));    // 1
```

### Roster::nameAt

`Roster::nameAt(position)`

The name at a position, counted from 0. With `teamAt` this lets you loop without making a list.

```
for (%i = 0; %i < Roster::count(); %i++) {
    echo(Roster::nameAt(%i) @ " is on team " @ Roster::teamAt(%i));
}
```

### Roster::teamAt

`Roster::teamAt(position)`

The team of the player at that position.

```
echo(Roster::teamAt(0));
```

### Roster::onTeam

`Roster::onTeam(team)`

A new list of the names on one team.

```
%names = Roster::onTeam(1);
echo(List::join(%names, ", "));
List::destroy(%names);
```

### Roster::all

`Roster::all()`

A new list of every name.

```
%all = Roster::all();
List::destroy(%all);
```

### Roster::refresh

`Roster::refresh()`

Read everyone from the game again. This happens for you, so you rarely need it.

```
Roster::refresh();
```

### Roster::dump

`Roster::dump()`

Print the roster to the console.

```
Roster::dump();
```

Listen for changes with the signal `onRosterChanged`, which passes the name, what happened (`join`, `drop` or `team`) and the team. After a full re-read it passes no name and `refresh`.

```
function MyMod::init(%this)
{
    Obj::Event(%this, "onRosterChanged");
}

function MyMod::onRosterChanged(%this, %name, %what, %team)
{
    echo(%name @ " " @ %what);
}
```

To try it without a server: `exec("demos\\roster_demo.cs"); RosterDemo::run();`.

### Roster::name

`Roster::name(%cl)`

The player's name for a client id, or empty if that id is not on the server.

```
echo(Roster::name(2049));
```

### Roster::hasClient

`Roster::hasClient(%cl)`

1 if that client id is on the server, 0 if not.

### Roster::teamOfClient

`Roster::teamOfClient(%cl)`

The team of a client id, or empty if that id is not here.

### Roster::clientOf

`Roster::clientOf("Zed")`

The client id for a name, or -1 if that player is not here.

```
echo(Roster::clientOf("Zed"));
```

### Roster::ids

`Roster::ids()`

A map (see std.map) of client id to name, if you want to walk every player yourself.

---

## std.scoreboard: a ranked player panel

A panel that lists players best first and keeps itself up to date. It is built on `std.stats`, so every number comes from there, and it redraws shortly after any number changes. It needs your HUD manager script (the one with `Hud::New`), like `std.hud`.

```
import("std.scoreboard");
```

It looks like this, with your own name highlighted:

```
Name        K   D   C
Ana         7   2   1
Zed         5   3   0
[TR] Cat    1   0   0
```

It shows the top eight players. Each column is its own text area, so the numbers line up whatever the font.

### Scoreboard::create

`Scoreboard::create("Key", x, y, "stat stat stat")`

Make a scoreboard. The key must be unique (letters and digits only). The columns are any stats from `std.stats`, including your own, and it ranks by the first one. Running your script again gives back the same scoreboard.

```
$Board = Scoreboard::create("MyBoard", 440, 8, "kills deaths caps");
```

### Scoreboard::sortBy

`Scoreboard::sortBy(%board, "stat")`

Rank by a different stat.

```
Scoreboard::sortBy($Board, "deaths");
```

### Scoreboard::show

`Scoreboard::show(%board)`

Show the panel.

```
Scoreboard::show($Board);
```

### Scoreboard::hide

`Scoreboard::hide(%board)`

Hide the panel.

```
Scoreboard::hide($Board);
```

### Scoreboard::redraw

`Scoreboard::redraw(%board)`

Draw it right now. You rarely need this, because it redraws itself when a number changes.

```
Scoreboard::redraw($Board);
```

To try it with made-up players: `exec("demos\\scoreboard_demo.cs"); ScoreboardDemo::run();`, then `ScoreboardDemo::more();` and `ScoreboardDemo::stop();`.

---

## std.scripts: switch your scripts on or off

A window that lists every script in your `Modules` folder (the `*.acs.cs` files), sorted A to Z in two columns. Click a script to turn it on or off. A script you turn off stays off after a restart. It needs your HUD manager script, like `std.hud`.

```
import("std.scripts");
Scripts::openKey("f10");
```

**Put the import in `autoexec.cs`, above the line that loads your modules** (`Autoload("Modules/*.acs.cs");`). The game's autoload runs each file once and skips files it has already run. Importing `std.scripts` first marks every script you turned off as already run, so autoload skips it.

### The window

Each line is `[x] Name` for on or `[ ] Name` for off. Turning a script **on** that was skipped at startup loads it right away. Turning a script **off** cannot unload it (the game cannot forget functions), so the line says `(restart)` until the next start. A script that is off and was never loaded says `(off)`. A script that is on but was not loaded yet also says `(restart)`. If you have more scripts than fit, use the arrows at the bottom. The `-` box minimizes and the `x` box in the top right corner closes, like any framed panel. The mouse is turned on while the window is open.

### Scripts::openKey, open, close and flip

`Scripts::openKey("f10")`

`Scripts::openKey("f10")` makes a key that opens and closes the window. `Scripts::open()`, `Scripts::close()` and `Scripts::flip()` do the same from your own code.

### Scripts::isOff and setOff

`Scripts::isOff("Name.acs.cs")`

`Scripts::isOff("ZoomReset.acs.cs")` is 1 if the script is saved as off. `Scripts::setOff("ZoomReset.acs.cs", 1)` saves it as off (0 to turn it back on). The list is saved in `scripts_off.cs` in your config folder.

### Scripts::count and name

`Scripts::count()`

`Scripts::count()` and `Scripts::name(i)` give the sorted list of file names, after the window has been opened once. If your folder or pattern differ, set `$Scripts::Folder` and `$Scripts::Pattern` before the import.

To try it: `exec("demos\\scripts_demo.cs"); ScriptsDemo::run();`.


---

## std.session: totals across matches

`std.stats` starts again every match. This keeps running totals, so you can ask about everything since the game was opened. Each total includes the match in progress.

```
import("std.session");
```

Just before `std.stats` clears itself it announces `onStatsResetting`, and the session adds those numbers to its totals first. So a `PlayerStats::reset()` that you call by hand counts too. A finished match is one where something was counted (players who only sat there, with every number at 0, do not make a match), and it is filed under the last map the server reported (or `unknown`). Totals last until the game closes.

### Session::get

`Session::get("name", "stat")`

The total for a player and a stat over every match so far.

```
echo(Session::get("Ana", "kills"));    // 41
```

### Session::getOn

`Session::getOn("map", "name", "stat")`

The same, but only on one map.

```
echo(Session::getOn("Raindance", "Ana", "kills"));
```

### Session::matches

`Session::matches()`

How many finished matches are counted.

```
echo(Session::matches());
```

### Session::players

`Session::players()`

How many players have been seen.

```
echo(Session::players());
```

### Session::sort

`Session::sort("stat")`

Put the players in order of one stat, highest first. Then read them by position.

```
Session::sort("kills");
```

### Session::nameAt

`Session::nameAt(position)`

The player at a position in the sorted order.

```
echo(Session::nameAt(0));
```

### Session::valueAt

`Session::valueAt("stat", position)`

The total for the player at that position.

```
echo(Session::valueAt("kills", 0));
```

### Session::reset

`Session::reset()`

Forget every total and start the session again.

```
Session::reset();
```

### Session::dump

`Session::dump()`

Print the totals to the console.

```
Session::dump();
```

To try it without a server: `exec("demos\\session_demo.cs"); SessionDemo::run();`.

---

## std.set: things with no duplicates

A set is a bag of values where each value is in there once, for example the names of everyone you have seen. Values can be any text, ignore upper and lower case, and keep the order they were added in.

```
import("std.set");
```

### Set::create

`Set::create()`

Make an empty set. Returns its number.

```
%seen = Set::create();
```

### Set::add

`Set::add(%set, value)`

Add a value. Gives 1 if it was new and 0 if it was already there, which makes it easy to spot first times.

```
if (Set::add(%seen, "Ana")) {
    echo("first time seeing Ana");
}
```

### Set::has

`Set::has(%set, value)`

1 if the value is in the set.

```
if (Set::has(%seen, "ana")) { echo("yes"); }
```

### Set::remove

`Set::remove(%set, value)`

Take a value out. Gives 1, or 0 if it was not there.

```
Set::remove(%seen, "Ana");
```

### Set::size

`Set::size(%set)`

How many values.

```
echo(Set::size(%seen));
```

### Set::nameAt

`Set::nameAt(%set, position)`

The value at a position, counted from 0, in the order added.

```
echo(Set::nameAt(%seen, 0));
```

### Set::each

`Set::each(%set, "Function", extra)`

Call `Function(value, position, extra)` for every value. Do not add or remove values inside it.

```
Set::each(%seen, "Demo::show");
```

### Set::union

`Set::union(%a, %b)`

A new set of everything in either one.

```
%all = Set::union(%a, %b);
```

### Set::intersect

`Set::intersect(%a, %b)`

A new set of what is in both.

```
%both = Set::intersect(%a, %b);
```

### Set::minus

`Set::minus(%a, %b)`

A new set of what is in the first but not the second.

```
%only = Set::minus(%a, %b);
```

### Set::copy

`Set::copy(%set)`

A new set with the same values.

```
%c = Set::copy(%a);
```

### Set::clear

`Set::clear(%set)`

Remove every value.

```
Set::clear(%seen);
```

### Set::destroy

`Set::destroy(%set)`

Throw the set away completely.

```
Set::destroy(%seen);
```

To try it: `exec("demos\\set_demo.cs"); SetDemo::run();`.

---

## std.settings: a panel of checkboxes and sliders

A settings panel of the game's own checkboxes and `std.hud` sliders. The values are `$pref::` variables, which the game saves to `ClientPrefs.cs` when you exit, so they are remembered with no extra code. It needs your HUD manager script, like `std.hud`.

```
import("std.settings");
```

### Settings::toggle

`Settings::toggle("Auto kit", "$pref::MyMod::AutoKit", 1)`

Add a checkbox. The arguments are the label, the variable name and the default (1 or 0). The default is only used the first time: a variable that is already set keeps its value.

### Settings::slider

`Settings::slider("Kit below", "$pref::MyMod::Below", 20, 90, 65)`

Add a slider: label, variable, minimum, maximum and default. If both ends are whole numbers, the slider gives whole numbers. Drag it, click along it, or pick it with up and down and move it with left and right.

### Settings::on

`Settings::on("$pref::MyMod::AutoKit")`

1 if a toggle is on. A checkbox stores the text `True` or `False`, so read toggles with this and not a plain `if`. Read a slider as the plain variable: `if ($Health < $pref::MyMod::Below) { ... }`.

### Settings::openKey, open, close and flip

`Settings::openKey("f9")`

Makes a key that opens and closes the panel. Or call `Settings::open()`, `Settings::close()` or `Settings::flip()` yourself. Adding the same variable again only changes its label, so reloading your script is safe. To move or size the panel set `$Settings::X`, `$Settings::Y` and `$Settings::Width` before the first call; `$Settings::Rows` is how many rows it has (default 8). Open turns the mouse on and close turns it off again.

To try it: `exec("demos\\settings_demo.cs"); SettingsDemo::run();`.


---

## std.signal: your own events

Announce something from your mod, and let other mods listen for it with the same `Obj::Event` they use for game events. Neither side needs to know about the other.

```
import("std.signal");
```

### Signal::define

`Signal::define("onScoreChanged")`

Say that a signal exists. Do this once, in the mod that owns it, before anything listens. Safe to call again.

```
Signal::define("onScoreChanged");
```

### Signal::emit

`Signal::emit("onScoreChanged", arg1, arg2, ...)`

Tell everyone who is listening, in the order they signed up. Up to five arguments. Nothing happens if nobody listens.

```
Signal::emit("onScoreChanged", "Ana", 7);
```

Listen with `Obj::Event`, exactly as for a game event:

```
function Board::init(%this)
{
    Obj::Event(%this, "onScoreChanged");
}

function Board::onScoreChanged(%this, %name, %score)
{
    echo(%name @ " now has " @ %score);
}
```

`std.stats` uses it: it emits `onStatChanged` (with the player and the stat) and `onStatsReset`. As with game events, do not add or remove handlers, or destroy objects, from inside a handler. To try it: `exec("demos\\signal_demo.cs"); SignalDemo::run();`.

---

## std.stats: kills, deaths and flag counts

Keeps a tally for every player, with nothing to set up. As soon as you import it, it listens to the game's events and counts for you.

```
import("std.stats");
```

The stats it keeps are `kills`, `deaths`, `teamkills`, `suicides`, `grabs`, `caps`, `returns`, `assists`, `pickups`, `carrierkills` (flag carriers you killed) and `score` (the game's own score points, added up). `deaths` counts every death, including suicides and team kills. Numbers start again on a new connection, match or mission. If you join a match that is already running, they start from when you joined.

### PlayerStats::get

`PlayerStats::get("name", "stat")`

The number for a player and a stat, or 0 if there is none yet. Names ignore upper and lower case.

```
echo(PlayerStats::get("Ana", "kills"));    // 7
```

### PlayerStats::players

`PlayerStats::players()`

How many players have been seen.

```
echo(PlayerStats::players());
```

### PlayerStats::sort

`PlayerStats::sort("stat")`

Put the players in order of one stat, highest first. Then read them by position with `nameAt` and `valueAt`.

```
PlayerStats::sort("kills");
```

### PlayerStats::nameAt

`PlayerStats::nameAt(position)`

The name at a position in the sorted order, counted from 0.

```
echo(PlayerStats::nameAt(0));    // the top player
```

### PlayerStats::valueAt

`PlayerStats::valueAt("stat", position)`

The value of a stat for the player at that position.

```
PlayerStats::sort("kills");
for (%i = 0; %i < PlayerStats::players(); %i++) {
    echo(PlayerStats::nameAt(%i) @ ": " @ PlayerStats::valueAt("kills", %i));
}
```

### PlayerStats::add

`PlayerStats::add("name", "stat", by)`

Count something yourself. `by` is optional and defaults to 1. A new stat name is created on the fly (one word, letters, digits and underscores).

```
PlayerStats::add("Zed", "headshots");
PlayerStats::add("Zed", "headshots", 4);    // 5 in total
```

### PlayerStats::reset

`PlayerStats::reset()`

Forget every number and every player.

```
PlayerStats::reset();
```

### PlayerStats::seed

`PlayerStats::seed()`

Add everyone on the server right now, with zeros, using `Client::getFirst` and `Client::getNext`. It runs for you when a match, mission or connection starts and when the library loads, so a player who has not done anything yet, or who was there before you joined, still shows up. Nothing happens if those functions are missing.

```
PlayerStats::seed();
```

### PlayerStats::stats

`PlayerStats::stats()`

The names of all the stats, as one text with spaces.

```
echo(PlayerStats::stats());    // kills deaths teamkills ...
```

### PlayerStats::dump

`PlayerStats::dump()`

Print the whole table to the console.

```
PlayerStats::dump();
```

Flag events credit the player who did it. An automatic flag return has no player and is skipped. It announces changes with the signals `onStatChanged` (player and stat), `onStatsResetting` (just before everything is cleared, with the numbers still there) and `onStatsReset`, which you can listen for with `Obj::Event` (see `std.signal`). To try it without a game, run `exec("demos\\stats_demo.cs"); StatsDemo::run();`.

---

## std.test: checks and tests for your scripts

Write down what your code should do, and the library tells you when it stops doing it. A **check** compares a result with what you expected. A **test** is a function full of checks, with a name. Checks print a line only when they fail, so a good run is quiet apart from one summary line.

```
import("std.test");
```

Equality ignores upper and lower case, because `==` does on this build. Use `Assert::exact` when case matters. A failing check does not stop the test; T1 cannot catch a script error, so a test that causes one stops the run where it happened.

### Assert::equal

`Assert::equal(actual, expected, "label")`

Pass when the two values are equal (case ignored). A failure prints what was expected and what you got.

```
Assert::equal(Maths::add(2, 3), 5, "2 + 3");
```

### Assert::exact

`Assert::exact(actual, expected, "label")`

Pass when the two texts are the same, letter case included.

```
Assert::exact(List::join(%l, ", "), "Apple, banana", "sorted");
```

### Assert::notEqual

`Assert::notEqual(actual, other, "label")`

Pass when the values differ.

```
Assert::notEqual(%a, %b, "different");
```

### Assert::true

`Assert::true(value, "label")`

Pass for anything except empty and 0.

```
Assert::true(Set::has(%s, "Ana"), "Ana is in");
```

### Assert::false

`Assert::false(value, "label")`

Pass for empty or 0.

```
Assert::false(Set::has(%s, "Bob"), "Bob is not in");
```

### Assert::greater

`Assert::greater(a, b, "label")`

Pass when a is bigger than b. `Assert::less` is the other way round.

```
Assert::greater(Text::width("abcdef"), Text::width("abc"), "wider");
```

### Assert::near

`Assert::near(a, b, tolerance, "label")`

Pass when two numbers are within a tolerance of each other.

```
Assert::near(%seconds, 10, 0.5, "about ten seconds");
```

### Assert::contains

`Assert::contains(text, part, "label")`

Pass when the text includes the part.

```
Assert::contains(%msg, "flag", "mentions the flag");
```

### Assert::fail

`Assert::fail("label")`

A check that always fails, for a spot that should never be reached.

```
Assert::fail("should not get here");
```

### Assert::report

`Assert::report()`

Print the totals so far. `Assert::reset()` starts the count again. Use these for checks typed at the console.

```
Assert::report();    // Checks: 5, passed 5, failed 0
```

### Test::add

`Test::add("Suite", "name", "Function")`

Register a test. The function takes no arguments and makes checks. Registering the same suite and name again replaces it, so running your script again is safe.

```
function Maths::testAdd()
{
    Assert::equal(Maths::add(2, 3), 5, "2 + 3");
}

Test::add("Maths", "adding", "Maths::testAdd");
```

### Test::run

`Test::run("Suite")`

Run every test, or just one suite, and print a summary. Gives back how many tests failed, so `if (Test::run() == 0) { ... }` works.

```
Test::run();
// FAIL  [Maths/adding] 2 + 3: expected [5] got [6]
// Tests: 1 run, 0 passed, 1 failed  (1 checks, 1 failed)
```

### Test::setup

`Test::setup("Suite", "Function")`

Run a function before each test in the suite. `Test::teardown` runs one after each.

```
Test::setup("Maths", "Maths::reset");
```

### Test::verbose

`Test::verbose(1)`

Also print every check that passes. Use 0 to go quiet again.

```
Test::verbose(1);
```

### Test::list

`Test::list()`

Print every registered test. `Test::count()` gives how many, and `Test::clear()` forgets them all.

```
Test::list();
```

To see it work, including a failure on purpose: `exec("demos\\test_demo.cs"); TestDemo::run();`. To check the libraries themselves without a server: `exec("tests\\selftest.cs"); SelfTest::run();`. It ends with `Tests: 14 run, 14 passed, 0 failed`. It leaves stats, session, goals, phase and the HUD libraries alone, because they would reset or draw on the live game.

---

## std.hudlayout: place controls without counting pixels

Place HUD controls in a column, a row, or rows that wrap, without counting pixels. A `HudStack` only works out positions: it makes nothing and draws nothing, so it works with every control from std.hud (sliders, toggles, buttons, grids, labels) and inside panels, tabs and splits.

```
import("std.hudlayout");
```

Make one with where it starts and which way it goes, ask it for the room each control needs, in the order you want them, and put each control at the position it gives you:

```
%col = Obj::named("MyColumn", "HudStack", 16, 34, "down");
HudStack::reset(%col);
%pos = HudStack::next(%col, 150, 18);
Obj::named("MyVolume", "HudSlider", %panel, getWord(%pos, 0), getWord(%pos, 1), 150, "0 100");
%pos = HudStack::next(%col, 120, 18);
Obj::named("MySound", "HudToggle", %panel, getWord(%pos, 0), getWord(%pos, 1), "Sound");
```

To try it: `exec("demos\hudlayout_demo.cs"); HudLayoutDemo::run();`.

### Obj::named HudStack

`Obj::named("MyStack", "HudStack", x, y, "down")`

Where the first control goes, and the way it goes: `"down"` (one under the other, the default), `"across"` (side by side) or `"flow"` (side by side, and on to the next row when the width runs out; give the width as a fifth number: `Obj::named("MyFlow", "HudStack", 10, 30, "flow", 300)`).

```
%row = Obj::named("MyRow", "HudStack", 10, 30, "flow", 300);
```

### HudStack::next

`HudStack::next(%stack, width, height)`

Gives the `"x y"` for the next control, which needs that much room, and moves on past it. In a flow, a control that does not fit in what is left of the row goes at the start of the next row.

```
%pos = HudStack::next(%row, 70, 20);
Obj::named("MyKit1", "HudBoxButton", %panel, getWord(%pos, 0), getWord(%pos, 1), 70, "Kit 1");
```

### HudStack::x and y

`HudStack::x(%stack)` and `HudStack::y(%stack)`

The x or the y that `next` gave last, so you do not need `getWord`.

```
HudStack::next(%col, 150, 18);
Obj::named("MyVolume", "HudSlider", %panel, HudStack::x(%col), HudStack::y(%col), 150, "0 100");
```

### HudStack::setGap

`HudStack::setGap(%stack, pixels)`

The space between controls. It is 6 to begin with.

```
HudStack::setGap(%col, 10);
```

### HudStack::skip

`HudStack::skip(%stack, pixels)`

Extra space before the next control, in the way the stack goes: down for a column, across for a row.

```
HudStack::skip(%col, 8);
```

### HudStack::wrap

`HudStack::wrap(%stack)`

Start the next row (across and flow) or the next column (down) now.

```
HudStack::wrap(%col);
```

### HudStack::size

`HudStack::size(%stack)`

The `"width height"` of everything placed so far, to size a panel around its controls.

```
%size = HudStack::size(%col);
echo(getWord(%size, 0) @ " by " @ getWord(%size, 1));
```

### HudStack::reset

`HudStack::reset(%stack)`

Go back to the start. A script that runs again gets the same stack back from `Obj::named`, still where it stopped, so call this first and the controls come out in the same places.

```
HudStack::reset(%col);
```

---

## std.hudmove: move the HUDs and save layouts

A layout editor for the game's own HUDs. Drag any HUD where you want it, with a snap grid and guide lines, then save the layout under a name and bring it back later. It works like `std.hudsize`, which resizes the HUDs, and the two can be used together.

```
import("std.hudmove");
```

### HudMove::add and addAll

`HudMove::add("name")` and `HudMove::addAll()`

Make a HUD movable by its control name (`chatDisplayHud`, `compassHud`, or the name of one of your own HUDs). `addAll` adds every HUD there is, except the grips of this library and of `std.hudsize` and the fixed 1 pixel ones; `HudMove::skip("name")` leaves one out. A HUD the game makes later (the flag HUD, the item HUD) is added when a match starts.

```
HudMove::add("chatDisplayHud");
HudMove::skip("clockHud");
HudMove::addAll();
```

### HudMove::edit, flip and openKey

`HudMove::edit(1)`, `HudMove::flip()` and `HudMove::openKey("f6")`

Edit mode shows a small orange square on the top left corner of every added HUD, with its name beside it. Drag the square to move the HUD. It snaps to the grid, and to the edges of the screen and of the other HUDs when it comes within 6 pixels (a thin orange line shows the edge it caught). `edit(0)` hides the squares again. Edit mode turns the mouse on and turning it off turns it off again. `openKey` binds a key to `flip`.

```
HudMove::openKey("f6");
```

### HudMove::toolbar

`HudMove::toolbar()`

Opens the small Layout window: a switch for edit mode, the grid size (0, 8, 16 or 32), the list of saved layouts (click one to choose it), a box for a name and the buttons Save, Load, Delete and Reset every HUD.

```
HudMove::toolbar();
```

### HudMove::set, get, reset and resetAll

`HudMove::set("name", x, y)`, `HudMove::get("name")`, `HudMove::reset("name")` `HudMove::resetAll()` and `HudMove::forget("name")`

Move a HUD from a script (it is kept on the screen and remembered), read its place as `"x y"`, and put one or all back where they were when added. `forget` stops moving a HUD and deletes its square. Places are saved in `hudmove_saved.cs` in your config folder and put back the next time the HUD is added.

```
HudMove::set("chatDisplayHud", 40, 300);
```

### HudMove::setGrid

`HudMove::setGrid(pixels)`

The size of the snap grid. 0 turns the grid off; the default is 8.

```
HudMove::setGrid(16);
```

### HudMove::saveLayout, useLayout, layouts and deleteLayout

`HudMove::saveLayout("name")`, `HudMove::useLayout("name")`, `HudMove::layouts()` and `HudMove::deleteLayout("name")`

A layout is the place of every added HUD under a name, for example one for fighting and one for flag running. `useLayout` puts them all back and gives 1 (0 if there is no such layout); `layouts` gives the names as one string. They are saved in `hudmove_layouts.cs`.

```
HudMove::saveLayout("Fight");
HudMove::useLayout("Fight");
```

---

## std.hudtheme: change the colors of every HUD

A theme for every std.hud control: four colors, changed live, with presets and an editor window. Change one color and every panel, button, slider and list on the screen follows at once, including the ones from other scripts that use std.hud. The colors are saved in `hudtheme_saved.cs` in your config folder and come back next time you start.

```
import("std.hudtheme");
```

The four places are `frame` (outlines), `on` (a chosen tab, box button or switch), `field` (the dark fill of tracks, input boxes and lists) and `knob` (the light knobs and handles). The text keeps its own colors, because the game only has a few fonts.

### HudTheme::set and get

`HudTheme::set("frame", "#f08020")` and `HudTheme::get("frame")`

Change one place to a hex color and read it back (without the #). New controls made afterward use the new color too.

```
HudTheme::set("on", "#4992db");
```

### HudTheme::use and presets

`HudTheme::use("name")` and `HudTheme::presets()`

Put a whole set of four colors on at once. `tangerine`, `green` and `slate` are built in. `presets` gives the names as one string.

```
HudTheme::use("slate");
```

### HudTheme::save and delete

`HudTheme::save("name")` and `HudTheme::delete("name")`

Keep the four colors you have now under a name, or forget one you saved. The three built in names cannot be saved over or deleted.

```
HudTheme::save("Mine");
```

### HudTheme::editor

`HudTheme::editor()`

Opens the Theme window: pick a place (frame, on, field, knob), drag in the color picker, and the whole screen changes as you go. Under it is the list of presets (click one to use it), a box for a name, and the buttons Save and Delete.

```
HudTheme::editor();
```

---

## std.hudstudio: design the colors of every HUD

A theme designer in one window: a workspace of mock game screens made of real std.hud controls, an inspector for the colors, and undo and redo. It opens in the middle of the screen, sized to fit it (four fifths of the screen, at most 960 by 680), the first time you open it. It builds on `std.hudtheme`, which does the recoloring.

```
import("std.hudstudio");
HudStudio::open();
```

The window has a menu bar (File, Edit, View), Undo, Redo and Original buttons at the right end of the menu row, the list of themes on the left, a row of screen tabs above the workspace in the middle, and the inspector on the right. The status line at the bottom says which color place you are editing and how many undo and redo steps there are.

### HudStudio::open, close, flip and openKey

`HudStudio::open()`, `HudStudio::close()`, `HudStudio::flip()` and `HudStudio::openKey("f8")`

Open the Studio in the middle of the screen, close it, open it if it is shut and shut it if it is open, or bind a key to `flip`. Each time it opens, the colors on the screen at that moment become the start colors that Original and Revert go back to. The window is made at the screen size of the first open; start the game at the size you play at.

```
HudStudio::openKey("f8");
```

### The workspace

Click a tab above the workspace, or use View: Match (chat, compass, score, flag, bars and items), Scoreboard, Menu and Controls. They are copies built from real controls, so they recolor as you edit. Use a part (click a tab, a button or an item, drag a slider, switch a toggle, type in a box, pick a row) and the inspector jumps to the color place that part is made of.

### The inspector

The four color places are `frame` (outlines), `on` (a chosen tab, row or switch), `field` (the dark fill of boxes) and `knob` (switch knobs and the edge of slider knobs). Choose one at the top, then click or drag in the color picker. Under it are a name box with Save and Delete for themes of your own, and a legend whose swatches show the colors now. Click a theme in the list on the left to put all four colors on at once.

### Undo, redo and Original

`HudStudio::undo()`, `HudStudio::redo()`, `HudStudio::revert()` and `HudStudio::compare()`

Every change is a step, and the steps of one drag in the picker count as one. Undo and Redo are buttons at the right end of the menu row (a click lights the button for half a second) and are also in the Edit menu. Original shows the colors the Studio was opened with; press it again (it lights up and now says Mine) to come back to yours. Revert to start in the Edit menu puts the start colors back as a step you can undo.

### Export and import

`HudStudio::export()` and `HudStudio::import()`

File: Export theme opens a small dialog where you type a name and press OK or Cancel. OK writes the colors now to `hudtheme_NAME.cs` in the config folder. A name may use letters, digits, `_` and `-`. File: Import themes adds every `hudtheme_*.cs` file in the config folder to the theme list. A theme file is one line, so you can give it to a friend. Import skips names that are built in (green, tangerine, slate), and a file made after the game started is found at the next start.

```
HudStudio::export();
HudStudio::import();
```

---

## std.hudsize: resize the default HUDs

Resize the game's own HUDs with a grip: the chat box, and the box you get when you press Tab (the score screen). In edit mode each HUD you added gets a small grip on its bottom right corner; drag it and the HUD follows. The sizes are remembered (in `hudsize_saved.cs` in your config folder), so they are back next time you start.

```
import("std.hudsize");
HudSize::add("chatDisplayHud", 150, 40);     // the HUD's control name, then its smallest width and height
HudSize::add("ScoreGui", 400, 250);          // the Tab score screen
HudSize::openKey("f7");                      // F7 shows and hides the grips
```

A bigger HUD means more room, not bigger letters: the chat box shows more lines and the score screen shows more players. A HUD that is only a fixed picture (the health bar, the clock) does not stretch. The grips are hidden outside edit mode, so they never get in the way of play. The game only makes the score screen the first time you press Tab; `HudSize` watches for it and puts its grip on the menu's corner.

To try it: `exec("demos\hudsize_demo.cs"); HudSizeDemo::run();`.

### HudSize::add

`HudSize::add(name, minW, minH)`

Add a HUD by its control name. The smallest width and height keep it from being dragged away to nothing. If the HUD has a saved size, it gets that size at once. Safe to call again.

```
HudSize::add("chatDisplayHud", 150, 40);
```

### HudSize::addAll

`HudSize::addAll(minW, minH)`

Add every HUD there is: each control in `playGui` that has a name and a real size, the game's own ones and HUDs made with `Hud::New` (like `CtfHUD::Container`). Grips, unnamed controls, the 1 pixel ones the game uses for hooks, and the HUDs that are one fixed picture (`healthHud`, `jetPackHud`, `clockHud`, `compassHud`, `sensorHUD`, `reticleCompass`, `weaponHud`, `crosshairHud`) are left out. Leave out more with `HudSize::skip("name")` before `addAll`; `HudSize::add` still works on any of them. HUDs the game makes later are added when a match starts. A HUD with controls inside it has them moved and sized along with it; their text keeps its size.

```
HudSize::addAll(30, 16);
```

### HudSize::edit and flip

`HudSize::edit(1)`, `HudSize::edit(0)`, `HudSize::flip()`

Show the grips, or hide them. Edit mode turns the mouse on, and turning it off turns the mouse off again.

```
HudSize::edit(1);
```

### HudSize::openKey

`HudSize::openKey(key)`

A key that switches edit mode on and off. Needs `std.menu`.

```
HudSize::openKey("f7");
```

### HudSize::set

`HudSize::set(name, width, height)`

Make a HUD this size from a script. It is kept between its smallest size and the screen, and remembered.

```
HudSize::set("chatDisplayHud", 400, 90);
```

### HudSize::reset

`HudSize::reset(name)`

Back to the size the HUD had when it was added, and forget the saved size.

```
HudSize::reset("chatDisplayHud");
```

### HudSize::get

`HudSize::get(name)`

The HUD's size as `"width height"`.

```
%size = HudSize::get("chatDisplayHud");
```

## std.textfit: make text fit

Measure text in pixels and make it fit a width. It uses the same font call as StatHUD (`sf_orange214_10.pft`) unless you change it.

```
import("std.textfit");
```

Fit or wrap the plain text **before** you add color tags or `HudText::escape`, because tags have no width of their own and would be counted.

### Text::width

`Text::width("text")`

How wide the text is in pixels.

```
echo(Text::width("Ana"));
```

### Text::fit

`Text::fit("text", pixels, "ending")`

Cut the text so it, plus the ending, is no wider than that. Text that already fits comes back unchanged. The ending is optional and defaults to `...`.

```
echo(Text::fit("[TR] A very long player name", 90));    // [TR] A very lo...
```

### Text::wrap

`Text::wrap("text", pixels)`

Add line breaks (`\n`) between words so no line is wider than that. A word is never split, so a single long word gets a line to itself.

```
$HudText = Text::wrap(%message, 140);
```

### Text::setFont

`Text::setFont("font.pft")`

Choose which font to measure with. The measurement must match the font your HUD really uses.

```
Text::setFont("sf_orange214_10.pft");
```

To try it: `exec("demos\\textfit_demo.cs"); TextFitDemo::run();`.

### Text::font

`Text::font()`

The font the measuring uses: the one you set with `Text::setFont`, or the one StatHUD uses.

```
echo(Text::font());
```

---

## std.timer: delays and cooldowns

Call a method later, repeatedly, or at most once every so often. Timers call a **method on an object**, so you give an object and a method name.

```
import("std.timer");
```

### Timer::after

`Timer::after(%obj, "method", seconds, arg)`

Call the method once after a delay. `arg` is optional and is passed to the method. Returns a timer number. The shortest delay is 0.1 seconds.

```
function Warner::onWarn(%this, %msg)
{
    echo("Warning: " @ %msg);
}

Timer::after(%w, "onWarn", 5, "five seconds passed");
```

### Timer::every

`Timer::every(%obj, "method", seconds, arg)`

Call the method again and again. Returns a timer number. The method may cancel its own timer.

```
%t = Timer::every(%w, "onWarn", 10, "still here");
```

### Timer::cancel

`Timer::cancel(%timer)`

Stop one timer.

```
Timer::cancel(%t);
```

### Timer::cancelAll

`Timer::cancelAll(%obj)`

Stop every timer belonging to an object.

```
Timer::cancelAll(%w);
```

### Timer::isActive

`Timer::isActive(%timer)`

1 if the timer will still fire.

```
if (Timer::isActive(%t)) { echo("running"); }
```

### Cooldown::try

`Cooldown::try(%obj, "name", seconds)`

The easy one. If the cooldown is over, it starts it and gives 1. Otherwise it gives 0.

```
if (Cooldown::try(%w, "greet", 30)) {
    echo("hello");        // at most once every 30 seconds
}
```

### Cooldown::start

`Cooldown::start(%obj, "name", seconds)`

Begin a cooldown. Starting again restarts it.

```
Cooldown::start(%w, "greet", 30);
```

### Cooldown::ready

`Cooldown::ready(%obj, "name")`

1 when the cooldown is over.

```
if (Cooldown::ready(%w, "greet")) { echo("ready"); }
```

A timer stops by itself when its object is destroyed. T1 cannot take back a scheduled call, so a cancelled timer simply does nothing when its time comes.

---

## std.timer: running a plain function on a timer

The timers above call a method on an object. For a plain function there is a shorter way.

### Timer::run

`Timer::run("MyMod::tick", 0.1)`

Call `MyMod::tick()` every 0.1 seconds, starting at load time, and keep going across map changes. A timer set before you first join a server is started again when you connect. An optional third argument is passed to the function.

```
Timer::run("MyMod::tick", 0.1);
```

### Timer::stop

`Timer::stop("MyMod::tick")`

End a timer started with `Timer::run`.

```
Timer::stop("MyMod::tick");
```

---

## std.palette: a command palette

Press a key, type a few letters, press Enter. It lists the commands you add, narrows the list as you type, and runs the one picked. It is built from the `std.hud` list and text box and needs `std.menu` for the key.

```
import("std.palette");
Palette::add("Reload HUD", "MyMod::reload");
Palette::add("Night mode", "MyMod::mode", "night", "Mode");
Palette::bind("p");
```

Click the text box and type: only the commands with those letters in their name or group show (capitals do not matter) and the first one is picked. Enter runs the picked command and closes the palette; a click on a line runs that line. Esc gives the keys back to the game and leaves the palette open.

### Palette::add

`Palette::add("text", "Function", arg, "group")`

Add a command. `Function(arg)` runs when it is chosen. The group is optional and shows at the right.

```
Palette::add("Say good game", "MyMod::say", "gg", "Chat");
```

### Palette::bind

`Palette::bind("key")`

The key that opens and closes the palette.

```
Palette::bind("p");
```

### Palette::open, close and toggle

`Palette::open()`, `Palette::close()` and `Palette::toggle()`

Open it from your own code. Opening clears the text box and picks the first command.

```
Palette::open();
```

### Palette::clear

`Palette::clear()`

Forget every command.

```
Palette::clear();
```

---

## std.hudaccordion: sections you open and close

Stacked sections, each with a header you click to open or close it. It is built from `std.hud` boxes and labels, in the theme's colors.

```
import("std.hudaccordion");
```

Each section's content is its own area, used like a tab: pass it where a control asks for its panel, and its x and y count from the top left corner of the area under the header. When a section closes the ones below it move up; when one opens they move down. All sections start closed, and the panel's minimize button and tabs leave a closed section closed. Sections are cut at the bottom of the panel, so leave room for the open ones.

### Obj::named HudAccordion

`Obj::named("Opts", "HudAccordion", %panel, x, y, width)`

Make the accordion. Headers are 20 pixels high, 2 apart, and the width is the same for every section.

```
%a = Obj::named("Opts", "HudAccordion", %panel, 14, 34, 250);
```

### HudAccordion::add

`HudAccordion::add(%accordion, "title", height)`

Add a section; `height` is the height of its content area. Returns the area, to use as the panel of the controls inside it.

```
%video = HudAccordion::add(%a, "Video", 60);
Obj::named("Fov", "HudSlider", %video, 4, 4, 200, "60 120");
```

### HudAccordion::open, close and toggle

`HudAccordion::open(%accordion, "title")`, `HudAccordion::close(%accordion, "title")`, `HudAccordion::toggle(%accordion, "title")` and `HudAccordion::isOpen(%accordion, "title")`

A section by its title or its number (from 0). A click on a header does `toggle`.

```
HudAccordion::open(%a, "Video");
```

### HudAccordion::setSingle

`HudAccordion::setSingle(%accordion, 1)`

With 1, opening a section closes the others, so only one shows at a time.

```
HudAccordion::setSingle(%a, 1);
```

### HudAccordion::onToggle

`HudAccordion::onToggle(%accordion, "Function", arg)`

`Function(arg, title, open)` runs when a section opens or closes, with `open` 1 or 0. With `setSingle` it runs for the one that closed too.

```
HudAccordion::onToggle(%a, "MyMod::folded", "");
```

---

## std.hudmenubar: a menu bar with drop-down menus

A row of menu names; click one and its items drop down, with submenus to the side. It is built from `std.hud` boxes and lists, in the theme's colors.

```
import("std.hudmenubar");
```

There is no hover: click a name to open its menu, and click it again to close it. A click anywhere else closes the menus too. Menus open over everything below them and are not cut off at the edge of the panel.

### Obj::named HudMenuBar

`Obj::named("Bar", "HudMenuBar", %panel, x, y)`

The bar's names go along from `x`, 20 pixels high. It starts empty; add items, then use it.

```
%m = Obj::named("Bar", "HudMenuBar", %panel, 14, 30);
```

### HudMenuBar::add

`HudMenuBar::add(%bar, "Menu/Item", "Function", arg)`

Add an item by its path: the menu's name, then the item, then (for a submenu) its item, up to three names separated by `/`. A name that is already there is reused, so adding `File/Open` and `File/Quit` makes one File menu. An item with items under it opens them to the side; any other item runs `Function(arg)` and closes the menus. Add every item before the first click.

```
HudMenuBar::add(%m, "File/Open", "MyMod::open");
HudMenuBar::add(%m, "File/Recent/Map one", "MyMod::recent", "one");
```

### HudMenuBar::close

`HudMenuBar::close(%bar)`

Close whatever is open.

```
HudMenuBar::close(%m);
```

---

## std.chattabs: tabs on the chat

Tabs on the game's own chat box, with unread counts. Every message the game gets is also kept by type, so each tab can show its own kind of line. The tabs and the list for the other tabs live in one panel that is sent behind the game's HUDs, so the game's chat box stays on top of it (and stays untouched on the All tab).

```
import("std.chattabs");
```

Needs your HUD manager script (the one with Hud::New), like `std.hud`.

### ChatTabs::show and hide

`ChatTabs::show()` and `ChatTabs::hide()`

Put tabs on top of the game's own chat box, or take them away and give the chat box back. The tabs start as All (the game's own chat box, untouched), Chat, Team and Server. The tab strip is as wide as the chat box: if the chat box is too narrow for the tabs it is made wider (and moved left if it would run off the screen). The tabs follow the chat box when it is moved or resized.

```
ChatTabs::show();
```

### ChatTabs::addTab

`ChatTabs::addTab("name", "types", "contains")`

Add a tab. The types are the game's message type numbers it takes, as words (`"2 3"`), or `""` for any: 0 system, 1 game, 2 chat, 3 team chat, 4 command. The text is something a line must contain (capitals do not matter), or `""` for none. Adding a name that exists changes nothing. Returns the tab's number.

```
ChatTabs::addTab("Mentions", "", "alex");
ChatTabs::addTab("Team talk", "3", "");
```

### ChatTabs::select

`ChatTabs::select("name")`

Show a tab by name or number. All shows the game's own chat box; any other tab hides it and draws the matching lines in the same place, wrapped to fit, newest at the bottom (it keeps following the bottom unless you scrolled up). A tab you are not looking at counts new lines in its name, like `Team (3)`; opening it clears the count.

```
ChatTabs::select("Team");
```

### ChatTabs::count, unread and clear

`ChatTabs::count("name")`, `ChatTabs::unread("name")` and `ChatTabs::clear()`

How many lines a tab holds and how many are new since you opened it (-1 for a tab that does not exist), and forget every line. It keeps the last 300 lines. `ChatTabs::feed(type, "text")` gives it a line by hand, for tests.

```
echo(ChatTabs::unread("Team"));
```

---

## std.huddock: panels that share the edges of the screen

Panels that sit against the edges of the screen (or of an area) and share it, with a center panel that takes what is left. A panel you drag far from its place leaves the dock, and one you leave near an edge docks there. It uses `HudPanel::setSize`, so give each panel a titled frame (shaded 2), and `HudPanel::onResize` if what is inside should follow.

```
import("std.huddock");
```

### Obj::named HudDock

`Obj::named("Main", "HudDock", x, y, width, height)`

The area the panels share. With `0, 0, 0, 0` it is the whole screen.

```
%d = Obj::named("Main", "HudDock", 0, 0, 0, 0);
```

### HudDock::add

`HudDock::add(%dock, %panel, "edge", size)`

Dock a panel. The edge is `"left"`, `"right"`, `"top"`, `"bottom"` or `"center"`. The size is the width for left and right and the height for top and bottom; the center ignores it. Top and bottom panels run the full width of the area; left and right panels fill what is between them; the center gets the rest. Several panels on one edge sit side by side in the order they were added. A panel cannot be smaller than 150 by 60.

```
HudDock::add(%d, %players, "left", 200);
HudDock::add(%d, %log, "bottom", 120);
HudDock::add(%d, %map, "center", 0);
```

### HudDock::allowSnap and setSnap

`HudDock::allowSnap(%dock, %panel)` and `HudDock::setSnap(%dock, pixels)`

A floating panel that docks itself to the nearest edge when you leave it within 20 pixels of one (change the distance with `setSnap`). It keeps its size: its width for left and right, its height for top and bottom. The check runs every quarter of a second while the mouse cursor is on.

```
HudDock::allowSnap(%d, %tools);
```

### HudDock::setSize, undock and isDocked

`HudDock::setSize(%dock, %panel, size)`, `HudDock::undock(%dock, %panel)` and `HudDock::isDocked(%dock, %panel)`

A new width or height for a docked panel, take a panel out of the dock where it stands, and ask whether it is docked.

```
HudDock::setSize(%d, %players, 240);
```

### HudDock::layout

`HudDock::layout(%dock)`

Place every docked panel again. The dock does this itself whenever something changes; call it after the screen size changes.

```
HudDock::layout(%d);
```

---

## std.hudchart: a line chart with axes and a legend

A line chart for numbers that change over time: a left axis with the bottom, middle and top of the range, grid lines, a caption at each end under the plot, and a legend that hides and shows lines when you click a name. It is built from `std.hud` boxes and labels, in the theme's colors.

```
import("std.hudchart");
```

Each number moves the lines one step left; the newest is at the right. The lines are drawn as steps: a flat piece for each number with a riser to the next, 4 pixels apart. Up to six lines. Without a range the bottom is 0 and the top is the biggest number showing, rounded up to 1, 2 or 5 times a power of ten.

### Obj::named HudChart

`Obj::named("Fps", "HudChart", %panel, x, y, width, height)`

Make the chart. The left axis takes 34 pixels, and under the plot there is a row for the captions and one for the legend, so the plot is 36 pixels shorter than the height.

```
%c = Obj::named("Fps", "HudChart", %panel, 20, 40, 260, 140);
```

### HudChart::addSeries

`HudChart::addSeries(%chart, "name", "color")`

Add a line. The color is hex like `#e08030` or `"r g b"`; leave it out to take the next one in the set (the theme's frame color first). Returns the line's number, from 0. Add every line before the first number.

```
HudChart::addSeries(%c, "Ping", "#e08030");
HudChart::addSeries(%c, "Fps");
```

### HudChart::add and push

`HudChart::add(%chart, "name" or number, value)` and `HudChart::push(%chart, "v0 v1 v2")`

`add` gives one number to one line. `push` gives one number to every line at once, in the order they were added; use it when the numbers come together.

```
HudChart::add(%c, "Ping", 42);
HudChart::push(%c, "42 61");
```

### HudChart::setRange

`HudChart::setRange(%chart, "min max")`

Fix the bottom and top. `""` goes back to fitting the data. A number outside the range is drawn at the edge.

```
HudChart::setRange(%c, "0 100");
```

### HudChart::setXAxis

`HudChart::setXAxis(%chart, "left", "right")`

The two captions under the plot.

```
HudChart::setXAxis(%c, "30 s ago", "now");
```

### HudChart::clear

`HudChart::clear(%chart)`

Forget every number. The lines and the legend stay.

```
HudChart::clear(%c);
```

### HudChart::setStep

`HudChart::setStep(%chart, pixels)`

The distance between numbers (4 by default; at least 2). Call it before the first line is added: it decides how many numbers fit.

```
HudChart::setStep(%c, 3);
```

---

## std.hudwindow: dialogs and drawers

A dialog over a dimmed screen (`HudModal`) and a panel that slides in from an edge (`HudDrawer`). Both are built from `std.hud` panels.

```
import("std.hudwindow");
```

A modal covers the whole screen with a dimmed panel that takes every click, so nothing under it can be clicked until it closes. A drawer slides in over the game from its edge and slides back out.

### Obj::named HudModal

`Obj::named("Sure", "HudModal", width, height, "title")`

Make a dialog. It starts hidden.

```
%m = Obj::named("Sure", "HudModal", 300, 140, "Delete this?");
HudModal::setText(%m, "This cannot be undone.");
HudModal::addButton(%m, "Delete", "MyMod::delete", 3);
HudModal::addButton(%m, "Cancel");
HudModal::show(%m);
```

### HudModal::show and hide

`HudModal::show(%modal)`, `HudModal::hide(%modal)` and `HudModal::isOpen(%modal)`

Open the dialog in the middle of the screen, or close it. Showing it turns the mouse cursor on.

```
HudModal::show(%m);
```

### HudModal::setText and setTitle

`HudModal::setText(%modal, "text")` and `HudModal::setTitle(%modal, "title")`

The message in the dialog (it wraps) and its title.

```
HudModal::setText(%m, "Really delete the thing?");
```

### HudModal::addButton

`HudModal::addButton(%modal, "label", "Function", arg)`

A button at the bottom right. The first one added is the right-most and is filled. `Function(arg)` runs after the dialog has closed, so it may open another one. With no function the button just closes the dialog.

```
HudModal::addButton(%m, "Cancel");
```

### HudModal::setDismiss and onClose

`HudModal::setDismiss(%modal, 1)` and `HudModal::onClose(%modal, "Function", arg)`

`setDismiss` makes a click on the dimmed screen close the dialog. `Function(arg)` runs when the dialog is closed with the x in its corner or by that click, but not when a button closes it.

```
HudModal::setDismiss(%m, 1);
```

### HudModal::panel

`HudModal::panel(%modal)`

The panel inside the dialog, so you can add your own controls to it (the content starts about 30 pixels down).

```
%p = HudModal::panel(%m);
```

### Obj::named HudDrawer

`Obj::named("Side", "HudDrawer", "edge", size)`

A panel on an edge of the screen: `"left"`, `"right"`, `"top"` or `"bottom"`. The size is its width for left and right, or its height for top and bottom; it fills the rest of that edge. It starts shut.

```
%d = Obj::named("Side", "HudDrawer", "right", 220);
HudPanel::setTitle(HudDrawer::panel(%d), "Players");
```

### HudDrawer::open, close and toggle

`HudDrawer::open(%drawer)`, `HudDrawer::close(%drawer)`, `HudDrawer::toggle(%drawer)` and `HudDrawer::isOpen(%drawer)`

Slide it in or out. The x in its corner slides it out too.

```
HudDrawer::toggle(%d);
```

### HudDrawer::panel

`HudDrawer::panel(%drawer)`

The panel to put your controls in.

```
%p = HudDrawer::panel(%d);
```

---

---

## std.toast: short messages on screen

Messages that show for a few seconds and go away. They stack from the top down in the order they arrived. When every line is in use, new messages wait in a queue and appear as lines free up, so nothing is lost and nothing overlaps. It needs your HUD manager script (the one with `Hud::New`), like `std.hud`.

```
import("std.toast");
```

The text is plain: it is cut to fit the width and made safe for the HUD, so player names and server text can go straight in.

To move it or change its size, set these **before** the first `Toast::show` (they are used once, and your HUD manager remembers where you drag the panel after that):

```
$Toast::X = 170;  $Toast::Y = 40;  $Toast::Width = 300;  $Toast::Lines = 4;
$Toast::Center = 1;     // 0 for left-aligned
```

### Toast::show

`Toast::show("text", seconds, color)`

Show a message. `seconds` is optional and defaults to 4. `color` is optional and is a number as used by `HudText::color`.

```
Toast::show("Ana captured the flag");
Toast::show("Warning!", 5, 3);
```

### Toast::clear

`Toast::clear()`

Remove every message, including the ones waiting.

```
Toast::clear();
```

### Toast::count

`Toast::count()`

How many are showing right now, not counting ones waiting.

```
echo(Toast::count());
```

To try it: `exec("demos\\toast_demo.cs"); ToastDemo::run();` (needs the HUD manager). Six messages go in and only four lines show; the other two appear as the first ones time out.

---

## std.trace: watch a function being called

Prints every call to a function with its arguments and its result, so you can see what your own scripts are doing. It is built on `std.hook`.

```
import("std.trace");
```

You give the names of the function's parameters (without the `%`), in order, because a hook must have the same parameters as the function it hooks. Trace builds its two hook functions from those names with `eval`, so the probe's section 12g checks that your game can define a function from text. If it cannot, Trace says so and does nothing. It works best on your own functions and on the libraries, because built-in engine functions have no parameter names.

### Trace::on

`Trace::on("Target::function", "name stat")`

Start tracing a function. The second part lists its parameter names and can be left out for a function with none. Every call prints `trace: -> PlayerStats::get(Zed, kills)` and then `trace: <- PlayerStats::get(Zed, kills) = 5`. Gives 1, or 0 if it could not be set up.

```
Trace::on("PlayerStats::get", "name stat");
```

### Trace::off

`Trace::off("Target::function")`

Stop tracing one function.

```
Trace::off("PlayerStats::get");
```

### Trace::offAll

`Trace::offAll()`

Stop tracing everything.

```
Trace::offAll();
```

### Trace::count

`Trace::count("Target::function")`

How many times the function has been called while it was traced.

```
echo(Trace::count("PlayerStats::get"));
```

### Trace::list

`Trace::list()`

Print what is being traced, with the call counts.

```
Trace::list();
```

To try it: `exec("demos\\trace_demo.cs"); TraceDemo::run();`.

---

## std.watch: react when a variable changes

Call a function when a global variable changes value. A timer reads the variable every so often and calls you only when it differs from last time.

```
import("std.watch");
```

A change that comes and goes between two checks is missed, and each watch costs a little time, so keep it to a handful of variables. The shortest time between checks is 0.1 seconds.

### Watch::var

`Watch::var("$variable", "Function", seconds)`

Start watching. Your function gets `(name, oldValue, newValue)`. `seconds` is optional and defaults to 1. The name must start with `$`. Watching the same variable with the same function twice does nothing, so it is safe to run your script again.

```
function MyMod::changed(%name, %old, %new)
{
    echo(%name @ " went from " @ %old @ " to " @ %new);
}

Watch::var("$MyMod::mode", "MyMod::changed");
```

### Watch::stop

`Watch::stop("$variable")`

Stop watching one variable.

```
Watch::stop("$MyMod::mode");
```

### Watch::stopAll

`Watch::stopAll()`

Stop every watch.

```
Watch::stopAll();
```

### Watch::count

`Watch::count()`

How many watches are running.

```
echo(Watch::count());
```

### Watch::list

`Watch::list()`

Print every watch and the value it last saw.

```
Watch::list();
```

To try it: `exec("demos\\watch_demo.cs"); WatchDemo::run();` (about five seconds).

---

## std.when: do something when something happens

Write a rule in one line: when this happens, show a toast, play a sound or call a function. There are no handler functions to write and no events to wire.

```
import("std.when");
```

Every rule has a trigger (the function you call), an action and some text. The action is one of three words:

- `"toast"` shows the text on screen with `std.toast` (which needs the HUD manager).
- `"sound"` plays a sound. The text is its name, for example `"crash"`.
- `"run"` calls a function. The text is the function's name, and it is given the trigger's values, in the order listed below.

In the text of a toast, `{name}` is replaced with a value from the trigger. The values for each trigger are: `onMyKill` gives `{victim}` and `{weapon}`; `onMyDeath` gives `{killer}` and `{weapon}`; `onMyTeamKill` gives `{victim}`; the flag triggers give `{player}` and `{team}` (the team whose flag it is); `onJoin` and `onLeave` give `{player}`; `onMap` gives `{map}` and `{type}`; `onChange` gives `{name}`, `{old}` and `{new}`; `onMessage` gives the `{names}` you wrote in the pattern. The rest give nothing.

Each call gives back the rule's number. Adding a rule that is exactly the same as one you already have (same trigger, action and text) does nothing, so running your script again is safe. Rules are not saved: put the lines in a script that runs at every start.

### When::onMyKill

`When::onMyKill("action", "text")`

When you kill an enemy. The values are `{victim}` and `{weapon}`.

```
When::onMyKill("sound", "crash");
When::onMyKill("toast", "{victim} down with the {weapon}");
```

### When::onMyDeath

`When::onMyDeath("action", "text")`

When someone kills you. The values are `{killer}` and `{weapon}`.

```
When::onMyDeath("toast", "{killer} got you with {weapon}");
```

### When::onMyTeamKill

`When::onMyTeamKill("action", "text")`

When you kill a teammate. The value is `{victim}`.

```
When::onMyTeamKill("toast", "Oops, that was {victim}!");
```

### When::onMySuicide

`When::onMySuicide("action", "text")`

When you kill yourself.

```
When::onMySuicide("toast", "Careful!");
```

### When::onFlagTaken

`When::onFlagTaken("action", "text")`

When a flag is taken from its base. The values are `{player}` and `{team}`.

```
When::onFlagTaken("toast", "{player} took the {team} flag");
```

### When::onFlagCap

`When::onFlagCap("action", "text")`

When a flag is captured. The values are `{player}` and `{team}`.

```
When::onFlagCap("sound", "fb.wing");
```

### When::onFlagReturn

`When::onFlagReturn("action", "text")`

When a flag is returned. The values are `{player}` and `{team}`. `{player}` is "no one" when it returns by itself.

```
When::onFlagReturn("toast", "{team} flag returned");
```

### When::onFlagDrop

`When::onFlagDrop("action", "text")`

When a flag is dropped. The values are `{player}` and `{team}`.

```
When::onFlagDrop("toast", "{player} dropped the {team} flag");
```

### When::onMatchStart

`When::onMatchStart("action", "text")`

When a match starts.

```
When::onMatchStart("toast", "Good luck");
```

### When::onJoin

`When::onJoin("action", "text")`

When a player joins. The value is `{player}`.

```
When::onJoin("toast", "{player} joined");
```

### When::onLeave

`When::onLeave("action", "text")`

When a player leaves. The value is `{player}`.

```
When::onLeave("toast", "{player} left");
```

### When::onMap

`When::onMap("MapName", "action", "text")`

When a map loads. Use `"*"` for any map. The values are `{map}` and `{type}`.

```
When::onMap("Raindance", "run", "MyMod::sniper");
```

### When::onMessage

`When::onMessage("pattern", "action", "text")`

When the server sends a line that fits the pattern. The pattern works as in `Listen::on`: `{name}` captures words, and up to four captures are given.

```
When::onMessage("{shooter} lands [ {meters} meter ] mid-air on {victim}", "toast", "{shooter}: {meters}m");
```

### When::onChange

`When::onChange("$variable", "action", "text")`

When a variable changes (checked twice a second, with `std.watch`). The values are `{name}`, `{old}` and `{new}`.

```
When::onChange("$pref::AutoKit::On", "toast", "Auto kit is now {new}");
```

### When::every

`When::every(seconds, "action", "text")`

Over and over, every so many seconds. The shortest is 0.1.

```
When::every(120, "toast", "Press F10 for scripts");
```

### When::list

`When::list()`

Print every rule with its number, its action and whether it is off.

```
When::list();
```

### When::off

`When::off(3)`

Switch rule 3 off. It stays in the list. Returns 1, or 0 if there is no such rule.

```
When::off(3);
```

### When::on

`When::on(3)`

Switch rule 3 on again.

```
When::on(3);
```

### When::panel

`When::panel()`

Open a list of every rule on screen. Up and down choose a rule, space turns it on or off, delete removes it and escape closes the panel. It shows `[x]` for a rule that is on and `[ ]` for one that is off.

```
When::panel();
```

### When::panelKey

`When::panelKey("F8")`

A key that opens and closes the rules panel. Call it once from your script.

```
When::panelKey("F8");
```

### When::remove

`When::remove(3)`

Delete rule 3. The other rules keep their numbers.

```
When::remove(3);
```

### When::clear

`When::clear()`

Delete every rule.

```
When::clear();
```

### When::count

`When::count()`

How many rules there are.

```
echo(When::count());
```

To try it: `exec("demos\\when_demo.cs"); WhenDemo::run();`. It fires the game's events by hand, and the comments in that file show what is printed.

## The import system

`lib.cs` is what makes `import` work. You load it once from `autoexec.cs` (`exec("libs\\lib.cs");`) and never again. Every library loads once, however many scripts ask for it, and a library that needs another loads it first. Circular imports are caught and reported instead of looping.

### import

`import("library")`

Load a library. Returns 1 if it is loaded, 0 if it could not be.

```
import("std.map");
```

### Library::isLoaded

`Library::isLoaded("library")`

1 if the library is loaded.

```
if (Library::isLoaded("std.map")) { echo("have maps"); }
```

### Library::version

`Library::version("library")`

The version text of a loaded library.

```
echo(Library::version("std.class"));
```

### Library::list

`Library::list()`

Print every loaded library and its version.

```
Library::list();
```

### Library::reload

`Library::reload("library")`

Run a library's files again after you edit them.

```
Library::reload("std.map");
```

### Library::path

`Library::path("folder")`

Add a folder to search for libraries. `libs\\` is already there.

```
Library::path("mylibs\\");
```

### Library::declare

`Library::declare("name", "1.0.0")`

In your own library's `library.cs`: give it a name and version.

### Library::requires

`Library::requires("other", "1.0")`

In `library.cs`: load another library first. The version is optional.

### Library::provides

`Library::provides("Namespace")`

In `library.cs`: say which `Name::` prefixes your code defines, so clashes are reported.

### Library::files

`Library::files("a.cs b.cs")`

In `library.cs`: the script files to load, in order. No spaces in file names.

A library of your own is a folder `libs\mylib\` with a `library.cs`:

```
Library::declare("mylib", "1.0.0");
Library::requires("std.list", "1.0");
Library::provides("MyLib");
Library::files("mylib.cs");
```

Then `import("mylib");` loads `std.list` first, then your file.
