using System.Net.Http.Formatting;
using FluentlyHttpClient.Entity;
using FluentlyHttpClient.MediaFormatters;
using Newtonsoft.Json.Serialization;
using static FluentlyHttpClient.Test.ServiceTestUtil;

namespace Test;

public class JsonFormatterTest
{
	[Fact]
	public void DefaultFormatter_IsSystemTextJsonWithWebDefaults()
	{
		// Arrange
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.Build();

		// Act
		var formatter = httpClient.GetFormatter();

		// Assert
		var stj = formatter.ShouldBeOfType<SystemTextJsonMediaTypeFormatter>();
		stj.SerializerOptions.PropertyNameCaseInsensitive.ShouldBeTrue();
		stj.SerializerOptions.PropertyNamingPolicy.ShouldBe(System.Text.Json.JsonNamingPolicy.CamelCase);
		httpClient.Formatters.JsonFormatter.ShouldBeNull();
		httpClient.Headers.Accept.ShouldContain(x => x.MediaType == "application/json");
	}

	[Fact]
	public async Task DefaultFormatter_WritesCamelCase_AndReadsCaseInsensitive()
	{
		// Arrange
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Post, "https://sketch7.com/api/heroes")
			.WithContent("""{"heroName":"Azmodan"}""")
			.Respond("application/json", """{ "Name": "Azmodan", "TITLE": "Lord of Sin" }""");
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler(mockHttp)
			.Build();

		// Act
		var hero = await httpClient.Post<Hero>("/api/heroes", new { HeroName = "Azmodan" }, cancellationToken: TestContext.Current.CancellationToken);

		// Assert
		hero.ShouldNotBeNull();
		hero.Name.ShouldBe("Azmodan");
		hero.Title.ShouldBe("Lord of Sin");
	}

	[Fact]
	public async Task DefaultFormatter_EmptyBody_ReturnsDefault()
	{
		// Arrange
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When("https://sketch7.com/api/heroes/azmodan")
			.Respond(HttpStatusCode.OK, "application/json", string.Empty);
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler(mockHttp)
			.Build();

		// Act
		var hero = await httpClient.Get<Hero>("/api/heroes/azmodan", TestContext.Current.CancellationToken);

		// Assert
		hero.ShouldBeNull();
	}

	[Fact]
	public async Task NewtonsoftFormatter_OptIn_IsUsed()
	{
		// Arrange
		var mockHttp = new MockHttpMessageHandler();
		mockHttp.When(HttpMethod.Post, "https://sketch7.com/api/heroes")
			.WithContent("""{"heroName":"Azmodan"}""")
			.Respond("application/json", """{ 'name': 'Azmodan' }""");
		var newtonsoft = new JsonMediaTypeFormatter
		{
			SerializerSettings = { ContractResolver = new CamelCasePropertyNamesContractResolver() },
		};
		var httpClient = GetNewClientFactory().CreateBuilder("sketch7")
			.WithBaseUrl("https://sketch7.com")
			.WithMockMessageHandler(mockHttp)
			.ConfigureFormatters(opts => opts.Default = newtonsoft)
			.Build();

		// Act
		var hero = await httpClient.Post<Hero>("/api/heroes", new { HeroName = "Azmodan" }, cancellationToken: TestContext.Current.CancellationToken);

		// Assert
		httpClient.DefaultFormatter.ShouldBe(newtonsoft);
		hero.ShouldNotBeNull();
		hero.Name.ShouldBe("Azmodan");
	}

	[Fact]
	public void DataSerializer_HttpRequestMessage_RoundTrips()
	{
		// Arrange
		using var request = new HttpRequestMessage(HttpMethod.Post, "https://sketch7.com/api/heroes?id=1")
		{
			Version = HttpVersion.Version20,
		};
		request.Headers.Add(HeaderTypes.Authorization, "Bearer the-xx");
		request.Headers.Add(HeaderTypes.Accept, ["application/json", "text/json"]);

		// Act
		using var copy = DataSerializer.Deserialize<HttpRequestMessage>(DataSerializer.Serialize(request));

		// Assert
		copy.Method.ShouldBe(HttpMethod.Post);
		copy.RequestUri.ShouldBe(new Uri("https://sketch7.com/api/heroes?id=1"));
		copy.Version.ShouldBe(HttpVersion.Version20);
		copy.Headers.Authorization!.ToString().ShouldBe("Bearer the-xx");
		copy.Headers.Accept.Select(x => x.MediaType).ShouldBe(["application/json", "text/json"]);
	}

	[Fact]
	public void DataSerializer_FluentHttpHeaders_RoundTrips()
	{
		// Arrange
		var headers = new FluentHttpHeaders
		{
			{ HeaderTypes.Accept, ["json", "msgpack"] },
			{ HeaderTypes.XForwardedHost, ["sketch7.com"] },
		};

		// Act
		var json = DataSerializer.Serialize(headers);
		var copy = DataSerializer.Deserialize<FluentHttpHeaders>(json);

		// Assert
		json.ShouldBe("""{"Accept":["json","msgpack"],"X-Forwarded-Host":["sketch7.com"]}""");
		copy.Count.ShouldBe(2);
		copy[HeaderTypes.Accept].ShouldBe(["json", "msgpack"]);
	}
}
