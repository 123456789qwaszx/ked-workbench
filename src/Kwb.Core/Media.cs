namespace Kwb.Core;
internal enum CastingKind { Music, Background }
internal sealed record CastingOption(CastingKind Kind,string Name,string Path);
internal static class CastingFile { internal static string Hash(byte[] bytes) => Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes)); }
internal static class CastingMedia
{
    // 확장자를 바꾼 파일과 잘린 헤더는 설치 전에 거절한다. 실제 디코딩은 Player가 맡는다.
    internal static void Check(string root, CastingOption option)
    {
        using var input = File.OpenRead(ContentUnit.Resolve(root, option.Path));
        CheckHeader(input, option.Kind == CastingKind.Music, option.Path);
    }

    internal static void CheckHeader(Stream input, bool audio, string name)
    {
        Span<byte> header = stackalloc byte[24];
        bool valid = input.ReadAtLeast(header, header.Length, throwOnEndOfStream: false) == header.Length &&
            (audio
                ? header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WAVE"u8) && input.Length >= 44
                : header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
                    && header[12..16].SequenceEqual("IHDR"u8)
                    && System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header[16..]) > 0
                    && System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header[20..]) > 0);
        if (!valid) throw new InvalidDataException($"에셋의 파일 형식을 확인하세요 · {name}");
    }
}
