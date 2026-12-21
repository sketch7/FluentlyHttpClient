using Microsoft.Extensions.Primitives;
using System.Diagnostics;
using System.Runtime.Serialization;
using static FluentlyHttpClient.Test.ServiceTestUtil;

// ReSharper disable InconsistentNaming
namespace Test;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class QueryStringTestParams
{
	private string DebuggerDisplay => $"Role: '{Role}', Class: '{Class}', Secret: '{Secret}'";

	public string? Role { get; set; }

	[IgnoreDataMember]
	public string? Secret { get; set; }

	protected string ProtectedStuff { get; set; } = "nobody";

	public string? Class { get; set; }
}

public class RequestBuilder_Build
{
	[Fact]
	public async Task WithoutUrl_ShouldUseBaseUrl()
	{
		var response = await GetNewClientFactory().CreateBuilder("abc")
			.WithBaseUrl("https://sketch7.com/api/heroes")
			.WithMockMessageHandler()
			.Build()
			.CreateRequest()
			.ReturnAsResponse();

		response.Message.RequestMessage?.RequestUri?.ToString().ShouldBe("https://sketch7.com/api/heroes/");
	}

	[Fact]
	public void WithBaseUrlEmpty_ShouldBeValid()
	{
		var request = GetNewRequestBuilder(configureClient: c => c.WithBaseUrl(string.Empty))
			.Build();

		request.Uri?.ToString().ShouldBe("/api");
	}

	[Fact]
	public async Task WithBaseUrlTrailingSlash_ShouldNotIncludeTrailingSlash()
	{
		var response = await GetNewClientFactory().CreateBuilder("abc")
			.WithBaseUrl("https://sketch7.com/oauth/token")
			.WithMockMessageHandler()
			.WithBaseUrlTrailingSlash(useTrailingSlash: false)
			.Build()
			.CreateRequest()
			.ReturnAsResponse();

		response.Message.RequestMessage?.RequestUri?.ToString().ShouldBe("https://sketch7.com/oauth/token");
	}

	[Fact]
	public async Task WithBaseUrlTrailingSlash_SubClient_ShouldNotIncludeTrailingSlash()
	{
		var response = await GetNewClientFactory().CreateBuilder("abc")
			.WithBaseUrl("https://sketch7.com/oauth/token")
			.WithMockMessageHandler()
			.WithBaseUrlTrailingSlash(useTrailingSlash: false)
			.Build()
			.CreateClient("abc-sub")
			.Build()
			.CreateRequest()
			.ReturnAsResponse();

		response.Message.RequestMessage?.RequestUri?.ToString().ShouldBe("https://sketch7.com/oauth/token");
	}

	[Fact]
	public async Task SubClientWithoutUrl_ShouldUseBaseUrl()
	{
		var response = await GetNewClientFactory().CreateBuilder("abc")
			.WithBaseUrl("https://sketch7.com/api/heroes")
			.WithMockMessageHandler()
			.Build()
			.CreateClient("sub")
			.WithBaseUrl("v1", replace: false)
			.Build()
			.CreateRequest()
			.ReturnAsResponse();

		response.Message.RequestMessage?.RequestUri?.ToString().ShouldBe("https://sketch7.com/api/heroes/v1/");
	}

	[Fact]
	public async Task WithoutUrlAndWithQueryString_ShouldInterpolateQueryString()
	{
		var response = await GetNewClientFactory().CreateBuilder("abc")
			.WithBaseUrl("https://sketch7.com/api/heroes/")
			.WithMockMessageHandler()
			.Build()
			.CreateRequest()
			.WithQueryParams(new { Language = "en" })
			.ReturnAsResponse();

		response.Message.RequestMessage?.RequestUri?.ToString().ShouldBe("https://sketch7.com/api/heroes/?language=en");
	}
}

