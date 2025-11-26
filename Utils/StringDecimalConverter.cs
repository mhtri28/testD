using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dotnet20Blazor.Utils;

public class StringDecimalConverter : JsonConverter<decimal> {
  public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
    if (reader.TokenType == JsonTokenType.Number) {
      return reader.GetDecimal();
    }


    if (reader.TokenType == JsonTokenType.String) {
      var stringValue = reader.GetString();
      if (string.IsNullOrWhiteSpace(stringValue)) {
        return 0m;
      }


      if (decimal.TryParse(stringValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var value)) {
        return value;
      }
    }


    return 0m;
  }

  public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) {
    writer.WriteNumberValue(value);
  }
}