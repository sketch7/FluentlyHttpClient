using Microsoft.Extensions.Primitives;
using System.Collections;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentlyHttpClient;

/// <summary>
/// <see cref="FluentHttpHeaders"/> options.
/// </summary>
public record FluentHttpHeadersOptions
{
	/// <summary>
	/// Predicate function to exclude headers from being hashed in <see cref="FluentHttpHeaders.ToHashString"/>.
	/// </summary>
	public Predicate<KeyValuePair<string, string[]>>? HashingExclude { get; private set; }

	/// <summary>
	/// Add headers exclude filtering (it will be combined).
	/// </summary>
	/// <param name="predicate">Predicate to add for excluding headers.</param>
	/// <param name="replace">Determine whether to replace instead of combine.</param>
	/// <returns>When true is returned header will be filtered.</returns>
	public FluentHttpHeadersOptions WithHashingExclude(Predicate<KeyValuePair<string, string[]>> predicate, bool replace = false)
	{
		if (replace)
			HashingExclude = predicate;
		else
		{
			var headersExclude = HashingExclude;
			if (headersExclude == null)
				HashingExclude = predicate;
			else
				HashingExclude = p => headersExclude(p) || predicate(p);
		}

		return this;
	}
}

/// <summary>
/// Collection of headers and their values.
/// </summary>
[JsonConverter(typeof(FluentHttpHeadersJsonConverter))]
public partial class FluentHttpHeaders : IFluentHttpHeaderBuilder<FluentHttpHeaders>, IEnumerable<KeyValuePair<string, string?[]?>>
{
	private static readonly FluentHttpHeadersOptions DefaultOptions = new();
	private FluentHttpHeadersOptions _options = DefaultOptions;
	private readonly Dictionary<string, string?[]?> _data = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>Gets or sets the header values for the specified key.</summary>
	public string?[]? this[string key]
	{
		get => _data[key];
		set => _data[key] = value;
	}

	/// <summary>
	/// Gets the headers count.
	/// </summary>
	public int Count => _data.Count;

	/// <summary>
	/// Initializes a new instance.
	/// </summary>
	public FluentHttpHeaders()
	{
	}

	/// <summary>
	/// Initializes a new instance.
	/// </summary>
	public FluentHttpHeaders(IEnumerable<KeyValuePair<string, string[]>> headers)
	{
		AddRange(headers);
	}

	/// <summary>
	/// Initializes a new instance with specified headers.
	/// </summary>
	/// <param name="headers">Headers to initialize with.</param>
	public FluentHttpHeaders(IDictionary<string, string[]> headers)
	{
		AddRange(headers);
	}

	/// <summary>
	/// Initializes a new instance with specified headers.
	/// </summary>
	/// <param name="headers">Headers to initialize with.</param>
	public FluentHttpHeaders(IDictionary<string, IEnumerable<string>> headers)
	{
		AddRange(headers);
	}

	/// <summary>
	/// Initializes a new instance.
	/// </summary>
	public FluentHttpHeaders(IDictionary<string, StringValues> headers)
	{
		AddRange(headers);
	}

	/// <summary>
	/// Initializes a new instance with specified headers.
	/// </summary>
	/// <param name="headers">Headers to initialize with.</param>
	public FluentHttpHeaders(IDictionary<string, string> headers)
	{
		AddRange(headers);
	}

	/// <summary>
	/// Initializes a new instance with specified headers.
	/// </summary>
	/// <param name="headers">Headers to initialize with.</param>
	public FluentHttpHeaders(HttpHeaders headers)
	{
		AddRange(headers);
	}

	/// <summary>
	/// Add single header.
	/// </summary>
	/// <param name="header">Header to add.</param>
	/// <param name="value">Header value to add.</param>
	public FluentHttpHeaders Add(string header, string value)
	{
		_data.Add(header, [value]);
		return this;
	}

	/// <summary>
	/// Add single header.
	/// </summary>
	/// <param name="header">Header to add.</param>
	/// <param name="value">Header value to add.</param>
	public FluentHttpHeaders Add(string header, string[] value)
	{
		_data.Add(header, value);
		return this;
	}

	/// <summary>
	/// Add single header.
	/// </summary>
	/// <param name="header">Header to add.</param>
	/// <param name="value">Header value to add.</param>
	public FluentHttpHeaders Add(string header, StringValues value)
	{
		_data.Add(header, value);
		return this;
	}

	#region AddRange
	/// <summary>
	/// Add range and throws if already exists.
	/// </summary>
	/// <param name="headers">Headers to add from.</param>
	public FluentHttpHeaders AddRange(IEnumerable<KeyValuePair<string, string[]>> headers)
	{
		foreach (var header in headers)
			_data.Add(header.Key, header.Value);
		return this;
	}

	/// <summary>
	/// Add range and throws if already exists.
	/// </summary>
	/// <param name="headers">Headers to add from.</param>
	public FluentHttpHeaders AddRange(IDictionary<string, string[]> headers)
	{
		foreach (var header in headers)
			_data.Add(header.Key, header.Value);
		return this;
	}

