using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using FinTrack.Models;

namespace FinTrack.Services;

public class JsonStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonStorageService(string filePath = "wallet_database.json")
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    public void SaveWalletState(IEnumerable<Account> accounts)
    {
        string json = JsonSerializer.Serialize(accounts, _options);
        File.WriteAllText(_filePath, json);
    }

    public List<Account> LoadWalletState()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Account>();
        }

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Account>();
        }

        return JsonSerializer.Deserialize<List<Account>>(json, _options) ?? new List<Account>();
    }
}
