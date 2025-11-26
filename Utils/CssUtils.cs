namespace Dotnet20Blazor.Utils;

public static class CssUtils {
  public static string Cn(params string?[] classes) {
    return string.Join(" ", classes.Where(c => !string.IsNullOrWhiteSpace(c))).Trim();
  }
}