#nullable enable

using System.Net;
using System.Text.RegularExpressions;

namespace Dfe.PrepareConversions.Consumers;

public static partial class SignificantChangeNarrativeTextNormalizer
{
   [GeneratedRegex(@"<br\s*/?>", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
   private static partial Regex BrTagRegex();

   [GeneratedRegex(@"&lt;br\s*/?&gt;", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
   private static partial Regex EncodedBrTagRegex();

   public static string? Normalize(string? value)
   {
      if (value is null)
      {
         return null;
      }

      string lineBreaksNormalized = BrTagRegex().Replace(value, "\n");
      lineBreaksNormalized = EncodedBrTagRegex().Replace(lineBreaksNormalized, "\n");
      return WebUtility.HtmlDecode(lineBreaksNormalized);
   }
}
