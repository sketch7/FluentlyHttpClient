using System.Net;
using System.Text.Json;

namespace FluentlyHttpClient.MediaFormatters;

/// <summary>Media type formatter that uses <c>System.Text.Json</c> for JSON serialization (default JSON formatter).</summary>
public class SystemTextJsonMediaTypeFormatter : MediaTypeFormatter
{
	/// <summary>
	/// Default serializer options (<see cref="JsonSerializerDefaults.Web"/>: camelCase, case-insensitive read, numbers from strings).
	/// </summary>
	public static JsonSerializerOptions DefaultOptions { get; } = new(JsonSerializerDefaults.Web);

	/// <summary>
	/// Gets the serializer options used by this formatter.
	/// </summary>
	public JsonSerializerOptions SerializerOptions { get; }

	/// <summary>
	/// Initializes a new instance with <see cref="DefaultOptions"/>.
	/// </summary>
	public SystemTextJsonMediaTypeFormatter()
		: this(null)
	{
	}

	/// <summary>
	/// Initializes a new instance with the provided serializer options.
	/// </summary>
	/// <param name="options">Serializer options (defaults to <see cref="DefaultOptions"/>).</param>
	public SystemTextJsonMediaTypeFormatter(JsonSerializerOptions? options)
	{
		SupportedMediaTypes.Add(new("application/json"));
		SupportedMediaTypes.Add(new("text/json"));
		SerializerOptions = options ?? DefaultOptions;
	}

	/// <inheritdoc />
	public override bool CanReadType(Type type)
	{
		ArgumentNullException.ThrowIfNull(type, nameof(type));
		return true;
	}

	/// <inheritdoc />
	public override bool CanWriteType(Type type)
	{
		ArgumentNullException.ThrowIfNull(type, nameof(type));
		return true;
	}

	/// <inheritdoc />
	public override Task<object?> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		=> ReadFromStreamAsync(type, readStream, content, formatterLogger, CancellationToken.None);

	/// <inheritdoc />
	public override async Task<object?> ReadFromStreamAsync(
		Type type,
		Stream readStream,
		HttpContent content,
		IFormatterLogger formatterLogger,
		CancellationToken cancellationToken
	)
	{
		if (content?.Headers.ContentLength == 0)
			return GetDefaultValueForType(type);

		return await JsonSerializer.DeserializeAsync(readStream, type, SerializerOptions, cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public override Task WriteToStreamAsync(Type type, object? value, Stream writeStream, HttpContent content, TransportContext transportContext)
		=> WriteToStreamAsync(type, value, writeStream, content, transportContext, CancellationToken.None);

	/// <inheritdoc />
	public override Task WriteToStreamAsync(
		Type type,
		object? value,
		Stream writeStream,
		HttpContent content,
		TransportContext transportContext,
		CancellationToken cancellationToken
	) => JsonSerializer.SerializeAsync(writeStream, value, type, SerializerOptions, cancellationToken);
}

/// <summary>Extension methods for <see cref="MediaTypeFormatterCollection"/> to register additional formatters.</summary>
public static partial class MediaTypeFormattingExtensions
{
	/// <summary>
	/// Create new System.Text.Json media type formatter.
	/// </summary>
	/// <param name="formatters"></param>
	/// <param name="options">Json serialization options.</param>
	public static SystemTextJsonMediaTypeFormatter SystemTextJsonFormatter(
		this MediaTypeFormatterCollection formatters,
		JsonSerializerOptions? options = null
	) => new(options);
}
