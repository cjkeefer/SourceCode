namespace FileOps;

public class FileDetails(string fileName, long fileSize, DateTime createdDate, 
DateTime modifiedDate, string filePath, FileExtension fileExtension, FileType fileType)
{
    public ImportDetails ImportInfo { get; set; } = new ImportDetails();

    public ExportDetails ExportInfo { get; set; } = new ExportDetails();    
    public FileType FileType { get; set; } = fileType;
    public string FileName { get; set; } = fileName;
    public long FileSize { get; set; } = fileSize;
    public DateTime CreatedDate { get; set; } = createdDate;
    public DateTime ModifiedDate { get; set; } = modifiedDate;

    public string FilePath { get; set; } = filePath;

    public string Notes { get; set; } = string.Empty;   


    public bool IsReadOnly { get; set; } = false;

    public string Owner { get; set; } = string.Empty;

    public DateTime LastAccessedDate { get; set; } = DateTime.MinValue;

    public string Permissions { get; set; } = string.Empty;
     public string  FileHash { get; set; } = string.Empty;

     public FileExtension FileExtension { get; set; } = fileExtension;


    public override string ToString()
    {
        return $"FileDetails: {{ FileName: {FileName}, FileSize: {FileSize}, CreatedDate: {CreatedDate}, ModifiedDate: {ModifiedDate}, FileType: {FileType}, FilePath: {FilePath} }}";
    }

    public class ImportDetails
    {
        public string Source { get; set; } = string.Empty;
        public DateTime ImportedDate { get; set; } = DateTime.MinValue;
        public string ImportedBy { get; set; } = string.Empty;

        public string Delinator { get; set; } = string.Empty;   

        public bool HasHeader { get; set; } = false;    
    }

    public class ExportDetails
    {
        public string Destination { get; set; } = string.Empty;
        public DateTime ExportedDate { get; set; } = DateTime.MinValue;
        public string ExportedBy { get; set; } = string.Empty;
        public string Delinator { get; set; } = string.Empty; 
        public bool IncludeHeader { get; set; } = false;
    }
    public void UpdateFileSize(long newSize)
    {
        FileSize = newSize;
        ModifiedDate = DateTime.Now;
    }

}

public enum FileType
{
    Text,
    Image,
    Video,
    Audio,
    Document,
    Archive,
    Other
}

public  enum FileCategory
{
    System,
    User,
    Temporary,
    Backup,
    Log,
    Config,
    Cache,
    Other
}

public enum FilePermission
{
    Read,
    Write,
    Execute,
    ReadWrite,
    FullControl,
    None
}

public enum FileEncoding
{
    UTF8,
    ASCII,
    Unicode,
    UTF32,
    Latin1,
    Other
}

public enum FileExtension
{
    Txt,
    Csv,
    Json,
    Xml,
    Jpg,
    Png,
    Mp4,
    Mp3,
    Pdf,
    Docx,
    Xlsx,
    Zip,
    Other
}