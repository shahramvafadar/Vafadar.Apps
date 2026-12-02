using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Messages;

namespace Vafadar.Dastan.Studio.Site.Assistance;

/// <summary>A picture sent with a request, to be looked at.</summary>
/// <param name="Bytes">The file.</param>
/// <param name="MediaType">Its type, such as <c>image/jpeg</c>.</param>
public sealed record AssistantImage(byte[] Bytes, string MediaType);

/// <summary>What a service answered to a request for a text.</summary>
/// <param name="Text">The text; empty when the service declined.</param>
/// <param name="InputTokens">The tokens that went in, as the service counted them.</param>
/// <param name="OutputTokens">The tokens that came out.</param>
/// <param name="Declined">Whether the service declined to answer.</param>
/// <param name="Cut">Whether the answer reached the greatest length of a request and was cut off.</param>
public sealed record AssistantAnswer(string Text, long InputTokens, long OutputTokens, bool Declined = false, bool Cut = false);

/// <summary>What a service answered to a request for a picture.</summary>
/// <param name="Bytes">The picture, as JPEG.</param>
/// <param name="InputTokens">The tokens that went in.</param>
/// <param name="OutputTokens">The tokens that came out.</param>
public sealed record AssistantPicture(byte[] Bytes, long InputTokens, long OutputTokens);

/// <summary>A request a service refused or could not answer, with what it said; nothing of the key is in it.</summary>
public sealed class AssistantException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// The services of assistance (D-125): Claude through the Messages API and the pictures and texts of OpenAI
/// through their own interfaces. The tests replace it with one that sends nothing.
/// </summary>
public interface IAssistantClient
{
    /// <summary>Asks a service for a text.</summary>
    Task<AssistantAnswer> Write(string provider, string model, string key, string system, string text, AssistantImage? image, CancellationToken cancel);

    /// <summary>Asks a service for a picture.</summary>
    Task<AssistantPicture> Draw(string provider, string model, string key, string prompt, string size, string quality, CancellationToken cancel);
}

/// <summary>The services as they are: requests over the network with the key the owner gave.</summary>
public sealed class AssistantClient(IHttpClientFactory factory) : IAssistantClient
{
    /// <summary>The name of the HTTP client of the requests to OpenAI.</summary>
    public const string OpenAiClient = "openai";

    /// <summary>The name of the HTTP client of the requests to Anthropic.</summary>
    public const string AnthropicClientName = "anthropic";

    /// <summary>How long a request may take: a review that thinks first, or a picture of high quality, takes minutes.</summary>
    public static readonly TimeSpan Patience = TimeSpan.FromMinutes(10);

    // A text of the tasks is a few paragraphs; a review may name many statements, and Claude thinks first.
    private const int MostTokens = 16000;

    /// <inheritdoc />
    public async Task<AssistantAnswer> Write(string provider, string model, string key, string system, string text, AssistantImage? image, CancellationToken cancel)
    {
        return provider switch
        {
            AssistantTasks.Anthropic => await Claude(model, key, system, text, image, cancel).ConfigureAwait(false),
            AssistantTasks.OpenAi => await Responses(model, key, system, text, image, cancel).ConfigureAwait(false),
            _ => throw new AssistantException($"{provider}: no such service."),
        };
    }

    private async Task<AssistantAnswer> Claude(string model, string key, string system, string text, AssistantImage? image, CancellationToken cancel)
    {
        // The connection comes from the factory, so that a request does not leave a socket of its own behind.
        var client = new AnthropicClient { ApiKey = key, HttpClient = factory.CreateClient(AnthropicClientName), Timeout = Patience };
        List<ContentBlockParam> content = [];
        if (image is not null)
        {
            content.Add(new ImageBlockParam { Source = new Base64ImageSource { Data = Convert.ToBase64String(image.Bytes), MediaType = image.MediaType } });
        }

        content.Add(new TextBlockParam { Text = text });
        try
        {
            var response = await client.Messages.Create(
                new MessageCreateParams
                {
                    Model = model,
                    MaxTokens = MostTokens,
                    System = system,
                    // A review against sources is a task that profits from thinking first (D-125).
                    Thinking = new ThinkingConfigAdaptive(),
                    Messages = [new UserMessageParam { Content = content }],
                },
                cancel).ConfigureAwait(false);
            var said = string.Concat(response.Content.Select(block => block.Value).OfType<TextBlock>().Select(block => block.Text));
            return new AssistantAnswer(said, response.Usage.InputTokens, response.Usage.OutputTokens, response.StopReason == "refusal", response.StopReason == "max_tokens");
        }
        catch (AnthropicException failed)
        {
            // Every failure of the client – a refusal of the service, a connection that broke, an answer it could not
            // read – is said on the page, instead of failing the page.
            throw new AssistantException($"Anthropic: {failed.Message}", failed);
        }
    }

