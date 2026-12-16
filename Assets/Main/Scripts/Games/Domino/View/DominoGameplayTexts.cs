using System;
using UnityEngine.Localization;

namespace Main.Games.Domino
{
    [Serializable]
    public sealed class DominoGameplayTexts
    {
        public LocalizedString YourTurn = new();
        public LocalizedString OtherTurn = new();
        public LocalizedString Drew = new();
        public LocalizedString Passed = new();
        public LocalizedString Scored = new();
        public LocalizedString Fish = new();
        public LocalizedString FishTaken = new();
        public LocalizedString Info = new();
        public LocalizedString Score = new();
        public LocalizedString Bazaar = new();
        public LocalizedString Round = new();
        public LocalizedString WentOut = new();
        public LocalizedString ModeBlock = new();
        public LocalizedString ModeBazaar = new();
        public LocalizedString ModeFives = new();

        public string Mode(DominoMode mode) => mode switch
        {
            DominoMode.Bazaar => ModeBazaar.GetLocalizedString(),
            DominoMode.Fives => ModeFives.GetLocalizedString(),
            _ => ModeBlock.GetLocalizedString(),
        };
    }
}
