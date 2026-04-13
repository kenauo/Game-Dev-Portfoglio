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
    class Shelf : ObstacleBase
    {
        private LevelBase level;
        private int size = 0;
        private Rectangle fallRect = new Rectangle();
        protected KeyboardState keyboardState, oldKeyboardState;
        protected GamePadState gamepadState, oldGamepadState;
        protected Keys currentKey;
        protected Buttons currentButton;

        public Shelf(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid,
           int size, LevelBase level)
            : base(game, spriteBatch, levelStage, xGrid, yGrid)
        {
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Shelf");
            this.size = size;
            this.level = level;
        }

        public Shelf(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid,
          int size)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Shelf");
            this.size = size;
        }

        public override void setBorders()
        {
            borderLocations[(int)borderLoc.up] = new Vector2(spritePosition.X + 34, spritePosition.Y);
            borderLocations[(int)borderLoc.down] = new Vector2();
            borderLocations[(int)borderLoc.left] = new Vector2();
            borderLocations[(int)borderLoc.right] = new Vector2();

            if (tangible)
            {
                borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X,
                    (int)borderLocations[(int)borderLoc.up].Y,
                    (size * 40) + 12, 1);
                borderRecs[(int)borderLoc.down] = new Rectangle();
                borderRecs[(int)borderLoc.left] = new Rectangle();
                borderRecs[(int)borderLoc.right] = new Rectangle();
            }
            else
            {
                borderRecs[(int)borderLoc.up] = new Rectangle();
                borderRecs[(int)borderLoc.down] = new Rectangle();
                borderRecs[(int)borderLoc.left] = new Rectangle();
                borderRecs[(int)borderLoc.right] = new Rectangle();
            }

            fallRect = new Rectangle((int) spritePosition.X + 34,(int) spritePosition.Y - 10, (size * 40) + 12, 10);
        }

        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);

            if (tangible)
            {
                if (level != null)
                {
                    if (level.Player.BorderRecs[(int)borderLoc.fall].Intersects(fallRect) &&
                    (CheckKey(Keys.Down) || CheckKey(Buttons.DPadDown)))
                    {
                        tangible = false;
                        setBorders();
                    }
                }
            }
            else
            {
                tangible = true;
                setBorders();
            }

            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            spriteBatch.Draw(sprite,spritePosition + stageOffset, new Rectangle(0,0,40,40),Color.White);

            spriteBatch.Draw(sprite, spritePosition + new Vector2(40,10) + stageOffset, new Rectangle(40, 10, 20, 30), Color.White);

            for (int i = 0; i < size; i++)
            {
                spriteBatch.Draw(sprite, spritePosition + stageOffset + new Vector2((i + 1) * 40, 0),
                new Rectangle(40, 0, 40, 10), Color.White);
            }

            spriteBatch.Draw(sprite, spritePosition + stageOffset + new Vector2(((size) * 40) + 20, 10),
                new Rectangle(60, 10, 20, 30), Color.White);
            spriteBatch.Draw(sprite, spritePosition + stageOffset + new Vector2((size + 1) * 40, 0),
                new Rectangle(80, 0, 40, 40), Color.White);

            drawAfter();
        }

        #region keyChecks
        protected bool CheckTap(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
                oldKeyboardState.IsKeyDown(theKey);
        }
        protected bool CheckKey(Keys theKey)
        {
            currentKey = theKey;
            return oldKeyboardState.IsKeyDown(theKey);
        }
        protected bool ReleaseKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey);
        }
        protected bool CheckTap(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton) &&
                oldGamepadState.IsButtonDown(theButton);
        }
        protected bool CheckKey(Buttons theButton)
        {
            currentButton = theButton;
            return oldGamepadState.IsButtonDown(theButton);
        }
        protected bool ReleaseKey(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton);
        }
        #endregion

        public int Size
        {
            get { return size; }
            set { size = value; }
        }
    }
}