public class RequestBuilder_WithUri
{
	[Fact]
	public void ShouldInterpolate()
	{
		var request = GetNewRequestBuilder()
			.WithUri("{Language}/heroes/{Hero}", new
			{
				Language = "en",
				Hero = "azmodan"
			}).Build();

		request.Uri?.ToString().ShouldBe("en/heroes/azmodan");
	}

	[Fact]
	public void NullValue_ShouldThrow()
	{
		var requestBuilder = GetNewRequestBuilder();
		Should.Throw<ArgumentNullException>(() => requestBuilder.WithUri("{Language}/heroes", new
		{
			Language = (string?)null
		}));
	}
}

public class RequestBuilder_WithQueryParams
{
	[Theory]
	[InlineData(QueryStringCollectionMode.KeyPerValue, "/users?email=a%2bb%40sketch7.com&exact=true&max=1.5&roles=admin&roles=dev")]
	[InlineData(QueryStringCollectionMode.CommaSeparated, "/users?email=a%2bb%40sketch7.com&exact=true&max=1.5&roles=admin,dev")]
	public void AnonymousObject_FormatsValuesAndCollections(QueryStringCollectionMode mode, string expected)
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/users")
			.WithQueryParams(new
			{
				Email = "a+b@sketch7.com",
				Exact = true,
				Max = 1.5m,
				Roles = new[] { "admin", "dev" },
			}, opts => opts.CollectionMode = mode).Build();

		request.Uri!.OriginalString.ShouldBe(expected);
	}

	[Fact]
	public void AddQuery()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7")
			.WithQueryParams(new
			{
				Page = 1,
				Filter = "all"
			}).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7?page=1&filter=all");
	}

	[Fact]
	public void AddWithoutAsModel()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7")
			.WithQueryParams(new
			{
				Page = 1,
				Filter = "all"
			}, c => c.WithKeyFormatter(null!)).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7?Page=1&Filter=all");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	public void NullOrEmptyValue_RemainAsIs(string? data)
	{
		string? filter = data;
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7")
			.WithQueryParams(new
			{
				filter,
			}).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7");
	}

	[Fact]
	public void NullValue_Omitted()
	{
		string? filter = null;
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7")
			.WithQueryParams(new
			{
				filter,
				Page = 1
			}).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7?page=1");
	}

	[Fact]
	public void AppendQuery()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7?hero=rex")
			.WithQueryParams(new
			{
				Page = 1,
				Filter = "all"
			}).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7?hero=rex&page=1&filter=all");
	}

	[Fact]
	public void EmptyObject_RemainAsIs()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7")
			.WithQueryParams(new { })
			.Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7");
	}

	[Fact]
	public void IgnoredAndInaccessibleProps_ShouldBeStripped()
	{
		var builder = GetNewRequestBuilder();

		var qsParams = new QueryStringTestParams
		{
			Role = "assassin",
			Secret = "trustme",
			Class = "rogue",
		};
		var request = builder.WithUri("/org/sketch7")
			.WithQueryParams(qsParams)
			.Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7?role=assassin&class=rogue");
	}

	[Fact]
	public void CollectionQueryString()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7/heroes")
			.WithQueryParams(new
			{
				Roles = new List<string> { "warrior", "assassin" },
				Powers = new List<int> { 1337, 2337 }
			}).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7/heroes?roles=warrior&roles=assassin&powers=1337&powers=2337");
	}

	[Fact]
	public void CollectionQueryString_CommaSeparated()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7/heroes")
			.WithQueryParams(new
			{
				Roles = new List<string> { "warrior", "assassin" },
			}, opts => opts.CollectionMode = QueryStringCollectionMode.CommaSeparated
			).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7/heroes?roles=warrior,assassin");
	}

	[Fact]
	public void InheritOptions_AsDefaults()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7/heroes")
			.WithQueryParamsOptions(opts => opts.CollectionMode = QueryStringCollectionMode.CommaSeparated)
			.WithQueryParams(new
			{
				Roles = new List<string> { "warrior", "assassin" },
			}, opts => opts.WithKeyFormatter(s => s.ToUpper())
			).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7/heroes?ROLES=warrior,assassin");
	}

	[Fact]
	public void WithQueryParamsOptions_MultipleCallsShouldKeepConfiguring()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7/heroes")
			.WithQueryParamsOptions(opts => opts.CollectionMode = QueryStringCollectionMode.CommaSeparated)
			.WithQueryParamsOptions(opts => opts.WithKeyFormatter(s => s.ToUpper()))
			.WithQueryParamsOptions(opts => opts.WithValuePerKeyFormatter(new Dictionary<string, Func<object, string>>()
			{
				["POWERS"] = val => (val is string valStr) ? valStr.ToUpper() : null!
			}))
			.WithQueryParams(new
			{
				Roles = new List<string> { "warrior", "assassin" },
				Powers = new List<string> { "medium", "high" }
			}
			).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7/heroes?ROLES=warrior,assassin&POWERS=MEDIUM,HIGH");
	}

	[Fact]
	public void WithQueryParamsOptions_ValuePerKeyTransform()
	{
		var builder = GetNewRequestBuilder();
		var request = builder.WithUri("/org/sketch7/heroes")
			.WithQueryParamsOptions(opts => opts.WithValuePerKeyFormatter(new Dictionary<string, Func<object, string>>()
			{
				["power"] = val => (val is string valStr) ? valStr.ToUpper() : null!,
				["dateTime"] = val => (val is DateTime valStr) ? valStr.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'") : null!
			}))
			.WithQueryParamsOptions(opts => opts.WithValueEncoder(x => x))
			.WithQueryParams(new
			{
				Role = "warrior",
				Power = "medium",
				DateTime = new DateTime(2025, 1, 1)
			}
			).Build();

		request.Uri?.ToString().ShouldBe("/org/sketch7/heroes?role=warrior&power=MEDIUM&dateTime=2025-01-01T00:00:00Z");
	}
}

