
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



var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("config.json", optional: false, reloadOnChange: true)
    .Build();





DirectoryInterface directoryInterface = new DirectoryInterface(new ScanPath(config), config.GetValue<string>("LibraryPath") ?? string.Empty); 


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

void OpenFolder()
{
    Console.WriteLine("Interact");
    directoryInterface.OpenFolder(null);
}

void ExitFolder()
{
    
    //UpdateScanPath(Path.Combine(currentDirectory));

}

while (true)
{
    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

    if (keyInfo.Key == ConsoleKey.UpArrow)
        break;

    if (keyInfo.Key == ConsoleKey.DownArrow)
        break;

    if (keyInfo.Key == ConsoleKey.Enter)
        OpenFolder();

    if (keyInfo.Key == ConsoleKey.Backspace)
        ExitFolder();


    
}


class DirectoryInterface
{
    private readonly ScanPath scanner;

    
    public string ActiveItem { get; private set; } = string.Empty;

    public ScanPath.PathData CurrentPathData { get; private set; }

    public DirectoryInterface(ScanPath scanner, string initialPath)
    {
        this.scanner = scanner;
        CurrentPathData = UpdateScanPath(initialPath);
    }

    //string folderPath { get; set; } = string.Empty;


    public ScanPath.PathData UpdateScanPath(string folderPath)
    {

        ScanPath.PathData pathData = scanner.LibraryScanner(folderPath);

        //foreach (var folder in PathData.Folders)
        //{
        //    Console.WriteLine("Папка: " + Path.GetFileName(folder));
        //}

        //foreach (var file in PathData.Files)
        //{
        //    Console.WriteLine("Файл:" + Path.GetFileName(file));
        //}

        this.ActiveItem = Path.GetFileName(pathData.Folders.First()) ?? string.Empty;

        Console.WriteLine("Active Item: " + ActiveItem);

        Console.WriteLine("Current Directory " + folderPath);

        return pathData;
    }

    
    public void OpenFolder(string? folderName)
    {
        folderName ??= ActiveItem;


        if(string.IsNullOrEmpty(folderName))
        {
            return;
        }
        


        string folderPath = Path.Combine(scanner.LibraryScanner().CurrentDirectory, folderName);
        //ScanPath.PathData pathData = scanner.LibraryScanner(folderPath);


        Console.WriteLine("Folder Name" + folderName);
        Console.WriteLine("Await Directory" + Path.Combine(scanner.LibraryScanner().CurrentDirectory, folderName));
        Console.WriteLine("Current Directory " + folderPath);

        UpdateScanPath(folderPath);
    }

    //public DirectoryData { get; } = new UpdateScanPath();

}

