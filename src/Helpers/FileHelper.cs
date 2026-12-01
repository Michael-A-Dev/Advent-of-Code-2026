using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Advent_of_Code_2026.Helpers
{
    internal class FileHelper
    {
        public static string[] ReadFile(string fileName)
        {
            var folderPrefix = Path.Combine(AppContext.BaseDirectory, "Inputs");
            return File.ReadAllLines(Path.Combine(folderPrefix, fileName));
        }
    }
}
