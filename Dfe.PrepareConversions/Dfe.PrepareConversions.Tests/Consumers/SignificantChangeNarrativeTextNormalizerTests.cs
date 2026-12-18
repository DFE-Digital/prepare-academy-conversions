#nullable enable

using Dfe.PrepareConversions.Consumers;
using Xunit;

namespace Dfe.PrepareConversions.Tests.Consumers;

public class SignificantChangeNarrativeTextNormalizerTests
{
   [Theory]
   [InlineData("First line<br>Second line", "First line\nSecond line")]
   [InlineData("First line<br/>Second line", "First line\nSecond line")]
   [InlineData("First line<br />Second line", "First line\nSecond line")]
   [InlineData("First line<BR />Second line", "First line\nSecond line")]
   [InlineData("First line&lt;br&gt;Second line", "First line\nSecond line")]
   [InlineData("First line&lt;BR /&gt;Second line", "First line\nSecond line")]
   public void Normalize_replaces_html_line_break_tags(string input, string expected)
   {
      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(input);

      Assert.Equal(expected, result);
   }

   [Fact]
   public void Normalize_preserves_multiple_paragraph_breaks()
   {
      const string input = "Paragraph one&lt;br /&gt;&lt;br /&gt;Paragraph two&lt;br /&gt;&lt;br /&gt;Paragraph three";

      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(input);

      Assert.Equal("Paragraph one\n\nParagraph two\n\nParagraph three", result);
   }

   [Fact]
   public void Normalize_decodes_html_entities_once()
   {
      const string input = "One &amp; two &lt;b&gt;three&lt;/b&gt;";

      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(input);

      Assert.Equal("One & two <b>three</b>", result);
   }

   [Fact]
   public void Normalize_preserves_unicode()
   {
      const string input = "Caf&eacute; – 東京<br />🙂";

      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(input);

      Assert.Equal("Café – 東京\n🙂", result);
   }

   [Fact]
   public void Normalize_preserves_literal_html_text()
   {
      const string input = "&lt;script&gt;alert(1)&lt;/script&gt;";

      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(input);

      Assert.Equal("<script>alert(1)</script>", result);
   }

   [Fact]
   public void Normalize_keeps_null_value()
   {
      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(null);

      Assert.Null(result);
   }

   [Fact]
   public void Normalize_preserves_character_limit_boundaries()
   {
      string input = new('a', 5000);

      string? result = SignificantChangeNarrativeTextNormalizer.Normalize(input);

      Assert.Equal(5000, result!.Length);
      Assert.Equal(input, result);
   }
}
