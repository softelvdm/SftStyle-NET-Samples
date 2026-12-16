# SftStyle/NET Samples

C# and VB.NET sample projects for **SftStyle/NET 3.0**, which shows the forms of a Windows Forms application in dark mode or with the colors of the Windows contrast theme, on .NET 10 and the .NET Framework, and adds a message box, a task dialog, a color dialog and a slider that follow the same mode.

![The SftStyle/NET DemoSample in dark mode](images/sftstyle-net.png)

**[Product page and free trial](https://softelvdm.com/Store/Product-Detail/Name/SftStyle%20NET%203%200?ProductId=3142)** · **[Documentation](https://softelvdm.com/Documentation/SftStyle%20NET%203%200)**

## What SftStyle/NET does

- One `SftStyle` component on the main form styles every form of the application, those that are open and those created later
- Dark mode and high contrast Off, On or following the Windows settings, with open forms switching when the Windows setting changes
- Colors the application set itself stay; system colors are translated, and a switch back to light restores every color
- Title bars, menus, tool strips, scroll bars and the standard Windows Forms controls in dark colors, on the .NET Framework as well as on .NET 10
- `SftMessageBox` with every overload of the Windows Forms MessageBox, so a message box changes by its class name
- `SftTaskDialog` with the classes and members of the Windows Forms TaskDialog, also on the .NET Framework
- `SftColorDialog` with the properties of the Windows Forms ColorDialog, plus RGB, HSV and hexadecimal fields, alpha and a screen color picker
- `SftSlider` with the main properties and events of the TrackBar, a range with two thumbs, custom ticks and labels, and three looks
- Per-Monitor v2 DPI and UI Automation for screen readers
- .NET 10 (or later) and .NET Framework 4.7 (or later), Visual Studio 2019 or later
- Applications you build with SftStyle/NET ship royalty-free

## Samples

| Sample | C# | VB.NET | Shows |
| --- | --- | --- | --- |
| DemoSample | [CSharp/DemoSample](CSharp/DemoSample) | [VB/DemoSample](VB/DemoSample) | Standard controls, a slider and a range slider, and buttons that open the message box, a task dialog and the color dialog, with options that change dark mode, high contrast and the look of the sliders |
| EventViewer | [CSharp/EventViewer](CSharp/EventViewer) | [VB/EventViewer](VB/EventViewer) | The events of the SftStyle component, of the sliders, of a task dialog page and of the color dialog, and the `Styling` event leaving a control as it is |

The documentation's [Samples](https://softelvdm.com/Documentation/SftStyle%20NET%203%200/Topic/g_samples) topic has a page for each sample.

## Building the samples

1. Install SftStyle/NET from the [product page](https://softelvdm.com/Store/Product-Detail/Name/SftStyle%20NET%203%200?ProductId=3142); the free trial works. Setup installs the component in `C:\Program Files (x86)\Softelvdm\SftStyle NET 3.0\Bin`, where the sample projects look for it.
2. Open a sample's `.sln` file in Visual Studio and run it.

If SftStyle/NET is installed in another folder, set the `SftStyleNETBin` environment variable to its `Bin` folder, or change the default in `Directory.Build.props`.

The samples are .NET Framework 4.8 projects. A .NET 10 project references the `Softelvdm.SftStyleNET` NuGet package that Setup installs, as described in [Using SftStyle/NET with .NET 10](https://softelvdm.com/Documentation/SftStyle%20NET%203%200/Topic/g_dotnet10).

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the SftStyle/NET documentation through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt).

## License

The sample code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. SftStyle/NET itself is commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
