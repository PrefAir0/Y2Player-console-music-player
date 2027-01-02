
using Spectre.Console;
using System.IO.Abstractions;
using System.Runtime.CompilerServices;
using System.Timers;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.Configuration;
using TagLib.Ape;
using System.Security.Cryptography.X509Certificates;
using Y2Player.Library.FolderLogic.Scanning;
using Onigwrap;
using Y2Player.Library.Navigaator;
using Y2Player.Library.FolderLogic.RootLib;



var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("config.json", optional: false, reloadOnChange: true)
    .Build();

DirectoryNavigator directoryNavigator = new DirectoryNavigator(config); 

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
        directoryNavigator.MoveUp();

    if (keyInfo.Key == ConsoleKey.DownArrow)
        directoryNavigator.MoveDown();

    if (keyInfo.Key == ConsoleKey.Enter)
        directoryNavigator.InteractItem();

    if (keyInfo.Key == ConsoleKey.Backspace)
        directoryNavigator.ExitFolder();
}

