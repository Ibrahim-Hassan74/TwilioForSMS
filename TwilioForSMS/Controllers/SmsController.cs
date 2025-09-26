using Microsoft.AspNetCore.Mvc;
using TwilioForSMS.Model;
using TwilioForSMS.ServiceContract;

namespace TwilioForSMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmsController : ControllerBase
    {
        private readonly IInfobipService _infobipService;
        private readonly ITwilioService _twilioService;
        public SmsController(IInfobipService infobipService, ITwilioService twilioService)
        {
            _infobipService = infobipService;
            _twilioService = twilioService;
        }
        [HttpPost("send/infobip")]
        public async Task<IActionResult> SendViaInfobip([FromBody] SmsRequest request)
        {
            await _infobipService.SendSms(request);
            return Ok(new { success = true, provider = "Infobip" });
        }

        [HttpPost("send/twilio")]
        public async Task<IActionResult> SendViaTwilio([FromBody] SmsRequest request)
        {
            await _twilioService.SendSms(request);
            return Ok(new { success = true, provider = "Twilio" });
        }
    }
}
