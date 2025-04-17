using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

class WebClient
{
    static HttpClient client = new HttpClient();
    static string baseUrl = "http://localhost:5062";

    public static async Task Load()
    {
        await RunAsync();
    }

    public static async Task<AnimalData> RunAsync()
    {
        client.BaseAddress = new Uri(baseUrl);
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            var animalData = await GetMonkey();
            return animalData;
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
            return null;
        }

    }

    static async Task<AnimalData> GetMonkey()
    {
        AnimalData animal = null;
        Debug.Log("::::::");
        HttpResponseMessage response = await client.GetAsync(baseUrl + "/api/File/monkey.json");
        Debug.Log("?????");
        if (response.IsSuccessStatusCode)
        {
            string jsonString = await response.Content.ReadAsStringAsync();
            animal = JsonConvert.DeserializeObject<AnimalData>(jsonString);
        }
        return animal;
    }
}