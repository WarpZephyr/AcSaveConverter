using System;

namespace AcSaveConverter.Editors.AcfaEditor.Views;

public interface IView : IDisposable
{
    public string WindowTitle { get; }
    public bool Display();
}
