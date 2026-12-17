using AcSaveConverter.Editors.Ac4Editor.Utilities;
using AcSaveConverter.Editors.Framework;
using AcSaveConverter.Interface;
using AcSaveConverter.Logging;
using AcSaveFormats.ArmoredCore4;
using ImGuiNET;
using System;

namespace AcSaveConverter.Editors.Ac4Editor.Views
{
    public class GameProgressView : IView
    {
        public const string WindowTitle = "Game Progress##ArmoredCore4";

        private GameProgress Data;
        private bool disposedValue;

        string IView.WindowTitle => WindowTitle;

        public GameProgressView()
        {
            Data = new GameProgress();
        }

        public bool Display()
        {
            bool visible = false;
            EditorDecorator.SetupWindow();
            if (ImGui.Begin(WindowTitle))
            {
                visible = true;
                ShowProperties(Data);
            }

            ImGui.End();
            return visible;
        }

        private void ShowProperties(GameProgress data)
        {
            if (ImGui.BeginTable("GameProgressTable", 2, ImGuiTableFlags.Resizable))
            {
                ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthStretch, 2.0f); // Default twice larger

                // Variables
                var dataPacksUnlocked = data.DataPacksUnlocked;
                bool arenaUnlocked = dataPacksUnlocked[0];
                bool orcaArenaUnlocked = dataPacksUnlocked[1];
                var frsAmount = data.FrsAmount;

                // Name Column
                ImGui.TableNextColumn();
                ImGui.AlignTextToFramePadding();
                ImGuiEx.RightAlignedColumnText("Arena Unlocked");
                ImGuiEx.ShowHoverTooltip("Whether or not the arena is unlocked.");

                ImGui.AlignTextToFramePadding();
                ImGuiEx.RightAlignedColumnText("Frs Amount");
                ImGuiEx.ShowHoverTooltip("The amount of FRS points the save has unlocked.");

                // Value Column
                ImGui.TableNextColumn();
                ImGui.AlignTextToFramePadding();
                if (ImGui.Checkbox("##ArenaUnlocked", ref arenaUnlocked))
                {
                    if (data.DataPacksUnlocked[0] != arenaUnlocked)
                    {
                        data.DataPacksUnlocked[0] = arenaUnlocked;
                    }
                }

                ImGui.AlignTextToFramePadding();
                if (ImGui.InputInt("##FrsAmount", ref frsAmount))
                {
                    frsAmount = Math.Clamp(frsAmount, 0, data.IsXbox360 ? GameProgress.MaxFrsCountXbox360 : GameProgress.MaxFrsCountPs3);
                    if (data.FrsAmount != frsAmount)
                    {
                        data.FrsAmount = frsAmount;
                    }
                }

                ImGui.EndTable();
            }
        }

        public void Load(string path)
        {
            try
            {
                var data = GameProgress.Read(path);
                Load(data);
            }
            catch (Exception ex)
            {
                Log.WriteLine($"Error: Game Progress load failed: {ex.Message}");
            }
        }

        public void Load(GameProgress data)
        {
            GameProgressValidator.Validate(data);
            Data = data;
        }

        public GameProgress GetData()
            => Data;

        #region IDisposable

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {

                }

                disposedValue = true;
            }
        }

        void IDisposable.Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
