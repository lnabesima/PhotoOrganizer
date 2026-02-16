using System.IO.Compression;

string EntryPointFolder = @"CaixaDeEntrada";
string ProcessedFolder = @"Processados";
string HumanReviewFolder = @"RevisaoHumana";
HashSet<string> imageExtensions = new(StringComparer.OrdinalIgnoreCase)
{
    ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"
};

Console.WriteLine("Iniciando programa...");

EnsureDirectoryExists(EntryPointFolder, "Caixa de Entrada");
EnsureDirectoryExists(ProcessedFolder, "Processados");
EnsureDirectoryExists(HumanReviewFolder, "Revisão Humana");
UncompressFiles(EntryPointFolder);
MoveFiles(EntryPointFolder, ProcessedFolder);


// TODO: move this to a helpers folder
void EnsureDirectoryExists(string path, string friendlyName)
{
    if (Directory.Exists(path))
    {
        Console.WriteLine($"Pasta '{friendlyName}' já existe!");
        return;
    }

    Directory.CreateDirectory(path);
    Console.WriteLine($"Criando pasta '{friendlyName}'...");
}

void UncompressFiles(string baseDirectory)
{
    var counter = 1;
    IEnumerable<string> zipFiles = Directory.EnumerateFiles(baseDirectory, "*.zip");
    foreach (string zipFile in zipFiles)
    {
        Console.WriteLine($"Extraindo {counter}º arquivo...");
        ZipFile.ExtractToDirectory(zipFile, baseDirectory, true);
        counter++;
        Console.WriteLine($"Extração concluída com sucesso!");
    }
}

void MoveFiles(string baseFolder, string targetFolder)
{
    string[] files = Directory.GetFiles(baseFolder);

    foreach (string file in files)
    {
        if (imageExtensions.Contains(Path.GetExtension(file)))
        {
            string fileName = Path.GetFileName(file);
            string destination = Path.Combine(targetFolder, fileName);
            Console.WriteLine($"Movendo: {fileName}");
            File.Move(file, destination, true);
        }
    }
}