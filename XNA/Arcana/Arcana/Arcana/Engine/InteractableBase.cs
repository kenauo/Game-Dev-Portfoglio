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
    class InteractableBase : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected SpriteBatch spriteBatch;
        protected Stage levelStage;
        protected Texture2D dot;
        private bool finished = false;

        //Sprite info
        protected Texture2D sprite;
        protected Vector2 spritePosition = new Vector2();
        private Rectangle spriteRec = new Rectangle();
        protected int xGrid = 0, yGrid = 0;

        //size info
        protected int blockHeight = 0;

        //View info
        protected Vector2 stageOffset = new Vector2(381, 452);
        protected Rectangle offsetBorder = new Rectangle(262, 150, 275, 300);

        public InteractableBase(Game game, SpriteBatch spriteBatch,Stage levelStage, int xGrid, int yGrid)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.levelStage = levelStage;
            this.dot = game.Content.Load<Texture2D>("Dot");
            this.xGrid = xGrid;
            this.yGrid = yGrid;
        }

        protected void setInteractablePosition(int xGrid, int yGrid)
        {
            spritePosition.X = (xGrid * Stage.TileWidth);
            spritePosition.Y = (yGrid * -Stage.TileHeight);
        }
        public void setStageOffset(Vector2 stageOffset)
        {
            this.stageOffset = stageOffset;
        }
        public Rectangle SpriteRec
        {
            get { return spriteRec; }
            set { spriteRec = value; }
        }
        public virtual void interact()
        {
            //empty method
        }
        public bool checkInteractable(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);

            Rectangle interactableRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y,
            (int)spriteRec.Width, (int)spriteRec.Height);

            if (selectRec.Intersects(interactableRec))
            {
                return false;
            }
            return true;
        }
        public bool deleteInteractable(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);


            Rectangle interactableRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y,
            (int)spriteRec.Width, (int)spriteRec.Height);

            if (selectRec.Intersects(interactableRec))
            {
                return true;
            }
            return false;
        }

        public override void Initialize()
        {
            setInteractablePosition(xGrid, yGrid);
            spriteRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y, sprite.Width, sprite.Height);
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));

            spriteBatch.Draw(sprite, spritePosition + stageOffset, Color.White);

            spriteBatch.End();
        }

        public bool Finished
        {
            get { return finished; }
            set { finished = value; }
        }
        public int XGrid
        {
            get { return xGrid; }
            set { xGrid = value; }
        }
        public int YGrid
        {
            get { return yGrid; }
            set { yGrid = value; }
        }
    }
}
