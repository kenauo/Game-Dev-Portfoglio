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
    class ShotBase : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected SpriteBatch spriteBatch;
        protected Texture2D dot;
        protected Stats stats;

        //Elements
        protected Stage levelStage;

        //Basic info
        protected bool shotRelative = false, removeFlag = false;
        protected Rectangle shotRec = new Rectangle();
        protected Vector2 shotLoc = new Vector2(), shotOrigin = new Vector2(0,0);

        //Default shot info
        protected Texture2D shot;
        protected int shotSpeed = 0, shotLimit = 0, damage = 1, mpCost = 0;
        protected float shotInterval = 0f;
        protected bool pierce = false;

        //Advanced shot info
        protected int shotFrame = 0, shotCurrentMove = 0, inset = 0, level = 1;
        protected Rectangle shotSource = new Rectangle();
        protected Direction shotDir = new Direction();
        protected float shotTimer = 0, shotSize = 0, shotSpin = 0;

        //View info
        protected Vector2 stageOffset = new Vector2(381, 452);

        public ShotBase(Game game, SpriteBatch spriteBatch, Stage levelStage,Stats stats)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.dot = game.Content.Load<Texture2D>("Dot");
            this.levelStage = levelStage;
            this.stats = stats;
            this.damage = stats.StatValue[(int)statName.Attack];
        }

        protected virtual void movePart(GameTime gameTime, Vector2 spriteMove)
        {
            shotLoc += spriteMove;
            this.shotRec = new Rectangle((int)(shotLoc.X - shotOrigin.X) + inset, (int)(shotLoc.Y - shotOrigin.Y) + inset,
                shot.Width / 2 - (inset * 2), shot.Height - (inset * 2));
        }

        public void setStageOffset(Vector2 stageOffset)
        {
            this.stageOffset = stageOffset;
        }
        public Rectangle getShotRec()
        {
            return shotRec;
        }
        public bool getRemoveFlag()
        {
            return removeFlag;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));

            //spriteBatch.Draw(dot, stageOffset + new Vector2(shotRec.X, shotRec.Y), shotRec, Color.Purple);

            if (shot != null)
            {
                if (shotDir == Direction.right)
                {
                    spriteBatch.Draw(shot, stageOffset + shotLoc, shotSource, Color.White, shotSpin, shotOrigin, shotSize, SpriteEffects.None, 0);
                }
                else if (shotDir == Direction.left)
                {
                    spriteBatch.Draw(shot, stageOffset + shotLoc, shotSource, Color.White, shotSpin, shotOrigin, shotSize, SpriteEffects.FlipHorizontally, 0);
                }
            }

            spriteBatch.End();
        }

        public bool Pierce
        {
            get { return pierce; }
            set { pierce = value; }
        }
        public int Damage
        {
            get { return damage; }
            set { damage = value; }
        }
        public int MpCost
        {
            get { return mpCost; }
            set { mpCost = value; }
        }
    }
}
