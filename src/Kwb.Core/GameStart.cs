using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

namespace Kwb.Core;

// 런처와 배포용 시작 프로그램이 함께 쓰는 실행 규약. 로컬 설치 기록이나 셸을 사용하지 않는다.
internal static class GameStart
{
    internal const string SkipRegistration = "KED_PLAYER_SKIP_REGISTRATION";
    public const string FileName = "start.json";
    public const string Format = "ked-start/1";
    public const string HomeFormat = "ked-start/2";

    internal static void CheckName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 255 || name.StartsWith('.') || name.EndsWith('.') ||
            name.Trim() != name || name.Any(char.IsControl) || name.IndexOfAny(['/', '\\', ':', '*', '?', '"', '<', '>', '|']) >= 0)
            throw new InvalidDataException("배포 파일 이름을 확인하세요.");
    }
}
