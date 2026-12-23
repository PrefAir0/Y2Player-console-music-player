using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FoldersAnalyzer
{
    internal class DirectoryInterface
    {
        private readonly ScanPath scanner;

        public string FolderPath { get; set; }
        public string ActiveItem { get; private set; } = string.Empty;

        public ScanPath.PathData CurrentPathData { get; private set; }

        public DirectoryInterface(ScanPath scanner, string initialPath)
        {
            this.scanner = scanner;
            CurrentPathData = UpdateScanPath(initialPath);

            // Определение базового пути (папки из конфига)
            FolderPath = scanner.LibraryScanner().CurrentDirectory;
        }

        

        public ScanPath.PathData UpdateScanPath(string folderPath)
        {

            CurrentPathData = scanner.LibraryScanner(folderPath);

            var firstFolder = CurrentPathData.Folders.FirstOrDefault();

            ActiveItem = firstFolder != null
                ? Path.GetFileName(firstFolder)
                : string.Empty;

            Console.WriteLine("Active Item: " + ActiveItem);

            Console.WriteLine("Current Directory " + folderPath);
            FolderPath = folderPath;


            return CurrentPathData;
        }


        public void OpenFolder(string? folderName = null)
        {
            folderName ??= ActiveItem;


            if (string.IsNullOrEmpty(folderName))
            {
                return;
            }


            FolderPath = Path.Combine(FolderPath ,folderName);


            Console.WriteLine("Folder Name: " + folderName);
            Console.WriteLine("Await Directory " + FolderPath);


            //Console.WriteLine("Дирректория до " + scanner.LibraryScanner(FolderPath).CurrentDirectory);
            //scanner.LibraryScanner(FolderPath).CurrentDirectory = FolderPath;

            //Console.WriteLine("Дирректория после " + scanner.LibraryScanner(FolderPath).CurrentDirectory);

            UpdateScanPath(FolderPath);
        }

        public void ExitFolder()
        {
            
            string? parentDirectory = Directory.GetParent(FolderPath)?.FullName;

            if(parentDirectory == null)
            {
                Console.WriteLine("No parent directory found.");
                return;
            }

            Console.WriteLine("Parent Directory: " + parentDirectory);

            UpdateScanPath(parentDirectory);
        }

        //public DirectoryData { get; } = new UpdateScanPath();

    }

}
