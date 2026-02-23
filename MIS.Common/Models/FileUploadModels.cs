using System;

namespace MIS.Common.Models
{
    public enum FileState
    {
        Attached = 0,
        Added = 1,
        Modified = 2,
        Deleted = 3
    }

    public class FilePayload
    {
        public string? Filename { get; set; }
        public string? Base64 { get; set; }
        public FileState State { get; set; }
    }
}
