using System.Text.Json;
using MakerNotes.DTO;
using MakerNotes.Interfaces;

namespace MakerNotes.Services;

public class GrammarService : IGrammarService
{
    private readonly HttpClient _http;

    public GrammarService(HttpClient http)
    {
        _http = http;
    }

    public async Task<GrammarResponseDto> CheckAsync(string text)
    {
        var content = new FormUrlEncodedContent(new[]
        {
        new KeyValuePair<string, string>("text", text),
        new KeyValuePair<string, string>("language", "pt-BR")
    });

        var response = await _http.PostAsync("https://api.languagetool.org/v2/check", content);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var doc = JsonDocument.Parse(json);

        var matches = doc.RootElement.GetProperty("matches");

        var result = new GrammarResponseDto();

        foreach (var match in matches.EnumerateArray())
        {
            var error = new GrammarErrorDto
            {
                Message = match.GetProperty("message").GetString() ?? "",
                Length = match.GetProperty("length").GetInt32(),
                Offset = match.GetProperty("offset").GetInt32(),
                ShortMessage = match.GetProperty("shortMessage").GetString() ?? "",
                Context = match.GetProperty("context").GetProperty("text").GetString() ?? "",
                Suggestions = match.GetProperty("replacements")
                    .EnumerateArray()
                    .Select(r => r.GetProperty("value").GetString() ?? "")
                    .ToList()
            };

            result.Errors.Add(error);
        }

        return result;
    }
}
