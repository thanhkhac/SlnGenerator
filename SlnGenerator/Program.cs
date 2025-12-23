using Microsoft.VisualStudio.SolutionPersistence.Model;
using Microsoft.VisualStudio.SolutionPersistence;
using System.Text;
using Microsoft.VisualStudio.SolutionPersistence.Serializer;

namespace SlnxGenerator;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (args.Length == 0 || args[0] != "gen")
        {
            PrintUsage();
            return 1;
        }
        
        var root = args.Length > 1 && !args[1].StartsWith("-")
            ? Path.GetFullPath(args[1])
            : Directory.GetCurrentDirectory();
            
        var output = Path.Combine(root, "Solution.slnx");


        for (int i = 1; i < args.Length - 1; i++)
        {
            if (args[i] == "-o" || args[i] == "--output")
            {
                output = Path.GetFullPath(args[i + 1]);
            }
        }

        if (!Directory.Exists(root))
        {
            Console.WriteLine($"❌ Root folder not found: {root}");
            return 1;
        }
        
        var solution = new SolutionModel();
        
        foreach (var csproj in Directory.GetFiles(root, "*.csproj", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(root, csproj)
                .Replace('\\', '/');
        
            var folderPath = Path.GetDirectoryName(relativePath)!
                .Replace('\\', '/');
    
            var index = folderPath.LastIndexOf("/", StringComparison.Ordinal);
            
            // ReSharper disable once InconsistentNaming
            var removedNearestFolder_Path = index < 0 ? folderPath : folderPath.Substring(0, index);
        
            var solutionFolderPath = $"/{removedNearestFolder_Path}/";
        
            var folder = solution.AddFolder(solutionFolderPath);
        
            solution.AddProject(
                filePath: relativePath,
                projectTypeName: null,
                folder: folder
            );
        }
        
        await using var stream = File.Create(output);
        await SolutionSerializers.SlnXml.SaveAsync(
            stream,
            solution,
            CancellationToken.None
        );
        
        return 0;
    }
    
    
    static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  slngen gen [root-path] [-o output.slnx]");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  slngen gen");
        Console.WriteLine("  slngen gen .");
        Console.WriteLine("  slngen gen F:\\Project -o My.slnx");
    }
}