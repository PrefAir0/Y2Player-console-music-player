using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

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

            //if (!Directory.Exists(folderPath))
            //{
            //    throw new DirectoryNotFoundException(
            //        $"Directory not found: {folderPath}"
            //    );
            //}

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
                .ToList();

            var files = musicFormats
                .SelectMany(format => Directory.EnumerateFiles(
                    folderPath,
                    format,
                    searchOptions
                ))
                .OrderBy(Path.GetFileName)
                .ToList();

            return new PathData
            {
                CurrentDirectory = folderPath,
                Folders = folders,
                Files = files
            };
        }

        public class PathData
        {
            public string CurrentDirectory { get; set; } = string.Empty;

            public List<string> Folders { get; set; } = new();

            public List<string> Files { get; set; } = new();
        }
    }
    
}
