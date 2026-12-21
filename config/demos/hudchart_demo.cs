// hudchart_demo.cs  -  a line chart with two lines that update by themselves.
//   exec("demos/hudchart_demo.cs");  HudChartDemo::run();

function HudChartDemo::tick()
{
    $HudChartDemo::T = $HudChartDemo::T + 1;
    %a = 50 + floor(40 * (($HudChartDemo::T % 20) / 20));
    %b = 20 + ($HudChartDemo::T * 7) % 60;
    HudChart::push($HudChartDemo::Chart, %a @ " " @ %b);
    schedule("HudChartDemo::tick();", 0.5);
}

function HudChartDemo::run()
{
    import("std.hudchart");
    %p = Obj::named("ChartDemo", "HudPanel", 300, 60, 300, 190, 2);
    HudPanel::setTitle(%p, "Chart");
    $HudChartDemo::Chart = Obj::named("ChartDemoLine", "HudChart", %p, 16, 34, 268, 140);
    HudChart::addSeries($HudChartDemo::Chart, "Ping", "#e08030");
    HudChart::addSeries($HudChartDemo::Chart, "Fps");
    HudChart::setXAxis($HudChartDemo::Chart, "30 s ago", "now");
    HudPanel::show(%p);
    if ($HudChartDemo::Running != 1) {
        $HudChartDemo::Running = 1;
        HudChartDemo::tick();
    }
}
