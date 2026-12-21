namespace FluentlyHttpClient;

/// <summary>
/// Fluent HTTP client extensions.
/// </summary>
public static class FluentHttpClientExtensions
{
	/// <summary>
	/// Create and send a HTTP GET request and return content.
	/// </summary>
	/// <typeparam name="T">Type to deserialize content to.</typeparam>
	/// <param name="client">HTTP client instance.</param>
	/// <param name="uri">Request resource uri to send.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	/// <returns>Returns task with the result data.</returns>
	public static Task<T?> Get<T>(this IFluentHttpClient client, string? uri, CancellationToken cancellationToken = default)
		=> client.CreateRequest(uri)
			.AsGet()
			.WithSuccessStatus()
			.WithCancellationTokenIfSet(cancellationToken)
			.Return<T>();

	/// <summary>
	/// Create and send a HTTP POST request and return content.
	/// </summary>
	/// <typeparam name="T">Type to deserialize content to.</typeparam>
	/// <param name="client">HTTP client instance.</param>
	/// <param name="uri">Request resource uri to send.</param>
	/// <param name="data">Payload data content to send.</param>
	/// <param name="contentType">(Optional) content type to use when sending data.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	/// <returns>Returns task with the result data.</returns>
	public static Task<T?> Post<T>(this IFluentHttpClient client, string? uri, object data, MediaTypeHeaderValue? contentType = null, CancellationToken cancellationToken = default)
		=> client.CreateRequest(uri)
			.AsPost()
			.WithSuccessStatus()
			.WithBody(data, contentType)
			.WithCancellationTokenIfSet(cancellationToken)
			.Return<T>();

	/// <summary>
	/// Create and send a HTTP PUT request and return content.
	/// </summary>
	/// <typeparam name="T">Type to deserialize content to.</typeparam>
	/// <param name="client">HTTP client instance.</param>
	/// <param name="uri">Request resource uri to send.</param>
	/// <param name="data">Payload data content to send.</param>
	/// <param name="contentType">(Optional) content type to use when sending data.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	/// <returns>Returns task with the result data.</returns>
	public static Task<T?> Put<T>(this IFluentHttpClient client, string? uri, object data, MediaTypeHeaderValue? contentType = null, CancellationToken cancellationToken = default)
		=> client.CreateRequest(uri)
			.AsPut()
			.WithSuccessStatus()
			.WithBody(data, contentType)
			.WithCancellationTokenIfSet(cancellationToken)
			.Return<T>();

	/// <summary>
	/// Create and send a HTTP PATCH request and return content.
	/// </summary>
	/// <typeparam name="T">Type to deserialize content to.</typeparam>
	/// <param name="client">HTTP client instance</param>
	/// <param name="uri">Request resource uri to send.</param>
	/// <param name="data">Payload data content to send.</param>
	/// <param name="contentType">(Optional) content type to use when sending data.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	/// <returns>Returns task with the result data.</returns>
	public static Task<T?> Patch<T>(this IFluentHttpClient client, string? uri, object data, MediaTypeHeaderValue? contentType = null, CancellationToken cancellationToken = default)
		=> client.CreateRequest(uri)
			.AsPatch()
			.WithSuccessStatus()
			.WithBody(data, contentType)
			.WithCancellationTokenIfSet(cancellationToken)
			.Return<T>();

	/// <summary>
	/// Create and send a HTTP QUERY request and return content.
	/// </summary>
	/// <typeparam name="T">Type to deserialize content to.</typeparam>
	/// <param name="client">HTTP client instance</param>
	/// <param name="uri">Request resource uri to send.</param>
	/// <param name="data">Query payload to send as the body.</param>
	/// <param name="contentType">(Optional) content type to use when sending data.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	/// <returns>Returns task with the result data.</returns>
	public static Task<T?> Query<T>(this IFluentHttpClient client, string? uri, object data, MediaTypeHeaderValue? contentType = null, CancellationToken cancellationToken = default)
		=> client.CreateRequest(uri)
			.AsQuery()
			.WithSuccessStatus()
			.WithBody(data, contentType)
			.WithCancellationTokenIfSet(cancellationToken)
			.Return<T>();

	/// <summary>
	/// Create and send a HTTP DELETE request and return content.
	/// </summary>
	/// <typeparam name="T">Type to deserialize content to.</typeparam>
	/// <param name="client">HTTP client instance</param>
	/// <param name="uri">Request resource uri to send.</param>
	/// <param name="data">Payload data content to send.</param>
	/// <param name="contentType">(Optional) content type to use when sending data.</param>
	/// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
	/// <returns>Returns task with the result data.</returns>
	public static Task<T?> Delete<T>(this IFluentHttpClient client, string? uri, object data, MediaTypeHeaderValue? contentType = null, CancellationToken cancellationToken = default)
		=> client.CreateRequest(uri)
			.AsDelete()
			.WithSuccessStatus()
			.WithBody(data, contentType)
			.WithCancellationTokenIfSet(cancellationToken)
			.Return<T>();

	// no token passed keeps the one from the request builder defaults
	private static FluentHttpRequestBuilder WithCancellationTokenIfSet(this FluentHttpRequestBuilder builder, CancellationToken cancellationToken)
		=> cancellationToken.CanBeCanceled ? builder.WithCancellationToken(cancellationToken) : builder;
}
