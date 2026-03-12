using Microsoft.Extensions.Options;
using StudentManagement.Models;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace StudentManagement.Services
{
    public class SmsService(IOptions<TwilioSettings> settings)
    {
        private readonly TwilioSettings _settings = settings.Value;

        public async Task SendOtpAsync(string phoneNumber, string otp)
        {
            TwilioClient.Init(_settings.AccountSid, _settings.AuthToken);

            await MessageResource.CreateAsync(
                body: $"Your Student Management OTP is: {otp}. Valid for 10 minutes.",
                from: new Twilio.Types.PhoneNumber(_settings.FromNumber),
                to: new Twilio.Types.PhoneNumber(phoneNumber)
            );
        }
    }
}