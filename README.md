# Paway.WPF

一套面向企业级桌面应用的 WPF 控件与 MVVM 基础设施库，包含 40+ 扩展控件、动态主题、装饰器（Toast / 进度 / 水波纹）、动画与分页数据模型。

- 目标框架：`net462` / `net48` / `net8.0-windows`
- 当前版本：`1.6.6`
- 许可证：MIT

控件命名空间已映射到 WPF 默认命名空间（`http://schemas.microsoft.com/winfx/2006/xaml/presentation`），因此 `ButtonEXT`、`WindowEXT` 等可直接在 XAML 中使用，无需额外声明 `xmlns`。

## 特性

| 模块 | 说明 |
|---|---|
| 扩展控件 | Button / TextBox / ComboBox / DataGrid / ListView / TreeView / TabControl 等基础控件的样式与行为增强 |
| 组合控件 | `ComboDate`、`ComboTime`、`ComboMulti`、`ComboQuery`、`ComboTree`、`ComboView`、`CalendarEXT` |
| 指示控件 | `ProgressBarEXT`、`ProgressRound`、`ProgressBoard`、`Badge`、`TransitionControl` |
| 分页 | `DataPager` + `PagedCollectionView`，支持排序、过滤、分组与页切换 |
| 动态主题 | 运行时修改主题色、字体、字号，全部绑定自动跟随（`ThemeForeground` / `ThemeFontFamily` / `ThemeFontSize`） |
| 装饰层 | `PMethod.Notice` / `Toast` / `Hit` / `SlowIn` / `WaterAdorner` / `ProgressAsync` |
| 窗口 | `WindowEXT` 自定义标题栏窗体、`FunctionBar` 功能条、`MessageWindow` 提示窗、DPI 适配 |
| 虚拟键盘 | 全键盘 / 数字键盘（含独立宿主 `Paway.Keyboard`） |
| MVVM | `ViewModelBasePlus`、`DataGridPageModel<T>`、`AddWindowModel<T>`、`ViewModelLocator`、Messenger 消息 |
| 工具方法 | `PMethod`（文件对话框、模板导出、窗口定位、键值转换）、转换器与标记扩展、动画助手 |

## 项目结构

```
Paway.WPF/
├─ Paway.WPF/            控件库（控件、主题、转换器、工具方法）
│  ├─ Controls/          Extended / DataPager / Window / Progress / Keyboard / Custom
│  ├─ Method/            PMethod.*、PConfig、Converter、Helper、Internal
│  ├─ Resources/         各控件样式字典（Button.xaml、DataGrid.xaml …）
│  └─ Themes/            Paway.xaml（入口）、Generic.xaml（默认样式）
├─ Paway.Model/          MVVM 基类、通用页面/窗体、消息定义
├─ Paway.WPFTest/        示例与自测程序（net48，可直接运行）
├─ Paway.Keyboard/       虚拟键盘独立宿主
└─ builder/              nuspec、.NET Reactor 混淆工程、打包脚本
```

`Paway.WPF` 约 155 个源文件 / 3.5 万行，`Paway.Model` 约 41 个源文件 / 4 千行。

## 快速开始

### 1. 引用

```xml
<PackageReference Include="Paway.WPF" Version="1.6.6" />
<PackageReference Include="Paway.Model" Version="1.6.6" />
```

离线环境可直接引用仓库根目录下的 `Paway.WPF.1.6.6.nupkg` / `Paway.Model.1.6.6.nupkg`。

`Paway.Model` 已传递依赖 `Paway.WPF`：做 MVVM 开发时只引用 `Paway.Model` 即可，纯控件开发则直接引用 `Paway.WPF`。

### 2. 合并主题资源

在 `App.xaml` 中合并入口字典（内部会带上所有控件样式与默认颜色）：

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="/Paway.WPF;component/Themes/Paway.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

### 3. 主窗口

```xml
<WindowEXT x:Class="Demo.MainWindow"
           xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           Title="Demo" Height="600" Width="900"
           WindowStartupLocation="CenterScreen" TextPadding="120,0,0,0">
    <WindowEXT.FunctionBar>
        <WindowFunctionBar>
            <ButtonEXT Content="主页" IsLight="True" ItemBorder="0" Radius="0"
                       Command="{Binding HomeCommand}" />
        </WindowFunctionBar>
    </WindowEXT.FunctionBar>
    <!-- 内容区 -->
</WindowEXT>
```

`WindowEXT` 基于 `WindowChrome` 实现自定义标题栏：图标、标题、最小化 / 最大化 / 还原 / 关闭按钮、边框拖拽与缩放热区，并处理了最大化时的内边距。`FunctionBar` 放标题左侧内容，`FunctionBarRight` 放右侧操作区；`WindowStyle="None"` 时标题栏自动隐藏，可直接做无边框窗体。

### 4. 控件与分页

```xml
<DataGridEXT ItemsSource="{Binding ObList}" AutoGenerateColumns="False" />
<DataPager Source="{Binding PagedList}" PageSize="20" DockPanel.Dock="Bottom" />
```

`PagedCollectionView` 作为 `DataPager.Source` 的数据源，页大小、总条数、当前页由视图模型控制；`PageSize = 0` 表示不分页。

### 5. 提示与进度

