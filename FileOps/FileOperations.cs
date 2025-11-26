
namespace FileOps;

public class FileOperations : IFileOperations
{
    public void CopyFile(string sourcePath, string destinationPath, string fileName, out bool isSuccess, bool overwrite = false)
    {
        // code to copy file
        isSuccess = false;
        Directory.CreateDirectory(destinationPath);
        var sourceFile = Path.Combine(sourcePath, fileName);
        var destFile = Path.Combine(destinationPath, fileName);
        try
        {
            if (File.Exists(sourceFile))
            {
                if (File.Exists(destFile))
                {
                    if (overwrite)
                    {
                        File.Delete(destFile);
                    }
                    else
                    {
                        isSuccess = false;
                        return;
                    }
                }
                File.Copy(sourceFile, destFile);
                isSuccess = true;
            }
            else
            {
                isSuccess = false;
            }
        }
        catch
        {
            isSuccess = false;
        }   





    }

    public void DeleteFile(string filePath, string fileName, out bool isSuccess)
    {
        // code to delete file
        isSuccess = false;
        var fullFilePath = Path.Combine(filePath, fileName);
        try
        {
            if (File.Exists(fullFilePath))
            {
                File.Delete(fullFilePath);
                isSuccess = true;

            }
        }
        catch
        {
            isSuccess = false;
        }
    }

    public void ExportContentsToFile<T>(IEnumerable<T> objects, FileDetails fileDetails, out string logMessage) where T : class, new()
    {
        // Implement export logic based on file type
        logMessage = string.Empty;
        try
        {
            switch (fileDetails.FileExtension)
            {
                case FileExtension.Csv:
                    // Implement CSV export logic
                    FileOperations.ExportToCsv(objects, fileDetails, out logMessage);
                    break;
                case FileExtension.Json:
                    // Implement JSON export logic
                    FileOperations.ExportToJson(objects, fileDetails, out logMessage);
                    break;
                case FileExtension.Xml:
                    // Implement XML export logic
                    FileOperations.ExportToXml(objects, fileDetails, out logMessage);
                    break;
                default:
                    throw new NotSupportedException($"File type {fileDetails.FileExtension} is not supported for export.");
            }   

        }
        catch (Exception ex)
        {
            logMessage = $"Error during export: {ex.Message}";
        }
    }

