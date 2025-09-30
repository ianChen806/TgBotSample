using System.Net.Http.Json;

var botToken = "{botToken}";

await SendMessage(botToken, new TgPayload
{
    chat_id = "chat id", // user or group
    text = "send to user"
});
return;

async Task SendMessage(string token, TgPayload payload)
{
    using var httpClient = new HttpClient();
    var url = $"https://api.telegram.org/bot{token}/sendMessage?chat_id={payload.chat_id}&text={payload.text}";

    try
    {
        var response = await httpClient.PostAsJsonAsync(url, payload);
        var result = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("訊息發送成功！");
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine($"發送失敗: {response.StatusCode}");
            Console.WriteLine(result);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"發生錯誤: {ex.Message}");
    }
}

public class TgPayload
{
    public string chat_id { get; set; }

    public string text { get; set; }
}