```csharp
// 轻提示（3 秒后自动消失）
PMethod.Notice(this, "保存成功", ColorType.Success);

// 带遮罩的进度：action 在后台线程执行，完成后自动关闭遮罩
await PMethod.ProgressAsync(this, "正在加载…", adorner =>
{
    LoadData();
});

// 确认框
if (PMethod.AskYN(this, "确定删除该记录？")) { /* ... */ }
```

### 6. 运行时换肤

```csharp
PConfig.Color = Color.FromRgb(0x40, 0x9E, 0xFF);   // 主题色
PConfig.FontSize = 16;                              // 全局字号
PConfig.Background = Colors.White;                  // 背景色
```

`PConfig` 的 `Color / FontFamily / FontSize / Foreground / Background` 变更会通过弱事件广播到所有 `ThemeForeground`、`ThemeFontSize` 等绑定包装类型，不需要重启或重建界面。

### 7. MVVM

实体继承 `BaseOperateOnceInfo`（满足 `IOperateOnceInfo` / `IId` 约束）后，即可复用分页页面的基类：

```csharp
public class UserPageModel : DataGridPageModel<User>
{
    // 页面加载后调用：注入数据服务、初始数据与 DataGrid 实例，iPage 表示启用分页
    public void Load(IDataGridService service, DataGridEXT grid)
    {
        Init(service, service.Find<User>(), grid, iPage: true);
    }

    // 可选：自定义查询。基类默认实现为 server.Find<T>(sqlFilter)
    protected override List<User> Find() => server.Find<User>();
}
```

`DataGridPageModel<T>` 已内置刷新 / 新增 / 编辑 / 删除 / 导入 / 导出 / 搜索命令、缓存同步与分页联动，子类通常只需实现 `Find()`，或重写 `AddWindow()` 指定新增窗体。

视图模型通过 `ViewModelLocator` 暴露给 XAML：

```csharp
public class DemoLocator : ViewModelLocator
{
    public UserPageModel UserPage => GetModelInstance<UserPageModel>();
}
```

```xml
<ResourceDictionary>
    <local:DemoLocator x:Key="Locator" d:IsDataSource="True" />
</ResourceDictionary>
```

```xml
<Page DataContext="{Binding UserPage, Source={StaticResource Locator}}">
```

`ViewModelLocator` 基类已提供登录页、主题设置、通用输入窗、状态栏等模型的单例访问；模型间通信用 `WeakReferenceMessenger`（`LoadMessage`、`KeyMessage`、`StatuMessage` 等）。

## 常用 API

| 方法 | 用途 |
|---|---|
| `PMethod.Notice / Toast / Hit` | 轻提示、气泡、点击反馈 |
| `PMethod.ProgressAsync` | 带遮罩的异步进度 |
| `PMethod.CustomAdorner / ClearAdorner` | 自定义装饰层 |
| `PMethod.ShowWindow(parent, window)` | 带遮罩的模态子窗 |
| `PMethod.Show / Ask / AskYN / AskYNC` | 统一风格的提示与确认框 |
| `PMethod.GetTemplateXaml(control)` | 导出控件当前模板 XAML |
| `PMethod.OpenFile / SaveFile / OpenFolder` | 文件与目录对话框 |
| `PMethod.KeyToChar` | WPF `Key` 转字符（虚拟键盘用） |

## 构建

```bash
dotnet build Paway.WPF.sln -c Release
```

注意事项：

- **Release** 走 NuGet 包（`Paway.Helper` / `Paway.Utils` 2.8.2），可直接克隆构建。
- **Debug** 通过 `ProjectReference` 引用同级仓库 `..\..\Paway.Forms\Paway.Helper`、`..\..\Paway.Utils`；本地没有该仓库时请用 Release，或把这两个项目放到 `Paway.WPF` 的同级目录。
- 示例程序 `Paway.WPFTest`（输出名 `Paway.Test`）目标框架为 `net48`：用 VS 打开解决方案后把它设为启动项目，或直接运行 `bin\Release\Test\Paway.Test.exe`，可逐个查看全部控件效果。
- 版本号由根目录 `AssemblyVersion.cs` 统一管理（当前 `1.6.6.902`）。

### 打包

`builder.cmd` 依次执行：`GitVersion` 取版本 → `devenv` 重建 Release → `.NET Reactor` 混淆 → `nuget pack` 生成 `Paway.WPF` / `Paway.Model` 包。需要本机安装 Visual Studio、.NET Reactor 与 nuget CLI。

## 开发约定

- 源码保持 **C# 7.3** 兼容（`net462` 的默认语言版本）：三个目标框架共用一套源码，禁止使用 C# 8+ 语法（`switch` 表达式、`is not`、`??=`、文件级命名空间、`record`、`using` 声明、范围索引）。
- 不使用 `net462` 缺失的 API（`Math.Clamp`、`HashCode.Combine`、`Span<T>`、`string.Contains(char)` 等），改动需保证三框架均编译通过。
- 控件样式使用隐式样式（`<Style TargetType="{x:Type local:XxxEXT}">`），新增控件需在 `Resources/` 下新增样式字典，并在 `Themes/Generic.xaml` 中登记；`Themes/Paway.xaml` 是应用侧合并的入口。
- 高频路径（`OnRender`、`MeasureOverride`、鼠标回调）避免 LINQ、字符串拼接与未冻结的画刷/几何对象。

## 许可证

本项目采用 [MIT](https://opensource.org/licenses/MIT) 许可证，Copyright © 2020-2026 Tinn。

仓库：<https://github.com/tindream/Paway.WPF>