public class RequestBuilder_BuildValidation
{
	[Fact]
	public void ThrowsErrorWhenMethodNotSpecified()
	{
		var builder = GetNewRequestBuilder();
		Should.Throw<RequestValidationException>(() => builder.WithMethod(null!).WithUri("/org").Build());
	}

	[Fact]
	public void ThrowsErrorWhenGetAndHasBodySpecified()
	{
		var requestBuilder = GetNewRequestBuilder()
			.AsGet()
			.WithBody(new { Name = "Kaboom!" });
		Should.Throw<RequestValidationException>(() => requestBuilder.Build());
	}
}

public class RequestBuilder_WithHeaders
{
	[Fact]
	public void AddHeader()
	{
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithHeader("chiko", "hex")
			;
		var request = builder.Build();

		var header = request.Headers.GetValues("chiko").FirstOrDefault();
		header.ShouldNotBeNull();
		header.ShouldBe("hex");
	}

	[Fact]
	public void AddHeaderStringValues()
	{
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithHeader("locale", new StringValues(["mt", "en"]))
			;
		var request = builder.Build();

		var headers = request.Headers.GetValues("locale");
		headers.ShouldNotBeNull();
		headers.ShouldBe(["mt", "en"]);
	}

	[Fact]
	public void AddAlreadyExistsHeader_ShouldReplace()
	{
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithHeader("chiko", "hex")
				.WithHeader("chiko", "hexII")
			;
		var request = builder.Build();

		var header = request.Headers.GetValues("chiko").FirstOrDefault();
		header.ShouldNotBeNull();
		header.ShouldBe("hexII");
	}