	/// <summary>
	/// Add range and throws if already exists.
	/// </summary>
	/// <param name="headers">Headers to add from.</param>
	public FluentHttpHeaders AddRange(IDictionary<string, IEnumerable<string>> headers)
	{
		foreach (var header in headers)
			_data.Add(header.Key, header.Value.ToArray());
		return this;
	}

	/// <summary>
	/// Add range and throws if already exists.
	/// </summary>
	/// <param name="headers">Headers to add from.</param>
	public FluentHttpHeaders AddRange(IDictionary<string, string> headers)
	{
		foreach (var header in headers)
			_data.Add(header.Key, [header.Value]);
		return this;
	}

	/// <summary>
	/// Add range and throws if already exists.
	/// </summary>
	/// <param name="headers">Headers to add from.</param>
	public FluentHttpHeaders AddRange(IDictionary<string, StringValues> headers)
	{
		foreach (var header in headers)
			Add(header.Key, header.Value);
		return this;
	}

	/// <summary>
	/// Add range and throws if already exists.
	/// </summary>
	/// <param name="headers">Headers to add from.</param>
	public FluentHttpHeaders AddRange(HttpHeaders headers)
	{
		foreach (var header in headers)
			_data.Add(header.Key, header.Value.ToArray());
		return this;
	}
	#endregion

	/// <summary>
	/// Get header by key or return null.
	/// </summary>
	/// <param name="header">Header to try get.</param>
	public StringValues Get(string header)
	{
		_data.TryGetValue(header, out var value);
		return value;
	}

	/// <summary>
	/// Get header as string by key or return null.
	/// </summary>
	/// <param name="header">Header to try get.</param>
	public string? GetValue(string header)
		=> _data.TryGetValue(header, out var value) ? value?[0] : null;

	/// <summary>
	/// Set single header add/update if exists instead of throwing.
	/// </summary>
	/// <param name="header">Header to add.</param>
	/// <param name="value">Header value to add.</param>
	public FluentHttpHeaders Set(string header, string value)
	{
		this[header] = [value];
		return this;
	}

	/// <summary>
	/// Set single header add/update if exists instead of throwing.
	/// </summary>
	/// <param name="header">Header to add.</param>
	/// <param name="values">Header values to add.</param>
	public FluentHttpHeaders Set(string header, StringValues values)
	{
		this[header] = values;
		return this;
	}

	/// <summary>
	/// Set range add/update if exists instead of throwing.
	/// </summary>
	/// <param name="headers">Headers to set from.</param>
	public FluentHttpHeaders SetRange(IDictionary<string, IEnumerable<string>> headers)
	{
		foreach (var header in headers)
			this[header.Key] = header.Value.ToArray();
		return this;
	}

	/// <summary>
	/// Set range add/update if exists instead of throwing.
	/// </summary>
	/// <param name="headers">Headers to set from.</param>
	public FluentHttpHeaders SetRange(IDictionary<string, string> headers)
	{
		foreach (var header in headers)
			Set(header.Key, header.Value);
		return this;
	}

	/// <summary>
	/// Set range add/update if exists instead of throwing.
	/// </summary>
	/// <param name="headers">Headers to set from.</param>
	public FluentHttpHeaders SetRange(IDictionary<string, string[]> headers)
	{
		foreach (var header in headers)
			this[header.Key] = header.Value;
		return this;
	}

	/// <summary>
	/// Set range add/update if exists instead of throwing.
	/// </summary>
	/// <param name="headers">Headers to set from.</param>
	public FluentHttpHeaders SetRange(IDictionary<string, StringValues> headers)
	{
		foreach (var header in headers)
			this[header.Key] = header.Value;
		return this;
	}

	/// <summary>
	/// Set range add/update if exists instead of throwing.
	/// </summary>
	/// <param name="headers">Headers to set from.</param>
	public FluentHttpHeaders SetRange(FluentHttpHeaders headers)
	{
		foreach (var header in headers)
			this[header.Key] = header.Value;
		return this;
	}

	/// <summary>
	/// Remove the specified header.
	/// </summary>
	/// <param name="header">Header to remove.</param>
	public FluentHttpHeaders Remove(string header)
	{
		_data.Remove(header);
		return this;
	}

	/// <summary>
	/// Determines whether the specified header exists.
	/// </summary>
	/// <param name="header">Header to remove.</param>
	public bool Contains(string header) => _data.ContainsKey(header);

	/// <summary>
	/// Set range add/update if exists instead of throwing.
	/// </summary>
	/// <param name="headers">Headers to set from.</param>
	public FluentHttpHeaders SetRange(HttpHeaders headers)
	{
		foreach (var header in headers)
			this[header.Key] = header.Value.ToArray();
		return this;
	}

	/// <summary>
	/// Configure header options.
	/// </summary>
	/// <param name="configure">Configure options action.</param>
	public FluentHttpHeaders WithOptions(Action<FluentHttpHeadersOptions> configure)
	{
		if (_options == DefaultOptions)
			_options = new();
		configure(_options);
		return this;
	}

