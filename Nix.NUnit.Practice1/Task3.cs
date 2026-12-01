using Nix.NUnit.Practice1.Models;
using RestSharp;

namespace Nix.NUnit.Practice1;

public class Task3
{
    private readonly RestClient _client;

    public Task3()
    {
        _client = new RestClient("https://countries.dev/");
        _client.AddDefaultHeader("User-Agent", "Learning Automation");
    }

    public async Task<List<Country>> GetCountries()
    {
        var request = new RestRequest("countries");
        return await _client.GetAsync<List<Country>>(request) ?? [];
    }

    public async Task<List<Country>> GetCountriesByLanguage(string lang)
    {
        var request = new RestRequest($"lang/{lang}");
        return await _client.GetAsync<List<Country>>(request) ?? [];
    }

    public async Task<List<string>> GetAllLanguages()
    {
        var countries = await GetCountries();
        return countries
            .SelectMany(c => c.Languages ?? [])
            .Select(l => l.Iso639_2)
            .OfType<string>()
            .Distinct()
            .ToList();
    }

    public async Task<Dictionary<string, long>> GetPopulationByLanguage()
    {
        var languages = await GetAllLanguages();
        var result = new Dictionary<string, long>();
        foreach (var lang in languages)
        {
            var langCountries = await GetCountriesByLanguage(lang);
            result[lang] = langCountries.Sum(c => c.Population);
        }
        return result;
    }
}