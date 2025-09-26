using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using TwilioForSMS.Model;
using TwilioForSMS.ServiceContract;

namespace TwilioForSMS.Service
{
    public class TwilioService : ITwilioService
    {
        private readonly TwilioSettings _settings;

        public TwilioService(IOptions<SmsSettings> options)
        {
            _settings = options.Value.Twilio;
        }

        public async Task SendSms(SmsRequest request)
        {
            TwilioClient.Init(_settings.AccountSid, _settings.AuthToken);

            var msg = await MessageResource.CreateAsync(
                body: request.Message,
                from: new PhoneNumber(_settings.Sender),
                to: new PhoneNumber(request.To)
            );

            if (msg.Status == MessageResource.StatusEnum.Failed || msg.Status == MessageResource.StatusEnum.Undelivered)
                throw new System.Exception($"Twilio SMS failed: {msg.Status}");
        }
    }
}
