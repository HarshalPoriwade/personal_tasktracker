class Program
{
    private static readonly HttpClient _httpClient = new HttpClient();
 
    static async Task Main(string[] args)
    {
        string url = "https://jsonplaceholder.typicode.com/users";
 
        try
        {
            Console.WriteLine("Fetching JSON from API...");
            string json = await GetJsonAsync(url);
            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
 
    static async Task<string> GetJsonAsync(string url)
    {
        HttpResponseMessage response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}