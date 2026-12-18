namespace Irrigacao.Arquitetura.Tests;

internal static class RepositoryRoot
{
    private const string SolutionFileName = "Irrigacao.slnx";

    public static string Path { get; } = Find();

    public static string RelativePath(string fullPath) =>
        System.IO.Path.GetRelativePath(Path, fullPath).Replace('\\', '/');

    public static IEnumerable<string> SourceFiles(string folder) =>
        Directory
            .EnumerateFiles(
                System.IO.Path.Combine(Path, folder),
                "*.cs",
                SearchOption.AllDirectories
            )
            .Where(file => !IsBuildOutput(file))
            .Order(StringComparer.Ordinal);

    private static bool IsBuildOutput(string file) =>
        RelativePath(file).Split('/').Any(segment => segment is "bin" or "obj");

    private static string Find()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(System.IO.Path.Combine(directory.FullName, SolutionFileName)))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            $"Nenhuma pasta acima de {AppContext.BaseDirectory} contém {SolutionFileName}."
        );
    }
}
