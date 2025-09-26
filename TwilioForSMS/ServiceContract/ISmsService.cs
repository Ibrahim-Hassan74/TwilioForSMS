using TwilioForSMS.Model;

namespace TwilioForSMS.ServiceContract
{
    public interface ISmsService
    {
        Task SendSms(SmsRequest request);
    }
}
