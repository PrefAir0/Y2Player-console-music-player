using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FoldersAnalyzer
{
    internal class DirectoryInterface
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


            if (string.IsNullOrEmpty(folderName))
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

}
