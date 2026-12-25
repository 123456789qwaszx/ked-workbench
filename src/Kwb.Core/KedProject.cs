namespace Kwb.Core;

internal static class KedProject
{
    internal const string FileName = "ked-project.json";
    internal const string ProgressionSuffix = ".progression.json";

    internal static string Target(string root, string role) => role switch
    {
        "writer" => ContentUnit.Resolve(root, "story/project.vnproject.json"),
        "stager" => ContentUnit.Resolve(root, "story/staging"),
        "assets" => root,
        _ => throw new InvalidDataException("지원하지 않는 도구입니다.")
    };
}
