using AcSaveConverter.Editors;
using AcSaveConverter.Editors.Ac4Editor;
using AcSaveConverter.Editors.AcfaEditor;
using AcSaveConverter.Resources;
using System;

namespace AcSaveConverter.Interface
{
    public class EditorHandler : IDisposable
    {
        public readonly IEditorScreen[] Editors;
        public IEditorScreen FocusedEditor;

        public Ac4EditorScreen Ac4Editor;
        public AcfaEditorScreen AcfaEditor;
        private bool disposedValue;

        public EditorHandler(ResourceHandler resourceHandler)
        {
           
            Ac4Editor = new Ac4EditorScreen();
            AcfaEditor = new AcfaEditorScreen(resourceHandler);
            FocusedEditor = Ac4Editor;

            Editors =
            [
                Ac4Editor,
                AcfaEditor
            ];
        }

        public void Update(float deltaTime)
        {
            foreach (var editor in Editors)
            {
                editor.Update(deltaTime);
            }
        }

        public void OnMenuGui()
        {
            FocusedEditor.OnMenuGui();
        }

        #region IDisposable

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    foreach (var editor in Editors)
                    {
                        editor.Dispose();
                    }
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
