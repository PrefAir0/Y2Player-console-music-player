using System;
using System.Collections.Generic;
using System.Text;
using Y2Player.Library.FoldersAnalyzer;
using Y2Player.Library.Playback;
using Y2Player.Library.Scanning;

namespace Y2Player.Library.Navigaator
{
    internal class DirectoryNavigator
    {
        private readonly ScanPath scanner;

        public int CurrentIndex { get; private set; } = 0;

        public PathData CurrentPathData { get; private set; }

        public DirectoryNavigator(ScanPath scanner, string initialPath)
        {
            this.scanner = scanner;
            CurrentPathData = UpdateScanPath(initialPath);

        }

        public DirectoryItem? SelectedItem { get
            {
                var items = CurrentPathData.AllItems;
                return CurrentIndex >= 0 && CurrentIndex < items.Count ? items[CurrentIndex] : null;
            } 
        }


        public PathData UpdateScanPath(string? folderPath)
        {
            CurrentPathData = scanner.LibraryScanner(folderPath);

            CurrentIndex = 0;
            // Отладочный код (потом можно удалять всю конструкцию First folder)
            var firstFolder = CurrentPathData.AllItems.FirstOrDefault();
            Console.WriteLine(firstFolder);

            if (firstFolder == null)
            {
                Console.WriteLine("Эта папка пуста");
                //CurrentPathData.AllItems[CurrentIndex].Name = null;
                return CurrentPathData;
            }
            else
            {
                //ActiveItem = firstFolder;

                Console.WriteLine("Active Item: " + CurrentPathData.AllItems[CurrentIndex]);

                foreach (DirectoryItem Item in CurrentPathData.AllItems)
                    Console.WriteLine("item: " + Item.Path);

                Console.WriteLine("Current Directory " + folderPath);
            }

            return CurrentPathData;
        }


        public DirectoryItem? InteractItem(DirectoryItem? item = null)
        {

            var taraget = item ?? SelectedItem;

            if (taraget is null) return null;

            // Возращает null если это папка и открывает её
            if (taraget.IsFolder)
            {
                UpdateScanPath(taraget.Path);
                return null;
            }

            return taraget;
            // Console.WriteLine("Folder Name: " + item);
            // Console.WriteLine("Await Directory " + CurrentPathData.CurrentDirectory);
            
        }

        public void ExitFolder()
        {
            // TODO Позже необходимо при выходе из директории указанной в конфиге открывать HUB со всеми добавленными ссылками
            var exitedPath = CurrentPathData.CurrentDirectory;
            var parent = Directory.GetParent(CurrentPathData.CurrentDirectory)?.FullName;

            if (parent is null)
            {
                // TODO: открыть HUB
                return;
            }

            UpdateScanPath(parent);

            CurrentIndex = (CurrentPathData.AllItems.FindIndex(x => x.Path == exitedPath));
        }



        public void MoveUp()
        {

            if (CurrentIndex <= 0)
            {
                Console.WriteLine("Верх списка");
                return;
            }

            CurrentIndex = CurrentIndex - 1;

            Console.WriteLine("Count in folders: " + CurrentPathData.AllItems.Count);
            Console.WriteLine("Current Index: " + CurrentIndex);
        }

        public void MoveDown()
        {

            Console.WriteLine("Count in folders: " + CurrentPathData.AllItems.Count);


            if (CurrentIndex >= CurrentPathData.AllItems.Count - 1)
            {
                Console.WriteLine("Низ списка");
                return;
            }

            CurrentIndex++;

            Console.WriteLine("Current Index: " + CurrentIndex);

            //ActiveItem = CurrentPathData.AllItems[CurrentIndex];
        }
    }

}
