using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace LAB8_Avalonia;

// Кроссплатформенный класс для работы с INI-файлами (работает на Windows, macOS и Linux без kernel32.dll)
public class IniFile
{
    private readonly string _appName = Assembly.GetExecutingAssembly().GetName().Name ?? "Settings";
    private readonly string _filePath;
    private readonly Dictionary<string, Dictionary<string, string>> _data =
        new(StringComparer.OrdinalIgnoreCase);

    public IniFile(string? iniPath = null)
    {
        string fileName = iniPath ?? _appName + ".ini";
        _filePath = Path.IsPathRooted(fileName)
            ? fileName
            : Path.Combine(AppContext.BaseDirectory, fileName);
        Load();
    }

    private void Load()
    {
        _data.Clear();
        if (!File.Exists(_filePath))
            return;

        string currentSection = _appName;
        foreach (string rawLine in File.ReadAllLines(_filePath, Encoding.UTF8))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith(';') || line.StartsWith('#'))
                continue;

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                currentSection = line[1..^1].Trim();
                if (!_data.ContainsKey(currentSection))
                    _data[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
            else
            {
                int eqIndex = line.IndexOf('=');
                if (eqIndex <= 0) continue;

                string key = line[..eqIndex].Trim();
                // Значение берём из исходной строки, чтобы не потерять пробелы в конце
                string value = rawLine[(rawLine.IndexOf('=') + 1)..];

                if (!_data.TryGetValue(currentSection, out var sectionDict))
                {
                    sectionDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    _data[currentSection] = sectionDict;
                }
                sectionDict[key] = value;
            }
        }
    }

    private void Save()
    {
        var sb = new StringBuilder();
        foreach (var section in _data)
        {
            if (section.Value.Count == 0) continue;
            sb.Append('[').Append(section.Key).AppendLine("]");
            foreach (var pair in section.Value)
            {
                sb.Append(pair.Key).Append('=').AppendLine(pair.Value);
            }
            sb.AppendLine();
        }
        File.WriteAllText(_filePath, sb.ToString(), new UTF8Encoding(false));
    }

    // Запись ключа Key со значением Value в секцию Section
    public void WriteKey(string key, string value, string? section = null)
    {
        string sec = section ?? _appName;
        if (!_data.TryGetValue(sec, out var sectionDict))
        {
            sectionDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            _data[sec] = sectionDict;
        }
        sectionDict[key] = value;
        Save();
    }

    // Чтение ключа Key из секции Section
    public string ReadKey(string key, string? section = null)
    {
        string sec = section ?? _appName;
        if (_data.TryGetValue(sec, out var sectionDict) &&
            sectionDict.TryGetValue(key, out string? value))
        {
            return value;
        }
        return "";
    }

    // Удаление ключа Key из секции Section
    public void DeleteKey(string key, string? section = null)
    {
        string sec = section ?? _appName;
        if (_data.TryGetValue(sec, out var sectionDict) && sectionDict.Remove(key))
        {
            Save();
        }
    }

    // Удаление секции Section
    public void DeleteSection(string? section = null)
    {
        string sec = section ?? _appName;
        if (_data.Remove(sec))
        {
            Save();
        }
    }

    // Проверка существования ключа в секции
    public bool KeyExists(string key, string? section = null)
    {
        string sec = section ?? _appName;
        return _data.TryGetValue(sec, out var sectionDict) && sectionDict.ContainsKey(key);
    }

    // Удаление ini-файла
    public bool DeleteFile()
    {
        _data.Clear();
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
        return !File.Exists(_filePath);
    }
}
