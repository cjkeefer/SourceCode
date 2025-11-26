namespace FileOps;

public interface IFileOperations
{
    void CopyFile(string sourcePath, string destinationPath, string fileName, out bool isSuccess, bool overwrite = false);
    void MoveFile(string sourcePath, string destinationPath, string fileName, out bool isSuccess, bool overwrite = false);
    void DeleteFile(string filePath, string fileName, out bool isSuccess);
    FileDetails GetFileDetails(string filePath, string fileName);

    void RenameFile(string filePath, string currentFileName, string newFileName, out bool isSuccess);

    void MoveFilesByBulk(string sourcePath, string destinationPath, FileType fileType,IEnumerable<string> files, out bool isSuccess, bool overwrite = false);

    dynamic ReadFileContents(string filePath, string fileName, FileType fileType, out bool isSuccess);

    dynamic ImportFileContents<T>(FileDetails fileDetails,out IList<T>? objects, out string logMessage) where T : class, new();

    void ExportContentsToFile<T>(IEnumerable<T> objects, FileDetails fileDetails, out string logMessage) where T : class, new();

}
