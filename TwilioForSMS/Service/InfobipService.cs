using Microsoft.Extensions.Options;
using RestSharp;
using System.Runtime;
using TwilioForSMS.Model;
using TwilioForSMS.ServiceContract;

namespace TwilioForSMS.Service
{
    public class InfobipService : IInfobipService
    {
        private readonly InfobipSettings _settings;

        public InfobipService(IOptions<SmsSettings> options)
        {
            _settings = options.Value.Infobip;
        }
        public async Task SendSms(SmsRequest request)
        {
            var client = new RestClient(new RestClientOptions(_settings.BaseUrl) { MaxTimeout = -1 });
            var restRequest = new RestRequest("/sms/2/text/advanced", Method.Post);
            restRequest.AddHeader("Authorization", $"App {_settings.ApiKey}");
            restRequest.AddHeader("Content-Type", "application/json");

            var body = $@"{{
                ""messages"": [
                    {{
                        ""destinations"": [{{ ""to"": ""{request.To}"" }}],
                        ""from"": ""{_settings.Sender}"",
                        ""text"": ""{request.Message}""
                    }}
                ]
            }}";

            restRequest.AddStringBody(body, DataFormat.Json);
            var response = await client.ExecuteAsync(restRequest);

            if (!response.IsSuccessful)
                throw new System.Exception($"Infobip SMS failed: {response.Content}");
        }
    }
}
