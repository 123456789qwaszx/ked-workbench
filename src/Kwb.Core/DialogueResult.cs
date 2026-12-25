using System.Collections.Concurrent;
using System.Text.Json;

namespace Kwb.Core;

public sealed record DialogueResult(string Screen, string Digest, string State, string? Property = null, string? Reason = null)
{
    internal bool Valid() => Screen == "dialogue" && Digest != null && Digest.Length == 64 && Digest.All(char.IsAsciiHexDigitLower)
        && (State is "pending" or "displayed" && Property == null && Reason == null ||
            State == "rejected" && Property is "image" or "bottom" or "size" or "dialogue" or "dateTop" or "initialRapport"
            && Reason is { Length: > 0 and <= 240 } && !Reason.Any(char.IsControl));
}
