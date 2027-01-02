using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Y2Player.Library.FolderLogic.RootLib
{
    internal class RootPathData
    {
        public RootItem[]? AllRoots {get; private set;}
        public int rootIndex { get; set; } = 0;

        public bool exited { get; set; } = false;

        public RootPathData(IConfiguration config)
        {
            AllRoots = config.GetValue<RootItem[]>("LibraryPath") ?? null;
            Console.WriteLine(AllRoots);
        }

        public RootData ScanRoot()
        {
            if(AllRoots is null)
            {
                throw new InvalidOperationException("Пути в конфиге не заданы");
            }

            List<RootItem> rootFolders = AllRoots.OrderBy(r => r.Name).ToList();

            return new RootData
            {
                RootFolders = rootFolders
            };
        }
    }
}
