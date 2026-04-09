using System.Security.Cryptography.X509Certificates;

namespace Regular_Api.Services
{
    public class DarRandom : IRandom
    {
        private readonly int _value;
        public int Value
        {
            get => _value;
        }

        public DarRandom()
        {
            
            _value = new Random().Next(1000);
        }


    }
}