	[Fact]
	public void AddHeaders()
	{
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithHeaders(new Dictionary<string, string>
				{
					["chiko"] = "hexII",
					["locale"] = "mt-MT"
				})
			;
		var request = builder.Build();

		var chikoHeader = request.Headers.GetValues("chiko").FirstOrDefault();
		var localeHeader = request.Headers.GetValues("locale").FirstOrDefault();
		chikoHeader.ShouldNotBeNull();
		chikoHeader.ShouldBe("hexII");
		localeHeader.ShouldNotBeNull();
		localeHeader.ShouldBe("mt-MT");
	}

	[Fact]
	public void AddHeadersStringValues()
	{
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithHeaders(new Dictionary<string, StringValues>
				{
					["chiko"] = "hexII",
					["locale"] = "mt-MT"
				})
			;
		var request = builder.Build();

		var chikoHeader = request.Headers.GetValues("chiko").FirstOrDefault();
		var localeHeader = request.Headers.GetValues("locale").FirstOrDefault();
		chikoHeader.ShouldNotBeNull();
		chikoHeader.ShouldBe("hexII");
		localeHeader.ShouldNotBeNull();
		localeHeader.ShouldBe("mt-MT");
	}

	[Fact]
	public void WithUserAgent()
	{
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithUserAgent("fluently")
			;
		var request = builder.Build();

		var userAgentHeader = request.Headers.GetValues(HeaderTypes.UserAgent).FirstOrDefault();
		userAgentHeader.ShouldNotBeNull();
		userAgentHeader.ShouldBe("fluently");
	}

	[Fact]
	public void WithUserAgent_WeirdButValid()
	{
		const string userAgent = "Mozilla/5.0 (Linux; Android 6.0; vivo 1601 Build/MRA58K; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/63.0.3239.111 Mobile Safari/537.36 [FB_IAB/FB4A;FBAV/153.0.0.53.88;]";
		var builder = GetNewRequestBuilder()
				.WithUri("/org/sketch7")
				.WithUserAgent(userAgent)
			;
		var request = builder.Build();

		var userAgentHeader = request.Headers.GetValues(HeaderTypes.UserAgent).FirstOrDefault();
		userAgentHeader.ShouldNotBeNull();
		userAgentHeader.ShouldBe(userAgent);
	}
}

public class RequestBuilder_Return
{
	[Fact]
	public async Task ReturnAsString()
	{
		var mockResponse = "{ \"name\": \"Azmodan\" }";
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When("https://sketch7.com/api/heroes/azmodan")
			.Respond("application/json", mockResponse);

		var httpClient = GetNewClientFactory()
			.CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMessageHandler(mockHttp)
			.Build();

		var response = await httpClient.CreateRequest("/api/heroes/azmodan")
			.ReturnAsString();

		response.ShouldNotBeNull();
		response.ShouldBe(mockResponse);
	}
}

public class RequestBuilder_PostWithBody
{
	[Fact]
	public async Task ReturnAsTypedObject()
	{
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Post, "https://sketch7.com/api/heroes/azmodan")
			.WithContent("{\"title\":\"Lord of Sin\"}")
			.Respond("application/json", "{ \"name\": \"Azmodan\", \"title\": \"Lord of Sin\" }");

		var httpClient = GetNewClientFactory()
			.CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMessageHandler(mockHttp)
			.Build();

		var response = await httpClient.CreateRequest("/api/heroes/azmodan")
			.AsPost()
			.WithBody(new
			{
				Title = "Lord of Sin"
			})
			.ReturnAsResponse<Hero>();

		response.EnsureSuccessStatusCode();
		response.ShouldNotBeNull();
		response.Data!.Title.ShouldBe("Lord of Sin");
	}
}

public class RequestBuilder_ReturnMulti
{
	[Fact]
	public async Task ShouldSendTwoRequests()
	{
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Post, "https://sketch7.com/api/heroes/azmodan")
			.Respond("application/json", "{ \"name\": \"Azmodan\", \"title\": \"Lord of Sin\" }");

		var fluentHttpClientFactory = GetNewClientFactory();
		fluentHttpClientFactory.CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMessageHandler(mockHttp)
			.UseLogging()
			.UseTimer()
			.Register();

