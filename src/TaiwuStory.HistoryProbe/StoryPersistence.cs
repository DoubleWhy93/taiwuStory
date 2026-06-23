using System;
using System.IO;
using System.Text;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class StoryRepository
    {
        private readonly string _modRoot;

        public StoryRepository(string modRoot)
        {
            _modRoot = modRoot ?? throw new ArgumentNullException(nameof(modRoot));
        }

        public string GetPath(int archiveId, int characterId)
        {
            return Path.Combine(_modRoot, "Stories", archiveId.ToString(), characterId + ".json");
        }

        public bool TryReadJson(int archiveId, int characterId, out string json)
        {
            string path = GetPath(archiveId, characterId);
            if (!File.Exists(path))
            {
                json = null;
                return false;
            }

            json = File.ReadAllText(path, Encoding.UTF8);
            return true;
        }

        public void SaveJson(
            int archiveId,
            int characterId,
            string json,
            Action<string, string> replace = null)
        {
            string target = GetPath(archiveId, characterId);
            string directory = Path.GetDirectoryName(target);
            Directory.CreateDirectory(directory);
            string temporary = target + ".tmp." + Guid.NewGuid().ToString("N");

            try
            {
                File.WriteAllText(temporary, json ?? string.Empty, new UTF8Encoding(false));
                (replace ?? ReplaceFile)(temporary, target);
            }
            finally
            {
                if (File.Exists(temporary))
                {
                    File.Delete(temporary);
                }
            }
        }

        private static void ReplaceFile(string temporary, string target)
        {
            if (File.Exists(target))
            {
                string backup = target + ".bak." + Guid.NewGuid().ToString("N");
                try
                {
                    File.Replace(temporary, target, backup);
                }
                finally
                {
                    if (File.Exists(backup))
                    {
                        File.Delete(backup);
                    }
                }
            }
            else
            {
                File.Move(temporary, target);
            }
        }
    }
}
