using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MROToolkit.Mode;

using MROToolkit.Desktop.Services;
using MROToolkit.Pulse;
using Frame = MROToolkit.Pulse.Frame;

namespace MROToolkit.Desktop;
internal sealed class PulsePage : UserControl
{
    const string paper="Paper",ink="Ink",muted="Muted",teal="Teal",blue="Blue";
    bool? dark;
    void ApplyTheme(){
        bool next=AppTheme.IsDark;
        if(dark==next)return;
        dark=next;
        void Set(string key,string light,string night){
            var brush=new SolidColorBrush((Color)ColorConverter.ConvertFromString(next?night:light));
            brush.Freeze();Resources[key]=brush;
        }
        Set(paper,"#F1F5F9","#101820");Set("Pulse.Card","#FFFFFF","#1B2835");
        Set(ink,"#112C40","#F1F6FB");Set(muted,"#52677B","#B8CADB");
        Set(teal,"#006E66","#5EE4CF");Set(blue,"#335BCD","#92B3FF");
        Set("Pulse.Match","#09683C","#75E6A5");Set("Pulse.Pending","#805200","#FFCF65");Set("Pulse.Failed","#B32332","#FF9299");
        Set("OnTeal","#FFFFFF","#092B2A");Set("Edge","#92A6B8","#647E93");
        Set("Hover","#DAF1EF","#2D4D58");Set("Disabled","#E5EBF1","#293644");
    }
    const string styles=@"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <Style TargetType='TextBlock'/>
    <Style TargetType='Border'/>
    <Style TargetType='ScrollViewer'/>
    <Style TargetType='ScrollBar'/>
    <Style x:Key='Field' TargetType='Control'>
        <Setter Property='Foreground' Value='{DynamicResource Ink}'/>
        <Setter Property='Background' Value='{DynamicResource Pulse.Card}'/>
        <Setter Property='BorderBrush' Value='{DynamicResource Edge}'/>
        <Style.Triggers>
            <Trigger Property='IsMouseOver' Value='True'><Setter Property='BorderBrush' Value='{DynamicResource Teal}'/></Trigger>
            <Trigger Property='IsKeyboardFocusWithin' Value='True'><Setter Property='BorderBrush' Value='{DynamicResource Blue}'/></Trigger>
            <Trigger Property='IsEnabled' Value='False'>
                <Setter Property='Foreground' Value='{DynamicResource Muted}'/>
                <Setter Property='Background' Value='{DynamicResource Disabled}'/>
                <Setter Property='BorderBrush' Value='{DynamicResource Edge}'/>
            </Trigger>
        </Style.Triggers>
    </Style>
    <Style TargetType='Button' BasedOn='{StaticResource Field}'>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='Button'>
                    <Border Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' CornerRadius='5' Padding='{TemplateBinding Padding}'>
                        <TextBlock Style='{x:Null}' Text='{TemplateBinding Content}' Foreground='{TemplateBinding Foreground}' HorizontalAlignment='Center' VerticalAlignment='Center'/>
                    </Border>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
        <Style.Triggers>
            <Trigger Property='Tag' Value='Accent'>
                <Setter Property='Background' Value='{DynamicResource Teal}'/>
                <Setter Property='Foreground' Value='{DynamicResource OnTeal}'/>
            </Trigger>
            <Trigger Property='IsMouseOver' Value='True'>
                <Setter Property='Background' Value='{DynamicResource Hover}'/>
                <Setter Property='Foreground' Value='{DynamicResource Ink}'/>
            </Trigger>
            <Trigger Property='IsPressed' Value='True'>
                <Setter Property='Background' Value='{DynamicResource Disabled}'/>
                <Setter Property='Foreground' Value='{DynamicResource Ink}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
                <Setter Property='Foreground' Value='{DynamicResource Muted}'/>
                <Setter Property='Background' Value='{DynamicResource Disabled}'/>
            </Trigger>
        </Style.Triggers>
    </Style>
    <Style TargetType='TextBox' BasedOn='{StaticResource Field}'>
        <Setter Property='CaretBrush' Value='{DynamicResource Ink}'/>
        <Setter Property='SelectionBrush' Value='{DynamicResource Blue}'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='TextBox'>
                    <Border Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' CornerRadius='5'>
                        <ScrollViewer x:Name='PART_ContentHost' Focusable='False'/>
                    </Border>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>
    <Style x:Key='Option' TargetType='ComboBoxItem' BasedOn='{StaticResource Field}'>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ComboBoxItem'>
                    <Border Background='{TemplateBinding Background}' Padding='8,6'>
                        <ContentPresenter>
                            <ContentPresenter.Resources><Style TargetType='TextBlock'/></ContentPresenter.Resources>
                        </ContentPresenter>
                    </Border>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
        <Style.Triggers>
            <Trigger Property='IsSelected' Value='True'>
                <Setter Property='Background' Value='{DynamicResource Teal}'/>
                <Setter Property='Foreground' Value='{DynamicResource OnTeal}'/>
            </Trigger>
            <Trigger Property='IsHighlighted' Value='True'>
                <Setter Property='Background' Value='{DynamicResource Hover}'/>
                <Setter Property='Foreground' Value='{DynamicResource Ink}'/>
            </Trigger>
        </Style.Triggers>
    </Style>
    <Style TargetType='ComboBox' BasedOn='{StaticResource Field}'>
        <Setter Property='ItemContainerStyle' Value='{StaticResource Option}'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ComboBox'>
                    <Grid>
                        <ToggleButton Style='{x:Null}' Focusable='False' ClickMode='Press' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' Foreground='{TemplateBinding Foreground}' IsChecked='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'>
                            <ToggleButton.Template>
                                <ControlTemplate TargetType='ToggleButton'>
                                    <Border Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' CornerRadius='5'>
                                        <Path Data='M0,0 L5,5 L10,0' StrokeThickness='1.5' Stroke='{TemplateBinding Foreground}' HorizontalAlignment='Right' VerticalAlignment='Center' Margin='0,0,9,0'/>
                                    </Border>
                                </ControlTemplate>
                            </ToggleButton.Template>
                        </ToggleButton>
                        <ContentPresenter Margin='8,0,26,0' IsHitTestVisible='False' VerticalAlignment='Center' Content='{TemplateBinding SelectionBoxItem}' ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}' ContentTemplateSelector='{TemplateBinding ItemTemplateSelector}'>
                            <ContentPresenter.Resources><Style TargetType='TextBlock'/></ContentPresenter.Resources>
                        </ContentPresenter>
                        <Popup x:Name='PART_Popup' Placement='Bottom' IsOpen='{TemplateBinding IsDropDownOpen}' Focusable='False'>
                            <Border MinWidth='{TemplateBinding ActualWidth}' MaxHeight='{TemplateBinding MaxDropDownHeight}' Background='{DynamicResource Pulse.Card}' BorderBrush='{DynamicResource Edge}' BorderThickness='1'>
                                <ScrollViewer VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled'><ItemsPresenter/></ScrollViewer>
                            </Border>
                        </Popup>
                    </Grid>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>
