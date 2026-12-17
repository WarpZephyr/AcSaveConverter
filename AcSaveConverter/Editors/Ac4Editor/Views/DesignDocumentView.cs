using AcSaveConverter.Editors.Ac4Editor.Popups;
using AcSaveConverter.Editors.Ac4Editor.Utilities;
using AcSaveConverter.Editors.Framework;
using AcSaveConverter.Logging;
using AcSaveFormats.ArmoredCore4;
using ImGuiNET;
using System;
using System.IO;

namespace AcSaveConverter.Editors.Ac4Editor.Views
{
    public class DesignDocumentView : IView
    {
        public const string WindowTitle = "Design Document##ArmoredCore4";

        private readonly AcColorSetPopup ColorPopup;
        private DesignDocument Data;
        private bool disposedValue;

        string IView.WindowTitle => WindowTitle;

        public DesignDocumentView(AcColorSetPopup colorPopup)
        {
            ColorPopup = colorPopup;

            Data = new DesignDocument
            {
                IsUtf16 = AppConfig.Current.IsUtf16,
                IsXbox360 = AppConfig.Current.IsXbox360
            };
        }

        public bool Display()
        {
            bool visible = false;
            EditorDecorator.SetupWindow();
            if (ImGui.Begin(WindowTitle))
            {
                visible = true;
                for (int i = 0; i < Data.Designs.Count; i++)
                {
                    DesignView.DisplayDesign(Data.Designs[i], ColorPopup);
                }
            }

            ImGui.End();
            return visible;
        }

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

                bool xbox360;
                if (AppConfig.Current.AutoDetectPlatform)
                {
                    xbox360 = DetectXbox360(path);
                    Log.WriteLine($"Detected design document platform: {(xbox360 ? "Xbox 360" : "PS3")}");
                }
                else
                {
                    xbox360 = AppConfig.Current.IsXbox360;
                }

                var data = DesignDocument.Read(path, utf16, xbox360);
                Load(data);
            }
            catch (Exception ex)
            {
                Log.WriteLine($"Error: Design Document load failed: {ex.Message}");
            }
        }

        public void Load(DesignDocument data)
        {
            DesignValidator.Validate(data);
            Data = data;
        }

        public DesignDocument GetData()
            => Data;

        #region Detection

        private static bool DetectUTF16(string file)
        {
            if (AppConfig.Current.AutoDetectEncoding)
            {
                var fileInfo = new FileInfo(file);
                long length = fileInfo.Length;
                if (length == 1005572 || length == 1005576)
                {
                    // A 2-byte encoding is being used
                    // Which should be UTF16
                    return true;
                }
                else if (length == 993284)
                {
                    // A 1-byte encoding is being used
                    // Which should be ShiftJIS
                    return false;
                }
            }

            // Encoding state could not be determined automatically or we choose to manually override it
            return AppConfig.Current.IsUtf16;
        }

        private static bool DetectXbox360(string file)
        {
            if (AppConfig.Current.AutoDetectPlatform)
            {
                string? directoryPath = Path.GetDirectoryName(file);
                if (!string.IsNullOrEmpty(directoryPath))
                {
                    bool ps3ParamSfoExists = File.Exists(Path.Combine(directoryPath, "PARAM.SFO"));
                    bool ps3IconExists = File.Exists(Path.Combine(directoryPath, "ICON0.PNG"));
                    bool ps3PictureExists = File.Exists(Path.Combine(directoryPath, "PIC1.PNG"));

                    bool hasPs3 = ps3ParamSfoExists || ps3IconExists || ps3PictureExists;

                    if (hasPs3)
                    {
                        // PS3 specific save files are present
                        return false;
                    }

                    string directoryName = Path.GetFileName(directoryPath);
                    if (directoryName.StartsWith("ASSMBLY"))
                    {
                        // The folder name starts the way an Xbox 360 folder would
                        return true;
                    }
                    else if (directoryName.Length == 19 && directoryName.EndsWith("ASSMBLY064"))
                    {
                        // The folder name ends the way a PS3 folder would
                        // It has the same length as a PS3 folder name
                        return false;
                    }
                }
            }

            // Platform state could not be determined automatically or we choose to manually override it
            return AppConfig.Current.IsXbox360;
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
