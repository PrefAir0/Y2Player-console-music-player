using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using TextMateSharp.Internal.Parser;

namespace Y2Player.Library.FolderLogic.Scanning
{
    internal class ScanPath
    {
        private readonly string? CurrentDirectory;

        //public ScanPath(string currentDirectory)
        //{

        //    CurrentDirectory = currentDirectory;
        //}

        public PathData LibraryScanner(string? folderPath = null)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path is empty.");

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(
                    $"Directory not found: {folderPath}"
                );
            

            folderPath ??= CurrentDirectory;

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

        


    }
    
}
