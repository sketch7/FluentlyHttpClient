namespace FluentlyHttpClient.Test.Utils;

public class QueryStringUtils_ToQueryString
{
	[Fact]
	public void ShouldGenerateBasicQueryString()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"heroName", "yasuo"},
			{"filter", "assassin"}
		};

		var result = queryCollection.ToQueryString();

		Assert.Equal("heroName=yasuo&filter=assassin", result);
	}

	[Fact]
	public void ShouldGenerateComplexQueryStringWithCollection()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"heroName", "yasuo"},
			{"filter", new List<string>{ "assassin", "fighter" }}
		};

		var result = queryCollection.ToQueryString();

		Assert.Equal("heroName=yasuo&filter=assassin&filter=fighter", result);
	}

	[Fact]
	public void ShouldGenerateComplexQueryStringWithoutCollection()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"heroName", "yasuo"},
			{"filter", new List<string>{ "" }},
		};

		var result = queryCollection.ToQueryString();

		Assert.Equal("heroName=yasuo", result);
	}

	[Fact]
	public void ShouldOmitEmptyOrNulls()
	{
		var queryCollection = new Dictionary<string, object?>
		{
			{"heroName", ""},
			{"cap", null},
			{"filter", new List<string>{ }},
			{"level", 100},
		};

		var result = queryCollection.ToQueryString();

		Assert.Equal("level=100", result);
	}

	[Fact]
	public void ShouldReturnEmptyString()
	{
		var queryCollection = new Dictionary<string, object>();

		var result = queryCollection.ToQueryString();

		Assert.Empty(result);
	}

	[Fact]
	public void ShouldFormatCollectionsCommaSeparated()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"heroName", "yasuo"},
			{"filter", new List<string>{ "assassin", "fighter" }}
		};
		var result = queryCollection.ToQueryString(opts => opts.CollectionMode = QueryStringCollectionMode.CommaSeparated);

		Assert.Equal("heroName=yasuo&filter=assassin,fighter", result);
	}

	[Fact]
	public void ShouldFormatCollectionsWithFormatter() // deprecated: remove
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"heroName", "yasuo"},
			{"filter", new List<HeroRole>{ HeroRole.Assassin, HeroRole.Fighter }},
			{"heroType", HeroRole.Assassin},
		};

		var result = queryCollection.ToQueryString(opts =>
		{
			opts.CollectionMode = QueryStringCollectionMode.CommaSeparated;
			opts.WithCollectionItemFormatter(valueObj =>
			{
				if (valueObj is Enum @enum)
					return @enum.GetEnumDescription();
				return valueObj.ToString() ?? string.Empty;
			});
		});

		Assert.Equal("heroName=yasuo&filter=assassin,fighter&heroType=Assassin", result);
	}

	[Fact]
	public void ShouldFormatValueWithFormatter()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"heroName", "yasuo"},
			{"filter", new List<HeroRole>{ HeroRole.Assassin, HeroRole.Fighter }},
			{"heroType", HeroRole.Assassin},
		};

		var result = queryCollection.ToQueryString(opts =>
		{
			opts.CollectionMode = QueryStringCollectionMode.CommaSeparated;
			opts.WithValueFormatter(valueObj =>
			{
				if (valueObj is Enum @enum)
					return @enum.GetEnumDescription();
				return valueObj.ToString() ?? string.Empty;
			});
		});

		Assert.Equal("heroName=yasuo&filter=assassin,fighter&heroType=assassin", result);
	}

	[Fact]
	public void ShouldFormatKeyToLower()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"HeroName", "yasuo"},
			{"Level", 100}
		};

		var result = queryCollection.ToQueryString(opts => opts.WithKeyFormatter(key => key.ToLower()));

		Assert.Equal("heroname=yasuo&level=100", result);
	}

	[Fact]
	public void ShouldFormatCollectionKey()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"HeroName", "yasuo"},
			{"filter", new List<string>{ "assassin", "fighter" }}
		};

		var result = queryCollection.ToQueryString(opts =>
			{
				opts.CollectionMode = QueryStringCollectionMode.KeyPerValue;
				opts.WithCollectionKeyFormatter(key => $"{key}[]");
			}
		);

		Assert.Equal("heroName=yasuo&filter[]=assassin&filter[]=fighter", result);
	}

	[Fact]
	public void ShouldNotHttpEncodeValue()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"HeroName", "yas,uo"},
			{"Level", 100}
		};

		var result = queryCollection.ToQueryString(opts => opts.WithValueEncoder(value => value));

		Assert.Equal("heroName=yas,uo&level=100", result);
	}

	[Fact]
	public void ShouldHttpEncodeValue()
	{
		var queryCollection = new Dictionary<string, object>
		{
			{"HeroName", "yas,uo"},
			{"Level", 100}
		};

		var result = queryCollection.ToQueryString();

		Assert.Equal("heroName=yas%2cuo&level=100", result);
	}

	public static TheoryData<object, string> DefaultValueFormats => new()
	{
		{ true, "true" },
		{ false, "false" },
		{ 1.5m, "1.5" },
		{ 1.5d, "1.5" },
		{ 1234567, "1234567" },
		{ HeroRole.Assassin, "Assassin" },
		{ new DateTime(2026, 12, 21, 13, 45, 30, DateTimeKind.Utc), "2026-12-21T13%3a45%3a30.0000000Z" },
		{ new DateTimeOffset(2026, 12, 21, 13, 45, 30, TimeSpan.FromHours(1)), "2026-12-21T13%3a45%3a30.0000000%2b01%3a00" },
		{ new DateOnly(2026, 12, 21), "2026-12-21" },
		{ Guid.Parse("0b9f6a3e-9f1e-4b7a-9d3a-2f1c7e5a8b11"), "0b9f6a3e-9f1e-4b7a-9d3a-2f1c7e5a8b11" },
		{ "a+b@sketch7.com", "a%2bb%40sketch7.com" },
	};

	[Theory]
	[MemberData(nameof(DefaultValueFormats))]
	public void ShouldFormatValueInvariant(object value, string expected)
	{
		// Arrange
		var queryCollection = new Dictionary<string, object> { { "value", value } };

		// Act
		var result = WithCulture("de-DE", () => queryCollection.ToQueryString());

		// Assert
		result.ShouldBe($"value={expected}");
	}

	[Theory]
	[InlineData(QueryStringCollectionMode.KeyPerValue, "values=1.5&values=true")]
	[InlineData(QueryStringCollectionMode.CommaSeparated, "values=1.5,true")]
	public void ShouldFormatCollectionValueInvariant(QueryStringCollectionMode mode, string expected)
	{
		// Arrange
		var queryCollection = new Dictionary<string, object> { { "values", new object[] { 1.5m, true } } };

		// Act
		var result = WithCulture("de-DE", () => queryCollection.ToQueryString(opts => opts.CollectionMode = mode));

		// Assert
		result.ShouldBe(expected);
	}

	[Fact]
	public void ValueFormatter_OverridesDefault()
	{
		var queryCollection = new Dictionary<string, object> { { "exact", true } };

		var result = queryCollection.ToQueryString(opts => opts.WithValueFormatter(x => x.ToString()!.ToUpperInvariant()));

		result.ShouldBe("exact=TRUE");
	}

	[Fact]
	public void ValuePerKeyFormatter_OverridesDefault()
	{
		var queryCollection = new Dictionary<string, object> { { "exact", true }, { "other", true } };

		var result = queryCollection.ToQueryString(opts => opts.WithValuePerKeyFormatter(new() { ["exact"] = _ => "1" }));

		result.ShouldBe("exact=1&other=true");
	}

	private static T WithCulture<T>(string culture, Func<T> action)
	{
		var original = System.Globalization.CultureInfo.CurrentCulture;
		try
		{
			System.Globalization.CultureInfo.CurrentCulture = new(culture);
			return action();
		}
		finally
		{
			System.Globalization.CultureInfo.CurrentCulture = original;
		}
	}
}