    private static void ExportToXml<T>(IEnumerable<T> objects, FileDetails fileDetails, out string logMessage) where T : class, new()
    {
        // Implement XML export logic
        logMessage = string.Empty;
        try
        {
            var filePath = fileDetails.FilePath;
            var serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<T>));
            var fullFilePath = Path.Combine(filePath, $"Export_{DateTime.Now:yyyyMMddHHmmss}.xml");
            using var writer = new StreamWriter(fullFilePath);
            serializer.Serialize(writer, objects.ToList());
            logMessage = "XML export successful.";      
        }
        catch (Exception ex)
        {
            logMessage = $"Error during XML export: {ex.Message}";
        }   
    }

    private static void ExportToJson<T>(IEnumerable<T> objects, FileDetails fileDetails, out string logMessage) where T : class, new()
    {
        // Implement JSON export logic
        logMessage = string.Empty;
        try
        {
            var filePath = fileDetails.FilePath;
            var jsonContent = System.Text.Json.JsonSerializer.Serialize(objects);
            var fullFilePath = Path.Combine(filePath, $"Export_{DateTime.Now:yyyyMMddHHmmss}.json");
            File.WriteAllText(fullFilePath, jsonContent);
            logMessage = "JSON export successful.";
        }
        catch (Exception ex)
        {
            logMessage = $"Error during JSON export: {ex.Message}";
        }
    }

    private static void ExportToCsv<T>(IEnumerable<T> objects, FileDetails fileDetails, out string logMessage) where T : class, new()
    {
        //implement CSV export logic
        logMessage = string.Empty;
        var FileEncoding = System.Text.Encoding.UTF8;   
        try 
        {
            var filePath = fileDetails.FilePath;
            var delinator = fileDetails.ExportInfo.Delinator;
            var includeHeader = fileDetails.ExportInfo.IncludeHeader;

            if (string.IsNullOrEmpty(delinator))
            {
                delinator = ",";
            }

            List<string> lines = new List<string>();

            var properties = typeof(T).GetProperties();

            if (includeHeader)
            {
                var headerLine = string.Join(delinator, properties.Select(p => p.Name));
                lines.Add(headerLine);
            }

            foreach (var obj in objects)
            {
                var values = properties.Select(p => p.GetValue(obj)?.ToString() ?? string.Empty);
                var line = string.Join(delinator, values);
                lines.Add(line);
            }

            var fullFilePath = Path.Combine(filePath, $"Export_{DateTime.Now:yyyyMMddHHmmss}.csv");
            
            File.WriteAllLines(fullFilePath, lines);
            logMessage = "CSV export successful.";
        }
        catch (Exception ex)
        {
            logMessage = $"Error during CSV export: {ex.Message}";
        }

    }

    public FileDetails GetFileDetails(string filePath, string fileName)
    {
        throw new NotImplementedException();
    }

    public dynamic ImportFileContents<T>(FileDetails fileDetails, out IList<T>? objects, out string logMessage) where T : class, new()
    {
        objects = [];
        logMessage = string.Empty;
        return fileDetails.FileExtension switch
        {
            FileExtension.Csv => FileOperations.ImportFromCsv(fileDetails, out objects, out logMessage),// Implement CSV import logic
            FileExtension.Json => FileOperations.ImportFromJson<T>(fileDetails, out objects, out logMessage),// Implement JSON import logic  
            FileExtension.Xml => FileOperations.ImportFromXml(fileDetails, out objects, out logMessage),// Implement XML import logic
            _ => throw new NotSupportedException($"File type {fileDetails.FileExtension} is not supported for import."),
        };

    }

    private static dynamic ImportFromXml<T>(FileDetails fileDetails, out IList<T> objects, out string logMessage) where T : class, new()
    {
        logMessage = string.Empty;
        objects = new List<T>();
        try 
        {
            var filePath = fileDetails.FilePath;
            var files = Directory.GetFiles(filePath);

            if (files.Length == 0)
            {
                logMessage = "No files found in the specified path.";
                return objects;
            }   
            foreach (var file in files)
            {
                if (Path.GetExtension(file).Equals(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    var xmlContent = File.ReadAllText(file);
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<T>));
                    using var reader = new StringReader(xmlContent);
                    if(reader == null) continue;
                    var deserializedObjects = (List<T>)serializer.Deserialize(reader);
                    if (deserializedObjects != null)
                    {
                        foreach (var obj in deserializedObjects)
                        {
                            objects.Add(obj);
                        }

                    }
                }
            }

            logMessage = "XML import successful.";
            return objects;
        }
        catch (Exception ex)
        {
            logMessage = $"Error during XML import: {ex.Message}";
            return objects;
        }
    }


    private static dynamic ImportFromJson<T>(FileDetails fileDetails, out IList<T> objects, out string logMessage) where T : class, new()
    {
        logMessage = string.Empty;
        objects = new List<T>();
        try 
        {
            var filePath = fileDetails.FilePath;
            var files = Directory.GetFiles(filePath);

            if (files.Length == 0)
            {
                logMessage = "No files found in the specified path.";
                return objects;
            }   
            foreach (var file in files)
            {
                if (Path.GetExtension(file).Equals(".json", StringComparison.OrdinalIgnoreCase))
                {
                    var jsonContent = File.ReadAllText(file);
                    var deserializedObjects = System.Text.Json.JsonSerializer.Deserialize<List<T>>(jsonContent);
                    if (deserializedObjects != null)
                    {
                        foreach (var obj in deserializedObjects)
                        {
                            objects.Add(obj);
                        }
                    }
                }
            }

            logMessage = "JSON import successful.";
            return objects;
        }
        catch (Exception ex)
        {
            logMessage = $"Error during JSON import: {ex.Message}";
            return objects;
        }
       
    }


    private static dynamic ImportFromCsv<T>(FileDetails fileDetails, out IList<T> objects, out string logMessage) where T : class, new()
    {
        logMessage = string.Empty;
        objects = new List<T>();
        try 
        {

            var filePath = fileDetails.FilePath;
            var delinator = fileDetails.ImportInfo.Delinator;
            var hasHeader = fileDetails.ImportInfo.HasHeader;
            var files = Directory.GetFiles(filePath);

            if (string.IsNullOrEmpty(delinator))
            {
                delinator = ",";
            }
            if (files.Length == 0)
            {
                logMessage = "No files found in the specified path.";
                return objects;
            }   
            foreach (var file in files)
            {
                if (Path.GetExtension(file).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    var lines = File.ReadAllLines(file);
                    int startLine = hasHeader ? 1 : 0;
                    for (int i = startLine; i < lines.Length; i++)
                    {
                        var values = lines[i].Split(delinator);
                        T obj = new T();
                        var properties = typeof(T).GetProperties();
                        for (int j = 0; j < properties.Length && j < values.Length; j++)
                        {
                            var prop = properties[j];
                            var convertedValue = Convert.ChangeType(values[j], prop.PropertyType);
                            prop.SetValue(obj, convertedValue);
                        }
                        objects.Add(obj);
                    }
                }
            }

            logMessage = "CSV import successful.";
            return objects;
        }
        catch (Exception ex)
        {
            logMessage = $"Error during CSV import: {ex.Message}";
            return objects;
        }
    }


    public void MoveFile(string sourcePath, string destinationPath, string fileName, out bool isSuccess, bool overwrite = false)
    {
        //implement move file logic
        isSuccess = false;
        Directory.CreateDirectory(destinationPath);
        var sourceFile = Path.Combine(sourcePath, fileName);
        var destFile = Path.Combine(destinationPath, fileName);
        try
        {
            if (File.Exists(sourceFile))
            {
                if (File.Exists(destFile))
                {
                    if (overwrite)
                    {
                        File.Delete(destFile);
                    }
                    else
                    {
                        isSuccess = false;
                        return;
                    }
                }
                File.Move(sourceFile, destFile);
                isSuccess = true;
            }
            else
            {
                isSuccess = false;
            }
        }
        catch
        {
            isSuccess = false;
        }   

    }

    public void MoveFilesByBulk(string sourcePath, string destinationPath, FileType fileType, IEnumerable<string> files, out bool isSuccess, bool overwrite = false)
    {
        // implement bulk move logic by file type
        isSuccess = false;
        Directory.CreateDirectory(destinationPath);
        try
        {
            foreach (var fileName in files)
            {
                var sourceFile = Path.Combine(sourcePath, fileName);
                var destFile = Path.Combine(destinationPath, fileName);
                var fileExtension = Path.GetExtension(fileName);

                if (File.Exists(sourceFile))
                {
                  if(CheckFileExtensionMatchesType(fileExtension, fileType))
                  {
                    if (File.Exists(destFile))
                    {
                        if (overwrite)
                        {
                            File.Delete(destFile);
                        }
                        else
                        {
                            continue;
                        }
                    }
                    File.Move(sourceFile, destFile);
                  } 
                }
            }
            isSuccess = true;
        }
        catch
        {
            isSuccess = false;
        }

    }

    private static bool CheckFileExtensionMatchesType(string fileExtension, FileType fileType)
    {
        if (string.IsNullOrEmpty(fileExtension))
        {
            return false;
        }
        fileExtension = fileExtension.ToLower();
        string fileTypeGiven = fileType.ToString().ToLower()    ;
        if(fileExtension.Equals(fileTypeGiven) || fileExtension.Equals($".{fileTypeGiven}"))
        {
            return true;
        }
        return false;
    }


    public dynamic ReadFileContents(string filePath, string fileName, FileType fileType, out bool isSuccess)
    {
        throw new NotImplementedException();
    }

    public void RenameFile(string filePath, string currentFileName, string newFileName, out bool isSuccess)
    {
        // code to rename file

        isSuccess = false;
    }

}
