using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using TextMateSharp.Internal.Parser;

namespace Y2Player.Library.FoldersAnalyzer
{
    internal class ScanPath
    {
        private readonly string currentDirectory;

        public ScanPath(IConfiguration config)
        {
            currentDirectory = config.GetValue<string>("LibraryPath")
                ?? string.Empty;
        }

        public PathData LibraryScanner(string? folderPath = null)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path is empty.");

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(
                    $"Directory not found: {folderPath}"
                );

            folderPath ??= currentDirectory;

            string[] musicFormats =
            {
                "*.mp3", "*.wav", "*.flac",
                "*.aac", "*.ogg", "*.wma"
            };

            var searchOptions = new EnumerationOptions
            {
                IgnoreInaccessible = true,
                MatchCasing = MatchCasing.CaseInsensitive
            };

            var folders = Directory
                .EnumerateDirectories(folderPath, "*", searchOptions)
                .OrderBy(Path.GetFileName)
                .Select(folder =>new DirectoryItem(folder, true))
                .ToList();

            var files = musicFormats
                .SelectMany(format => Directory.EnumerateFiles(
                    folderPath,
                    format,
                    searchOptions
                ))
                .OrderBy(Path.GetFileName)
                .Select(file => new DirectoryItem(file, false))
                .ToList();


            return new PathData
            {
                CurrentDirectory = folderPath,
                Folders = folders,
                Files = files,
            };
        }

        public class PathData
        {
            public string CurrentDirectory { get; set; } = string.Empty;

            public List<DirectoryItem> Folders { get; set; } = new();

            public List<DirectoryItem> Files { get; set; } = new();

            public List<DirectoryItem> AllItems => Folders.Concat(Files).ToList();


        }


        public class DirectoryItem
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
    
}
