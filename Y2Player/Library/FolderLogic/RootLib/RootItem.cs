using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FolderLogic.RootLib
{
    internal class RootItem
    {
        public string Name { get; set; }
        public string Path { get; set; }

        public RootItem(string path)
        {
            Name = System.IO.Path.GetFileName(path);
            Path = path;
        }
    }
}