		var httpClient = fluentHttpClientFactory.Get("sketch7");
		var requestBuilder = httpClient.CreateRequest("/api/heroes/azmodan")
			.AsPost()
			.WithBody(new
			{
				Title = "Lord of Sin"
			});
		var response1 = await requestBuilder.ReturnAsResponse<Hero>();
		var response2 = await requestBuilder.ReturnAsResponse<Hero>();

		response1.EnsureSuccessStatusCode();
		response1.ShouldNotBeNull();
		response1.Data!.Title.ShouldBe("Lord of Sin");

		response2.EnsureSuccessStatusCode();
		response2.ShouldNotBeNull();
		response2.Data!.Title.ShouldBe("Lord of Sin");
	}
}

public class FluentRequest_GetHash
{
	private static IFluentHttpClient GetClient()
	{
		var clientBuilder = GetNewClientFactory().CreateBuilder("sketch7")
				.WithBaseUrl("http://local.sketch7.io:5000")
				.WithHeader("locale", "en-GB")
				.WithHeader("X-SSV-VERSION", "2019.02-2")
			;
		return clientBuilder.Build();
	}

	[Fact]
	public void ShouldBeEqual()
	{
		var httpClient = GetClient();

		var request1 = httpClient.CreateRequest("/api/heroes/azmodan");
		var request2 = httpClient.CreateRequest("/api/heroes/azmodan");

		var request1Hash = request1.Build().GetHash();
		var request2Hash = request2.Build().GetHash();

		request1Hash.ShouldBe(request2Hash);
	}

	[Fact]
	public void ShouldHandleHeaders()
	{
		var httpClient = GetClient();

		var requestWithHeaders = httpClient.CreateRequest("/api/heroes/azmodan")
				.WithBearerAuthentication("XXX")
				.WithHeader("local", "en-GB")
			;
		var requestNoHeaders = httpClient.CreateRequest("/api/heroes/azmodan");

		var requestHashWithHeaders = requestWithHeaders.Build().GetHash();
		var noTokenRequestHash = requestNoHeaders.Build().GetHash();

		requestHashWithHeaders.ShouldNotBe(noTokenRequestHash);

		const string requestHashWithHeadersAssert =
			"method=GET;url=http://local.sketch7.io:5000/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently&locale=en-GB&X-SSV-VERSION=2019.02-2&Authorization=Bearer XXX&local=en-GB;content=";
		const string noHeadersRequestHashAssert =
			"method=GET;url=http://local.sketch7.io:5000/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently&locale=en-GB&X-SSV-VERSION=2019.02-2;content=";
		requestHashWithHeaders.ShouldBe(requestHashWithHeadersAssert);
		noTokenRequestHash.ShouldBe(noHeadersRequestHashAssert);
	}

	public class WithHashingOptions
	{
		[Fact]
		public void WithHeadersExclude_ShouldExclude()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithRequestHashOptions(opts =>
						opts.WithHeadersExclude(pair => pair.Key == HeaderTypes.Authorization))
					.WithUri("/api/heroes/azmodan")
					.WithBearerAuthentication("XXX")
					.WithHeader("local", "en-GB")
				;

			var hash = requestBuilder.Build().GetHash();

			const string assertHash = "method=GET;url=https://sketch7.com/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently&local=en-GB;content=";
			hash.ShouldBe(assertHash);
		}

		[Fact]
		public void WithHeadersExcludeByKey_ShouldExclude()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithRequestHashOptions(opts => opts.WithHeadersExcludeByKey(HeaderTypes.Accept))
					.WithUri("/api/heroes/azmodan")
					.WithHeader("local", "en-GB")
				;

			var hash = requestBuilder.Build().GetHash();

