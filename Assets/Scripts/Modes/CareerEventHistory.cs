using System;
using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class CareerEventHistoryEntry
    {
        public int eventIndex;
        public int chapter;
        public string title;
        public int finishingPosition;
        public float elapsedSeconds;
        public bool completed;
        public string recordedUtc;
    }

    [Serializable]
    internal sealed class CareerEventHistoryData
    {
        public List<CareerEventHistoryEntry> entries = new List<CareerEventHistoryEntry>();
    }

    /// <summary>Bounded local history of completed and failed career attempts.</summary>
    public static class CareerEventHistory
    {
        private const string SaveKey = "PSR_Career_EventHistory";
        private const int MaximumEntries = 20;

        public static int Count => Load().entries.Count;

        public static int PassedCount
        {
            get { int count = 0; foreach (CareerEventHistoryEntry item in Load().entries) if (item.completed) count++; return count; }
        }

        public static int FailedCount => Count - PassedCount;

        public static int AttemptsForEvent(int eventIndex)
        {
            int count = 0;
            foreach (CareerEventHistoryEntry item in Load().entries) if (item.eventIndex == eventIndex) count++;
            return count;
        }

        public static int CompletedAttemptsForEvent(int eventIndex)
        {
            int count = 0;
            foreach (CareerEventHistoryEntry item in Load().entries) if (item.eventIndex == eventIndex && item.completed) count++;
            return count;
        }

        public static float BestCompletedTime(int eventIndex)
        {
            float best = float.MaxValue;
            foreach (CareerEventHistoryEntry item in Load().entries)
                if (item.completed && item.eventIndex == eventIndex && item.elapsedSeconds > 0f)
                    best = Mathf.Min(best, item.elapsedSeconds);
            return best == float.MaxValue ? 0f : best;
        }

        public static string LatestSummary
        {
            get
            {
                List<CareerEventHistoryEntry> entries = Load().entries;
                if (entries.Count == 0) return "NO CAREER ATTEMPTS";
                CareerEventHistoryEntry latest = entries[entries.Count - 1];
                return "CH" + latest.chapter + " " + latest.title + " | " +
                    (latest.completed ? "PASSED" : "FAILED") + " | P" +
                    latest.finishingPosition + " | " + RaceSessionManager.FormatTime(latest.elapsedSeconds);
            }
        }

        public static CareerEventHistoryEntry GetNewest(int newestFirstIndex)
        {
            List<CareerEventHistoryEntry> entries = Load().entries;
            int index = entries.Count - 1 - newestFirstIndex;
            return index < 0 || index >= entries.Count ? null : entries[index];
        }

        public static void Record(int eventIndex, CareerEventDefinition definition,
            int finishingPosition, float elapsedSeconds, bool completed)
        {
            if (definition == null || eventIndex < 0 || eventIndex >= CareerEventCatalog.Events.Length) return;
            CareerEventHistoryData data = Load();
            data.entries.Add(new CareerEventHistoryEntry
            {
                eventIndex = eventIndex,
                chapter = Mathf.Clamp(definition.chapter, 1, 8),
                title = definition.title ?? string.Empty,
                finishingPosition = Mathf.Clamp(finishingPosition, 0, 100),
                elapsedSeconds = float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds)
                    ? 0f : Mathf.Clamp(elapsedSeconds, 0f, 599999f),
                completed = completed,
                recordedUtc = DateTime.UtcNow.ToString("o")
            });
            while (data.entries.Count > MaximumEntries) data.entries.RemoveAt(0);
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        private static CareerEventHistoryData Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return new CareerEventHistoryData();
            try
            {
                CareerEventHistoryData data = JsonUtility.FromJson<CareerEventHistoryData>(json);
                if (data == null || data.entries == null) return new CareerEventHistoryData();
                if (data.entries.Count > MaximumEntries)
                    data.entries.RemoveRange(0, data.entries.Count - MaximumEntries);
                return data;
            }
            catch (Exception)
            {
                return new CareerEventHistoryData();
            }
        }
    }
}
