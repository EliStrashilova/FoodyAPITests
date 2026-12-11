
using FoodyAPITests.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Text.Json;
using NUnit.Framework;

namespace FoodyAPITests
{
    public class Tests
    {
        private RestClient client;
        private static string foodId;

        private const string baseUrl = "http://144.91.123.158:81/api/";

        [SetUp]
        public void Setup()
        {
            var options = new RestClientOptions(baseUrl);
            var authClient = new RestClient(options);
            var request = new RestRequest("User/Authentication", Method.Post);

            request.AddJsonBody(new
            {
                userName = "eli12345",
                password = "eli12345"
            });

            var response = authClient.Execute(request);

            Assert.That(response.IsSuccessful, Is.True,
                $"Authentication failed: {response.Content}");

            var authData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(authData, Is.Not.Null);
            Assert.That(authData.AccessToken, Is.Not.Null.And.Not.Empty);

            string token = authData.AccessToken;

            client = new RestClient(new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            });

            authClient.Dispose();
        }

        [Test, Order(1)]
        public void CreateFood()
        {
            FoodDTO food = new FoodDTO()
            {
                Name = "Test Food",
                Description = "Food created for API testing",
                Url = ""
            };

            var request = new RestRequest("Food/Create", Method.Post);
            request.AddJsonBody(food);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Created));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData, Is.Not.Null);
            Assert.That(responseData.FoodId, Is.Not.Null.And.Not.Empty);

            foodId = responseData.FoodId;
        }

        [Test, Order(2)]
        public void EditFood()
        {
            var request = new RestRequest($"Food/Edit/{foodId}", Method.Patch);

            var body = new[]
            {
                new
                {
                    operationType = 0,
                    path = "/name",
                    op = "replace",
                    from = "",
                    value = "Updated Test Food"
                }
            };

            request.AddJsonBody(body);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public void GetAllFoods()
        {
            var request = new RestRequest("Food/All", Method.Get);
            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));

            var foods = JsonSerializer.Deserialize<List<FoodDTO>>(response.Content);

            Assert.That(foods, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteFood()
        {
            var request = new RestRequest($"Food/Delete/{foodId}", Method.Delete);
            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateFoodWithoutRequiredFields()
        {
            var request = new RestRequest("Food/Create", Method.Post);
            request.AddJsonBody(new { });

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditNonExistingFood()
        {
            var request = new RestRequest("Food/Edit/invalid-food-id", Method.Patch);

            var body = new[]
            {
                new
                {
                    operationType = 0,
                    path = "/name",
                    op = "replace",
                    from = "",
                    value = "Updated Food"
                }
            };

            request.AddJsonBody(body);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.NotFound));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData.Msg, Is.EqualTo("No food revues..."));
        }

        [Test, Order(7)]
        public void DeleteNonExistingFood()
        {
            var request = new RestRequest(
                "Food/Delete/00000000-0000-0000-0000-000000000000",
                Method.Delete);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.BadRequest));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData.Msg,
                Is.EqualTo("Unable to delete this food revue!"));
        }

        [TearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
