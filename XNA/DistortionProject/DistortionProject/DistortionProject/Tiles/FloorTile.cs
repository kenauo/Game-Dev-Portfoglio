using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace DistortionProject.Tiles
{
    enum floorTile
    {
        empty,
        open,
        upWall,
        downWall,
        leftWall,
        rightWall,
        leftRightPassage,
        upDownPassage,
        topRightCorner,
        topLeftCorner,
        bottomRightCorner,
        bottomleftCorner,
        upBox,
        downBox,
        leftBox,
        rightBox
    }

    class FloorTile : Tile
    {
        private TileName tName = TileName.FloorTile;
        private Texture2D tile;
        private bool up;
        private bool down;
        private bool left;
        private bool right;
        private bool allowMove;
        private bool tileShade;
        private SpriteEffects flip;
        private Rectangle sourceRect;
        private Rectangle miniRect;
        private Rectangle discoveredMiniRect;
        private Rectangle discoveredRect;
        private Rectangle shadowRect;
        private Point nextIndex;
        private Tile item;
        private List<Tile> adjItem = new List<Tile>();
        private floorTile floortile1;
        private bool discovered;

        public FloorTile(Texture2D TileSheet, floorTile tile)
        {
            this.tile = TileSheet;
            setFloorType(tile);
            floortile1 = tile;
        }
        public void setFloorType(floorTile tile)
        {
            switch (tile)
            {
                case floorTile.empty:
                    {
                        setFloorTile(this.tile, true, true, true, true, SpriteEffects.None, false, new Rectangle(96, 108, 96, 36), new Rectangle(192, 113, 5, 5));
                        break;
                    }
                case floorTile.open:
                    {
                        setFloorTile(this.tile, true, true, true, true, SpriteEffects.None, true, new Rectangle(192, 72, 96, 36), new Rectangle(232, 108, 5, 5));
                        break;
                    }
                case floorTile.upWall:
                    {
                        setFloorTile(this.tile, false, true, true, true, SpriteEffects.None, true, new Rectangle(0, 0, 96, 36), new Rectangle(192, 108, 5, 5));
                        break;
                    }
                case floorTile.downWall:
                    {
                        setFloorTile(this.tile, true, false, true, true, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, true, new Rectangle(0, 0, 96, 36), new Rectangle(192, 108, 5, 5));
                        break;
                    }
                case floorTile.leftWall:
                    {
                        setFloorTile(this.tile, true, true, false, true, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, true, new Rectangle(96, 0, 96, 36), new Rectangle(197, 108, 5, 5));
                        break;
                    }
                case floorTile.rightWall:
                    {
                        setFloorTile(this.tile, true, true, true, false, SpriteEffects.None, true, new Rectangle(96, 0, 96, 36), new Rectangle(197, 108, 5, 5));
                        break;
                    }
                case floorTile.leftRightPassage:
                    {
                        setFloorTile(this.tile, false, false, true, true, SpriteEffects.None, true, new Rectangle(0, 72, 96, 36), new Rectangle(222, 108, 5, 5));
                        break;
                    }
                case floorTile.upDownPassage:
                    {
                        setFloorTile(this.tile, true, true, false, false, SpriteEffects.None, true, new Rectangle(96, 72, 96, 36), new Rectangle(227, 108, 5, 5));
                        break;
                    }
                case floorTile.topRightCorner:
                    {
                        setFloorTile(this.tile, false, true, true, false, SpriteEffects.None, true, new Rectangle(192, 0, 96, 36), new Rectangle(202, 108, 5, 5));
                        break;
                    }
                case floorTile.topLeftCorner:
                    {
                        setFloorTile(this.tile, false, true, false, true, SpriteEffects.None, true, new Rectangle(0, 36, 96, 36), new Rectangle(207, 108, 5, 5));
                        break;
                    }
                case floorTile.bottomRightCorner:
                    {
                        setFloorTile(this.tile, true, false, true, false, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, true, new Rectangle(0, 36, 96, 36), new Rectangle(207, 108, 5, 5));
                        break;
                    }
                case floorTile.bottomleftCorner:
                    {
                        setFloorTile(this.tile, true, false, false, true, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, true, new Rectangle(192, 0, 96, 36), new Rectangle(202, 108, 5, 5));
                        break;
                    }
                case floorTile.upBox:
                    {
                        setFloorTile(this.tile, true, false, false, false, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, true, new Rectangle(192, 36, 96, 36), new Rectangle(217, 108, 5, 5));
                        break;
                    }
                case floorTile.downBox:
                    {
                        setFloorTile(this.tile, false, true, false, false, SpriteEffects.None, true, new Rectangle(192, 36, 96, 36), new Rectangle(217, 108, 5, 5));
                        break;
                    }
                case floorTile.leftBox:
                    {
                        setFloorTile(this.tile, false, false, true, false, SpriteEffects.None, true, new Rectangle(96, 36, 96, 36), new Rectangle(212, 108, 5, 5));
                        break;
                    }
                case floorTile.rightBox:
                    {
                        setFloorTile(this.tile, false, false, false, true, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, true, new Rectangle(96, 36, 96, 36), new Rectangle(212, 108, 5, 5));
                        break;
                    }
                default:
                    {
                        setFloorTile(this.tile, true, true, true, true, SpriteEffects.None, true, new Rectangle(96, 108, 96, 36), new Rectangle(192, 113, 5, 5));
                        break;
                    }
            }
        }
        public void setFloorTile(Texture2D TileSheet, bool up, bool down, bool left, bool right, SpriteEffects flip, bool tileShade, Rectangle sourceRect, Rectangle miniRect)
        {
            this.tile = TileSheet;
            this.up = up;
            this.down = down;
            this.left = left;
            this.right = right;
            this.allowMove = true;
            this.sourceRect = new Rectangle(96, 108, 96, 36);
            this.miniRect = new Rectangle(192, 113, 5, 5);
            this.shadowRect = new Rectangle(96, 108, 96, 36);
            this.discoveredRect = sourceRect;
            this.discoveredMiniRect = miniRect;
            this.tileShade = tileShade;
            this.flip = flip;
        }


        public Texture2D Tile
        {
            get { return tile; }
            set { tile = value; }
        }
        public bool Up
        {
            get { return up; }
            set { up = value; }
        }
        public bool Down
        {
            get { return down; }
            set { down = value; }
        }
        public bool Left
        {
            get { return left; }
            set { left = value; }
        }
        public bool Right
        {
            get { return right; }
            set { right = value; }
        }
        public bool AllowMove
        {
            get { return allowMove; }
            set { allowMove = value; }
        }
        public SpriteEffects Flip
        {
            get { return flip; }
            set { flip = value; }
        }
        public Rectangle SourceRect
        {
            get { return sourceRect; }
            set { sourceRect = value; }
        }
        public Rectangle MiniRect
        {
            get { return miniRect; }
            set { miniRect = value; }
        }
        public Rectangle ShadowRect
        {
            get { return shadowRect; }
            set { shadowRect = value; }
        }
        public Point NextIndex
        {
            get { return nextIndex; }
            set { nextIndex = value; }
        }
        public Tile Item
        {
            get { return item; }
            set { item = value; }
        }
        public List<Tile> AdjItem
        {
            get { return adjItem; }
            set { adjItem = value; }
        }
        public TileName TName
        {
            get { return tName; }
            set { tName = value; }
        }
        public floorTile Floortile1
        {
            get { return floortile1; }
            set { floortile1 = value; }
        }
        public bool Discovered
        {
            get { return discovered; }
            set { discovered = value; }
        }


        public void Discover()
        {
            sourceRect = discoveredRect;
            miniRect = discoveredMiniRect;
            discovered = true;
            if (tileShade)
            {
                shadowRect = new Rectangle(0, 108, 96, 36);
            }

            if (item != null)
            {
                item.Discover();
            }
        }
        public void Effect()
        {
            if (Item!= null)
            {
                Item.Effect();
                this.nextIndex = Item.NextIndex;
            }
            for (int i = 0; i < adjItem.Count; i++)
            {
                adjItem[i].Discover();
            }
        }
        public void ExaminEffect()
        {
            if (item != null)
            {
                item.ExaminEffect();
            }
        }

        #region Tile Members


        public Color Color1
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public int Index1
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public int Index2
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        #endregion
    }
}
