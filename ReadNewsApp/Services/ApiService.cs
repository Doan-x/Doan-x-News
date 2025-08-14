

namespace ReadNewsApp.Services;

public class ApiService
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiHost;

    public ApiService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _apiHost = _configuration["Api-Host"] ?? throw new Exception("API host is not configured.");
    }

    public async Task<HttpResponseMessage> GetAsync(string endpoint)
    {
        var client = _httpClientFactory.CreateClient("AuthClient");
        client.BaseAddress = new Uri(_apiHost);
        return await client.GetAsync(endpoint);
    }

    public async Task<HttpResponseMessage> PostAsync<T>(string endpoint, T? data)
    {
        var client = _httpClientFactory.CreateClient("AuthClient");
        client.BaseAddress = new Uri(_apiHost);
        return await client.PostAsJsonAsync(endpoint, data);
    }
    public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
    {
        var client = _httpClientFactory.CreateClient("ApiClient");
        client.BaseAddress = new Uri(_apiHost);
        return await client.DeleteAsync(endpoint);
    }

    public async Task<HttpResponseMessage> PutAsync<T>(string endpoint, T? data)
    {
        var client = _httpClientFactory.CreateClient("ApiClient");
        client.BaseAddress = new Uri(_apiHost);
        return await client.PutAsJsonAsync(endpoint,data);
    }
}
