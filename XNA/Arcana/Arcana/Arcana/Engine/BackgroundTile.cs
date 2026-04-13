using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Arcana.Engine
{
    class BackgroundTile
    {
        protected Vector2 tileLocation;
        protected int frame;
        protected Rectangle tileSource;
        protected Vector2 gridLoc;

        public BackgroundTile(int frame,int xGrid,int yGrid)
        {
            this.frame = frame;
            this.tileLocation = new Vector2(xGrid * Stage.TileWidth, yGrid * -Stage.TileHeight);
            this.tileSource = new Rectangle(frame * Stage.TileWidth, 0, Stage.TileWidth, Stage.TileHeight);
            this.gridLoc = new Vector2(xGrid, yGrid);
        }


        public int Frame
        {
            get { return frame; }
            set { frame = value; }
        }
        public Vector2 TileLocation
        {
            get { return tileLocation; }
            set { tileLocation = value; }
        }
        public Rectangle TileSource
        {
            get { return tileSource; }
            set { tileSource = value; }
        }
    }
}
