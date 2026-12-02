using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Vafadar.Dastan.Studio.Site.Assistance;

namespace Vafadar.Dastan.Studio.Tests;

/// <summary>
/// What the tool sends to OpenAI and how it reads the answer (D-125), against a stand-in for the service: nothing
/// leaves the machine, and no key is real.
/// </summary>
public sealed class AssistantClientTests
{
    private sealed class Answering(HttpStatusCode status, string answer) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            (Request, Body) = (request, await request.Content!.ReadAsStringAsync(cancellationToken));
            return new HttpResponseMessage(status) { Content = new StringContent(answer, Encoding.UTF8, "application/json") };
        }
    }

    private sealed class Factory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler, disposeHandler: false);
    }

    [Fact]
    public async Task A_picture_is_asked_for_as_a_jpeg_with_the_key_and_read_from_its_answer()
    {
        var picture = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3 };
        using var service = new Answering(HttpStatusCode.OK, $$$"""{"data":[{"b64_json":"{{{Convert.ToBase64String(picture)}}}"}],"usage":{"input_tokens":42,"output_tokens":5000}}""");

        var drawn = await new AssistantClient(new Factory(service)).Draw("openai", "gpt-image-2.6-sunburst", "sk-test-key", "Rostam at dusk.", "2560x1088", "high", CancellationToken.None);

        Assert.Equal(picture, drawn.Bytes);
        Assert.Equal((42L, 5000L), (drawn.InputTokens, drawn.OutputTokens));
        Assert.Equal("https://api.openai.com/v1/images/generations", service.Request!.RequestUri!.ToString());
        Assert.Equal("Bearer sk-test-key", service.Request.Headers.Authorization!.ToString());
        var body = JsonNode.Parse(service.Body!)!;
        Assert.Equal(("gpt-image-2.6-sunburst", "Rostam at dusk.", "2560x1088", "high", "jpeg"), ((string?)body["model"], (string?)body["prompt"], (string?)body["size"], (string?)body["quality"], (string?)body["output_format"]));
    }

    [Fact]
    public async Task What_the_service_says_went_wrong_is_said_without_the_key()
    {
        using var service = new Answering(HttpStatusCode.BadRequest, """{"error":{"message":"Your prompt was rejected."}}""");

        var failed = await Assert.ThrowsAsync<AssistantException>(() => new AssistantClient(new Factory(service)).Draw("openai", "gpt-image-2.6-sunburst", "sk-test-key", "x", "1024x1024", "low", CancellationToken.None));

        Assert.Equal("OpenAI: 400 Your prompt was rejected.", failed.Message);
    }

    [Fact]
    public async Task A_text_of_openai_is_read_from_the_output_of_the_responses_interface()
    {
        using var service = new Answering(HttpStatusCode.OK, """{"output":[{"type":"reasoning"},{"type":"message","content":[{"type":"output_text","text":"<proposal>New.</proposal>"}]}],"usage":{"input_tokens":10,"output_tokens":3}}""");

        var answer = await new AssistantClient(new Factory(service)).Write("openai", "a-model", "sk-test-key", "Be brief.", "Shorten.", null, CancellationToken.None);

        Assert.Equal(new AssistantAnswer("<proposal>New.</proposal>", 10, 3), answer);
        Assert.Equal("Be brief.", (string?)JsonNode.Parse(service.Body!)!["instructions"]);
    }

    [Fact]
    public async Task A_text_of_openai_that_reached_its_greatest_length_is_said_to_be_cut_off()
    {
        using var service = new Answering(HttpStatusCode.OK, """{"status":"incomplete","incomplete_details":{"reason":"max_output_tokens"},"output":[{"type":"message","content":[{"type":"output_text","text":"<proposal>Half"}]}],"usage":{"input_tokens":10,"output_tokens":16000}}""");

        var answer = await new AssistantClient(new Factory(service)).Write("openai", "a-model", "sk-test-key", "Be brief.", "Shorten.", null, CancellationToken.None);

        Assert.True(answer.Cut);
        Assert.False(answer.Declined);
    }

    [Fact]
    public async Task An_answer_of_openai_without_a_picture_is_a_failure_of_the_service()
    {
        using var service = new Answering(HttpStatusCode.OK, """{"data":[],"usage":{"input_tokens":1,"output_tokens":0}}""");

        var failed = await Assert.ThrowsAsync<AssistantException>(() => new AssistantClient(new Factory(service)).Draw("openai", "gpt-image-2.6-sunburst", "sk-test-key", "x", "1024x1024", "low", CancellationToken.None));

        Assert.Equal("OpenAI answered without a picture.", failed.Message);
    }

    [Fact]
    public async Task A_connection_to_anthropic_that_fails_is_a_failure_of_the_service_and_not_of_the_page()
    {
        using var service = new Failing();

        var failed = await Assert.ThrowsAsync<AssistantException>(() => new AssistantClient(new Factory(service)).Write("anthropic", "claude-opus-5-5", "sk-ant-test-key", "Be brief.", "Shorten.", null, CancellationToken.None));

        Assert.StartsWith("Anthropic: ", failed.Message, StringComparison.Ordinal);
        Assert.True(service.Asked);
    }

    // A network that refuses every connection.
    private sealed class Failing : HttpMessageHandler
    {
        public bool Asked { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Asked = true;
            throw new HttpRequestException("The connection was refused.");
        }
    }

    [Fact]
    public async Task Anthropic_makes_no_pictures()
    {
        using var service = new Answering(HttpStatusCode.OK, "{}");

        await Assert.ThrowsAsync<AssistantException>(() => new AssistantClient(new Factory(service)).Draw("anthropic", "claude-opus-5-5", "k", "x", "1024x1024", "low", CancellationToken.None));
        Assert.Null(service.Request);
    }
}
