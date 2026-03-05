using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceStation
{
    public class StationLog : IDisposable
    {
        private StreamWriter _writer;
        private bool _disposed = false;

        public StationLog(string filePath)
        {
            _writer = new StreamWriter(filePath, append: true);
            Console.WriteLine($"[Log] Log file opened: {filePath}");
        }

        public void Write(string message)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            _writer.WriteLine(entry);
            Console.WriteLine($"[Log] {entry}");
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _writer.Flush();
                _writer.Close();
                _disposed = true;
                Console.WriteLine("[Log] Log file closed and saved.");
            }
        }
    }
}
