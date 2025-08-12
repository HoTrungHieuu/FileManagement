using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.ViewModel
{
    public class FileView
    {
        public string? Id {  get; set; }
        public string? Name { get; set; }
        public DateTime LastModified { get; set; }
        public bool IsFile {  get; set; }
        public string? Direction {  get; set; }
        public string? FileExtension { get; set; }
        public string? Size { get; set; }
        public List<FileView> ChildFiles { get; set; }

        public static string CovertSize(long byteFile)
        {
            long KB = byteFile/ 1024;
            byteFile = byteFile - KB * 1024;
            long MB = KB / 1024;
            KB = KB - MB * 1024;
            long GB = MB / 1024;
            MB = MB - GB * 1024;
            if (GB > 0) return GB.ToString() + " GB";
            else if (MB > 0) return MB.ToString() + " MB";
            else if (KB > 0) return KB.ToString() + " KB";
            else return byteFile + " byte";
        }
    }
}
