#nullable enable

using System.Net;
using System.Text.RegularExpressions;

namespace Dfe.PrepareConversions.Consumers;

public static partial class SignificantChangeNarrativeTextNormalizer
{
   [GeneratedRegex(@"<br\s*/?>", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
   private static partial Regex BrTagRegex();

   public static string? Normalize(string? value)
   {
      if (value is null)
      {
         return null;
      }

      string lineBreaksNormalized = BrTagRegex().Replace(value, "\n");
      return WebUtility.HtmlDecode(lineBreaksNormalized);
   }
}
