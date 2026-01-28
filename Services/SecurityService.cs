using Microsoft.Maui.Storage;

namespace VibeScribe.Services
{
    public class SecurityService
    {
        private const string PinKey = "UserPin";
        
        public bool HasPin() => Preferences.ContainsKey(PinKey);
        
        public bool CheckPin(string pin)
        {
            var stored = Preferences.Get(PinKey, string.Empty);
            return stored == pin;
        }
        
        public void SetPin(string pin)
        {
            Preferences.Set(PinKey, pin);
        }
        
        public void RemovePin()
        {
            Preferences.Remove(PinKey);
        }
    }
}
