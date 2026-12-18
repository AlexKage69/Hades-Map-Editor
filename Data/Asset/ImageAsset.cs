using Hades_Map_Editor.Managers;
using Hades_Map_Editor.Data.Map;
using Hades_Map_Editor.Data.Raw;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Hades_Map_Editor.Data.Map.Obstacle;

namespace Hades_Map_Editor.Data.Asset
{
    public class ImageAsset
    {
        public AssetType type { get; set; }
        public string assetPath { get; set; }

        public ImageAsset(string assetPath, AssetType type) {
            this.assetPath = assetPath;
            this.type = type;
        }
        public string GetPackagePath()
        {
            return "";
        }
    }
}
