using System.Text.Json;

internal class IpData
{
    public string ip { get; set; }
    public string city { get; set; }
    public string region { get; set; }
    public string country { get; set; }
    public string loc { get; set; }
    public string org { get; set; }
    public string postal { get; set; }
    public string timezone { get; set; }
    public string readme { get; set; }
}

internal class Program
{
    private static readonly HttpClient client = new HttpClient();

    private static async Task<IpData> GetIpDataAsync(string ip)
    {
        try
        {
            string url = $"https://ipinfo.io/{ip}/json";
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();

            var ipData = JsonSerializer.Deserialize<IpData>(responseBody);
            return ipData;
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }

    private static async Task Main(string[] args)
    {
        string[] ipAddresses;
        try
        {
            ipAddresses = await File.ReadAllLinesAsync("IPs.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл IPs.txt не найден!");
            return;
        }

        List<IpData> ipDataList = new List<IpData>();

        await GetDataList(ipAddresses, ipDataList);

        var countryGroups = ipDataList
            .Where(d => !string.IsNullOrEmpty(d.country))
            .GroupBy(d => d.country)
            .Select(g => new { Country = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count);

        Console.WriteLine("Страны и количество IP-адресов:");
        foreach (var group in countryGroups)
        {
            Console.WriteLine($"{group.Country} - {group.Count}");
        }
        if (countryGroups.Any())
        {
            var topCountry = countryGroups.First();
            Console.WriteLine($"\nСтрана с наибольшим количеством IP-адресов: {topCountry.Country} ({topCountry.Count} адресов)");

            var citiesInTopCountry = ipDataList
                .Where(d => d.country == topCountry.Country && !string.IsNullOrEmpty(d.city))
                .Select(d => d.city)
                .Distinct()
                .ToList();

            Console.WriteLine($"\nГорода в {topCountry.Country}:");
            if (citiesInTopCountry.Any())
            {
                foreach (var city in citiesInTopCountry)
                {
                    Console.WriteLine(city);
                }
            }
        }
        else
        {
            Console.WriteLine("\nНе удалось получить данные о странах");
        }
    }

    private static async Task GetDataList(string[] ipAddresses, List<IpData> ipDataList)
    {
        int processed = 0;
        foreach (var ip in ipAddresses)
        {
            if (!string.IsNullOrWhiteSpace(ip))
            {
                var ipData = await GetIpDataAsync(ip.Trim());
                if (ipData != null)
                {
                    ipDataList.Add(ipData);
                }
                processed++;
            }
        }
    }
}