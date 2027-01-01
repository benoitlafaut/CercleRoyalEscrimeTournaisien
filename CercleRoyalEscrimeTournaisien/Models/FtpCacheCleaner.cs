using System;
using System.IO;
using System.Threading;
public static class FtpCacheCleaner
{
    private static int _isRunning;

    public static int PurgeOlderThan(string cacheFolderPath, TimeSpan maxAge)
    {
        if (string.IsNullOrWhiteSpace(cacheFolderPath) || !Directory.Exists(cacheFolderPath))
            return 0;

        if (Interlocked.Exchange(ref _isRunning, 1) == 1)
            return 0;

        var deletedCount = 0;
        var cutoffUtc = DateTime.UtcNow - maxAge;

        try
        {
            foreach (var filePath in Directory.EnumerateFiles(cacheFolderPath, "*", SearchOption.AllDirectories))
            {
                try
                {
                    var info = new FileInfo(filePath);
                    if (info.LastWriteTimeUtc < cutoffUtc)
                    {
                        File.Delete(filePath);
                        deletedCount++;
                    }
                }
                catch (IOException) { /* Fichier en cours d'utilisation par IIS */ }
                catch (UnauthorizedAccessException) { /* Droits insuffisants */ }
            }
        }
        finally
        {
            Interlocked.Exchange(ref _isRunning, 0);
        }

        return deletedCount;
    }
}