using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System;
using Xunit;
using MLAPI.Controllers;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace MLTests
{
    public class UnitTest1 : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public UnitTest1(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task SendMessage_ReturnsBadRequest_WhenUserDoesNotExist()
        {
            var request = new SendMessageDto
            {
                ConversationId = Guid.NewGuid(),
                SenderId = Guid.NewGuid(),
                Text = "Hello Test!"
            };

            var response = await _client.PostAsJsonAsync("/api/messages", request);

            // Очікуємо помилку, бо користувача з таким SenderId немає в БД
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}