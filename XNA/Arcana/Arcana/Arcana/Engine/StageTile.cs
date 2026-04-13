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
    class StageTile : BackgroundTile
    {
        private Rectangle tileRec;
        private Rectangle[] borderRecs = new Rectangle[4];
        private Vector2[] borderLocations = new Vector2[4];

        public StageTile(int frame, int xGrid,int yGrid)
            : base(frame,xGrid,yGrid)
        {
            this.tileRec = new Rectangle((int)tileLocation.X, (int)tileLocation.Y, Stage.TileWidth, Stage.TileHeight);
            //Border Recs
            borderLocations[(int)borderLoc.up] = new Vector2(tileLocation.X, tileLocation.Y);
            borderLocations[(int)borderLoc.down] = new Vector2(tileLocation.X, tileLocation.Y + Stage.TileHeight - 1);
            borderLocations[(int)borderLoc.left] = new Vector2(tileLocation.X, tileLocation.Y);
            borderLocations[(int)borderLoc.right] = new Vector2(tileLocation.X + Stage.TileWidth - 1, tileLocation.Y);

            borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X, 
                (int)borderLocations[(int)borderLoc.up].Y, Stage.TileWidth, 1);
            borderRecs[(int)borderLoc.down] = new Rectangle((int)borderLocations[(int)borderLoc.down].X, 
                (int)borderLocations[(int)borderLoc.down].Y, Stage.TileWidth, 1);
            borderRecs[(int)borderLoc.left] = new Rectangle((int)borderLocations[(int)borderLoc.left].X, 
                (int)borderLocations[(int)borderLoc.left].Y, 1, Stage.TileHeight);
            borderRecs[(int)borderLoc.right] = new Rectangle((int)borderLocations[(int)borderLoc.right].X, 
                (int)borderLocations[(int)borderLoc.right].Y, 1, Stage.TileHeight);
        }

        public Rectangle TileRec
        {
            get { return tileRec; }
            set { tileRec = value; }
        }
        public Rectangle[] BorderRecs
        {
            get { return borderRecs; }
            set { borderRecs = value; }
        }
        public Vector2[] BorderLocations
        {
            get { return borderLocations; }
            set { borderLocations = value; }
        }
    }
}
