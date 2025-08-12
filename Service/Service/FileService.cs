using DAO;
using DAO.ViewModel;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class FileService : IFileService
    {
        public ServiceResult GetDirection(string rootPath)
        {
            try
            {
                var listFile = LoadDirection(rootPath, "");
                ListData.FileDataList = listFile;
                return new ServiceResult
                {
                    Status = 200,
                    Message = "List",
                    Data = listFile
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Status = 501,
                    Message = ex.ToString(),
                };
            }
        }
        public ServiceResult Copy(string id, string destinationFolder)
        {
            try
            {
                var file = FindId(id,ListData.FileDataList);
                bool isSuccess = false;
                if (file.IsFile)
                {
                    isSuccess = CopyFile(file.Direction, destinationFolder);
                }
                else
                {
                    isSuccess = CopyFolder(file.Direction, destinationFolder + $"//{file.Name}");
                }
                if (isSuccess)
                {
                    return new ServiceResult
                    {
                        Status = 200,
                        Message = "Success",
                    };
                }
                else
                {
                    return new ServiceResult
                    {
                        Status = 400,
                        Message = "Fail",
                    };
                }
                
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Status = 501,
                    Message = ex.ToString(),
                };
            }
        }
        public ServiceResult Move(string id, string destinationFolder)
        {
            try
            {
                var file = FindId(id, ListData.FileDataList);
                bool isSuccess = false;
                if (file.IsFile)
                {
                    isSuccess = MoveFile(file.Direction, destinationFolder);
                }
                else
                {
                    isSuccess = MoveFolder(file.Direction, destinationFolder + $"//{file.Name}");
                }
                if (isSuccess)
                {
                    return new ServiceResult
                    {
                        Status = 200,
                        Message = "Success",
                    };
                }
                else
                {
                    return new ServiceResult
                    {
                        Status = 400,
                        Message = "Fail",
                    };
                }

            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Status = 501,
                    Message = ex.ToString(),
                };
            }
        }
        public ServiceResult Delete(string id)
        {
            try
            {
                var file = FindId(id, ListData.FileDataList);
                bool isSuccess = false;
                if (file.IsFile)
                {
                    isSuccess = DeleteFile(file.Direction);
                }
                else
                {
                    isSuccess = DeleteFolder(file.Direction);
                }
                if (isSuccess)
                {
                    return new ServiceResult
                    {
                        Status = 200,
                        Message = "Success",
                    };
                }
                else
                {
                    return new ServiceResult
                    {
                        Status = 400,
                        Message = "Fail",
                    };
                }

            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Status = 501,
                    Message = ex.ToString(),
                };
            }
        }
        public ServiceResult SearchFile(string name, string extention)
        {
            try
            {
                List<FileView> listResults = ListData.FileDataList;
                if(name!= null && name != "")
                {
                    listResults = FindName(name, listResults);
                }
                if(extention != null && extention != "")
                {
                    listResults = FindExtention(extention, listResults);
                }
                return new ServiceResult
                {
                    Status = 200,
                    Message = "List",
                    Data = listResults
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Status = 501,
                    Message = ex.ToString(),
                };
            }
        }
        private FileView? FindId(string id, List<FileView> listFiles)
        {
            var file = listFiles.FirstOrDefault(l => l.Id == id);
            if(file != null) return file;
            var listFiless = listFiles.FindAll(l=>id.Contains(l.Id));
            foreach(var filess in listFiless)
            {
                var fileTemp = FindId(id, filess.ChildFiles);
                if(fileTemp != null) return fileTemp;
            }
            return null;
        }
        private List<FileView> LoadDirection(string rootPath, string previousId)
        {
            var rootDirectory = new DirectoryInfo(rootPath);
            var fileViews = new List<FileView>();
            if (!rootDirectory.Exists)
            {
                throw new DirectoryNotFoundException($"Thư mục không tồn tại: {rootPath}");
            }
            int id = 0;
            foreach (var dir in rootDirectory.GetDirectories())
            {
                id++;
                var dirView = new FileView
                {
                    Id = previousId + id.ToString() + ".",
                    Name = dir.Name,
                    LastModified = dir.LastWriteTime,
                    IsFile = false,
                    Direction = dir.FullName,
                    ChildFiles = LoadDirection(dir.FullName, previousId + id.ToString() + ".")
                };
                fileViews.Add(dirView);
            }

            foreach (var file in rootDirectory.GetFiles())
            {
                id++;
                var fileView = new FileView
                {
                    Id = previousId + id.ToString() + ".",
                    Name = file.Name,
                    LastModified = file.LastWriteTime,
                    IsFile = true,
                    Direction = file.FullName,
                    FileExtension = file.Extension,
                    Size = FileView.CovertSize(file.Length)
                };
                fileViews.Add(fileView);
            }
            return fileViews;
        }
        private bool CopyFile(string sourceFile, string destinationFolder)
        {
            string destinationFile = Path.Combine(destinationFolder, Path.GetFileName(sourceFile));
            try
            {
                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                }

                File.Copy(sourceFile, destinationFile, overwrite: true);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool CopyFolder(string sourceDirPath, string destinationDirPath)
        {
            try
            {
                if (!Directory.Exists(destinationDirPath))
                {
                    Directory.CreateDirectory(destinationDirPath);
                }

                foreach (string file in Directory.GetFiles(sourceDirPath))
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(destinationDirPath, fileName);
                    File.Copy(file, destFile, true);
                }

                foreach (string subDir in Directory.GetDirectories(sourceDirPath))
                {
                    string dirName = Path.GetFileName(subDir);
                    string destDir = Path.Combine(destinationDirPath, dirName);
                    Directory.CreateDirectory(destDir);
                    CopyFolder(subDir, destDir);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool MoveFile(string sourceFile, string destinationFolder)
        {
            string destinationFile = Path.Combine(destinationFolder, Path.GetFileName(sourceFile));
            try
            {
                if (!Directory.Exists(destinationFolder))
                {
                    Directory.CreateDirectory(destinationFolder);
                }

                File.Move(sourceFile, destinationFile, overwrite: true);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool MoveFolder(string sourceDirPath, string destinationDirPath)
        {
            try
            {
                if (!Directory.Exists(destinationDirPath))
                {
                    Directory.CreateDirectory(destinationDirPath);
                }

                foreach (string file in Directory.GetFiles(sourceDirPath))
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(destinationDirPath, fileName);
                    File.Move(file, destFile, true);
                }

                foreach (string subDir in Directory.GetDirectories(sourceDirPath))
                {
                    string dirName = Path.GetFileName(subDir);
                    string destDir = Path.Combine(destinationDirPath, dirName);
                    Directory.CreateDirectory(destDir);
                    MoveFolder(subDir, destDir);
                }
                DeleteFolder(sourceDirPath);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool DeleteFile(string sourceFile)
        {
            try
            {
                File.Delete(sourceFile);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool DeleteFolder(string sourceDirPath)
        {
            try
            {
                Directory.Delete(sourceDirPath, recursive: true);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private List<FileView> FindName(string name, List<FileView> listViews)
        {
            try
            {
                var listResults = listViews.FindAll(l => l.Name.ToLower().Contains(name.ToLower()));
                var listFolders = listViews.FindAll(l => l.IsFile == false);
                foreach(var folder in listFolders)
                {
                    listResults.AddRange(FindName(name, folder.ChildFiles));
                }
                return listResults;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private List<FileView> FindExtention(string extention, List<FileView> listViews)
        {
            try
            {
                var listResults = listViews.FindAll(l => l.FileExtension.ToLower() == extention.ToLower());
                var listFolders = listViews.FindAll(l => l.IsFile == false);
                foreach (var folder in listFolders)
                {
                    listResults.AddRange(FindExtention(extention, folder.ChildFiles));
                }
                return listResults;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
