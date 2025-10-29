using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

class Program
{
    private static readonly HttpClient client = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5243/")
    };

    static async Task Main()
    {
        Console.WriteLine("==== Llama Client ====");
        Console.WriteLine("Type 'reset' to reset conversation, 'exit' to quit.");

        while (true)
        {
            Console.Write("\nYou: ");
            string prompt = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrEmpty(prompt))
                continue;

            if (prompt.ToLower() == "exit")
                break;

            if (prompt.ToLower() == "reset")
            {
                await ResetConversation();
                continue;
            }

            string response = await SendChat(prompt);
            Console.WriteLine($"\nLlama: {response}");
        }
    }

    private static async Task<string> SendChat(string prompt)
    {
        try
        {
            var result = await client.PostAsJsonAsync("api/llama/chat", prompt);
            result.EnsureSuccessStatusCode();
            return await result.Content.ReadAsStringAsync();
        }
        catch (Exception ex)
        {
            return $"[Error]: {ex.Message}";
        }
    }

    private static async Task ResetConversation()
    {
        try
        {
            var result = await client.PostAsync("api/llama/reset", null);
            result.EnsureSuccessStatusCode();
            Console.WriteLine("[Conversation reset]");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error]: {ex.Message}");
        }
    }
}
