using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FoldersAnalyzer
{
    internal class DirectoryInterface
    {
        private readonly ScanPath scanner;

        public string ItemPath { get; set; }
        public ScanPath.DirectoryItem ActiveItem { get; private set; }

        public int CurrentIndex { get; private set; } = 0;

        public ScanPath.PathData CurrentPathData { get; private set; }

        public DirectoryInterface(ScanPath scanner, string initialPath)
        {
            this.scanner = scanner;
            CurrentPathData = UpdateScanPath(initialPath);

            // Определение базового пути (папки из конфига)
            ItemPath = scanner.LibraryScanner(initialPath).CurrentDirectory;
        }

        

        public ScanPath.PathData UpdateScanPath(string folderPath)
        {

            ItemPath = folderPath;

            CurrentPathData = scanner.LibraryScanner(folderPath);
            

            var firstFolder = CurrentPathData.AllItems.FirstOrDefault();
            //CurrentIndex = firstFolder != null ? 0 : -1;
            Console.WriteLine(firstFolder);
            //Console.WriteLine(firstFolder);

            if (firstFolder == null)
            {
                Console.WriteLine("Эта папка пуста");
                return CurrentPathData;
                
            }
            else
            {
                ActiveItem = firstFolder;

                Console.WriteLine("Active Item: " + ActiveItem.Name);

                foreach (ScanPath.DirectoryItem AllItems in CurrentPathData.AllItems)
                    Console.WriteLine("item: " + AllItems.Path);

                Console.WriteLine("Current Directory " + folderPath);
            }


            

            
            

            

            return CurrentPathData;
        }


        public void InteractItem(ScanPath.DirectoryItem? item = null)
        {


            //ItemName ??= ActiveItem;

            if(item == null)
            {
                item = CurrentPathData.AllItems.FirstOrDefault(x => x.Name == ActiveItem.Name);
            }

            
            if(item == null || !item.IsFolder)
            {
                return;
            }

            ItemPath = item.Path;

            Console.WriteLine("Folder Name: " + item);
            Console.WriteLine("Await Directory " + ItemPath);


            
            //Console.WriteLine("Дирректория до " + scanner.LibraryScanner(FolderPath).CurrentDirectory);
            //scanner.LibraryScanner(FolderPath).CurrentDirectory = FolderPath;

            //Console.WriteLine("Дирректория после " + scanner.LibraryScanner(FolderPath).CurrentDirectory);

            UpdateScanPath(ItemPath);
        }

        public void ExitFolder()
        {
            
            string? parentDirectory = Directory.GetParent(ItemPath)?.FullName;

            if(parentDirectory == null)
            {
                Console.WriteLine("No parent directory found.");
                return;
            }

            Console.WriteLine("Parent Directory: " + parentDirectory);

            UpdateScanPath(parentDirectory);
        }


        public void MoveUp()
        {

            if (CurrentPathData.AllItems.Count == 0)
            {
                Console.WriteLine("В папке нет предметов");
                return;
            }

            CurrentIndex = CurrentPathData.AllItems.FindIndex(
               folder => folder.Name == ActiveItem.Name
            );


            Console.WriteLine("Count in folders: " + CurrentPathData.AllItems.Count);
            Console.WriteLine("Current Index: " + CurrentIndex);


            if (CurrentIndex <= 0)
            {
                Console.WriteLine("Верх списка");
                return;
            }

            CurrentIndex = CurrentIndex - 1;

            ActiveItem = CurrentPathData.AllItems[CurrentIndex];
        }


        public void MoveDown()
        {


            if (CurrentPathData.AllItems.Count == 0)
            {
                Console.WriteLine("В папке нет предметов");
                return;
            }


            CurrentIndex = CurrentPathData.AllItems.FindIndex(
                item => item.Name == ActiveItem.Name
            );
          
            Console.WriteLine("Count in folders: " + CurrentPathData.AllItems.Count);


            if (CurrentIndex >= CurrentPathData.AllItems.Count - 1)
            {
                Console.WriteLine("Верх списка");
                return;
            }

            CurrentIndex++;

            Console.WriteLine("Current Index: " + CurrentIndex);

            ActiveItem = CurrentPathData.AllItems[CurrentIndex];
        }
    }

}
