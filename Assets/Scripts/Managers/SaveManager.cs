using System;
using System.IO;

namespace Steppe
{
    // Unity supplies JsonUtility. The console tests exercise the same disk operations without Unity.
    public sealed class SaveManager
    {
        readonly string path, backup;
        readonly Func<PlayerProgress,string> encode;
        readonly Func<string,PlayerProgress> decode;
        public bool Recovered { get; private set; }
        public bool NewAfterCorruption { get; private set; }
        public bool ReadOnly { get; private set; }
        public string Error { get; private set; }

        public SaveManager(string folder,Func<PlayerProgress,string> encode,Func<string,PlayerProgress> decode)
        {
            path=Path.Combine(folder,"progress.json");
            backup=path+".bak";
            this.encode=encode;
            this.decode=decode;
        }

        PlayerProgress Read(string file)
        {
            if (!File.Exists(file)) return null;
            string json=File.ReadAllText(file);
            PlayerProgress data;
            try { data=decode(json); }
            catch (ArgumentException) { return null; }
            catch (FormatException) { return null; }
            if (data==null) return null;
            if (data.version>PlayerProgress.Version)
            {
                ReadOnly=true;
                Error="Save belongs to a newer game version.";
                return null;
            }
            return data.Valid ? data : null;
        }

        public PlayerProgress Load(int[] defaults)
        {
            var fresh=PlayerProgress.Create(defaults);
            try
            {
                var data=Read(path);
                if (data!=null || ReadOnly) return data ?? fresh;
                data=Read(backup);
                if (ReadOnly) return fresh;
                Recovered=data!=null;
                NewAfterCorruption=!Recovered && (File.Exists(path) || File.Exists(backup));
                // Preserve broken files for diagnosis and never rotate one onto a good backup.
                if (File.Exists(path)) File.Move(path,path+".broken-"+Guid.NewGuid().ToString("N"));
                if (data==null && File.Exists(backup))
                    File.Move(backup,backup+".broken-"+Guid.NewGuid().ToString("N"));
                Save(data ?? fresh);
                return data ?? fresh;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Error=e.Message;
                ReadOnly=true;
                return fresh;
            }
        }

        public bool Save(PlayerProgress data)
        {
            if (ReadOnly) return false;
            if (data==null || !data.Valid) { Error="Invalid save data."; return false; }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temp=path+".tmp";
                File.WriteAllText(temp,encode(data));
                if (File.Exists(path)) File.Replace(temp,path,backup);
                else
                {
                    File.Move(temp,path);
                    if (!File.Exists(backup)) File.Copy(path,backup);
                }
                Error=null;
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                Error=e.Message;
                return false;
            }
        }
    }
}
