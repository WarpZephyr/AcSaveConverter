using AcSaveFormats.ArmoredCore4;

namespace AcSaveConverter.Editors.Ac4Editor.Data
{
    public record ExportGameData(
        Design Design,
        GameProgress GameProgress,
        OptionsSettings OptionsSettings,
        PlayerData PlayerData);
}
