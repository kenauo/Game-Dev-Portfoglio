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
    class ObstacleBase : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected SpriteBatch spriteBatch;
        protected Stage levelStage;
        protected Texture2D dot;
        protected bool standBy = false, set = false;

        //Sprite info
        protected Texture2D sprite;
        protected Vector2 spritePosition = new Vector2();       
        private Rectangle spriteRec = new Rectangle();
        protected int xGrid = 0, yGrid = 0;

        //size info
        protected int blockHeight = 0;
        private float scale = 1;

        //Collision info
        protected bool tangible = true, showBorder = false, climable = false;
        protected Color borderColor = Color.Yellow;
        protected Rectangle[] borderRecs = new Rectangle[4];
        protected Vector2[] borderLocations = new Vector2[4];
        protected Rectangle climbRec = new Rectangle();

        
        //View info
        protected Vector2 stageOffset = new Vector2(381, 452);
        protected Rectangle offsetBorder = new Rectangle(262, 150, 275, 300);

        public ObstacleBase(Game game, SpriteBatch spriteBatch,Stage levelStage, int xGrid, int yGrid)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.levelStage = levelStage;
            this.dot = game.Content.Load<Texture2D>("Dot");
            this.xGrid = xGrid;
            this.yGrid = yGrid;
        }
        public ObstacleBase(Game game, SpriteBatch spriteBatch, int xGrid, int yGrid, float scale)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.scale = scale;
            this.dot = game.Content.Load<Texture2D>("Dot");
            this.xGrid = xGrid;
            this.yGrid = yGrid;
        }

        protected void setObstaclePosition(int xGrid, int yGrid)
        {
            spritePosition.X = (xGrid * Stage.TileWidth);
            spritePosition.Y = (yGrid * -Stage.TileHeight);
        }
        public void setStageOffset(Vector2 stageOffset)
        {
            this.stageOffset = stageOffset;
        }
        public void movePlatform(Vector2 move)
        {
            spritePosition += move;
            setBorders();
        }
        public bool checkObstacle(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);

            Rectangle obstacleRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y,
            (int)spriteRec.Width, (int)spriteRec.Height);

            if (selectRec.Intersects(obstacleRec))
            {
                return false;
            }
            return true;
        }
        public bool deleteObstacle(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);


            Rectangle obstacleRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y,
            (int)spriteRec.Width, (int)spriteRec.Height);

            if (selectRec.Intersects(obstacleRec))
            {
                return true;
            }
            return false;
        }

        public virtual void interact()
        {
            //empty method
        }
        public virtual void reset()
        {
            this.set = false;
            Initialize();
        }
        public virtual void setBorders()
        {
            borderLocations[(int)borderLoc.up] = new Vector2(spritePosition.X, spritePosition.Y);
            borderLocations[(int)borderLoc.down] = new Vector2(spritePosition.X, spritePosition.Y + SpriteRec.Height - 1);
            borderLocations[(int)borderLoc.left] = new Vector2(spritePosition.X, spritePosition.Y + 1);
            borderLocations[(int)borderLoc.right] = new Vector2(spritePosition.X + SpriteRec.Width - 1, spritePosition.Y + 1);

            if (tangible)
            {
                borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X,
                    (int)borderLocations[(int)borderLoc.up].Y, 
                    SpriteRec.Width, 1);
                borderRecs[(int)borderLoc.down] = new Rectangle((int)borderLocations[(int)borderLoc.down].X, 
                    (int)borderLocations[(int)borderLoc.down].Y,
                    SpriteRec.Width, 1);
                borderRecs[(int)borderLoc.left] = new Rectangle((int)borderLocations[(int)borderLoc.left].X, 
                    (int)borderLocations[(int)borderLoc.left].Y, 
                    1, SpriteRec.Height - 2);
                borderRecs[(int)borderLoc.right] = new Rectangle((int)borderLocations[(int)borderLoc.right].X, 
                    (int)borderLocations[(int)borderLoc.right].Y, 
                    1, SpriteRec.Height - 2);
            }
            else
            {
                borderRecs[(int)borderLoc.up] = new Rectangle();
                borderRecs[(int)borderLoc.down] = new Rectangle();
                borderRecs[(int)borderLoc.left] = new Rectangle();
                borderRecs[(int)borderLoc.right] = new Rectangle();
            }
        }

        public override void Initialize()
        {
            if (!set)
            {
                setObstaclePosition(xGrid, yGrid);
                spriteRec = new Rectangle((int)spritePosition.X, (int)spritePosition.Y, sprite.Width, sprite.Height);
                setBorders();
                set = true;
            }
        }
        public override void Draw(GameTime gameTime)
        {
            if (levelStage != null)
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));
            }
            else
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(scale) * Matrix.CreateTranslation(new Vector3(640,80,0)));

                stageOffset = new Vector2();
            }
        }
        protected void drawAfter()
        {
            if (showBorder)
            {
                for (int i = 0; i < 4; i++)
                {
                    spriteBatch.Draw(dot, borderLocations[i] + stageOffset,borderRecs[i], borderColor);
                }
                showBorder = false;
                borderColor = Color.Yellow;
            }

            spriteBatch.End();
        }
        protected override void Dispose(bool disposing)
        {
            if (game.Components != null)
            {
                game.Components.Remove(this);
            }
            base.Dispose(disposing);
        }

        public Rectangle SpriteRec
        {
            get { return spriteRec; }
            set { spriteRec = value; }
        }
        public Vector2 SpritePosition
        {
            get { return spritePosition; }
            set { spritePosition = value; }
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
        public bool StandBy
        {
            get { return standBy; }
            set { standBy = value; }
        }
        public float Scale
        {
            get { return scale; }
            set { scale = value; }
        }
        public bool ShowBorder
        {
            get { return showBorder; }
            set { showBorder = value; }
        }
        public bool Set
        {
            get { return set; }
            set { set = value; }
        }
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; }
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
        public Rectangle ClimbRec
        {
            get { return climbRec; }
            set { climbRec = value; }
        }
        public bool Climable
        {
            get { return climable; }
            set { climable = value; }
        }
    }
}
