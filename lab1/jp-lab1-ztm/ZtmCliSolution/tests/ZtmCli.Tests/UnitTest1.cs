using System.Text.Json;
using ZtmCli;

namespace ZtmCli.Tests;

public class UnitTest1
{
    [Fact]
    public void FormatShouldReturnCorrectDepartures()
    {
        // Arrange
        var json = @"{
            ""departures"": [
                { ""stopId"": 2019, ""line"": ""185"", ""direction"": ""Dworzec Główny"", ""departureTime"": ""2025-01-15T10:30:00Z"" },
                { ""stopId"": 2019, ""line"": ""102"", ""direction"": ""Nowy Port"", ""departureTime"": ""2025-01-15T10:35:00Z"" },
                { ""stopId"": 2020, ""line"": ""210"", ""direction"": ""Zaspa"", ""departureTime"": ""2025-01-15T10:40:00Z"" }
            ]
        }";
        
        // Act
        var result = Api.Format(json, 2019, 10).ToList();
        
        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains("185", result[0]);
        Assert.Contains("102", result[1]);
    }

    [Fact]
    public void FormatShouldHandleEmptyDepartures()
    {
        // Arrange
        var json = @"{ ""departures"": [] }";
        
        // Act
        var result = Api.Format(json, 2019, 10).ToList();
        
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void FormatShouldRespectLimit()
    {
        // Arrange
        var json = @"{
            ""departures"": [
                { ""stopId"": 2019, ""line"": ""185"", ""direction"": ""Test1"", ""departureTime"": ""2025-01-15T10:30:00Z"" },
                { ""stopId"": 2019, ""line"": ""102"", ""direction"": ""Test2"", ""departureTime"": ""2025-01-15T10:35:00Z"" },
                { ""stopId"": 2019, ""line"": ""210"", ""direction"": ""Test3"", ""departureTime"": ""2025-01-15T10:40:00Z"" }
            ]
        }";
        
        // Act
        var result = Api.Format(json, 2019, 2).ToList();
        
        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FormatShouldFilterByStopId()
    {
        // Arrange
        var json = @"{
            ""departures"": [
                { ""stopId"": 2019, ""line"": ""185"", ""direction"": ""Test1"", ""departureTime"": ""2025-01-15T10:30:00Z"" },
                { ""stopId"": 2020, ""line"": ""102"", ""direction"": ""Test2"", ""departureTime"": ""2025-01-15T10:35:00Z"" },
                { ""stopId"": 2019, ""line"": ""210"", ""direction"": ""Test3"", ""departureTime"": ""2025-01-15T10:40:00Z"" }
            ]
        }";
        
        // Act
        var result = Api.Format(json, 2019, 10).ToList();
        
        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, r => Assert.DoesNotContain("102", r));
    }

    [Fact]
    public void FormatShouldSortDeparturesByTime()
    {
        // Arrange
        var json = @"{
            ""departures"": [
                { ""stopId"": 2019, ""line"": ""210"", ""direction"": ""Test"", ""departureTime"": ""2025-01-15T10:40:00Z"" },
                { ""stopId"": 2019, ""line"": ""185"", ""direction"": ""Test"", ""departureTime"": ""2025-01-15T10:30:00Z"" },
                { ""stopId"": 2019, ""line"": ""102"", ""direction"": ""Test"", ""departureTime"": ""2025-01-15T10:35:00Z"" }
            ]
        }";
        
        // Act
        var result = Api.Format(json, 2019, 10).ToList();
        
        // Assert
        Assert.Equal(3, result.Count);
        Assert.Contains("185", result[0]); // Najwcześniejszy
        Assert.Contains("102", result[1]); // Środkowy
        Assert.Contains("210", result[2]); // Najpóźniejszy
    }
}