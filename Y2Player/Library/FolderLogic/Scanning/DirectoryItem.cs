using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FolderLogic.Scanning
{
    internal class DirectoryItem
    {
        public string Name { get; set; }
        public string Path { get; set; }

        public bool IsFolder { get; set; }

        public DirectoryItem(string path, bool isFolder)
        {
            Name = System.IO.Path.GetFileName(path);
            Path = path;
            IsFolder = isFolder;
        }
    }
}
