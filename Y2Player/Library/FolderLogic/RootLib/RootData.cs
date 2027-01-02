using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FolderLogic.RootLib
{
    internal class RootData
    {
        public string CurrentRoot { get; set; } = string.Empty;

        public List<RootItem> RootFolders { get; set; } = new();
    }
}
