using AcSaveConverter.Editors.Ac4Editor.Popups;
using AcSaveConverter.Editors.Ac4Editor.Utilities;
using AcSaveConverter.Editors.Framework;
using AcSaveConverter.Fonts;
using AcSaveConverter.Interface;
using AcSaveConverter.Logging;
using AcSaveFormats.ArmoredCore4;
using ImGuiNET;
using System;
using System.IO;
using System.Numerics;

namespace AcSaveConverter.Editors.Ac4Editor.Views
{
    public class DesignView : IView
    {
        public const string WindowTitle = "Design##ArmoredCore4";

        private readonly AcColorSetPopup ColorPopup;

        private Design Data;
        private bool disposedValue;

        string IView.WindowTitle => WindowTitle;

        public DesignView(AcColorSetPopup colorPopup)
        {
            ColorPopup = colorPopup;
            Data = new Design()
            {
                IsUtf16 = AppConfig.Current.IsUtf16,
            };
        }

        public bool Display()
        {
            bool visible = false; 
            EditorDecorator.SetupWindow();
            if (ImGui.Begin(WindowTitle))
            {
                visible = true;
                DisplayDesign(Data, ColorPopup);
            }

            ImGui.End();
            return visible;
        }

        #region Inner Gui

        internal static void DisplayDesign(Design data, AcColorSetPopup colorPopup)
        {
            ImGui.BeginGroup();
            if (ImGui.BeginTable("##DesignTable", 2, ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.BordersOuter, new Vector2(0, 96)))
            {
                ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthStretch, 2.0f); // Default twice larger

                ShowProperties(data, colorPopup);
                ImGui.EndTable();
            }
            ImGui.EndGroup();
        }

        private static void ShowProperties(Design data, AcColorSetPopup colorPopup)
        {
            // Variables
            string designName = data.DesignName;
            string designerName = data.DesignerName;
            bool protect = data.Protect;
            byte category = data.Category;

            // Name Column
            ImGui.TableNextColumn();
            ImGui.AlignTextToFramePadding();
            ImGuiEx.RightAlignedColumnText("Design Name");
            ImGuiEx.ShowHoverTooltip("The design name.");

            ImGui.AlignTextToFramePadding();
            ImGuiEx.RightAlignedColumnText("Designer Name");
            ImGuiEx.ShowHoverTooltip("The designer name.");

            ImGui.AlignTextToFramePadding();
            ImGuiEx.RightAlignedColumnText("Category");
            ImGuiEx.ShowHoverTooltip("The category this design is under in the designs menu.");

            ImGui.AlignTextToFramePadding();
            ImGuiEx.RightAlignedColumnText("Colors");
            ImGuiEx.ShowHoverTooltip("The AcColorSet for this design.");

            // Value Column
            ImGui.TableNextColumn();

            var colWidth = ImGui.GetColumnWidth();
            ImGui.AlignTextToFramePadding();
            ImGui.SetNextItemWidth(colWidth);
            if (ImGui.InputText("##DesignName", ref designName, 48))
            {
                if (data.DesignName != designName)
                {
                    data.DesignName = designName;
                }
            }

            ImGui.AlignTextToFramePadding();
            ImGui.SetNextItemWidth(colWidth);
            if (ImGui.InputText("##DesignerName", ref designerName, 48))
            {
                if (data.DesignerName != designerName)
                {
                    data.DesignerName = designerName;
                }
            }

            ImGui.AlignTextToFramePadding();
            if (ImGuiEx.InputNumeric("##Category", ref category))
            {
                category = Math.Clamp(category, byte.MinValue, (byte)sbyte.MaxValue);
                if (data.Category != category)
                {
                    data.Category = category;
                }
            }
            ImGui.SameLine();
            ImGuiEx.PushStyleHideButtonBg();
            if (ImGui.Button(protect ? EditorFont.LockedIcon : EditorFont.UnlockedIcon, new Vector2(20, 18)))
            {
                protect = !protect;
                if (data.Protect != protect)
                {
                    data.Protect = protect;
                }
            }
            ImGuiEx.PopStyleHideButtonBg();
            ImGuiEx.ShowHoverTooltip("Lock this design to prevent editing.");

            ImGui.AlignTextToFramePadding();
            if (ImGui.Button("Edit"))
            {
                colorPopup.Load(data.Colors);
                colorPopup.OpenPopup = true;
            }
        }

        #endregion

        #region IO

        public void Load(string path)
        {
            try
            {
                bool utf16;
                if (AppConfig.Current.AutoDetectEncoding)
                {
                    utf16 = DetectUTF16(path);
                    Log.WriteLine($"Detected design document encoding: {(utf16 ? "UTF16" : "ShiftJIS")}");
                }
                else
                {
                    utf16 = AppConfig.Current.IsUtf16;
                }

                var data = Design.Read(path, utf16);
                Load(data, false);
            }
            catch (Exception ex)
            {
                Log.WriteLine($"Error: Design load failed: {ex.Message}");
            }
        }

        public void Load(Design data, bool xbox)
        {
            DesignValidator.Validate(data, xbox);
            Data = data;
        }

        public Design GetData()
            => Data;

        #endregion

        #region Detection

        private static bool DetectUTF16(string file)
        {
            if (AppConfig.Current.AutoDetectEncoding)
            {
                var fileInfo = new FileInfo(file);
                long length = fileInfo.Length;
                if (length == 7856)
                {
                    // A 2-byte encoding is being used
                    // Which should be UTF16
                    return true;
                }
                else if (length == 7760)
                {
                    // A 1-byte encoding is being used
                    // Which should be ShiftJIS
                    return false;
                }
            }

            // Encoding state could not be determined automatically or we choose to manually override it
            return AppConfig.Current.IsUtf16;
        }

        #endregion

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

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
