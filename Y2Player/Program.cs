
using Spectre.Console;
using System.IO.Abstractions;
using System.Runtime.CompilerServices;
using System.Timers;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.Configuration;
using TagLib.Ape;
using System.Security.Cryptography.X509Certificates;
using Y2Player.Library.FoldersAnalyzer;
using Onigwrap;
using Y2Player.Library.Navigaator;



var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("config.json", optional: false, reloadOnChange: true)
    .Build();





DirectoryNavigator directoryInterface = new DirectoryNavigator(new ScanPath(config), config.GetValue<string>("LibraryPath") ?? string.Empty); 


void Sructure()
{
    // Строим структуру
    var layout = new Layout("Root")
        .SplitRows(
            new Layout("Header")
                .MinimumSize(2)
                .Ratio(1)
                .SplitColumns(
                    new Layout("Logo").Update(new Markup("Y2Player"))
                ),
            new Layout("Main")
                .Ratio(15)
                .SplitColumns(
                    new Layout("Player"),

                    new Layout("Folder")
                ),
            new Layout("Footer")
                .Ratio(1)
                .SplitColumns(
                )
        );

    AnsiConsole.Write(layout);
}
Sructure();




//UpdateScanPath(config.GetValue<string>("LibraryPath") ?? string.Empty);

while (true)
{
    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

    if (keyInfo.Key == ConsoleKey.UpArrow)
        directoryInterface.MoveUp();

    if (keyInfo.Key == ConsoleKey.DownArrow)
        directoryInterface.MoveDown();

    if (keyInfo.Key == ConsoleKey.Enter)
        directoryInterface.InteractItem();

    if (keyInfo.Key == ConsoleKey.Backspace)
        directoryInterface.ExitFolder();
}

