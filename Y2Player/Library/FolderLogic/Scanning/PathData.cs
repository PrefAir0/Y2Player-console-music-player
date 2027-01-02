using System;
using System.Collections.Generic;
using System.Text;
using static Y2Player.Library.FolderLogic.Scanning.ScanPath;

namespace Y2Player.Library.FolderLogic.Scanning
{
    internal class PathData
    {
        public string CurrentDirectory { get; set; } = string.Empty;

        public List<DirectoryItem> Folders { get; set; } = new();

        public List<DirectoryItem> Files { get; set; } = new();

        public List<DirectoryItem> AllItems => Folders.Concat(Files).ToList();  
    }
}
