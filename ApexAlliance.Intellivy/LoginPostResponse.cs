using System.Collections.Generic;

namespace ApexAlliance.Intellivy
{
    public class LoginPostResponse
    {
        public int? id { get; set; }
        public string name { get; set; }
        public string legal { get; set; }
        public string email { get; set; }
        public List<LoginPostResponseEmail> emails { get; set; }
        public string vat_number { get; set; }
        public decimal vat_percentage { get; set; }
        public bool allow_repeated_customers { get; set; }
        public bool has_seen_onboarding_video { get; set; }
        public bool has_trial { get; set; }
        public string initials { get; set; }
        public int? trial_days_left { get; set; }
        public string current_plan { get; set; }
        public bool is_impersonated { get; set; }
        public bool private_access { get; set; }
        public bool is_user_activated { get; set; }
        public string token { get; set; }
        public string hash { get; set; }
    }

    public class LoginPostResponseEmail
    {
        public int? id { get; set; }
        public int? user_id { get; set; }
        public string email { get; set; }
        public string type { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }
}
