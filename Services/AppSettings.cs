using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Brainrot.Services
{
    public class AppSettings
    {
        public string AiProvider { get; set; } = "9Router";
        public string AiBaseUrl { get; set; } = "http://127.0.0.1:20128/v1";
        public string AiApiKeyEncrypted { get; set; } = "";
        public string AiModel { get; set; } = "claude-combo";
        public string SqliteDbPath { get; set; } = DefaultDbPath;
        
        public string HostUsername { get; set; } = "host";
        public string HostPasswordEncrypted {  get; set; } = "";

        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasHostPassword
        {
            get { return !string.IsNullOrEmpty(Decrypt(HostPasswordEncrypted)); }
        }


        [System.Text.Json.Serialization.JsonIgnore]
        public bool HostPasswordUnreadable
        {
            get { return !string.IsNullOrEmpty(HostPasswordEncrypted) && string.IsNullOrEmpty(Decrypt(HostPasswordEncrypted)); }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public string HostPassword
        {
            get { return Decrypt(HostPasswordEncrypted); }
            set { HostPasswordEncrypted = Encrypt(value ?? ""); }
        }

        public static string DefaultDbPath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "Brainrot", "Brainrot.db");
            }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public string AiApiKey
        {
            get { return Decrypt(AiApiKeyEncrypted); }
            set { AiApiKeyEncrypted = Encrypt(value ?? ""); }
        }

        

        private static AppSettings _current;
        public static AppSettings Current
        {
            get
            {
                if (_current == null) _current = Load();
                return _current;
            }
        }

        public static string SettingsPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "brainrot.settings.json"); }
        }

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
                    AppSettings s = JsonSerializer.Deserialize<AppSettings>(json);
                    if (s != null) return s;
                }
            }
            catch (Exception ex) { ErrorLog.Write("AppSettings.Load", ex); }
            return new AppSettings();
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            string tmp = SettingsPath + ".tmp";
            File.WriteAllText(tmp, json);
            if (File.Exists(SettingsPath)) File.Replace(tmp, SettingsPath, null);
            else File.Move(tmp, SettingsPath);
            _current = this;
        }

        public static void ApplyPreset(AppSettings s, string preset)
        {
            s.AiProvider = preset;
            switch (preset)
            {
                case "9Router":
                    s.AiBaseUrl = "http://127.0.0.1:20128/v1";
                    s.AiModel = "claude-combo";
                    break;
                case "OpenAi":
                    s.AiBaseUrl = "https://api.openai.com/v1";
                    s.AiModel = "gpt-4o-mini";
                    break;
                case "Gemini":
                    s.AiBaseUrl = "https://generativelanguage.googleapis.com/v1beta/openai/";
                    s.AiModel = "gemini-3.8-flash";
                    break;
                default:
                    break;
            }
        }

        public static string[] PresetNames
        {
            get { return new[] { "9Router", "OpenAi", "Gemini", "Custom" }; }
        }

        private static string Encrypt(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            byte[] bytes = Encoding.UTF8.GetBytes(plain);
            try
            {
                byte[] enc = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
                return "enc:" + Convert.ToBase64String(enc);
            }
            catch
            {
                return "b64:" + Convert.ToBase64String(bytes);
            }
        }

        private static string Decrypt(string stored)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            try
            {
                if (stored.StartsWith("enc:"))
                {
                    byte[] enc = Convert.FromBase64String(stored.Substring(4));
                    byte[] dec = ProtectedData.Unprotect(enc, null, DataProtectionScope.CurrentUser);
                    return Encoding.UTF8.GetString(dec);
                }
                if (stored.StartsWith("b64:"))
                {
                    return Encoding.UTF8.GetString(Convert.FromBase64String(stored.Substring(4)));
                }
            }
            catch (Exception ex) { ErrorLog.Write("AppSettings.Decrypt", ex); }
            return "";
        }
    }
}
