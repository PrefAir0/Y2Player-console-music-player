using System;
using System.Collections.Generic;
using System.Text;
using static Y2Player.Library.FoldersAnalyzer.ScanPath;

namespace Y2Player.Library.Scanning
{
    internal class PathData
    {
        public string CurrentDirectory { get; set; } = string.Empty;

        public List<DirectoryItem> Folders { get; set; } = new();

        public List<DirectoryItem> Files { get; set; } = new();

        public List<DirectoryItem> AllItems => Folders.Concat(Files).ToList();  
    }
}
