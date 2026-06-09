using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PRM.ConsoleClient.Models;

namespace PRM.ConsoleClient.Infrastructure;

public static class ApiClient
{
    // If the API runs on a different port, change this URL
    private const string BaseUrl = "http://localhost:5264";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri(BaseUrl)
    };

    public static void SetAuthToken(string token)
    {
        Http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public static void ClearAuthToken()
    {
        Http.DefaultRequestHeaders.Authorization = null;
    }

    public static async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object body)
    {
        try
        {
            var response = await Http.PostAsJsonAsync(endpoint, body, JsonOptions);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException)
        {
            return ApiResponse<T>.Fail("Cannot connect to the server. Make sure the API is running on " + BaseUrl);
        }
        catch (TaskCanceledException)
        {
            return ApiResponse<T>.Fail("Request timed out. The server may be slow or unreachable.");
        }
    }

    public static async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
    {
        try
        {
            var response = await Http.GetAsync(endpoint);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException)
        {
            return ApiResponse<T>.Fail("Cannot connect to the server. Make sure the API is running on " + BaseUrl);
        }
        catch (TaskCanceledException)
        {
            return ApiResponse<T>.Fail("Request timed out. The server may be slow or unreachable.");
        }
    }

    public static async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object body)
    {
        try
        {
            var response = await Http.PutAsJsonAsync(endpoint, body, JsonOptions);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException)
        {
            return ApiResponse<T>.Fail("Cannot connect to the server. Make sure the API is running on " + BaseUrl);
        }
    }

    public static async Task<ApiResponse<T>> DeleteAsync<T>(string endpoint)
    {
        try
        {
            var response = await Http.DeleteAsync(endpoint);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException)
        {
            return ApiResponse<T>.Fail("Cannot connect to the server. Make sure the API is running on " + BaseUrl);
        }
    }

    private static async Task<ApiResponse<T>> ParseResponseAsync<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            if (string.IsNullOrWhiteSpace(content))
                return ApiResponse<T>.Ok(default!);

            var data = JsonSerializer.Deserialize<T>(content, JsonOptions);
            return ApiResponse<T>.Ok(data!);
        }

        // Parse { "error": "..." } from API error responses
        try
        {
            var errorDoc = JsonDocument.Parse(content);
            if (errorDoc.RootElement.TryGetProperty("error", out var errorProp))
                return ApiResponse<T>.Fail(errorProp.GetString() ?? "An error occurred.");
        }
        catch { }

        return ApiResponse<T>.Fail($"Server returned status {(int)response.StatusCode}.");
    }
}
