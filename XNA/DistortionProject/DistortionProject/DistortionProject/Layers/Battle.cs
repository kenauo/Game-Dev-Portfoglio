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

namespace DistortionProject.Layers
{
    public class Battle : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Texture2D Hud;
        bool rotateDown;
        bool rotateUp;
        bool allowRotate = true;
        Vector2 centerPoint;

        Rectangle[] icon = new Rectangle[6];
        float iconRotation = 0;
        int chooserMove = 100;

        bool optionSelected;

        float rotation = 0;
        float autoRotation = 0;
        int selectedIndex;
        KeyboardState keyboardState;
        KeyboardState oldKeyboardState;
        SpriteBatch spriteBatch;
        SpriteFont spriteFont;

        public int SelectedIndex
        {
            get { return selectedIndex; }
            set
            {
                selectedIndex = value;
                if (selectedIndex < 0)
                    selectedIndex = 0;
                if (selectedIndex >= 6)
                    selectedIndex = 5;
            }
        }

        public Battle(Game game,
            SpriteBatch spriteBatch)
            : base(game)
        {
            this.spriteBatch = spriteBatch;
            this.spriteFont = game.Content.Load<SpriteFont>("Fonts\\startMenuFont");

            Hud = Game.Content.Load<Texture2D>("BattleHud");
            icon[0] = new Rectangle(352, 0, 30, 30);
            icon[1] = new Rectangle(382, 0, 30, 30);
            icon[2] = new Rectangle(412, 0, 30, 30);
            icon[3] = new Rectangle(352, 30, 30, 30);
            icon[4] = new Rectangle(382, 30, 30, 30);
            icon[5] = new Rectangle(412, 30, 30, 30);
    

            centerPoint = new Vector2(130, 400);
        }
       
        public override void Initialize()
        {
            base.Initialize();
        }
        private bool CheckKey(Keys theKey)
        {
            return oldKeyboardState.IsKeyDown(theKey);
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            if (allowRotate)
            {
                if (CheckKey(Keys.Down) || CheckKey(Keys.Left))
                {
                    allowRotate = false;
                    selectedIndex++;
                    if (selectedIndex == 6)
                        selectedIndex = 0;
                    rotateDown = true;
                }
                else if (CheckKey(Keys.Up) || CheckKey(Keys.Right))
                {
                    allowRotate = false;
                    selectedIndex--;
                    if (selectedIndex < 0)
                        selectedIndex = 5;
                    rotateUp = true;
                }
            }
            if (CheckKey(Keys.Z) && !optionSelected)
            {
                optionSelected = true;
                allowRotate = false;
                chooserMove = 100;
                autoRotation = 0;
            }
            if (CheckKey(Keys.X) && optionSelected)
            {
                optionSelected = false;
                allowRotate = true;
            }


            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            if (optionSelected)
            {
                selectOption(SelectedIndex);
            }
            else
            {
                drawHUD();
            }

            spriteBatch.End();
        }

        public void drawHUD()
        {
            if (rotateDown)
            {
                rotation += 0.1f;
                iconRotation -= 0.1f;
            }
            else if (rotateUp)
            {
                rotation -= 0.1f;
                iconRotation += 0.1f;
            }
            spriteBatch.Draw(Hud, centerPoint, new Rectangle(280,36,46,46), Color.White, rotation, new Vector2(24, 24), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(Hud, centerPoint, new Rectangle(150,0,130,130), Color.White, -rotation, new Vector2(65, 65), 1, SpriteEffects.None, 0);

            spriteBatch.Draw(Hud, centerPoint, new Rectangle(0, 0, 150, 150), Color.White, 0, new Vector2(120, 75), 1, SpriteEffects.None, 0);

            float optionAngle = 0;
            for (int i = 0; i < 6; i++)
            {
                spriteBatch.Draw(Hud, centerPoint, new Rectangle(280, 0, 36, 36), Color.White, -rotation + optionAngle, new Vector2(63, 18), 1, SpriteEffects.None, 0);
                optionAngle += 1.04f;
            }

            spriteBatch.Draw(Hud, centerPoint, new Rectangle(316, 0, 36, 36), Color.White, 0, new Vector2(63, 18), 1, SpriteEffects.None, 0);

            optionAngle = 0;
            for (int i = 0; i < 6; i++)
            {
                spriteBatch.Draw(Hud, centerPoint, icon[i], Color.White, iconRotation + optionAngle, new Vector2(60, 15), 1, SpriteEffects.None, 0);
                optionAngle += 1.04f;
            }

            if (rotation >= 1)
            {
                rotation = 0;
                iconRotation = 0;
                iconRotation = -1.04f * selectedIndex;
                rotateDown = false;
                allowRotate = true;
            }
            else if (rotation <= -1)
            {
                rotation = 0;
                iconRotation = 0;
                iconRotation = -1.04f * selectedIndex;
                rotateUp = false;
                allowRotate = true;
            }
        }

        public void selectOption(int index)
        {
            if (chooserMove > 0)
            {
                chooserMove -= 20;
            }
            autoRotation += 0.05f;

            spriteBatch.Draw(Hud, new Vector2(centerPoint.X - 80, centerPoint.Y + 20), new Rectangle(280, 36, 46, 46), Color.White, autoRotation, new Vector2(24, 24), 2, SpriteEffects.None, 0);
            spriteBatch.Draw(Hud, centerPoint, new Rectangle(0, 0, 150, 150), Color.White, 0, new Vector2(140 + chooserMove, -10 + 75), 1, SpriteEffects.FlipHorizontally, 0);
            spriteBatch.Draw(Hud, centerPoint, new Rectangle(316, 0, 36, 36), Color.White, 0, new Vector2(83, -10 + 18), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(Hud, centerPoint, icon[index], Color.White, 0, new Vector2(79, -11 + 15), 1, SpriteEffects.None, 0);
        }
    }
}
