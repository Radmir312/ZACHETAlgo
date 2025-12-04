using System;
using System.Net.Http;
using System.Text.Json;

public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}

class Program
{
    static async Task Main()
    {
        const string apiUrl = "https://jsonplaceholder.typicode.com/posts/1";

        using HttpClient client = new HttpClient();

        try
        {
            Console.WriteLine($"Отправка GET-запроса к: {apiUrl}\n");

            HttpResponseMessage response = await client.GetAsync(apiUrl);

            Console.WriteLine($"HTTP статус-код: {(int)response.StatusCode} ({response.StatusCode})\n");

            if (response.IsSuccessStatusCode)
            {
                string responseBody = await response.Content.ReadAsStringAsync();
                Post? post = JsonSerializer.Deserialize<Post>(responseBody);

                if (post != null)
                {
                    Console.WriteLine("Данные поста:");
                    Console.WriteLine($"ID: {post.Id}");
                    Console.WriteLine($"User ID: {post.UserId}");
                    Console.WriteLine($"Title: {post.Title}");
                    Console.WriteLine($"Body: {post.Body}");
                }
            }
            else
            {
                Console.WriteLine("Запрос завершился с ошибкой.");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Ошибка HTTP: {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Ошибка JSON: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}