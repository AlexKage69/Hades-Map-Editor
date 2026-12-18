using Hades_Map_Editor.Data.Map;
using Hades_Map_Editor.Data.Raw;
using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Hades_Map_Editor.Data.Map.Obstacle;

namespace Hades_Map_Editor.Data.Asset
{
    public class TilesetAsset: ImageAsset
    {
        public List<string> duplicates;
        public TilesetAsset(string assetPath) :base(assetPath, AssetType.Tileset) {
            duplicates = new List<string>();
        }
        public Image GetImage()
        {
            return Utility.LoadAssetImage(assetPath);
        }
        public Image GetImage(Size size)
        {
            return Utility.ResizeImage(GetImage(), size.Width, size.Height);
        }
        public string GetName()
        {
            return System.IO.Path.GetFileNameWithoutExtension(assetPath);
        }
        public string GetGroup()
        {
            return new DirectoryInfo(System.IO.Path.GetDirectoryName(assetPath)).Name;
        }
        public bool Compare(string path)
        {
            return GetName() == System.IO.Path.GetFileNameWithoutExtension(path);
        }
    }
}
