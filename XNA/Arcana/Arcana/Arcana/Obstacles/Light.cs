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
using Arcana.Engine;

namespace Arcana.Obstacles
{
    class Light : ObstacleBase
    {
        private SlideDoor currentDoor;

        public Light(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid, SlideDoor currentDoor)
            : base(game, spriteBatch, levelStage, xGrid, yGrid)
        {
            //Main info
            this.blockHeight = 1;
            this.tangible = false;
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Light");
            this.currentDoor = currentDoor;
        }
        public Light(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid, SlideDoor currentDoor)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {
            //Main info
            this.blockHeight = 1;
            this.tangible = false;
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Light");
            this.currentDoor = currentDoor;
        }


        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            Color lightColor = Color.White;
            if (currentDoor != null && currentDoor.Open)
            {
                lightColor = Color.Yellow;
            }
            spriteBatch.Draw(sprite, SpritePosition + stageOffset, lightColor);

            if (showBorder)
            {
                spriteBatch.Draw(dot, borderLocations[(int)borderLoc.up] + stageOffset, new Rectangle((int)borderLocations[(int)borderLoc.up].X, (int)borderLocations[(int)borderLoc.up].Y, SpriteRec.Width, 1), borderColor);
                spriteBatch.Draw(dot, borderLocations[(int)borderLoc.down] + stageOffset, new Rectangle((int)borderLocations[(int)borderLoc.down].X, (int)borderLocations[(int)borderLoc.down].Y, SpriteRec.Width, 1), borderColor);
                spriteBatch.Draw(dot, borderLocations[(int)borderLoc.left] + stageOffset, new Rectangle((int)borderLocations[(int)borderLoc.left].X, (int)borderLocations[(int)borderLoc.left].Y, 1, SpriteRec.Height - 2), borderColor);
                spriteBatch.Draw(dot, borderLocations[(int)borderLoc.right] + stageOffset, new Rectangle((int)borderLocations[(int)borderLoc.right].X, (int)borderLocations[(int)borderLoc.right].Y, 1, SpriteRec.Height - 2), borderColor);

                showBorder = false;
                borderColor = Color.Yellow;
            }
            spriteBatch.End();
        }

        public SlideDoor CurrentDoor
        {
            get { return currentDoor; }
            set { currentDoor = value; }
        }
    }
}