    private async Task<AssistantAnswer> Responses(string model, string key, string system, string text, AssistantImage? image, CancellationToken cancel)
    {
        var content = new JsonArray { new JsonObject { ["type"] = "input_text", ["text"] = text } };
        if (image is not null)
        {
            content.Add(new JsonObject { ["type"] = "input_image", ["image_url"] = $"data:{image.MediaType};base64,{Convert.ToBase64String(image.Bytes)}" });
        }

        var body = new JsonObject
        {
            ["model"] = model,
            ["instructions"] = system,
            ["max_output_tokens"] = MostTokens,
            ["input"] = new JsonArray { new JsonObject { ["role"] = "user", ["content"] = content } },
        };
        var answer = await OpenAi("v1/responses", key, body, cancel).ConfigureAwait(false);
        var said = string.Concat((answer["output"] as JsonArray ?? [])
            .SelectMany(item => item?["content"] as JsonArray ?? [])
            .Where(part => (string?)part?["type"] == "output_text")
            .Select(part => (string?)part!["text"]));
        // An answer that reached max_output_tokens is "incomplete": what it holds is cut off.
        var cut = (string?)answer["status"] == "incomplete";
        return new AssistantAnswer(said, (long?)answer["usage"]?["input_tokens"] ?? 0, (long?)answer["usage"]?["output_tokens"] ?? 0, said.Length == 0 && !cut, cut);
    }

    /// <inheritdoc />
    public async Task<AssistantPicture> Draw(string provider, string model, string key, string prompt, string size, string quality, CancellationToken cancel)
    {
        if (provider != AssistantTasks.OpenAi)
        {
            throw new AssistantException($"{provider}: this service makes no pictures; the pictures are made by OpenAI.");
        }

        var body = new JsonObject
        {
            ["model"] = model,
            ["prompt"] = prompt,
            ["size"] = size,
            ["quality"] = quality,
            ["output_format"] = "jpeg",
            ["output_compression"] = 92,
            ["n"] = 1,
        };
        var answer = await OpenAi("v1/images/generations", key, body, cancel).ConfigureAwait(false);
        var picture = (answer["data"] as JsonArray is { Count: > 0 } data ? (string?)data[0]?["b64_json"] : null)
            ?? throw new AssistantException("OpenAI answered without a picture.");
        return new AssistantPicture(Convert.FromBase64String(picture), (long?)answer["usage"]?["input_tokens"] ?? 0, (long?)answer["usage"]?["output_tokens"] ?? 0);
    }

    private async Task<JsonObject> OpenAi(string path, string key, JsonObject body, CancellationToken cancel)
    {
        using var client = factory.CreateClient(OpenAiClient);
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri("https://api.openai.com/"), path)) { Content = JsonContent.Create(body) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        using var response = await client.SendAsync(request, cancel).ConfigureAwait(false);
        var text = await response.Content.ReadAsStringAsync(cancel).ConfigureAwait(false);
        JsonObject? answer;
        try
        {
            answer = JsonNode.Parse(text) as JsonObject;
        }
        catch (JsonException)
        {
            answer = null;
        }

        if (!response.IsSuccessStatusCode || answer is null)
        {
            // What the service says went wrong; it never repeats the key.
            var said = (string?)answer?["error"]?["message"] ?? response.ReasonPhrase;
            throw new AssistantException($"OpenAI: {(int)response.StatusCode} {said}");
        }

        return answer;
    }
}
