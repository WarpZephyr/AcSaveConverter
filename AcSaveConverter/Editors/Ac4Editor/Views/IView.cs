using System;

namespace AcSaveConverter.Editors.Ac4Editor.Views;

public interface IView : IDisposable
{
    public string WindowTitle { get; }
    public bool Display();
}
