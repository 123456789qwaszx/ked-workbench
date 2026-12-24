namespace Kwb.Core;
internal static class ContentUnit
{
    internal static void CheckPath(string path)
    {
        if (string.IsNullOrEmpty(path) || path.Length > 768)
            throw new InvalidDataException("패키지 경로의 길이가 잘못되었습니다.");
        foreach (string part in path.Split('/'))
        {
            if (part.Length is 0 or > 255 || part.StartsWith('.') || part.EndsWith('.') || part.Trim() != part ||
                part.Any(char.IsControl) || part.IndexOfAny(['\\', ':', '*', '?', '"', '<', '>', '|']) >= 0 ||
                part.Split('.')[0].TrimEnd().ToUpperInvariant() is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$" or
                    ['C', 'O', 'M', >= '0' and <= '9' or '¹' or '²' or '³'] or ['L', 'P', 'T', >= '0' and <= '9' or '¹' or '²' or '³'])
                throw new InvalidDataException("사용할 수 없는 패키지 경로입니다.");
        }
    }
    internal static string Resolve(string root, string relative)
    {
        CheckPath(relative);
        string current = root;
        foreach (string part in relative.Split('/'))
        {
            current = Path.Combine(current, part);
            RejectLink(current);
        }
        return current;
    }

    internal static void RejectLink(string path)
    {
        if (new FileInfo(path).LinkTarget is not null || Path.Exists(path) && File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            throw new InvalidDataException($"링크 경로는 지원하지 않습니다. {Path.GetFileName(path)}");
    }
}
