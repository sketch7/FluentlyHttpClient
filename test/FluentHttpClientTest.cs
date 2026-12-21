using Microsoft.Extensions.DependencyInjection;
using Sketch7.MessagePack.MediaTypeFormatter;
using static FluentlyHttpClient.Test.ServiceTestUtil;

// ReSharper disable once CheckNamespace
namespace Test;

public class HttpClient
{
	private readonly MessagePackMediaTypeFormatter _messagePackMediaTypeFormatter = new();

	[Fact]
	public async Task Get_ShouldReturnContent()
	{
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When("https://sketch7.com/api/heroes/azmodan")
			.Respond("application/json", "{ \"name\": \"Azmodan\" }");

		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler(mockHttp)
			.Build();

		var hero = await httpClient.Get<Hero>("/api/heroes/azmodan", TestContext.Current.CancellationToken);

		hero.ShouldNotBeNull();
		hero.Name.ShouldBe("Azmodan");
	}

	[Fact]
	public async Task Post_ShouldReturnContent()
	{
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Post, "https://sketch7.com/api/heroes/azmodan")
			//.WithContent("{\"Title\":\"Lord of Sin\"}")
			.With(request =>
			{
				var contentTask = request.Content.ReadAsAsync<Hero>();
				contentTask.Wait();
				return contentTask.Result.Title == "Lord of Sin";
			})
			.Respond("application/json", "{ \"name\": \"Azmodan\", \"title\": \"Lord of Sin\" }");

		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler(mockHttp)
			.Build();

		var hero = await httpClient.Post<Hero>("/api/heroes/azmodan", new
		{
			Title = "Lord of Sin"
		}, cancellationToken: TestContext.Current.CancellationToken);

