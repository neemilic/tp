using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_tp
{
    public interface IFile
    {
        string Read(string name);
    }
    public class SpecFile : IFile
    {
        public int Reads = 0;

        private Dictionary<string, string> _files = 
            new Dictionary<string, string>()
        {
            { "file1", "First file content" },
            { "file2", "Second file content" }
        };

        public string Read(string name)
        {
            Reads++;
            return _files[name];
        }
    }
    public class FileProxy : IFile
    {
        private IFile _specfile;
        private Dictionary<string, string> _cache = new Dictionary<string, string>();
        public FileProxy(IFile specfile)
        {
            _specfile = specfile;
        }
        public string Read(string name)
        {
            if (!_cache.ContainsKey(name))
            {
                string content = _specfile.Read(name);
                _cache[name] = content;
            }

            return _cache[name];
        }

    }
}
