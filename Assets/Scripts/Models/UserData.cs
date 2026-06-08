using System.Collections.Generic;

namespace ArExperience.Models
{
    [System.Serializable]
    public class UserData
    {
        public string userId;
        public string email;
        public List<string> unlockedExperiences = new List<string>();
    }
}