</ResourceDictionary>";
    static TextBlock Text(string s="",int size=14,string color=ink){
        var t=new TextBlock{Text=s,FontSize=size,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(4,3,4,4)};
        t.SetResourceReference(TextBlock.ForegroundProperty,color);return t;
    }
    static Button Btn(string caption,Action action,bool primary=false){
        var b=new Button{Content=caption,Padding=new Thickness(14,7,14,7),Margin=new Thickness(4),MinHeight=34,Tag=primary?"Accent":null,Cursor=System.Windows.Input.Cursors.Hand};
        b.Click+=(_,_)=>action();return b;
    }
    static Border Card(UIElement child){
        var card=new Border{CornerRadius=new CornerRadius(10),Child=child,Padding=new Thickness(12),Margin=new Thickness(4,5,4,5)};
        card.SetResourceReference(Border.BackgroundProperty,"Pulse.Card");return card;
    }
    static StackPanel Box(params UIElement[] elements){var b=new StackPanel();foreach(var c in elements)b.Children.Add(c);return b;}
    static WrapPanel Row(params UIElement[] elements){var r=new WrapPanel();foreach(var c in elements)r.Children.Add(c);return r;}
    readonly DispatcherTimer clock=new(){Interval=TimeSpan.FromSeconds(1)};
    readonly TextBlock status=Text("正在连接 MRT…",14,teal), cpu=Text("—",23,teal), gpu=Text("—",23,blue), cpuInfo=Text(), gpuInfo=Text(), ram=Text(), reported=Text("",13,teal), hint=Text("仅同步当前档。未配置的项目保持空白。",13,muted), notice=Text("未执行写入",14,teal),log=Text("",13,muted), result=Text("尚未运行",14,muted);
    readonly ComboBox choices=new(){MinWidth=172,Height=34,Margin=new Thickness(4),DisplayMemberPath="Title",SelectedValuePath="Id"};
    readonly WrapPanel controls=new();
    readonly Dictionary<string,Control> input=new();
    readonly Queue<Metric> history=new();
    readonly Canvas graph=new(){Height=98,ClipToBounds=true,Margin=new Thickness(4)};
    readonly StackPanel tabs=new();
    readonly Button submit,reset,go;
    readonly StackPanel[] pages;
    readonly List<Button> buttons=new();
    readonly Queue<string> events=new();
    Frame? current,baseline,applied;
    readonly TextBlock[] limits=Enumerable.Range(0,4).Select(_=>Text("",13)).ToArray();
    readonly WrapPanel readbacks=new(){Visibility=Visibility.Collapsed};
    bool busy,dirty,conflict;
    CancellationTokenSource? run;
    readonly ISensorService? sensors;
    record Option(string Id,string Title);
    public PulsePage(ISensorService? sensors, Action openCustom){
        this.sensors=sensors;
        Resources=(ResourceDictionary)System.Windows.Markup.XamlReader.Parse(styles);
        ApplyTheme();SetResourceReference(BackgroundProperty,paper);SetResourceReference(ForegroundProperty,ink);
        graph.SetResourceReference(Panel.BackgroundProperty,paper);
        FontFamily=new FontFamily("Microsoft YaHei UI");FontSize=14;
        submit=Btn("应用到当前档",()=>Send(false),true);reset=Btn("重新读取",()=>{dirty=false;Refresh(true);});go=Btn("切换档位",()=>Send(true));
        var cards=new UniformGrid{Columns=2};cards.Children.Add(Card(Box(Text("CPU · 处理器",13,muted),cpu,cpuInfo)));cards.Children.Add(Card(Box(Text("GPU · 显卡",13,muted),gpu,gpuInfo)));
        var monitor=Box(cards,Card(Box(Text("最近 60 秒 · 温度趋势",16),Row(Text("━ CPU",13,teal),Text("━ GPU",13,blue),Text("0 – 110 °C",13,muted)),graph,ram)));
        readbacks.Children.Add(reported);
        foreach(var limit in limits)readbacks.Children.Add(limit);
        var adjust=Box(Card(Box(Text("自定义档 · 参数同步",17),hint,readbacks,controls,Row(submit,reset,Btn("MRT 自定义性能",()=>{if(dirty||busy||run!=null)Say("请先结束操作或重新读取，避免同时编辑。");else openCustom();})),Text("灰色项为 MRT 未开放或未报告范围。空值表示未指定，清空输入不会移除已保存值。",12,muted))));
        adjust.Children.Insert(0,CapCard());
        adjust.IsVisibleChanged+=(_,_)=>{if(adjust.IsVisible && cap==null)DetectCap();};
        choices.SelectionChanged+=(_,_)=>Enable();
        var bench=Box(Card(Box(Text("短时负载测试",17),Text("CPU 测试为最多 4 线程的浮点运算；图形测试调用 Windows WinSAT D3D，可能切换画面。测试最长 15 秒，温度缺失或 CPU ≥ 90°C、GPU ≥ 82°C 时请求停止。",13,muted),Row(Btn("CPU 测试",()=>Bench(false)),Btn("图形测试",()=>Bench(true)),Btn("停止",()=>run?.Cancel())),result)));
        var console=Box(Card(Box(Text("本次操作记录",16),log)));
        pages=new[]{monitor,adjust,bench,console};var nav=new WrapPanel();
        foreach(var caption in new[]{"监控","调校","测试","控制台"}){int i=buttons.Count;var b=Btn(caption,()=>ShowPage(i));buttons.Add(b);nav.Children.Add(b);}
        var header=Text("脉冲控制中心",23);header.FontWeight=FontWeights.SemiBold;
        var policy=Text("仅 GCU 连接就绪后可调校 · TGP 只读 · GPU 限频需手动应用",13,muted);
        System.Windows.Automation.AutomationProperties.SetAutomationId(policy,"PulsePolicy");
        System.Windows.Automation.AutomationProperties.SetAutomationId(status,"PulseStatus");
        System.Windows.Automation.AutomationProperties.SetAutomationId(cpu,"PulseCpu");
        System.Windows.Automation.AutomationProperties.SetAutomationId(gpu,"PulseGpu");
        var root=Box(header,policy,status,Row(choices,go),nav,notice,tabs);root.Margin=new Thickness(13);
        Content=new ScrollViewer{Content=root,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        graph.SizeChanged+=(_,_)=>Chart();ShowPage(0);
        clock.Tick+=(_,_)=>{ApplyTheme();Refresh();};
        IsVisibleChanged+=(_,_)=>{
            if(!IsVisible){Stop();return;}
            ApplyTheme();Refresh();clock.Start();
        };
        Unloaded+=(_,_)=>Stop();
    }
    void ShowPage(int page){
        if(tabs.Children.Contains(pages[page]))return;
        run?.Cancel();
        tabs.Children.Clear();tabs.Children.Add(pages[page]);for(int i=0;i<buttons.Count;i++)buttons[i].Tag=i==page?"Accent":null;
    }
    public void Stop(){clock.Stop();run?.Cancel();
        if(requestFrame!=null){ForgetRequest();ShowState(capResult,"已离开脉冲控制，请重新应用上限后验证。",CheckState.Pending);}
    }
    static void ShowState(TextBlock label,string message,CheckState state){
        label.Text=message;
        label.SetResourceReference(TextBlock.ForegroundProperty,state==CheckState.Neutral?muted:"Pulse."+state);
    }
    void Say(string message,CheckState state=CheckState.Neutral,string? detail=null){
        ShowState(notice,message,state);
        events.Enqueue(DateTime.Now.ToString("HH:mm:ss  ")+message+(string.IsNullOrWhiteSpace(detail)?"":"\n"+detail));
        while(events.Count>18)events.Dequeue();log.Text=string.Join("\n\n",events.Reverse());
    }
    void ShowReport(Frame? f){
        if(applied!=null && (f?.Report==null || !applied.Same(f))){
            applied=null;
            Say("档位、参数或连接已变化，已停止核对上次操作。",CheckState.Pending);
        }
        readbacks.Visibility=f?.Report==null?Visibility.Collapsed:Visibility.Visible;
        if(f?.Report==null || f.Active==null){readbacks.Visibility=Visibility.Collapsed;return;}
        var checks=f.Report.Compare(f.Active.Settings,applied?.Report?.Version);
        var state=checks.Any(c=>c.State==CheckState.Failed)?CheckState.Failed:checks.All(c=>c.State==CheckState.Match)?CheckState.Match:CheckState.Pending;
        string title=state==CheckState.Failed?"GCU · 回读有差异":state==CheckState.Match?"GCU · CPU 限值一致":"GCU · 待核实";
        ShowState(reported,dirty?title+"（对比已保存档位）":title,state);
        for(int i=0;i<checks.Length;i++)ShowState(limits[i],checks[i].Text,checks[i].State);
    }
    static string ModeTitle(PerfModeDefinition m)=>!string.IsNullOrWhiteSpace(m.UserName)?m.UserName:m.Kind switch {PerfModeKind.Silent=>"静音",PerfModeKind.Balanced=>"平衡",PerfModeKind.SilentTurbo=>"静音狂暴",PerfModeKind.Turbo=>"狂暴",_=>"自定义"};
    static string Num(double? n,string suffix,bool zero=true)=>n.HasValue && double.IsFinite(n.Value) && (zero?n.Value>=0:n.Value>0)?n.Value.ToString("0.#")+suffix:"—";
    void Refresh(bool force=false){
        try{
            var f=Channel.Read();var s=f.Sample;var changed=current?.Id!=f.Id;
            bool reconnected=current?.Generation!=f.Generation;
            if(sensors?.Read() is { } snapshot){
                if(snapshot.CpuFrequencyMhz>0)s=s with {MHz=snapshot.CpuFrequencyMhz};
                if(snapshot.GpuPowerWatts is double watts && double.IsFinite(watts) && watts>=0)s=s with {GWatts=watts};
            }
            status.Text=$"{f.Route}   /   {(f.Active==null?"尚未激活":ModeTitle(f.Active)+" · "+f.Id)}   /   {(f.Ready?"已连接":"等待就绪")}";
            if(changed || current==null || !f.Modes.Select(x=>(x.Id,x.UserName)).SequenceEqual(current.Modes.Select(x=>(x.Id,x.UserName)))){
                choices.ItemsSource=f.Modes.Select(x=>new Option(x.Id,$"{ModeTitle(x)}  ·  {x.Id}")).ToArray();choices.SelectedValue=f.Id;
                if(changed && current!=null)Say("MRT 已切换到 "+f.Id);
            }
            current=f;
            if(force||!f.Same(baseline)){
                if(!force && dirty){conflict=true;hint.Text="MRT 参数、连接或档位已变。请点「重新读取」放弃草稿并同步。";}
                else Bind(f);
            }
            ShowReport(f);
            cpu.Text=Num(s.Cpu," °C",false)+"   "+Num(s.Watts," W");gpu.Text=Num(s.Gpu," °C",false)+"   "+Num(s.GWatts," W");
            cpuInfo.Text=$"{Num(s.Load,"%")}  ·  {Num(s.MHz," MHz",false)}\n{Num(s.Fan," RPM")}  ·  {Num(s.Duty,"%")}";
            gpuInfo.Text=$"{Num(s.Graphics,"%")}  ·  {Num(s.GMHz," MHz",false)}\n{Num(s.GFan," RPM")}  ·  {Num(s.GDuty,"%")}";
            ram.Text="内存已用   "+Num(s.GB," GB",false)+"  /  "+Num(s.Ram,"%");
            history.Enqueue(s);if(history.Count>60)history.Dequeue();Chart();
            if(run!=null && (!Safe(f) || changed || reconnected))run.Cancel();
        }catch(Exception e){current=null;ShowReport(null);status.Text=e.GetBaseException().Message;run?.Cancel();if(dirty)conflict=true;}
        Enable();
    }
    void Enable(){
        bool ok=!busy && current?.Ready==true && !conflict && run==null;
        bool selected=ok && choices.SelectedValue as string==current?.Id;
        choices.IsEnabled=ok && !dirty;
        go.IsEnabled=choices.IsEnabled && !selected && choices.SelectedValue!=null;
        controls.IsEnabled=selected;
        submit.IsEnabled=selected && dirty && current?.Active?.IsCustom==true;
        reset.IsEnabled=!busy && run==null;
        if(capDetect!=null)UpdateCap(selected && !dirty);
    }
    GpuCap? cap;
    bool probing,capBinding;
    string? capProfile;
    int? savedCap;
    readonly TextBlock capInfo=Text("等待检测 NVIDIA 独显",13,muted),capLive=Text("",14,blue),capResult=Text("实际上限：驱动未提供可靠回读",13,muted);
    readonly Slider capSlider=new(){Width=260,Minimum=0,TickFrequency=1,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,Margin=new Thickness(6),VerticalAlignment=VerticalAlignment.Center};
    readonly TextBox capBox=new(){Width=76,Height=34,Padding=new Thickness(7,0,0,0),VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(4)};
    Button capSave=null!,capApply=null!,capReset=null!,capDetect=null!;
    Border CapCard(){
        capSave=Btn("仅保存预设",SaveCap);capApply=Btn("应用上限",()=>ApplyCap(false),true);
        capReset=Btn("恢复默认",()=>ApplyCap(true));capDetect=Btn("重新检测",DetectCap);
        System.Windows.Automation.AutomationProperties.SetName(capBox,"GPU 频率上限 MHz");
        System.Windows.Automation.AutomationProperties.SetName(capSlider,"GPU 频率上限频点");
        capSlider.ValueChanged+=(_,_)=>{if(!capBinding && cap!=null)capBox.Text=cap.Steps[(int)capSlider.Value].ToString();};
        capBox.TextChanged+=(_,_)=>{
            if(capBinding || cap==null)return;
            int i=int.TryParse(capBox.Text,out int n)?Array.IndexOf(cap.Steps,n):-1;
            if(i>=0){capBinding=true;capSlider.Value=i;capBinding=false;}
            if(requestFrame!=null && n==requestedMHz)ShowState(capResult,$"已请求上限 {requestedMHz} MHz · 待负载验证",CheckState.Pending);
            Enable();
        };
        var card=Card(Box(Row(Text("GPU 核心频率上限",17),capLive),capInfo,Row(capSlider,capBox,Text("MHz",14,muted)),
            Row(capApply,capReset,capSave,capDetect),ValidationRow(),capResult,
            Text("预设随自定义档载入，不自动写入。限频对整张显卡生效，切档不解除；恢复默认保留预设。",12,muted)));
        UpdateCap(false);return card;
    }
    async void DetectCap(){
        if(probing||busy||run!=null)return;
        probing=true;cap=null;capProfile=null;capInfo.Text="正在读取 NVIDIA 支持的频点…";Enable();
        try{cap=await Task.Run(GpuCap.Probe);}
        catch(Exception ex){capInfo.Text="无法读取独显频点，请检查 NVIDIA 驱动后重新检测。";Say("GPU 限频不可用，详见控制台。",CheckState.Failed,ex.ToString());}
        finally{probing=false;Enable();}
    }
    void UpdateCap(bool ok){
        capLive.Text="实时核心频率  "+Num(current?.Sample.GMHz," MHz",false);
        capDetect.IsEnabled=!probing&&!busy&&run==null;
        bool ready=ok && cap!=null && current?.Active!=null && choices.SelectedValue as string==current.Id;
        bool edit=ready && current?.Active?.IsCustom==true;
        capReset.IsEnabled=ready;capBox.IsEnabled=capSlider.IsEnabled=edit;
        if(cap!=null && current?.Active!=null){
            if(capProfile!=current.Id){
                capProfile=current.Id;savedCap=null;
                try{savedCap=cap.Load(capProfile);}catch(Exception ex){Say("读取限频预设失败，详见控制台。",CheckState.Failed,ex.ToString());}
                capBinding=true;capSlider.Maximum=cap.Steps.Length-1;
                int value=savedCap??cap.Steps[^1];capSlider.Value=Array.IndexOf(cap.Steps,value);capBox.Text=value.ToString();capBinding=false;
            }
            bool valid=int.TryParse(capBox.Text,out var mhz)&&cap.Steps.Contains(mhz);
            capInfo.Text=$"{capProfile}  ·  {cap.Steps[0]}–{cap.Steps[^1]} MHz  ·  "+(!current.Active.IsCustom?"请切换到自定义档设置上限":!valid?"无效频点，请使用滑块选择":savedCap.HasValue?$"已保存预设 {savedCap} MHz":"未保存预设");
            edit&=valid;
        }
        capSave.IsEnabled=capApply.IsEnabled=edit;
        if(requestFrame!=null && (cap==null || !requestFrame.Same(current) || current?.Active?.IsCustom!=true)){
            ForgetRequest();
            ShowState(capResult,"档位、连接或设备已变，请重新应用上限后验证。",CheckState.Pending);
        }
        bool sameTarget=requestFrame!=null && int.TryParse(capBox.Text,out var valueMHz) && requestedMHz==valueMHz;
        if(requestFrame!=null && !sameTarget)ShowState(capResult,$"输入未应用 · 上次请求 {requestedMHz} MHz",CheckState.Pending);
        verify.IsEnabled=edit && sameTarget;
    }
    Button verify=null!,stopVerify=null!;
    Frame? requestFrame;
    int requestedMHz;
    WrapPanel ValidationRow(){
        verify=Btn("负载验证",VerifyCap);
        stopVerify=Btn("停止验证",()=>run?.Cancel());stopVerify.Visibility=Visibility.Collapsed;
        capResult.Text="驱动未提供可靠回读，请先应用上限再验证。";
        capResult.SetResourceReference(TextBlock.ForegroundProperty,"Pulse.Pending");
        System.Windows.Automation.AutomationProperties.SetAutomationId(capResult,"PulseGpuValidation");
        capBox.IsVisibleChanged+=(_,_)=>{if(!capBox.IsVisible && stopVerify.Visibility==Visibility.Visible)run?.Cancel();};
        return Row(verify,stopVerify,Text("9 秒 · 仅验证本次实测频率，不读取或改写上限。",12,muted));
    }
    void ForgetRequest(){
        if(stopVerify.Visibility==Visibility.Visible)run?.Cancel();
        requestFrame=null;
    }
    async void VerifyCap(){
        if(!verify.IsEnabled || !capBox.IsVisible)return;
        Refresh();if(!verify.IsEnabled||requestFrame==null||cap==null)return;
        var before=requestFrame;var target=requestedMHz;var device=cap.Device;
        if(MessageBox.Show(Window.GetWindow(this),$"验证 {target} MHz 上限？请接通交流电源并确认散热正常。\n\n将运行 9 秒 CUDA 负载，前 2 秒预热。CPU ≥ 90 °C、GPU ≥ 82 °C、断电或离开调校页时停止。不会修改显卡设置。","脉冲控制 · 负载验证",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
        Refresh();if(!verify.IsEnabled || before!=requestFrame || !capBox.IsVisible)return;
        if(current==null || !Safe(current) || current.Sample.Cpu>=80 || current.Sample.Gpu>=74){
            ShowState(capResult,"待核实 · 请确认温度有效且 CPU < 80 °C、GPU < 74 °C。",CheckState.Pending);return;
        }
        run=new CancellationTokenSource(TimeSpan.FromSeconds(15));var token=run.Token;
        stopVerify.Visibility=Visibility.Visible;Enable();
        ShowState(capResult,$"正在准备验证 {target} MHz…",CheckState.Pending);
        try{
            void Progress(string text)=>Dispatcher.Invoke(()=>{if(!token.IsCancellationRequested)capResult.Text=text;});
            var check=await Task.Run(()=>GpuValidation.Run(device,target,token,Progress),token);
            Refresh();token.ThrowIfCancellationRequested();
            ShowState(capResult,check.Text,check.State);Say("GPU 负载验证结束，结果见调校页。",CheckState.Neutral,check.Text);
        }catch(OperationCanceledException){
            if(requestFrame!=null)ShowState(capResult,"验证已停止 · 手动取消、离开页面、超时或温度保护，待核实。",CheckState.Pending);
        }catch(Exception ex){
            var reason=ex is InvalidOperationException?ex.Message:"请检查 NVIDIA 驱动及 CUDA 支持";
            if(requestFrame!=null)ShowState(capResult,"待核实 · "+reason,CheckState.Pending);
            Say("负载验证未完成，详见控制台。",CheckState.Pending,ex.ToString());
        }finally{stopVerify.Visibility=Visibility.Collapsed;run.Dispose();run=null;Enable();}
    }
    void SaveCap(){
        if(!capSave.IsEnabled||cap==null||capProfile==null||current==null)return;
        try{
            GpuCap.Guard(current,Channel.Read(),false);int n=int.Parse(capBox.Text);
            cap.Save(capProfile,n);savedCap=n;Enable();Say($"已保存 {capProfile} 上限预设 {n} MHz，未写入显卡。");
        }catch(Exception ex){Say("未保存，检查档位及输入。",CheckState.Failed,ex.ToString());}
    }
    async void ApplyCap(bool restore){
        if(!(restore?capReset:capApply).IsEnabled||current==null||cap==null)return;
        var before=current;var device=cap;
        try{
            int? target=restore?null:device.Validate(int.Parse(capBox.Text));
            string action=restore?"解除 GPU 核心频率限制，恢复驱动默认值":$"将 GPU 核心频率上限设为 {target} MHz";
            busy=true;Enable();
            if(MessageBox.Show(Window.GetWindow(this),$"{before.Id}：{action}？\n\n此操作影响整张显卡，可能改变性能和功耗。切换档位不会自动恢复。不会修改 TGP、频率偏移或保存预设。","脉冲控制 · NVIDIA",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
            void Check()=>Dispatcher.Invoke(()=>{
                if(!IsLoaded||!capBox.IsVisible||choices.SelectedValue as string!=before.Id)throw new InvalidOperationException("当前页面或目标档位已变化");
                GpuCap.Guard(before,Channel.Read(),restore);
            });
            ForgetRequest();
            ShowState(capResult,"等待 MRT 处理…",CheckState.Pending);
            var reply=await Task.Run(()=>device.Apply(target,Check));
            if(reply.RequestedMHz is int mhz){requestFrame=before;requestedMHz=mhz;}
            ShowState(capResult,reply.Message,reply.State);Say(reply.Message,reply.State,reply.Detail);
        }catch(Exception ex){
            string msg=ex is InvalidOperationException && ex.Message.Length<45?ex.Message:"限频操作未确认，请查看控制台。";
            ShowState(capResult,msg,CheckState.Failed);Say(msg,CheckState.Failed,ex.ToString());
        }finally{busy=false;Refresh();}
    }
    void Chart(){
        if(graph.ActualWidth<1)return;graph.Children.Clear();
        foreach(var cpuLine in new[]{true,false}){
            int i=60-history.Count;Polyline? line=null;
            foreach(var m in history){int n=cpuLine?m.Cpu:m.Gpu;double x=graph.ActualWidth*i++/59;
                if(n<=0){line=null;continue;}
                if(line==null){line=new Polyline{Stroke=(Brush)Resources[cpuLine?teal:blue],StrokeThickness=2};graph.Children.Add(line);}
                line.Points.Add(new Point(x,97-96*Math.Clamp(n,0,110)/110.0));
            }
        }
    }
    void Bind(Frame f){
        baseline=f;dirty=false;conflict=false;controls.Children.Clear();input.Clear();
        hint.Text=!f.Ready?"GCU 未就绪，仅显示已保存的档位参数。":f.Active?.IsCustom!=true?"内置档只读，请在上方切换到自定义档。":f.Fields.Any(v=>v.Key=="p1"&&!v.Enabled)?"当前未取得持续功耗可写范围。请打开「MRT 自定义性能」核对当前档，本页会同步已保存的设置。":"只提交更改的字段。保存后由 MRT 通过当前后端应用。";
        void Changed(){dirty=true;ShowReport(current);Enable();}
        foreach(var item in f.Fields){
            Control c;
            if(item.Switch){var box=new ComboBox{ItemsSource=new[]{"未指定","关闭","开启"},SelectedIndex=(item.Value??-1)+1};box.SelectionChanged+=(_,_)=>Changed();c=box;}
            else {var box=new TextBox{Text=item.Value?.ToString()??"",VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(6,0,0,0)};box.TextChanged+=(_,_)=>Changed();c=box;}
            System.Windows.Automation.AutomationProperties.SetAutomationId(c,"PulseField_"+item.Key);
            c.IsEnabled=item.Enabled && f.Active?.IsCustom==true;c.Margin=new Thickness(4,1,4,1);c.Height=32;input[item.Key]=c;
            var b=Box(Text(item.Title,13),c,Text(item.Key=="tgp"?"机型固定 · 只读":!item.Enabled?(item.Switch||item.Max>item.Min?"只读 · MRT 未授权调节":"只读 · 无有效范围"):item.Switch?"档位开关":$"{item.Min} – {item.Max}",12,muted));b.Width=167;controls.Children.Add(b);
        }
    }
    async void Send(bool switching){
        if(busy||conflict||current?.Ready!=true||baseline==null||run!=null)return;
        var f=baseline;string? id=switching?choices.SelectedValue as string:f.Id;
        try{
            if(id==null||switching&&id==f.Id){Say("请选择不同的档位");return;}
            Dictionary<string,int>? patch=null;string message="切换到 "+id+"？";
            if(!switching){patch=new();var lines=new List<string>();
                foreach(var a in f.Fields){var control=input[a.Key];int n;
                    if(control is TextBox tb){if(string.IsNullOrWhiteSpace(tb.Text))continue;if(!int.TryParse(tb.Text,out n))throw new ArgumentException(a.Title+" 请输入整数");}
                    else {n=((ComboBox)control).SelectedIndex-1;if(n<0)continue;}
                    if(n==a.Value)continue;patch.Add(a.Key,n);lines.Add(a.Title+"  →  "+(a.Switch?(n==1?"开启":"关闭"):n.ToString()));
                }
                if(f.Active?.IsCustom!=true || patch.Count==0){Say("未发现可应用的修改。");return;}
                Channel.Edit(f.Active.Settings,f,patch);
                message=$"将更新 {id}（{f.Route}）并立即应用：\n\n"+string.Join("\n",lines)+"\n\n功耗或超频设置可能导致不稳定。确认继续？";
            }
            busy=true;Enable();
            if(MessageBox.Show(Window.GetWindow(this),message,"脉冲控制中心",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
            applied=null;
            Say("等待 MRT 回执…",CheckState.Pending);
            var reply=await Channel.Submit(f,id,patch);
            applied=reply.Applied;
            Say(reply.Message,reply.State,reply.Detail);
            Refresh(true);
        }catch(Exception e){
            var error=e.GetBaseException();
            Say(!busy && error.Message.Length<55?error.Message:"操作未完成，请查看控制台。",CheckState.Failed,error.ToString());
        }finally{busy=false;Enable();}
    }
    static bool Safe(Frame f)=>f.Ready && f.Sample.Cpu is >0 and <90 && f.Sample.Gpu is >0 and <82;
    async void Bench(bool graphics){
        if(run!=null || busy)return;
        Refresh();if(current==null||!Safe(current)){Say("通道未就绪、温度缺失或温度偏高，未开始测试。");return;}
        if(MessageBox.Show(Window.GetWindow(this),"将短时提高设备负载。请保存工作并确认散热正常。继续？","启动测试",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
        Refresh();
        if(!result.IsVisible || current==null || !Safe(current)){Say("页面、连接或温度状态已变化，未开始测试。");return;}
        run=new CancellationTokenSource(TimeSpan.FromSeconds(15));var token=run.Token;Enable();result.Text="测试中…";var sw=Stopwatch.StartNew();
        try{
            if(graphics){
                using var app=Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"WinSAT.exe"),"d3d -time 8 -width 1280 -height 720 -windowed"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true}) ?? throw new InvalidOperationException("无法启动 WinSAT");
                var stdout=app.StandardOutput.ReadToEndAsync();var stderr=app.StandardError.ReadToEndAsync();
                try{await app.WaitForExitAsync(token);}catch(OperationCanceledException){if(!app.HasExited)app.Kill();throw;}
                string output=(await stdout+"\n"+await stderr).Trim();
                result.Text=(app.ExitCode==0?"WinSAT 图形测试已结束":"WinSAT 未能完成 · "+app.ExitCode)+"\n"+output[Math.Max(0,output.Length-850)..];
            }else{
                var tasks=Enumerable.Range(0,Math.Min(4,Environment.ProcessorCount)).Select(i=>Task.Run(()=>{
                    long count=0;double x=1+i;
                    while(sw.Elapsed.TotalSeconds<8){token.ThrowIfCancellationRequested();for(int j=0;j<32768;j++)x=Math.Sqrt(x+1.00001);count+=32768;}
                    return double.IsFinite(x)?count:0;
                },token)).ToArray();
                var scores=await Task.WhenAll(tasks);result.Text=$"CPU · {tasks.Length} 线程 · {scores.Sum()/sw.Elapsed.TotalSeconds/1e6:F1} 百万次平方根 / 秒";
            }
            Say(graphics?"图形测试结束，请查看结果。":result.Text);
        }catch(OperationCanceledException){Say(result.Text="测试已停止（手动、超时、切档或温度保护）。");}catch(Exception e){Say(result.Text=e.GetBaseException().Message);}finally{run.Dispose();run=null;Enable();}
    }
}
