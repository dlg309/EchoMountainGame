using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace EchoMountain.Riding
{
    [Serializable]
    public sealed class RiderLook
    {
        public int version = 1;
        public int jacket;
        public int pants;
        public int helmet;
        public int goggles;
        public int topside;
        public int underside;
        public int bindings;
        public int character = 1;
        public bool toon;
        public bool cinemachine;

        public RiderLook Copy() => (RiderLook)MemberwiseClone();
    }

    public static class RiderCustomization
    {
        public static readonly string[] CharacterModels = { "Casual2_Male", "Casual_Male", "Casual_Female", "BlueSoldier_Female", "BlueSoldier_Male", "Casual2_Female", "Casual3_Female", "Casual3_Male", "Casual_Bald", "Chef_Female", "Chef_Male", "Cowboy_Female", "Cowboy_Male", "Doctor_Female_Old", "Doctor_Female_Young", "Doctor_Male_Old", "Doctor_Male_Young", "Elf", "Goblin_Female", "Goblin_Male", "Kimono_Female", "Kimono_Male", "Knight_Golden_Female", "Knight_Golden_Male", "Knight_Male", "Ninja_Female", "Ninja_Male", "Ninja_Sand", "Ninja_Sand_Female", "OldClassy_Female", "OldClassy_Male", "Pirate_Female", "Pirate_Male", "Soldier_Female", "Soldier_Male", "Suit_Female", "Suit_Male", "Viking_Female", "Viking_Male", "Witch", "Wizard", "Worker_Female", "Worker_Male", "Zombie_Female", "Zombie_Male" };
        public static readonly string[] CharacterNames = Array.ConvertAll(CharacterModels, name => name.Contains("Female") || name == "Witch" ? "Lucia" : "Jason");
        // Keep saved model IDs and familiar names; retain the original outfit description.
        public static readonly string[] CharacterDescriptions = Array.ConvertAll(CharacterModels,
            name => System.Text.RegularExpressions.Regex.Replace(name.Replace("_", " "), @"(?<=[a-z])(?=[A-Z0-9])", " "));
        public static string CharacterLabel(int index) => CharacterNames[index] + " / " + CharacterDescriptions[index];
        private static readonly System.Collections.Generic.HashSet<int> Removed = new() { 0, 6, 7, 8, 9, 10, 13, 14, 15, 16, 18, 19, 29, 30, 31, 32 };
        public static readonly int[] Roster = System.Array.FindAll(System.Array.ConvertAll(CharacterModels, name => System.Array.IndexOf(CharacterModels, name)), id => !Removed.Contains(id));
        public static bool IsAvailable(int id) => id >= 0 && id < CharacterModels.Length && !Removed.Contains(id);
        public static int NormalizeCharacter(int id) => IsAvailable(id) ? id : 1;
        public static readonly string[] ColorNames = { "Ember", "Glacier", "Pine", "Slate", "Snow" };
        public static readonly Color[] Colors =
        {
            new(0.84f, 0.28f, 0.13f), new(0.12f, 0.67f, 0.77f),
            new(0.15f, 0.46f, 0.31f), new(0.16f, 0.21f, 0.26f),
            new(0.88f, 0.92f, 0.91f)
        };
        public static readonly string[] DeckNames = { "Alpine", "Signal", "Night Run" };
        public static readonly Color[] DeckColors =
        {
            new(0.16f, 0.65f, 0.78f), new(0.90f, 0.43f, 0.17f), new(0.22f, 0.23f, 0.35f)
        };
        public static readonly Color[] DeckAccents =
        {
            new(0.94f, 0.98f, 0.94f), new(0.14f, 0.19f, 0.22f), new(0.88f, 0.75f, 0.40f)
        };

        public static bool Valid(RiderLook look) => look != null && look.version == 1
            && InRange(look.jacket, ColorNames.Length) && InRange(look.pants, ColorNames.Length)
            && InRange(look.helmet, ColorNames.Length) && InRange(look.goggles, ColorNames.Length)
            && InRange(look.topside, DeckNames.Length) && InRange(look.underside, DeckNames.Length)
            && InRange(look.character, CharacterNames.Length) && InRange(look.bindings, DeckNames.Length);

        private static bool InRange(int index, int count) => index >= 0 && index < count;
    }

    // Cosmetic data is independent of course records and their versioned physics rules.
    public sealed class RiderCustomizationStore
    {
        public const string FileName = "rider-look-v1.json";
        private readonly string path;
        public RiderLook Look { get; private set; } = new();
        public string Notice { get; private set; } = "";
        private static readonly string BatchDirectory = Path.Combine(Application.temporaryCachePath,
            "EchoMountain-Batch-Look-" + Guid.NewGuid().ToString("N"));

        public RiderCustomizationStore(string filePath)
        {
            path = filePath;
            try
            {
                if (!File.Exists(path)) return;
                if (new FileInfo(path).Length > 4096) throw new InvalidDataException();
                string json = File.ReadAllText(path);
                RiderLook loaded = JsonUtility.FromJson<RiderLook>(json);
                if (!json.Contains("\"bindings\"")) loaded.bindings = loaded.topside;
                if (!RiderCustomization.Valid(loaded)) throw new InvalidDataException();
                loaded.character = RiderCustomization.NormalizeCharacter(loaded.character);
                Look = loaded;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                Notice = "Saved look could not be read. Showing default colors.";
            }
        }

        public static RiderCustomizationStore OpenDefault()
        {
            string directory = Application.isBatchMode ? BatchDirectory : Application.isEditor
                ? Path.Combine(Application.temporaryCachePath, "EchoMountain-Editor") : Application.persistentDataPath;
            return new RiderCustomizationStore(Path.Combine(directory, FileName));
        }

        public bool Set(RiderLook look)
        {
            if (!RiderCustomization.Valid(look)) return false;
            Look = look.Copy();
            Look.character = RiderCustomization.NormalizeCharacter(Look.character);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                string temporary = path + ".tmp";
                byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(Look, true));
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
                else File.Move(temporary, path);
                Notice = "Look saved on this PC.";
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException || error is NotSupportedException)
            {
                Notice = "Could not save look. This session still uses it.";
                return false;
            }
        }
    }
}
