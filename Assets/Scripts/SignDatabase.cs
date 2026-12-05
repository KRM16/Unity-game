using System;
using System.Collections.Generic;

namespace SignQuest
{
    [Serializable]
    public struct SignEntry
    {
        public string Id;
        public string Word;
        public string KidTip;
        public string ResourcePath;

        public SignEntry(string id, string word, string tip, string resourcePath)
        {
            Id = id;
            Word = word;
            KidTip = tip;
            ResourcePath = resourcePath;
        }
    }

    /// <summary>
    /// Curated library of 10 kid-friendly basic Sign Language words and hand cues.
    /// </summary>
    public static class SignDatabase
    {
        public static readonly IReadOnlyList<SignEntry> All = new[]
        {
            new SignEntry("hello",     "HELLO",      "Open hand waving side to side!",          "Art/Signs/sign_hello"),
            new SignEntry("love",      "I LOVE YOU", "Thumb, index & pinky fingers up!",       "Art/Signs/sign_love"),
            new SignEntry("yes",       "YES",        "Closed fist nodding up and down!",       "Art/Signs/sign_yes"),
            new SignEntry("no",        "NO",         "Two fingers tap the thumb like a beak!", "Art/Signs/sign_no"),
            new SignEntry("thankyou",  "THANK YOU",  "Flat hand moves forward from chin!",     "Art/Signs/sign_thankyou"),
            new SignEntry("please",    "PLEASE",     "Flat palm makes a circle on chest!",     "Art/Signs/sign_please"),
            new SignEntry("help",      "HELP",       "Thumbs-up resting on an open palm!",     "Art/Signs/sign_help"),
            new SignEntry("good",      "GOOD",       "Big thumbs-up!",                         "Art/Signs/sign_good"),
            new SignEntry("peace",     "PEACE",      "Two fingers up in a V shape!",           "Art/Signs/sign_peace"),
            new SignEntry("stop",      "STOP",       "Flat upright palm facing forward!",      "Art/Signs/sign_stop")
        };
    }
}
