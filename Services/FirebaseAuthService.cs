using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace StudentCourseTracker.Services
{
    public class FirebaseAuthService
    {
        private static readonly HttpClient _http = new HttpClient();
        private readonly string _apiKey;

        public FirebaseAuthService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> SignInAnonymouslyAsync()
        {
            string url = "https://identitytoolkit.googleapis.com/v1/accounts:signUp?key=" + _apiKey;

            var content = new StringContent("{}", Encoding.UTF8, "application/json");
            var resp = await _http.PostAsync(url, content);

            string json = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new Exception("Anonim giriş başarısız:\n" + resp.StatusCode + "\n" + json);

            var obj = JObject.Parse(json);
            string token = (string)obj["idToken"];

            if (string.IsNullOrWhiteSpace(token))
                throw new Exception("idToken alınamadı.");

            return token;
        }
    }
}
