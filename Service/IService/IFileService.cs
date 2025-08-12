using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.IService
{
    public interface IFileService
    {
        public ServiceResult GetDirection(string rootPath);
        public ServiceResult Copy(string id, string destinationFolder);
        public ServiceResult Move(string id, string destinationFolder);
        public ServiceResult Delete(string id);
        public ServiceResult SearchFile(string name, string extention);
    }
}
