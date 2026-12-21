# Fluently Http Changelog

[_vNext_](https://github.com/sketch7/FluentlyHttpClient/compare/6.0.0...6.1.0) (202X-X-X)

## [6.0.0](https://github.com/sketch7/FluentlyHttpClient/compare/5.0.0...6.0.0) (2026-X-X)

### Features

- **request builder:** expose `CancellationToken` (set via `WithCancellationToken`)
- **request builder:** `ReturnAsString`, `ReturnAsStream` and `ReturnAsByteArray` honour the request cancellation token
- **http client:** `Get`, `Post`, `Put`, `Patch` and `Delete` extensions accept an optional `CancellationToken`
- **http client:** `Send(HttpRequestMessage)` accepts an optional `CancellationToken`
- **http client:** HTTP `QUERY` support: `AsQuery()` request builder method and `Query<T>(uri, data)` simple API
- **caching:** `IResponseCacheService`, `IHttpResponseSerializer.Serialize` and `FluentHttpResponse.Clone` accept an optional `CancellationToken`; response cache and logger middleware honour the request token

### Bug Fixes

- **http client:** pass the request cancellation token (`WithCancellationToken`) to `HttpClient.SendAsync`, so cancelling it aborts the in-flight HTTP call instead of waiting for the client timeout

### BREAKING CHANGES

- **formatters:** System.Text.Json (`SystemTextJsonMediaTypeFormatter`) is the default JSON formatter, with `JsonSerializerDefaults.Web` (camelCase, case-insensitive read); the Newtonsoft `JsonMediaTypeFormatter` is no longer registered (`Formatters.JsonFormatter` is `null`) - add it explicitly to opt in (see README)
- **formatters:** `SystemTextJsonMediaTypeFormatter` default options changed from camelCase-only to `JsonSerializerDefaults.Web`; it now also handles `text/json`, any type (e.g. anonymous bodies) and empty bodies (returns `default`)
- **caching:** request hash body content is serialized with System.Text.Json, so request hashes change (existing cache entries will miss)
- **entity:** `DataSerializer` uses System.Text.Json (stored headers/request message format changed); existing cached rows may not deserialize - clear the cache table when upgrading. No direct `Newtonsoft.Json` dependency
- **headers:** `FluentHttpHeaders` serializes with System.Text.Json as an object (`{"Accept":["json"]}`) via `FluentHttpHeadersJsonConverter`
- **query string:** values are formatted culture invariant by default (`QueryStringOptions.DefaultValueFormatter`): `bool` as `true`/`false` (was `True`/`False`), dates/times as ISO 8601 `O`, numbers etc. with the invariant culture (was current culture), enums by name (unchanged); also for collection items. Comma-separated collection items use the configured `ValueEncoder` (was always `HttpUtility.UrlEncode`)
- **http client:** `IFluentHttpClient.Send(HttpRequestMessage)` is now `Send(HttpRequestMessage, CancellationToken = default)`; custom implementations must be updated
- **http client:** `Send(HttpRequestMessage)` no longer disposes the request message; it is owned (and disposed) by the caller
- **request builder:** `AsPatch()` sends the standard `PATCH` method (`HttpMethod.Patch`), was `Patch`; servers matching the method case-sensitively now receive `PATCH`
- **caching:** `IResponseCacheService.Get`/`Set` and `IHttpResponseSerializer.Serialize` take an optional `CancellationToken`; custom implementations must be updated
- **api:** methods which gained an optional `CancellationToken` parameter are binary breaking; recompile against 6.0

## [5.0.0](https://github.com/sketch7/FluentlyHttpClient/compare/4.1.1...5.0.0) (2026-05-09)

### Features

- **nullability:** improved nullable reference annotations

### BREAKING CHANGES

- **deps:** now target .net10
- **graphql:** remove obsolete `GqlQuery`

<!-- ## [4.2.0](https://github.com/sketch7/FluentlyHttpClient/compare/4.1.0...4.2.0) (2024-10-11) -->

## [4.1.1](https://github.com/sketch7/FluentlyHttpClient/compare/4.1.0...4.1.1) (2025-07-24)

### Features

- **transform value:** format value per key

## [4.1.0](https://github.com/sketch7/FluentlyHttpClient/compare/4.0.0...4.1.0) (2024-10-11)

### Features

- **logger middleware:** log pops individually for request/response
- **http client factory:** expose `Count` to know how many clients are registered
- **http client builder:** auto register client into factory - can be omitted via `WithAutoRegisterFactory` (or `.Build(skipAutoRegister: true)`)
- **service collection:** configurable defaults on `services.AddFluentlyHttpClient`

## [4.0.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.6...4.0.0) (2024-07-24)

### Features
- **http client builder:** configurable http version/policy via `WithVersion`, `WithVersionPolicy`
- **http client builder:** defaults to http version http2.0
- **media type formatter:** add `SystemTextJsonFormatter` `.ConfigureFormatters(x => x.Default = x.Formatters.SystemTextJsonFormatter())`

### Performance
- **logging:** middleware loggings changed to compile-time logging
- **request builder:** uri interpolation regex compile-time

### BREAKING CHANGES

- **deps:** now target .net8
- **http request:** remove deprecated `FluentHttpRequest.Formatters`
- **models:** change several options/context models to `record`'s

## [3.9.6](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.5...3.9.6) (2024-06-11)

### Features

- **util:** add `QueryStringOptions.WithCollectionKeyFormatter` to be able to format keys only e.g. convert php like by appending `[]` to the key
- **deps:** update `Newtonsoft.Json` and `Microsoft.AspNet.WebApi.Client` fixing vulnerability warnings

## [3.9.5](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.4...3.9.5) (2024-03-22)

### Features

- **util:** add `QueryStringOptions.WithValueEncoder` to configure value encoding

## [3.9.4](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.3...3.9.4) (2023-07-07)

### Bug Fixes

- **headers:** changed case insensitive for getting value

## [3.9.3](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.2...3.9.3) (2023-06-09)

### Chore

- **ci:** migrate ci to github actions
- **all:** refactor global namespaces, global usings, filescoped namespaces etc...

## [3.9.2](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.1...3.9.2) (2022-09-26)

### Bug Fixes

- **util:** fix adding querystring when collection is empty and is not first value to be added

## [3.9.1](https://github.com/sketch7/FluentlyHttpClient/compare/3.9.0...3.9.1) (2021-01-06)

### Bug Fixes

- **http client builder:** inherit `WithBaseUrlTrailingSlash` for sub clients

## [3.9.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.8.0...3.9.0) (2020-04-03)

### Features

- **http client:** allow empty baseUrl and not mandatory anymore
- **http client:** `HttpRequestMessage` are being disposed after sending
- **http client:** add better support for file uploads (from: path, stream, bytes) e.g.
```cs
var multiForm = new MultipartFormDataContent
{
  { "hero", "Jaina" }
};
multiForm.AddFile("file", "./animal-mustache.jpg");
httpClient.CreateRequest("/api/sample/upload")
  .AsPost()
  .WithBodyContent(multiForm)
```
- **header builder:** add `WithBasicAuthentication` and `WithBasicAuthentication(username, password)` (`username:password` base64 encoded)

## [3.8.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.7.2...3.8.0) (2019-12-11)

### Features

- **logger middleware:** add condense mode which reduces clutter logs, add timings in responses. This might make a bit Timer logger a bit redundant, however log level thershold is not implemented. Unless its really needed removing `TimerMiddleware` from the pipeline it is suggested.
- **graphql:** add `OperationName`
- **graphql:** rename `GqlQuery` to `GqlRequest`
- **csharp:** initial nullability support

### Bug Fixes

- **logger middleware:** when `ShouldLogDetailedRequest` is specified and had content null was not logging headers

### Deprecated code

- **graphql:** rename `GqlQuery`

## [3.7.2](https://github.com/sketch7/FluentlyHttpClient/compare/3.7.1...3.7.2) (2019-10-08)

### Bug Fixes

- **timer middleware:** change non warning timing log to `Debug` instead of `Info` (as it was too spammy especially when used with `LoggerMiddleware`)

## [3.7.1](https://github.com/sketch7/FluentlyHttpClient/compare/3.7.0...3.7.1) (2019-10-07)

### Bug Fixes

- **http client:** attempt to fix issue `RequestTracker.push` internal Dictionary throws error on TryGet in certain scenarios (possibly concurrency)

## [3.7.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.6.0...3.7.0) (2019-09-09)

### Features

- **logging:** add headers to log message in `LoggerHttpMiddleware`

## [3.6.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.5.0...3.6.0) (2019-09-04)

### Features

- **headers:** add several utility methods
  - `ctor IDictionary<string, StringValues>`
  - `Add(string, StringValues)`
  - `Remove(string)`
  - `Contains(string)`
- **util:** querystring options `WithValueFormatter` now sets also `WithCollectionItemFormatter`
- **util:** querystrings now ignore `private`, `protected` and properties marked with `IgnoreDataMemberAttribute` when using `.WithQueryParams` or so

### Deprecated code

- **util:** `WithCollectionItemFormatter` deprecated in favor of `WithValueFormatter` as it will work for all query string values - collection items and props

## [3.5.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.4.0...3.5.0) (2019-09-03)

### Features

- **util:** add querystring option `WithValueFormatter` similar to `WithCollectionItemFormatter` to format each value e.g. enum formatter

### Deprecated code

- **util:** query options deprecate `CollectionItemFormatter` and `KeyFormatter` with `WithCollectionItemFormatter`, `WithKeyFormatter` instead of exposing func directly

## [3.4.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.3.2...3.4.0) (2019-08-26)

### Features

- **http client builder:** add `WithBaseUrlTrailingSlash` to control whether to include trailing slashes or not in base url

## [3.3.2](https://github.com/sketch7/FluentlyHttpClient/compare/3.3.1...3.3.2) (2019-08-20)

### Bug Fixes

- **http request:** `HttpRequestMessage.Properties` were not being flown to `FluentHttpRequest` when using raw client
- **http client:** fix issue when using `Send(HttpRequestMessage request)` (raw send) was creating `FluentHttpResponse` twice and the second which is returned was not including the `.Items`

## [3.3.1](https://github.com/sketch7/FluentlyHttpClient/compare/3.3.0...3.3.1) (2019-06-12)

### Bug Fixes

- **http request:** add `Items` from `FluentHttpRequestBuilder` which where missing when executing requests using `FluentHttpClient.RawHttpClient`

## [3.3.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.2.1...3.3.0) (2019-05-29)

### Features

- **http client:** implicit conversion between `FluentHttpClient` and `HttpClient`
- **http client:** retain middleware logic when using `FluentHttpClient.RawHttpClient`
- **http client:** add overload `Send(HttpRequestMessage request)` for better interoperability with the native when already having `HttpRequestMessage`
- **headers:** `FluentHttpHeaders` now implements `IFluentHttpHeaderBuilder`, any extension methods added to `IFluentHttpHeaderBuilder` will be available for `FluentHttpHeaders` also, along with `FluentHttpClientBuilder` and `FluentHttpRequestBuilder`
- **middleware context:** `FluentHttpMiddlewareClientContext` now includes formatters

### Deprecated code

- **request:** `FluentHttpRequest.Formatters` is now deprecated, this was added to be passed down to middleware. Now instead use the `FluentHttpMiddlewareClientContext.Formatters`

## [3.2.1](https://github.com/sketch7/FluentlyHttpClient/compare/3.2.0...3.2.1) (2019-05-21)

### Bug Fixes

- **http client builder:** fix formatters' merging when creating sub clients

## [3.2.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.1.1...3.2.0) (2019-05-07)

### Features

- **request builder:** when using `WithQueryParams` and configure options or configure options with `WithQueryParamsOptions` will inherit from the previous configured options instead of the defaults

## [3.1.1](https://github.com/sketch7/FluentlyHttpClient/compare/3.1.0...3.1.1) (2019-05-02)

### Features

- **http client:** client identifier inherits parent's e.g. `{parentId}.{id}` in the future this will be configurable

### Bug Fixes

- **request builder:** fix request without path to build full uri with base correctly

## [3.1.0](https://github.com/sketch7/FluentlyHttpClient/compare/3.1.0...3.1.0) (2019-04-25)

### Features

- **request builder:** now supports request without `Uri` to use only `BaseUri`

## [3.0.1](https://github.com/sketch7/FluentlyHttpClient/compare/3.0.0...3.0.1) (2019-04-12)

### Bug Fixes

- **headers:** `_data` was `public` now is set to `private` as intended

## [3.0.0](https://github.com/sketch7/FluentlyHttpClient/compare/2.2.0...3.0.0) (2019-04-12)

Middleware has been reworked, its now much more efficient as it creates instances per middleware per client, instead of every request.

### Features

- **middleware:** middleware has been reworked, and now are much more efficient
- **middleware:** middleware now logs the identifier in source e.g. `FluentlyHttpClient.Middleware.sketch7.Timer`, given HttpClient identifier was `sketch7`,
  so logs can be more fine controlled
- **headers:** add `FluentHttpHeaders` since `HttpHeaders` (and all implementations) cannot create instances of, and changed all implementations to use it instead of `Dictionary<string, string>`
- **util:** add several extensions when working with `HttpHeaders`
- **http request:** now exposes the request builder
- **http request:** add request hash `FluentHttpRequest.GetHash`, `FluentHttpRequestBuilder.WithRequestHashOptions` which can be used to build an id hash for the request
- **request builder:** add `IFluentHttpMessageItems` which `FluentHttpRequestBuilder`, `FluentHttpRequest` and `FluentHttpResponse` implements, so items extension methods can target all
- **http client builder:** `WithBaseUrl` now accepts optional bool `replace` which will append to the existing. Useful when creating sub client to inherit and continue adding to it
- **response caching middleware:** implemented response caching middleware `UseResponseCaching` which the intention is not for performance improvements but more to proxy/mocking, as it copies responses and serve them if they were already requested.
  We also implemented remote caching which stores in database using EntityFramework see [FluentlyHttpClient.Entity](./src/FluentlyHttpClient.Entity/README.md). It can also be extended to implement custom stores e.g. we have another which is for Microsoft Orleans (not published - yet)

### Bug Fixes

- **http client:** fix `identifier` for sub client when using `CreateClient` was being replaced by the parent's instead of the one specified
- **http client builder:** fix an issue when base url doesn't contain a trailing `/` in certain cases it will trim last value e.g. http://myapi.com/v1 would result in http://myapi.com

### BREAKING CHANGES

Even though breaking changes are quite a lot, most of them are more internal

- **middleware:** `FluentHttpRequestDelegate` has been removed in favor of `FluentHttpMiddlewareDelegate`
- **middleware:** `IFluentHttpMiddlewareRunner` and `FluentHttpMiddlewareRunner` has been reworked
- **middleware:** `IFluentHttpMiddleware` changed from `Invoke(FluentHttpRequest)` to `Invoke(FluentHttpMiddlewareContext)`
- **middleware:** renamed `MiddlewareConfig` to `FluentHttpMiddlewareConfig` for consistency
- **http client builder:** `FluentHttpClientOptions` changed `List<MiddlewareConfig> Middleware` to `FluentHttpMiddlewareBuilder MiddlewareBuilder`
- **http client factory:** removed `Add(FluentHttpClientOptions)` from `IFluentHttpClientFactory` and moved it as an extension method
- **exceptions:** exceptions has been moved correctly to `FluentlyHttpClient` namespace
- **util:** querystrings now defaults to camel casing instead of lower casing
- **request builder:** `FluentHttpRequestBuilder.WithQueryParams(object, bool)` has been removed
- **request builder:** change headers from `Dictionary<string, string>` to `FluentHttpHeaders`
- **http client builder:** change options headers from `Dictionary<string, string>` to `FluentHttpHeaders`

See [these changes](https://github.com/sketch7/FluentlyHttpClient/pull/25/files#diff-efc205ab9587ec42db3de44d14c0ce86)
in order to help you update an existing middleware to the new version (fear not, changes are minimal :)).

## [2.2.0](https://github.com/sketch7/FluentlyHttpClient/compare/2.1.2...2.2.0) (2019-03-03)

- **http client:** now able to create a new http client from an existing one and inheriting options with `CreateClient`
- **http client builder:** add `FromOptions` which gets configured via `FluentHttpClientOptions`
- **http client builder:** rename `Build` to `BuildOptions` and `Build` now returns the http client
- **http client builder:** `WithRequestBuilderDefaults` now will combine previous defaults instead of replacing them.
  If you want to replace the previous defaults (as it was working), use `WithRequestBuilderDefaults(..., replace: true)`.
  This behavior is changed because its more expected that they are combined, especially when creating a sub-client and adding/changing request defaults would loose the previous defaults from the creator (parent).
- **http client factory:** add overload `Add(IFluentHttpClient)`

### BREAKING CHANGES

- **http client builder:** `Build` has been renamed to `BuildOptions` and add `Build` which now returns an Http Client.
  _Most probably it won't affect anyone since its more for internal use_

## [2.1.2](https://github.com/sketch7/FluentlyHttpClient/compare/2.1.1...2.1.2) (2018-10-24)

### Chore

- **build:** build correctly as `Release` mode

## [2.1.1](https://github.com/sketch7/FluentlyHttpClient/compare/2.1.0...2.1.1) (2018-10-13)

### Features

- **util:** expose FluentlyHttpClient version via `FluentlyHttpClientMeta.Version`

## [2.1.0](https://github.com/sketch7/FluentlyHttpClient/compare/2.0.1...2.1.0) (2018-09-14)

### Features

- **util:** implemented more powerful options to querystring

  - `CollectionMode` - this will allow to configure collection items in querystrings as below:
    - `KeyPerValue` e.g. `"filter=assassin&filter=fighter"`
    - `CommaSeparated` e.g. `"filter=assassin,fighter"`
  - `CollectionItemFormatter` - Allows you to format item value e.g. take enum description value. (see tests)
  - `KeyFormatter` - Allows you to format key with via a custom function e.g. lowercase, camelCase, PascalCase and you can utilize other libraries such as [humanizer](http://humanizr.net/).

- **request builder:** now using the new querystring options `WithQueryParams(object queryParams, QueryStringOptions options)` (and similar with `Action`)
- **request builder:** `WithQueryParamsOptions(QueryStringOptions options)` (and similar with `Action`) which can be used nicer in conjuction with `WithRequestBuilderDefaults` as below:

```cs
clientBuilder.WithRequestBuilderDefaults(builder =>
  builder.WithQueryParamsOptions(opts =>
  {
    opts.CollectionMode = QueryStringCollectionMode.CommaSeparated;
    opts.KeyFormatter = key => key.ToUpper();
  })
);
```

### Deprecated code

- **request builder:** `WithQueryParams(object queryParams, bool lowerCaseQueryKeys)` has been marked as obsolete, instead the newly `WithQueryParams(object queryParams, Action<QueryStringOptions> configure)`.
  e.g. `WithQueryParams(params, opts => opts.KeyFormatter = key => key.ToLower())`

## [2.0.1](https://github.com/sketch7/FluentlyHttpClient/compare/2.0.0...2.0.1) (2018-07-31)

### Bug Fixes

- **querystring builder:** fix issue with query string when have multiple values.

## [2.0.0](https://github.com/sketch7/FluentlyHttpClient/compare/1.4.5...2.0.0) (2018-06-24)

### Features

- **deps:** update to .net standard 2.0 + .net core 2.1.
- **deps:** remove `WinInsider.System.Net.Http.Formatting` and replaced with `Microsoft.AspNet.WebApi.Client`.
- **http client:** now using `IHttpClientFactory` inorder to create `HttpClient` (without message handler)
- **services:** `AddFluentlyHttpClient` now uses `TryAddSingleton` and registers `AddHttpClient`
- **request builder:** when building querystring now supports collections

  e.g. `Roles = new List<string> { "warrior", "assassin" }` => `roles=warrior&roles=assassin`

- **timer middleware:** add `UseTimer(this FluentHttpClientBuilder builder, Action<TimerHttpMiddlewareOptions> configure = null)` overload.
- **logger middleware:** add `WithLoggingOptions(this FluentHttpRequestBuilder builder, Action<LoggerHttpMiddlewareOptions> configure = null)` overload.
- **logger middleware:** add `UseLogging(this FluentHttpClientBuilder builder, Action<LoggerHttpMiddlewareOptions> configure = null)` overload.

### Changes

- **timer middleware:** increase warning threshold to `400`ms by default.

### BREAKING CHANGES

- Removed deprecated code
  - `IDictionary.Set`, `FluentHttpClientBuilder.Withdentifier` (typo) and `FluentHttpClientBuilder.WithFormatters`

## [1.4.4](https://github.com/sketch7/FluentlyHttpClient/compare/1.4.3...1.4.4) (2018-06-11)

### Bug Fixes

- **request builder:** fix issue with query string `.WithQueryParams` when value is empty string.

## [1.4.3](https://github.com/sketch7/FluentlyHttpClient/compare/1.4.2...1.4.3) (2018-04-07)

### Bug Fixes

- **request builder:** losen parsing for `userAgent` header, since errors are thrown when having user agent like the below which seems to be still valid.
  `Mozilla/5.0 (Linux; Android 6.0; vivo 1601 Build/MRA58K; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/63.0.3239.111 Mobile Safari/537.36 [FB_IAB/FB4A;FBAV/153.0.0.53.88;]`

## [1.4.2](https://github.com/sketch7/FluentlyHttpClient/compare/1.4.1...1.4.2) (2018-03-18)

### Features

- **timer middleware:** now logs even when an exception is thrown, which might be useful when a timeout has triggered.
- **timer middleware:** `SetTimeTaken` now returns `FluentHttpResponse` instead of `void`.

## [1.4.1](https://github.com/sketch7/FluentlyHttpClient/compare/1.4.0...1.4.1) (2018-03-04)

### Bug Fixes

- **request builder:** items within request/response e.g. time taken (from timer middleware) were updating the request builder items which
  was causing susequent requests built by the same request builder to fail.
- **http client builder:** `Withdentifier` has been renamed correctly to `WithIdentifier` previous one was marked as obsolete.

### Deprecated code

- **http client builder:** `Withdentifier` has been marked as obsolete, instead the newly `WithIdentifier`.

## [1.4.0](https://github.com/sketch7/FluentlyHttpClient/compare/1.3.0...1.4.0) (2018-03-03)

### Features

- **logger middleware:** add `LoggerHttpMiddlewareOptions` to configure `ShouldLogDetailedRequest` and `ShouldLogDetailedResponse`.
- **logger middleware:** add `WithLoggingOptions` on request builder, to specify options per request.
- **timer middleware:** add `WithTimerWarnThreshold` on request builder, to specify options per request.

## [1.3.0](https://github.com/sketch7/FluentlyHttpClient/compare/1.2.1...1.3.0) (2018-02-24)

### Features

- **http client builder:** add `ConfigureFormatters` which now able to configure `Default` formatter to be used.
- **sample:** add sample for MessagePack formatter - see `MessagePackIntegrationTest` and `MessagePackMediaTypeFormatter`.

### Deprecated code

- **http client builder:** `WithFormatters` has been marked as obsolete, instead the newly `ConfigureFormatters`.

## [1.2.1](https://github.com/sketch7/FluentlyHttpClient/compare/1.2.0...1.2.1) (2018-02-16)

### Bug Fixes

- **regex extensions:** `ReplaceTokens` now validates object instead of throwing null reference exception.
  This now will give better errors when using interpolations without value.
- **request builder:** `WithQueryParams` now omits query param when value is null instead of null reference exception.

### Deprecated code

- **collection extensions:** `Set` has been marked as obsolete, as it can be replaced by 1 liner.

## [1.2.0](https://github.com/sketch7/FluentlyHttpClient/compare/1.1.0...1.2.0) (2018-01-12)

### Features

- **graphql:** add support for GraphQL to have simpler api's specifically for GraphQL. (thanks to [Kurt Cassar](https://github.com/nismolo) for contribution)
- **consts:** add `XForwardedFor` in `HeaderTypes`.

New apis such as:

- `fluentHttpClient.CreateGqlRequest(query)` - Creates a new HTTP request and configure for GraphQL.
- `requestBuilder.AsGql(query)` - Configures an existing HTTP request builder as a GraphQL request.
- `requestBuilder.ReturnAsGqlResponse<T>()` - Sends request and unwrap GraphQL data to be available directly in the `.Data`.

See documentation for an example on how it can be used.

## [1.1.0](https://github.com/sketch7/FluentlyHttpClient/compare/1.0.0...1.1.0) (2017-07-02)

### Features

- **request builder:** implement `WithItem` which allows to set custom items that can be used to share data within the scope of request, response, and middleware.
- **request builder:** add `WithUserAgent` extension.
- **request builder:** add validation for request when 'GET' and has body content, to not be allowed. As it will blow up the underlying HttpClient.

- **request:** add `Formatters` which can be useful for middleware.
- **message state:** extract interface `IFluentHttpMessageState`, which both `FluentHttpRequest` and `FluentHttpResponse` implements.
  This will allow sharing implementations for extensions methods across `FluentHttpRequest` and `FluentHttpResponse` related to `Items`.

- **header builder:** extract interface `IFluentHttpHeaderBuilder`, which both `FluentHttpClientBuilder` and `FluentHttpRequestBuilder` implements.
  This will allow sharing implementations for extensions methods across `FluentHttpClientBuilder` and `FluentHttpRequestBuilder` related to `Headers`.

- **http client builder:** formatter JSON is now configured with camelcase property names by default.
- **http client builder:** now shares request builder headers extensions such as `WithUserAgent` and `WithBearerAuthentication`.
- **http client builder:** implement `ConfigureDefaults` which enables to configure defaults for newly created http clients.

- **logger middleware:** add extension method `UseLogging`.

- **consts:** add constants for headers and auth schemes `HeaderTypes` and `AuthSchemeTypes`

## [1.0.0](https://github.com/sketch7/FluentlyHttpClient/compare/0.3.0...1.0.0) (2017-06-30)

### Features

- **http client factory:** `Remove` now disposes `IFluentHttpClient`.
- **http client builder:** implement `WithFormatters` to be able to configure formatters.

- **http client:** implement `IDisposable` in order to dispose underlying `HttpClient`.

- **request builder:** implement `ReturnAsString`, `ReturnAsStream` and `ReturnAsByteArray`.

- **request:** `Method` and `Uri` has now also setters.
- **request:** add `Items` in order to share state across requests/response.

- **response:** `StatusCode` and `ReasonPhrase` has now also setters.
- **response:** `Items` now are shared with request.
- **response:** expose `Content` from `Message`.

- **middleware:**now supports arguments via `UseMiddleware<T>(args)`.

- **timer middleware:** now supports options, for configure `WarnThreshold`.
- **timer middleware:** add extension method `UseTimer` for convience.

### Code Refactoring

- **http client builder:** rename `AddMiddleware` to `UseMiddleware`.
- **http client builder:** `UseMiddleware<T>`, <T> is now constrained with `IFluentHttpMiddleware`.

- **request:** rename `Url` to `Uri`.

### BREAKING CHANGES

- `FluentHttpClientBuilder.AddMiddleware` has been renamed to `FluentHttpClientBuilder.UseMiddleware`.
- `FluentHttpClientBuilder.UseMiddleware` is now constrained with `IFluentHttpMiddleware`.
- `FluentHttpRequest.Url` has been renamed to `FluentHttpRequest.Uri`.
- `FluentHttpRequest` rename `RawRequest` to `Message`
- `FluentHttpResponse` rename `RawResponse` to `Message`

## [0.3.0](https://github.com/sketch7/FluentlyHttpClient/compare/0.2.1...0.3.0) (2017-06-28)

### Features

- **http client factory:** validate options on `Add`, in order to have better errors.
- **http client factory:** add default options to reduce the amount of config required (when not specified).
- **http client factory:** `Add` now returns newly created `FluentHttpClient`.
- **http client factory:** implement `WithRequestBuilderDefaults` additional hook in order customize `FluentHttpRequestBuilder` on creation.
- **http client factory:** implement `WithMessageHandler` in order to replace the HTTP stack for the HTTP client.
- **http client factory:** implement `Add` with `FluentHttpClientOptions`.
- **http client factory:** extract interface `IFluentHttpClientFactory` from `FluentHttpClientFactory`.

- **http client builder:** add new method `AddMiddleware(Type)`.
- **http client builder:** align naming with request builder.

- **request builder:** implement `WithSuccessStatus` to specify or not whether to throw or not when request is not successful.
- **request builder:** implement `WithCancellationToken` to be able to cancel http request.
- **request builder:** Http method now defaults as `Get`.

- **http client:** implement `Patch` and `Delete` methods.
- **http client:** extract interface `IFluentHttpClient` from `FluentHttpClient`.

### BREAKING CHANGES

- `IFluentHttpResponse` has been removed and added `FluentHttpResponse` instead. In addition, most of `FluentHttpResponse<T>` method has been changed with `FluentHttpResponse`.
  Most of the changes should only effect the internals, apart from middlewares.
- Now requests created by `FluentHttpRequestBuilder` won't throw unless specified when request is not succeeded.
- `FluentHttpClientFactory.Add` now returns the new `FluentHttpClient` instance instead of `FluentHttpClientFactory`.
- `FluentHttpClientBuilder` methods naming alignment
  - `SetBaseUrl` => `WithBaseUrl`
  - `SetTimeout` => `WithTimeout`
  - `AddHeader` => `WithHeader`
  - `AddHeaders` => `WithHeaders`
  - `AddHeaders` => `WithHeaders`
- Middleware related has been moved to `FluentlyHttpClient.Middleware` namespace, this effects:
  - `LoggerHttpMiddleware`
  - `TimerHttpMiddleware`
  - `IFluentHttpMiddleware`
  - `IFluentHttpMiddlewareRunner`
- `FluentHttpClientFactory` usages now is changed with `IFluentHttpClientFactory`
- `FluentHttpClient` usages now is changed with `IFluentHttpClient`

## [0.2.1](https://github.com/sketch7/FluentlyHttpClient/compare/0.2.0...0.2.1) (2017-06-25)

### Features

- **request builder:** validate request on `Build`, in order to have better errors.
- **request builder:** implement query string `WithQueryParams`.
- **request builder:** implement headers `WithHeader`, `WithHeaders` and `WithBearerAuthentication`.

- **http client:** implement `Send` method with `FluentHttpRequest`.

- **http client builder:** implement `AddHeaders` which accepts a dictionary.
- **http client builder:** `AddHeader` now replaces, instead of throwing when already defined.