	/// <summary>
	/// Converts headers to hash string.
	/// </summary>
	public string ToHashString()
	{
		var headers = (IEnumerable<KeyValuePair<string, string[]>>)_data;

		if (_options.HashingExclude != null)
			headers = headers.Where(x => !_options.HashingExclude(x));

		return headers.ToFormattedString();
	}

	/// <inheritdoc />
	public IEnumerator<KeyValuePair<string, string?[]?>> GetEnumerator() => _data.GetEnumerator();

	/// <summary>
	/// Converts to string.
	/// </summary>
	public override string ToString() => ToHashString();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	/// <summary>
	/// Converts to dictionary.
	/// </summary>
	public Dictionary<string, string?[]?> ToDictionary() => _data;

	FluentHttpHeaders IFluentHttpHeaderBuilder<FluentHttpHeaders>.WithHeader(string key, string value) => Add(key, value);
	FluentHttpHeaders IFluentHttpHeaderBuilder<FluentHttpHeaders>.WithHeader(string key, StringValues values) => Add(key, values);
	FluentHttpHeaders IFluentHttpHeaderBuilder<FluentHttpHeaders>.WithHeaders(IDictionary<string, string> headers) => SetRange(headers);
	FluentHttpHeaders IFluentHttpHeaderBuilder<FluentHttpHeaders>.WithHeaders(IDictionary<string, string[]> headers) => SetRange(headers);
	FluentHttpHeaders IFluentHttpHeaderBuilder<FluentHttpHeaders>.WithHeaders(IDictionary<string, StringValues> headers) => SetRange(headers);
	FluentHttpHeaders IFluentHttpHeaderBuilder<FluentHttpHeaders>.WithHeaders(FluentHttpHeaders headers) => SetRange(headers);
}

// headers accessors
public partial class FluentHttpHeaders
{
	/// <summary>
	/// Gets or sets the Accept header.
	/// </summary>
	public StringValues Accept
	{
		get => Get(HeaderTypes.Accept);
		set => this[HeaderTypes.Accept] = value;
	}

	/// <summary>
	/// Gets or sets the Accept-Language header.
	/// </summary>
	public StringValues AcceptLanguage
	{
		get => Get(HeaderTypes.AcceptLanguage);
		set => this[HeaderTypes.Accept] = value;
	}

	/// <summary>
	/// Gets or sets the Authorization header.
	/// </summary>
	public string? Authorization
	{
		get => Get(HeaderTypes.Authorization);
		set => this[HeaderTypes.Authorization] = value is null ? null : [value];
	}

	/// <summary>
	/// Gets or sets the Cache-Control header.
	/// </summary>
	public string? CacheControl
	{
		get => Get(HeaderTypes.CacheControl);
		set => this[HeaderTypes.CacheControl] = value is null ? null : [value];
	}

	/// <summary>
	/// Gets or sets the Content-Type header.
	/// </summary>
	public string? ContentType
	{
		get => Get(HeaderTypes.ContentType);
		set => this[HeaderTypes.ContentType] = value is null ? null : [value];
	}

	/// <summary>
	/// Gets or sets the User-Agent header.
	/// </summary>
	public string? UserAgent
	{
		get => Get(HeaderTypes.UserAgent);
		set => this[HeaderTypes.UserAgent] = value is null ? null : [value];
	}

	/// <summary>
	/// Gets or sets the X-Forwarded-For header.
	/// </summary>
	public StringValues? XForwardedFor
	{
		get => Get(HeaderTypes.XForwardedFor);
		set => this[HeaderTypes.XForwardedFor] = value;
	}

	/// <summary>
	/// Gets or sets the X-Forwarded-Host header.
	/// </summary>
	public string? XForwardedHost
	{
		get => Get(HeaderTypes.XForwardedHost);
		set => this[HeaderTypes.XForwardedHost] = value is null ? null : [value];
	}
}

/// <summary>
/// System.Text.Json converter for <see cref="FluentHttpHeaders"/>, serialized as an object of header name to values e.g. <c>{"Accept":["json"]}</c>.
/// </summary>
public sealed class FluentHttpHeadersJsonConverter : JsonConverter<FluentHttpHeaders>
{
	/// <inheritdoc />
	public override FluentHttpHeaders? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var data = JsonSerializer.Deserialize<Dictionary<string, string?[]?>>(ref reader, options);
		if (data is null)
			return null;

		var headers = new FluentHttpHeaders();
		foreach (var (key, value) in data)
			headers[key] = value;
		return headers;
	}

	/// <inheritdoc />
	public override void Write(Utf8JsonWriter writer, FluentHttpHeaders value, JsonSerializerOptions options)
	{
		writer.WriteStartObject();
		foreach (var (key, values) in value)
		{
			writer.WritePropertyName(key);
			JsonSerializer.Serialize(writer, values, options);
		}
		writer.WriteEndObject();
	}
}
