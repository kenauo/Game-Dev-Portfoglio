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
    public class StartMenu : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        Data data;
        Transition transition;
        Scenes.Story newGame;
        Texture2D BG;

        bool AllowControls = true;
        string[] menuItems;
        int selectedIndex;
        Color normal = Color.White;
        Color hilite = Color.Yellow;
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


        public StartMenu(Game game,
            SpriteBatch spriteBatch, Data data)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.data = data;
            this.spriteFont = game.Content.Load<SpriteFont>("Fonts\\startMenuFont");
            string[] Items = { "New Game", "Load Game", "Options" };
            this.menuItems = Items;
            this.BG = game.Content.Load<Texture2D>("WhiteDot");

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
            position = new Vector2(
            (Game.Window.ClientBounds.Width - width) / 2,
            (Game.Window.ClientBounds.Height - height) / 2);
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
            if (transition != null && !transition.fade)
            {
                switch (selectedIndex)
                {
                    case 0:
                        {
                            newGame.loadStoryScene(0);
                            game.Components.Remove(this);
                            break;
                        }
                    case 1:
                        {
                            break;
                        }
                    case 2:
                        {
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }
            }

            keyboardState = Keyboard.GetState();

            if (AllowControls)
            {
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
                    selectOption();
                }
            }

            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }
        public void selectOption()
        {
            switch (selectedIndex)
            {
                case 0:
                    {
                        AllowControls = false;
                        newGame = new Scenes.Story(game, spriteBatch,data);
                        transition = new Transition(game, spriteBatch, null, newGame);
                        break;
                    }
                case 1:
                    {
                        break;
                    }
                case 2:
                    {
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);
            
            Vector2 location = position;
            Color tint;

            spriteBatch.Draw(BG, new Rectangle(0, 0, 640, 480), Color.CornflowerBlue);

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
                location.Y += spriteFont.LineSpacing + 5;
            }

            spriteBatch.End();
        }
    }
}
