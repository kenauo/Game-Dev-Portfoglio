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
    class SwitchBlock : Tile
    {
        private TileName tName = TileName.SwitchBlock;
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
        private Color color;
        private int index1;
        private int index2;
        private Game game;
        private bool discovered;

        public SwitchBlock(Game game,Color color, int index1, int index2, bool allowMove)
        {
            this.color = color;
            this.tileShade = false;
            this.up = false;
            this.down = false;
            this.left = false;
            this.right = false;
            this.allowMove = allowMove;
            this.flip = SpriteEffects.None;
            this.tileShade = false;
            this.index1 = index1;
            this.index2 = index2;
            this.game = game;
            this.tile = game.Content.Load<Texture2D>("itemSheet");

            this.sourceRect = new Rectangle(288, 0, 96, 36);
            this.miniRect = new Rectangle(379, 0, 5, 5);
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
        public Color Color1
        {
            get { return color; }
            set { color = value; }
        }
        public int Index1
        {
            get { return index1; }
            set { index1 = value; }
        }
        public int Index2
        {
            get { return index2; }
            set { index2 = value; }
        }
        public TileName TName
        {
            get { return tName; }
            set { tName = value; }
        }
        public bool Discovered
        {
            get { return discovered; }
            set { discovered = value; }
        }

        public void Discover()
        {
            if (allowMove)
            {
                this.discoveredRect = new Rectangle(0, 0, 96, 36);
                this.discoveredMiniRect = new Rectangle(384, 5, 5, 5);
            }
            else
            {
                this.discoveredRect = new Rectangle(96, 0, 96, 36);
                this.discoveredMiniRect = new Rectangle(384, 0, 5, 5);
            }

            sourceRect = discoveredRect;
            miniRect = discoveredMiniRect;
            discovered = true;
        }

        public void Effect()
        {
        }
        public void ExaminEffect()
        {

        }

        #region Tile Members


        public Tile Item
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

        #region Tile Members


        public List<Tile> AdjItem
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
