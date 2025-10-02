using System.Text.Json;
using ConsumerAdviceApi.Models;
using static System.Console;
var Advice = $@"https://api.adviceslip.com/advice";

var client = new HttpClient();
try
{
    HttpResponseMessage? response = await client.GetAsync(Advice);
    response.EnsureSuccessStatusCode();
    string Conselho = await response.Content.ReadAsStringAsync();

    var conselho = JsonSerializer.Deserialize<Conselho>(Conselho);

    WriteLine($"Conselho de Hoje!:{conselho.slip.advice}");
}
catch (System.Exception e)
{

    throw;
}