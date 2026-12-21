using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentlyHttpClient.Entity;

/// <summary>JSON serialization helpers (System.Text.Json) for EF Core value conversions.</summary>
public static class DataSerializer
{
	private static readonly JsonSerializerOptions Options = new()
	{
		Converters = { new HttpRequestMessageJsonConverter() },
	};

	/// <summary>Serialize <paramref name="value"/> to a JSON string.</summary>
	public static string Serialize<TItem>(TItem value) => JsonSerializer.Serialize(value, Options);

	/// <summary>Deserialize a JSON string to <typeparamref name="TResult"/>.</summary>
	public static TResult Deserialize<TResult>(string value) =>
		// returns non-null when given a valid (non "null") JSON string and valid target type
		JsonSerializer.Deserialize<TResult>(value, Options)!;
}

/// <summary>
/// System.Text.Json converter for the stored <see cref="HttpRequestMessage"/>: method, uri, version and headers (content is not stored).
/// </summary>
internal sealed class HttpRequestMessageJsonConverter : JsonConverter<HttpRequestMessage>
{
	private sealed record Model(string Method, string? RequestUri, string? Version, FluentHttpHeaders? Headers);

	public override HttpRequestMessage? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var model = JsonSerializer.Deserialize<Model>(ref reader, options);
		if (model is null)
			return null;

		var message = new HttpRequestMessage(
			new(model.Method),
			model.RequestUri is null ? null : new Uri(model.RequestUri, UriKind.RelativeOrAbsolute)
		);
		if (model.Version is not null)
			message.Version = System.Version.Parse(model.Version);
		if (model.Headers is not null)
			foreach (var (key, values) in model.Headers)
				message.Headers.TryAddWithoutValidation(key, values?.Where(x => x is not null).Cast<string>() ?? []);
		return message;
	}

	public override void Write(Utf8JsonWriter writer, HttpRequestMessage value, JsonSerializerOptions options)
		=> JsonSerializer.Serialize(writer, new Model(
			value.Method.Method,
			value.RequestUri?.OriginalString,
			value.Version.ToString(),
			new FluentHttpHeaders(value.Headers)
		), options);
}
