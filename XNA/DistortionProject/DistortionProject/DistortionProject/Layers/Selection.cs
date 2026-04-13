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
    public class Selection : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        string[] menuItems;
        int selectedIndex;
        Color normal = Color.Black;
        Color hilite = Color.Red;
        KeyboardState keyboardState;
        KeyboardState oldKeyboardState;
        SpriteBatch spriteBatch;
        SpriteFont spriteFont;
        Vector2 position;
        float width = 0f;
        float height = 0f;
        public int SelectedIndex
        {
            get { return selectedIndex; }
            set
            {
                selectedIndex = value;
                if (selectedIndex < 0)
                    selectedIndex = 0;
                if (selectedIndex >= menuItems.Length)
                    selectedIndex = menuItems.Length - 1;
            }
        }


        public Selection(Game game,
            SpriteBatch spriteBatch,
            string[] menuItems)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.spriteFont = game.Content.Load<SpriteFont>("Fonts\\startMenuFont");
            this.menuItems = menuItems;
            this.DrawOrder = 3;

            MeasureMenu();
        }
        private void MeasureMenu()
        {
            height = 0;
            width = 0;
            foreach (string item in menuItems)
            {
                Vector2 size = spriteFont.MeasureString(item);
                if (size.X > width)
                    width = size.X;
                height += spriteFont.LineSpacing + 5;
            }
            position = new Vector2(73,355 - (menuItems.Length * 25));
        }
        public override void Initialize()
        {
            base.Initialize();
        }
        private bool CheckKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
            oldKeyboardState.IsKeyDown(theKey);
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            if (CheckKey(Keys.Down))
            {
                selectedIndex++;
                if (selectedIndex == menuItems.Length)
                    selectedIndex = 0;
            }
            else if (CheckKey(Keys.Up))
            {
                selectedIndex--;
                if (selectedIndex < 0)
                    selectedIndex = menuItems.Length - 1;
            }

            if (CheckKey(Keys.Z))
            {
                game.Components.Remove(this);
            }

            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);
            
            Vector2 location = position;
            Color tint;
            for (int i = 0; i < menuItems.Length; i++)
            {
                if (i == selectedIndex)
                {
                    tint = hilite;
                }
                else
                    tint = normal;
                spriteBatch.DrawString(
                spriteFont,
                menuItems[i],
                location,
                tint);
                location.Y += 25;
            }

            spriteBatch.End();
        }
    }
}
