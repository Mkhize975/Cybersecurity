using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Manages keyword-to-responses mappings using Dictionary of Lists (generic collections).
    /// Randomly selects from multiple predefined responses per keyword.
    /// Satisfies brief requirements 2 (Keyword Recognition) and 3 (Random Responses).
    /// </summary>
    public class KeywordResponder
    {
        // Generic collection: Dictionary<string, List<string>>
        private readonly Dictionary<string, List<string>> _responses;
        private readonly Random _random = new Random();

        public KeywordResponder()
        {
            _responses = new Dictionary<string, List<string>>
            {
                {
                    "password", new List<string>
                    {
                        "Make sure to use strong, unique passwords for each account. Avoid using personal details in your passwords.",
                        "Use a password that is at least 12 characters long with uppercase, lowercase, numbers, and symbols.",
                        "Never reuse the same password across multiple sites. A password manager can help you keep track.",
                        "Avoid using birthdays or names as passwords. Make them random and complex for best protection."
                    }
                },
                {
                    "phishing", new List<string>
                    {
                        "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                        "Never click suspicious links in emails. Go directly to the website by typing the URL yourself.",
                        "Look for spelling mistakes and urgent language in emails — these are common phishing red flags.",
                        "If an email asks for login credentials or payment details, treat it as suspicious immediately."
                    }
                },
                {
                    "privacy", new List<string>
                    {
                        "Review your social media privacy settings regularly to control who can see your personal data.",
                        "Be careful what personal information you share publicly — it can easily be used against you.",
                        "Read app privacy policies before signing up so you understand how your data is being used.",
                        "Use a VPN to encrypt your internet traffic and better protect your online privacy."
                    }
                },
                {
                    "scam", new List<string>
                    {
                        "Scammers can be very convincing. If an offer sounds too good to be true, it probably is.",
                        "Never send money to someone you have only met online without verifying their real identity.",
                        "Report scams to your national cybersecurity authority to help protect other people.",
                        "Scammers create urgency to pressure you into acting fast. Always take your time and verify first."
                    }
                },
                {
                    "malware", new List<string>
                    {
                        "Keep your antivirus software updated and run regular scans to detect malware early.",
                        "Never download software from untrusted websites — always use official and verified sources.",
                        "Malware can spread through email attachments. Never open files from unknown senders.",
                        "Keep your operating system updated. Security patches close vulnerabilities that malware exploits."
                    }
                },
                {
                    "ransomware", new List<string>
                    {
                        "Back up your data regularly using the 3-2-1 rule: 3 copies, 2 media types, 1 stored offsite.",
                        "Ransomware often enters through phishing emails. Never open unexpected or suspicious attachments.",
                        "Do not pay the ransom — it does not guarantee your files back and only funds criminals.",
                        "Disconnect from the network immediately if you suspect a ransomware infection on your device."
                    }
                },
                {
                    "firewall", new List<string>
                    {
                        "Always keep your firewall enabled — it is your first line of defence against network intruders.",
                        "A firewall monitors incoming and outgoing traffic and blocks suspicious or unauthorised connections.",
                        "Use both a hardware and software firewall for layered protection across your devices.",
                        "Check your firewall rules periodically to ensure no unnecessary ports are left open."
                    }
                },
                {
                    "vpn", new List<string>
                    {
                        "A VPN encrypts your internet traffic, making it much harder for anyone to spy on your activity.",
                        "Always use a VPN on public Wi-Fi networks to protect your sensitive personal data.",
                        "Choose a VPN provider with a strict no-logs policy to ensure your privacy is fully maintained.",
                        "A VPN hides your IP address and location, adding an extra layer of anonymity while browsing."
                    }
                },
                {
                    "2fa", new List<string>
                    {
                        "Two-factor authentication means even if your password is stolen, attackers cannot log in.",
                        "Enable 2FA on every account that supports it, especially your email and banking accounts.",
                        "Use an authenticator app rather than SMS for stronger two-factor authentication.",
                        "2FA is one of the single most effective ways to protect your online accounts from being hacked."
                    }
                },
                {
                    "encryption", new List<string>
                    {
                        "Encryption converts your data into unreadable code that only authorised parties can access.",
                        "Use encrypted messaging apps like Signal for sensitive personal or business conversations.",
                        "Always check that websites use HTTPS — the S means your connection is encrypted and secure.",
                        "Encrypt sensitive files on your device so they cannot be read if your device is ever stolen."
                    }
                }
            };
        }

        public string GetResponse(string input)
        {
            string lowered = input.ToLower();
            foreach (KeyValuePair<string, List<string>> pair in _responses)
            {
                if (lowered.Contains(pair.Key))
                {
                    int index = _random.Next(pair.Value.Count);
                    return pair.Value[index];
                }
            }
            return string.Empty;
        }

        public string GetLastMatchedKeyword(string input)
        {
            string lowered = input.ToLower();
            foreach (string key in _responses.Keys)
            {
                if (lowered.Contains(key))
                    return key;
            }
            return string.Empty;
        }

        public string GetResponseByKeyword(string keyword)
        {
            if (_responses.TryGetValue(keyword, out List<string>? list))
                return list[_random.Next(list.Count)];
            return string.Empty;
        }

        public List<string> GetAllKeywords()
        {
            return new List<string>(_responses.Keys);
        }
    }
}
