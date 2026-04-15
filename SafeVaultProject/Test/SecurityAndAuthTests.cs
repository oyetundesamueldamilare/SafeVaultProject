using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SafeVaultProject.Test
{
    public class SecurityAndAuthTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public SecurityAndAuthTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        // 🔒 Security Tests
        [Fact]
        public async Task Block_SQL_Injection()
        {
            var payload = "{\"Username\":\"admin'; DROP TABLE Users; --\",\"Email\":\"test@example.com\"}";
            var response = await _client.PostAsync("/api/user/submit", new StringContent(payload, Encoding.UTF8, "application/json"));
            Assert.False(response.IsSuccessStatusCode);
        }

        [Fact]
        public async Task Block_XSS_Attack()
        {
            var payload = "{\"Username\":\"<script>alert('XSS')</script>\",\"Email\":\"test@example.com\"}";
            var response = await _client.PostAsync("/api/user/submit", new StringContent(payload, Encoding.UTF8, "application/json"));
            Assert.False(response.IsSuccessStatusCode);
        }

        // 🔑 Authentication Tests
        [Fact]
        public async Task Invalid_Login_Should_Fail()
        {
            var payload = "{\"Username\":\"wrong\",\"Password\":\"badpass\"}";
            var response = await _client.PostAsync("/api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
            Assert.False(response.IsSuccessStatusCode);
        }

        [Fact]
        public async Task Unauthorized_User_Cannot_Access_Admin()
        {
            var response = await _client.GetAsync("/api/admin/dashboard");
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Admin_User_Can_Access_Admin()
        {
            // Simulate login with admin role (mock or seeded user)
            var payload = "{\"Username\":\"admin\",\"Password\":\"StrongPass123\"}";
            var loginResponse = await _client.PostAsync("/api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
            Assert.True(loginResponse.IsSuccessStatusCode);

            var response = await _client.GetAsync("/api/admin/dashboard");
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        }
    }
}