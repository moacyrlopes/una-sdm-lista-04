using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string url = "https://api.adviceslip.com/advice";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                AdviceResponse adviceResponse =
                    JsonSerializer.Deserialize<AdviceResponse>(json);

                Console.WriteLine("Conselho de Hoje:");
                Console.WriteLine(adviceResponse.Slip.Advice);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
        }

        Console.ReadLine();
    }
}
