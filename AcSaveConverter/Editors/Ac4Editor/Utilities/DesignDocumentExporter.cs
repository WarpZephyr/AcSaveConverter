using AcSaveConverter.Resources;
using AcSaveFormats.ArmoredCore4;
using AcSaveFormats.PlayStation3;
using System.IO;

namespace AcSaveConverter.Editors.Ac4Editor.Utilities
{
    internal static class DesignDocumentExporter
    {
        public static void Export(string folder, DesignDocument desdoc, bool xbox, bool jp)
        {
            bool utf16 = xbox || !jp;
            desdoc.Write(Path.Combine(folder, "DESDOC.DAT"), utf16, xbox);
            if (!xbox)
            {
                string iconName = Path.Combine("ArmoredCore4", "icon0_design.png");
                AssetPath.CopyImageTo(iconName, "ICON0.PNG", folder);

                string picName = Path.Combine("ArmoredCore4", "pic1_design.png");
                AssetPath.CopyImageTo(picName, "PIC1.PNG", folder);

                string subTitle;
                if (jp)
                {
                    subTitle = "機体図面データ";
                }
                else
                {
                    subTitle = "Schematic Data";
                }

                var sfo = BuildParamSfo(folder, subTitle);
                sfo.Write(Path.Combine(folder, "PARAM.SFO"));
            }
        }

        private static ParamSfo BuildParamSfo(string folder, string subTitle)
        {
            var sfo = new ParamSfo();
            var builder = new ParamSfoBuilder(sfo);
            builder.AddFile("DESDOC.DAT", 1);
            builder.AddFile("ICON0.PNG", 0);
            builder.AddFile("PIC1.PNG", 0);
            builder.SetDefaultsRPCS3();
            builder.BuildRPCS3BLIST();

            builder.SetSaveDataDirectory(Path.GetFileName(folder));
            builder.SetTitle("ARMORED CORE4");
            builder.SetSubTitle(subTitle);
            return sfo;
        }
    }
}
