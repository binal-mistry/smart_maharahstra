using System.Threading.Tasks;

namespace CBOModule.Areas.CBO.Interface
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
