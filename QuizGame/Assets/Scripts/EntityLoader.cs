using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public static class EntityLoader
{
    private const string FileName = "entities.csv";
    private const string ResourcesFolder = "Entities/";

    public static List<EntityData> Load()
    {
        List<EntityData> result = new List<EntityData>();
        string path = Path.Combine(Application.streamingAssetsPath, FileName);

        if (!File.Exists(path))
        {
            Debug.LogError("entities.csv bulunamadı: " + path);
            return result;
        }

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        // i = 1: ilk satır başlık (id,name,...), atlıyoruz
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            List<string> cols = ParseLine(lines[i]);

            if (cols.Count < 5)
            {
                Debug.LogWarning("Satır atlandı (eksik sütun): " + lines[i]);
                continue;
            }

            result.Add(new EntityData
            {
                id = cols[0],
                name = cols[1],
                category = cols[2],
                hint = cols[3],
                spriteKey = cols[4]
            });
        }

        return result;
    }

    // Görseli Assets/Resources/Entities/ içinden alır
    public static Sprite LoadSprite(string spriteKey)
    {
        Sprite sprite = Resources.Load<Sprite>(ResourcesFolder + spriteKey);
        if (sprite == null)
        {
            Debug.LogWarning("Görsel bulunamadı: " + spriteKey);
        }

        Debug.Log("Sprite aranıyor: " + spriteKey + " -> " + (sprite == null ? "NULL" : sprite.name));
        
        return sprite;
    }

    // Tırnak içindeki virgülleri sütun ayracı saymadan satırı böler
    private static List<string> ParseLine(string line)
    {
        List<string> cols = new List<string>();
        StringBuilder current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                // "" çifti tırnak karakteri demek (Excel böyle kaydeder)
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                cols.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        cols.Add(current.ToString().Trim());
        return cols;
    }
}