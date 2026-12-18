using Hades_Map_Editor.Data.Map;
using Hades_Map_Editor.Data.Raw;
using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Hades_Map_Editor.Data.Map.Obstacle;
using static IronPython.Modules._ast;

namespace Hades_Map_Editor.Data.Asset
{
    public class CompileData
    {
        public List<TilesetAsset> tilesets;
        public List<TilesetAsset> animations;
        public List<TilesetAsset> fx;
        public List<TilesetAsset> screens;
        public CompileData() { 
            tilesets = new List<TilesetAsset>();
            animations = new List<TilesetAsset>();
            fx = new List<TilesetAsset>();
            screens = new List<TilesetAsset>();
        }
        public TilesetAsset GetTilesetByName(string name)
        {
            var list = tilesets.Where(t => { return t.GetName() == name; }).ToList();
            if (list.Count == 0) return null;
            return list.First();
        }
        public List<TilesetAsset> GetTilesetsByGroup(string groupName)
        {
            return tilesets.Where(t => { return t.GetGroup() == groupName; }).ToList();
        }
        public List<string> GetGroups()
        {
            return tilesets.Select(x => x.GetGroup()).Distinct().ToList();
        }
    }
}
