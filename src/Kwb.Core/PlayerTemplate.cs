using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kwb.Core;

/// <summary>작품과 함께 옮기는 Player 명세. 실행 경로와 명령줄을 받지 않는다.</summary>
public sealed record PlayerTemplate(string Format, string Id, string Version, string ProjectVersion, string? ExeSha256)
{
    public const string Protocol = "ked-player/1";
    public const string BuiltIn = "ked-presentation-runtime";
    internal const int Limit = 4096;
    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 5,
        WriteIndented = true
    };
}
