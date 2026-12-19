using Hades_Map_Editor.Data.Map;
using Hades_Map_Editor.Data.Raw;
using Hades_Map_Editor.Managers;
using IronPython.Compiler.Ast;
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
        public List<string> duplicates;
        public AssetType type { get; set; }
        public string assetPath { get; set; }

        public ImageAsset(string assetPath, AssetType type) {
            this.assetPath = assetPath;
            this.type = type;
        }
        public List<string> GetPackages()
        {
            List<string> list = new List<string>();
            list.Add(assetPath.Split(new[] { "Resources\\" }, StringSplitOptions.None)[1].Split(new[] { "\\textures" }, StringSplitOptions.None)[0]);
            foreach(var duplicate in duplicates)
            {
                list.Add(duplicate.Split(new[] { "Resources\\" }, StringSplitOptions.None)[1].Split(new[] { "\\textures" }, StringSplitOptions.None)[0]);
            }
            
            return list;
        }
    }
}
