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
    class Switch : Tile
    {
        private TileName tName = TileName.Switch;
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
        private List<Tile> adjItem = new List<Tile>();
        private bool discovered;

        public Switch(Game game,Color color, int index1, int index2)
        {
            this.color = color;
            this.tileShade = false;
            this.up = false;
            this.down = false;
            this.left = false;
            this.right = false;
            this.allowMove = false;
            this.flip = SpriteEffects.None;
            this.tileShade = false;
            this.index1 = index1;
            this.index2 = index2;
            this.game = game;
            this.tile = game.Content.Load<Texture2D>("itemSheet");

            this.sourceRect = new Rectangle(288, 0, 96, 36);
            this.discoveredRect = new Rectangle(192, 0, 96, 36);
            this.miniRect = new Rectangle(379, 0, 5, 5);
            this.discoveredMiniRect = new Rectangle(384, 10, 5, 5);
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
        public List<Tile> AdjItem
        {
            get { return adjItem; }
            set { adjItem = value; }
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
        }

        public void Effect()
        {
        }
        public void ExaminEffect()
        {
            for (int i = 0; i < adjItem.Count; i++)
            {
                if (!adjItem[i].AllowMove)
                {
                    adjItem[i].AllowMove = true;
                    if (adjItem[i].Discovered)
                    {
                        adjItem[i].Discover();
                    }
                }
                else
                {
                    adjItem[i].AllowMove = false;
                    if (adjItem[i].Discovered)
                    {
                        adjItem[i].Discover();
                    }
                }
            }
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
    }
}