		hero.ShouldNotBeNull();
		hero.Title.ShouldBe("Lord of Sin");
	}

	[Fact]
	public async Task Query_SendsQueryWithBody_AndReturnsContent()
	{
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Query, "https://sketch7.com/api/heroes/search")
			.WithContent("{\"role\":\"assassin\"}")
			.Respond("application/json", "[{ \"name\": \"Valeera\", \"title\": \"Shadow of the Uncrowned\" }]");

		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler(mockHttp)
			.Build();

		var heroes = await httpClient.Query<List<Hero>>("/api/heroes/search", new { Role = "assassin" },
			cancellationToken: TestContext.Current.CancellationToken);

		heroes.ShouldNotBeNull().ShouldHaveSingleItem().Name.ShouldBe("Valeera");
	}

	[Fact]
	public void AsQuery_SetsQueryMethod()
		=> GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.Build()
			.CreateRequest("/api/heroes/search")
			.AsQuery()
			.Build()
			.Method.ShouldBe(HttpMethod.Query);

	[Fact]
	public void AsPatch_UsesTheStandardPatchMethod()
		=> GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.Build()
			.CreateRequest("/api/heroes/azmodan")
			.AsPatch()
			.Build()
			.Method.Method.ShouldBe("PATCH");

	[Fact]
	public void CreateClient_ShouldInheritOptions()
	{
		var serviceProvider = CreateContainer().BuildServiceProvider();
		var httpClientFactory = serviceProvider.GetRequiredService<IFluentHttpClientFactory>();
		var clientBuilder = httpClientFactory.CreateBuilder("sketch7")
				.WithBaseUrl("https://sketch7.com")
				.WithHeader("locale", "en-GB")
				.UseTimer()
				.ConfigureFormatters(x => x.Formatters.Add(_messagePackMediaTypeFormatter))
				.WithRequestBuilderDefaults(requestBuilder =>
				{
					requestBuilder.WithMethod(HttpMethod.Trace)
						.WithUri("api/graphql")
						.WithItem("error-mapping", "map this")
						.WithItem("context", "user")
						;
				})
			;

		var httpClient = clientBuilder.Build();
		var subClient = httpClient.CreateClient("subclient")
			.WithRequestBuilderDefaults(x => x.WithItem("context", "reward"))
			.WithHeader("locale", "de")
			.WithHeader("country", "de")
			.UseLogging()
			.Build();

		var httpClientRequest = httpClient.CreateRequest();
		var subClientRequest = subClient.CreateRequest();

		var httpClientLocale = httpClient.Headers.GetValues("locale").FirstOrDefault();
		var subClientLocale = subClient.Headers.GetValues("locale").FirstOrDefault();

		httpClient.Headers.TryGetValues("country", out var countryValues);
		var subClientCountry = subClient.Headers.GetValues("country").FirstOrDefault();

		httpClient.Identifier.ShouldBe("sketch7");
		subClient.Identifier.ShouldBe("sketch7.subclient");
		httpClientLocale.ShouldBe("en-GB");
		subClientLocale.ShouldBe("de");
		countryValues?.FirstOrDefault().ShouldBeNull();
		subClientCountry.ShouldBe("de");

		subClientRequest.HttpMethod.ShouldBe(httpClientRequest.HttpMethod);
		subClientRequest.Items["error-mapping"].ShouldBe(httpClientRequest.Items["error-mapping"]);
		httpClientRequest.Items["context"].ShouldBe("user");
		subClientRequest.Items["context"].ShouldBe("reward");
		subClient.Formatters.Count.ShouldBe(httpClient.Formatters.Count);
		// todo: check middleware count?

		httpClientFactory.Count.ShouldBe(2);
	}

	[Fact]
	public async Task GraphQL_ShouldReturnContent()
	{
		const string query = "{hero {name,title}}";
		const string operationName = "heroGet";

		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Post, "https://sketch7.com/api/graphql")
			.With(request =>
			{
				var contentTask = request.Content.ReadAsAsync<GqlRequest>();
				contentTask.Wait();
				var result = contentTask.Result;
				return result.Query == query
					   && result.OperationName == operationName;
			})
			.Respond("application/json", "{ \"data\": {\"name\": \"Azmodan\", \"title\": \"Lord of Sin\" }}");

		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithRequestBuilderDefaults(requestBuilder => requestBuilder.WithUri("api/graphql"))
			.WithMockMessageHandler(mockHttp)
			.Build();

		var response = await httpClient.CreateGqlRequest(query, operationName)
			.ReturnAsGqlResponse<Hero>();

		response.IsSuccessStatusCode.ShouldBeTrue();
		response.Data.ShouldNotBeNull();
		response.Data.Title.ShouldBe("Lord of Sin");
	}

	[Fact]
	public async Task Send_WithCancellationToken_CancelsInFlightRequest()
	{
		// Arrange
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithTimeout(TimeSpan.FromSeconds(30))
			.WithMessageHandler(new NeverRespondingHttpMessageHandler())
			.Build();
		using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

		// Act
		var send = httpClient.CreateRequest("/api/heroes/azmodan")
			.WithCancellationToken(cts.Token)
			.ReturnAsResponse();

		// Assert
		await Should.ThrowAsync<TaskCanceledException>(() => send.WaitAsync(TimeSpan.FromSeconds(5)));
	}

	[Fact]
	public async Task Get_WithoutToken_KeepsTheRequestBuilderDefaultsToken()
	{
		// Arrange
		using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithTimeout(TimeSpan.FromSeconds(30))
			.WithMessageHandler(new NeverRespondingHttpMessageHandler())
			.WithRequestBuilderDefaults(builder => builder.WithCancellationToken(cts.Token))
			.Build();

		// Act
#pragma warning disable xUnit1051 // no token on purpose: the defaults' token must apply
		var get = httpClient.Get<Hero>("/api/heroes/azmodan");
#pragma warning restore xUnit1051

		// Assert
		await Should.ThrowAsync<TaskCanceledException>(() => get.WaitAsync(TimeSpan.FromSeconds(5)));
	}

	[Fact]
	public async Task Send_HttpRequestMessage_WithCancellationToken_CancelsInFlightRequest()
	{
		// Arrange
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithTimeout(TimeSpan.FromSeconds(30))
			.WithMessageHandler(new NeverRespondingHttpMessageHandler())
			.Build();
		using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
		var request = new HttpRequestMessage(HttpMethod.Get, "/api/heroes/azmodan");

		// Act
		var send = httpClient.Send(request, cts.Token);

		// Assert
		await Should.ThrowAsync<TaskCanceledException>(() => send.WaitAsync(TimeSpan.FromSeconds(5)));
	}

	[Theory]
	[InlineData("string")]
	[InlineData("stream")]
	[InlineData("bytes")]
	public async Task ReturnAs_WithCancellationToken_CancelsSlowBodyRead(string returnAs)
	{
		// Arrange
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithTimeout(TimeSpan.FromSeconds(30))
			.WithMessageHandler(new SlowBodyHttpMessageHandler())
			.Build();
		using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
		var builder = httpClient.CreateRequest("/api/heroes/azmodan")
			.WithCancellationToken(cts.Token);

		// Act
		Task send = returnAs switch
		{
			"string" => builder.ReturnAsString(),
			"stream" => builder.ReturnAsStream(),
			_ => builder.ReturnAsByteArray(),
		};

		// Assert
		await Should.ThrowAsync<TaskCanceledException>(() => send.WaitAsync(TimeSpan.FromSeconds(5)));
	}

	[Fact]
	public void WithCancellationToken_ExposesToken()
	{
		// Arrange
		using var cts = new CancellationTokenSource();
		var builder = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler()
			.Build()
			.CreateRequest("/api/heroes/azmodan");

		// Act
		builder.WithCancellationToken(cts.Token);

		// Assert
		builder.CancellationToken.ShouldBe(cts.Token);
		builder.Build().CancellationToken.ShouldBe(cts.Token);
	}

	[Fact]
	public async Task Send_HttpRequestMessage_DoesNotDisposeCallerMessage()
	{
		// Arrange
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler()
			.Build();
		using var request = new HttpRequestMessage(HttpMethod.Post, "/api/heroes")
		{
			Content = new StringContent("azmodan"),
		};

		// Act
		await httpClient.Send(request, TestContext.Current.CancellationToken);

		// Assert
		(await request.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldBe("azmodan");
	}
}

// ---- Test doubles ----

file sealed class NeverRespondingHttpMessageHandler : HttpMessageHandler
{
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		await Task.Delay(Timeout.Infinite, cancellationToken);
		throw new InvalidOperationException("Unreachable.");
	}
}

/// <summary>Responds with headers immediately, but the body never finishes streaming.</summary>
file sealed class SlowBodyHttpMessageHandler : HttpMessageHandler
{
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		=> Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new NeverEndingContent(),
			RequestMessage = request,
		});
}

file sealed class NeverEndingContent : HttpContent
{
	protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
		=> SerializeToStreamAsync(stream, context, CancellationToken.None);

	protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
	{
		await stream.WriteAsync("{"u8.ToArray(), cancellationToken);
		await Task.Delay(Timeout.Infinite, cancellationToken);
	}

	protected override bool TryComputeLength(out long length)
	{
		length = 0;
		return false;
	}
}