			const string assertHash =
				"method=GET;url=https://sketch7.com/api/heroes/azmodan;headers=User-Agent=fluently&local=en-GB;content=";
			hash.ShouldBe(assertHash);
		}

		[Fact]
		public void WithHeadersExcludeByKeys_ShouldExclude()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithRequestHashOptions(opts =>
						opts.WithHeadersExcludeByKeys([HeaderTypes.Accept, HeaderTypes.UserAgent]))
					.WithUri("/api/heroes/azmodan")
					.WithHeader("local", "en-GB")
				;

			var hash = requestBuilder.Build().GetHash();

			const string assertHash = "method=GET;url=https://sketch7.com/api/heroes/azmodan;headers=local=en-GB;content=";
			hash.ShouldBe(assertHash);
		}

		[Fact]
		public void WithHeadersExclude_ShouldCombinedExclusions()
		{
			var requestBuilder = GetNewRequestBuilder(configureClient: clientBuilder =>
					{
						clientBuilder.WithRequestBuilderDefaults(rb =>
						{
							rb.WithRequestHashOptions(opts =>
							{
								opts.WithHeadersExclude(pair => pair.Key == HeaderTypes.Authorization)
									.WithHeadersExclude(pair => pair.Key == HeaderTypes.Accept);
							});
						});
					}).WithRequestHashOptions(opts =>
						opts.WithHeadersExclude(pair => pair.Key == HeaderTypes.UserAgent))
					.WithUri("/api/heroes/azmodan")
					.WithBearerAuthentication("XXX")
					.WithHeader("local", "en-GB")
				;

			var hash = requestBuilder.Build().GetHash();

			hash.ShouldBe("method=GET;url=https://sketch7.com/api/heroes/azmodan;headers=local=en-GB;content=");
		}

		[Fact]
		public void WithUri_ShouldRemoveQuerystringParam()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithRequestHashOptions(opts => opts.WithUri(uri =>
					{
						var ub = new UriBuilder(uri)
							.ManipulateQueryString(c => c.Remove("token"));
						return ub.Uri.ToString();
					}))
					.WithUri("/api/heroes/azmodan")
					.WithQueryParams(new { token = "XXX" })
				;

			var hash = requestBuilder.Build().GetHash();

			const string assertHash = "method=GET;url=https://sketch7.com/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently;content=";
			hash.ShouldBe(assertHash);
		}

		[Fact]
		public void WithUriQueryString_ShouldRemoveQuerystringParam()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithRequestHashOptions(opts => opts.WithUriQueryString(qs => qs.Remove("token")))
					.WithUri("/api/heroes/azmodan")
					.WithQueryParams(new { token = "XXX" })
				;

			var hash = requestBuilder.Build().GetHash();

			const string assertHash = "method=GET;url=https://sketch7.com/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently;content=";
			hash.ShouldBe(assertHash);
		}

		[Fact]
		public void Body_ShouldBeIncluded()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithUri("/api/heroes/azmodan")
					.AsPost()
					.WithBody(new
					{
						email = "chiko@sketch7.com"
					})
				;

			var requestHash = requestBuilder.Build().GetHash();

			const string assertHash = "method=POST;url=https://sketch7.com/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently;content={\"email\":\"chiko@sketch7.com\"}";
			requestHash.ShouldBe(assertHash);
		}

		[Fact]
		public void WithBodyInvariant_BodyShouldBeExcluded()
		{
			var requestBuilder = GetNewRequestBuilder()
					.WithRequestHashOptions(opts => opts.WithBodyInvariant())
					.WithUri("/api/heroes/azmodan")
					.AsPost()
					.WithBody(new
					{
						email = "chiko@sketch7.com"
					})
				;

			var hash = requestBuilder.Build().GetHash();

			const string assertHash = "method=POST;url=https://sketch7.com/api/heroes/azmodan;headers=Accept=application/json,text/json,application/xml,text/xml,application/x-www-form-urlencoded&User-Agent=fluently;content=";
			hash.ShouldBe(assertHash);
		}
	}
}