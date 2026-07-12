using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.SRP
{
    internal class SRPExample
    {
        public void Run()
        {
            Console.WriteLine("SRP example:");

            var emailService = new EmailService();
            IUserRepository userRepository = new UserRepository();
            UserService userService = new UserService(emailService, userRepository);

            userService.Register("demo@example.com", "p@ssword");

            Console.WriteLine("UserService handles registration only.");
            Console.WriteLine("Validation, storage, and email are delegated to separate classes.");
            Console.WriteLine("The non-SRP version lives in UserService_Non_SRP for comparison.");
        }
    }

    public class User
    {
        private string email;
        private string password;

        public User(string email, string password)
        {
            this.email = email;
            this.password = password;
        }
    }

    /// <summary>
    ///  it is not following SRP. The SendEmail and ValidateEmail methods have nothing to do with the UserService class. 
    /// </summary>
    public class UserService_Non_SRP
    {
        public void Register(string email, string password)
        {
            if (!ValidateEmail(email))
                throw new ValidationException("Email is not an email");
            var user = new User(email, password);

            SendEmail(new MailMessage("mysite@nowhere.com", email) { Subject = "HEllo foo" });
        }
        public virtual bool ValidateEmail(string email)
        {
            return email.Contains("@");
        }
        public bool SendEmail(MailMessage message)
        {
            var smtpClient = new SmtpClient("smtp.nowhere.com");
            try
            {
                smtpClient.Send(message);
                return true;
            }
            catch
            {
                throw;
            }
        }
    }


    public class UserService
    {
        EmailService emailService;
        IUserRepository userRepository;

        public UserService(EmailService emailService, IUserRepository userRepository)
        {
            this.emailService = emailService;
            this.userRepository = userRepository;
        }


        public void Register(string email, string password)
        {
            if (!emailService.ValidateEmail(email))
                throw new ValidationException("Email is not an email");
            
            
            var user = new User(email, password);

            // SRP: this service only coordinates the workflow.
            // Validation, persistence, and email delivery are delegated to dedicated classes.
            userRepository.Save(user);
            emailService.SendEmail(new MailMessage("myname@mydomain.com", email) { Subject = "Hi. How are you!" });

        }
    }

    public interface IUserRepository
    {
        void Save(User user);
    }

    /// <summary>
    /// Simple in-memory repository used to keep the SRP example buildable.
    /// A real application would replace this with a database-backed implementation.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly List<User> users = new();

        public void Save(User user)
        {
            users.Add(user);
        }
    }

    public class EmailService
    {
        private readonly List<MailMessage> sentMessages = new();

        public EmailService()
        {
        }
        public virtual bool ValidateEmail(string email)
        {
            return email.Contains("@");
        }
        public bool SendEmail(MailMessage message)
        {
            // The SRP sample does not need a real mail server.
            // Keeping the message in memory keeps the example local and buildable.
            sentMessages.Add(message);
            
            Console.WriteLine("An email has been sent to the registered user");
            return true;
        }

    }
}
