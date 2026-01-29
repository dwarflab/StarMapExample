using System;
using System.IO;
using System.IO.Compression;
using Avalonia.Platform;

namespace StarMapExample.Utils
{
    public static class SkyDataInitializer
    {
        public static string SkyDataPath { get; private set; } = string.Empty;

        public static void Initialize()
        {
            if (OperatingSystem.IsAndroid())
            {
                string personalFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
                SkyDataPath = Path.Combine(personalFolder, "skydata");
            }
            else
            {
                SkyDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "skydata");
            }

            if (!Directory.Exists(SkyDataPath))
            {
                try
                {
                    Uri uri = new Uri("avares://StarMapExample/Assets/skydata.zip");
                    if (AssetLoader.Exists(uri))
                    {
                        using var stream = AssetLoader.Open(uri);
                        using var archive = new ZipArchive(stream);
                        
                        // Check if the zip contains a root folder "skydata"
                        bool hasRootSkyData = false;
                        foreach(var entry in archive.Entries)
                        {
                             if (entry.FullName.StartsWith("skydata/", StringComparison.OrdinalIgnoreCase))
                             {
                                 hasRootSkyData = true;
                                 break;
                             }
                        }

                        string extractPath = hasRootSkyData ? Path.GetDirectoryName(SkyDataPath)! : SkyDataPath;
                        
                        if (!Directory.Exists(extractPath))
                        {
                            Directory.CreateDirectory(extractPath);
                        }

                        archive.ExtractToDirectory(extractPath);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to extract skydata: {ex}");
                }
            }
        }
    }
}
