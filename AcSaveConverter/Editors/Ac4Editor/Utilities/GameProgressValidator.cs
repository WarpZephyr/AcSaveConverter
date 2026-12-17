using AcSaveConverter.Logging;
using AcSaveFormats.ArmoredCore4;
using System;

namespace AcSaveConverter.Editors.Ac4Editor.Utilities
{
    internal static class GameProgressValidator
    {
        internal static void Validate(GameProgress data)
        {
            var frsAmount = data.FrsAmount;
            var clamped = Math.Clamp(data.FrsAmount, 0, data.IsXbox360 ? GameProgress.MaxFrsCountXbox360 : GameProgress.MaxFrsCountPs3);
            if (frsAmount != clamped)
            {
                Log.WriteLine($"Clamping invalid FRS \"{frsAmount}\" to \"{clamped}\".");
            }

            data.FrsAmount = clamped;
        }
    }
}
