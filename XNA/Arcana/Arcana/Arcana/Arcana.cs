#region Using Statements
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Storage;
using Microsoft.Xna.Framework.GamerServices;
using Arcana.Plans;
using Arcana.Engine;
using Arcana.Levels;
using Arcana.Dialogue;
using Arcana.Dev;
#endregion

namespace Arcana
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Arcana : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        protected KeyboardState keyboardState, oldKeyboardState;
        protected GamePadState gamepadState, oldGamepadState;
        protected Keys currentKey;
        protected Buttons currentButton;

        public Arcana()
            : base()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 600;
            Content.RootDirectory = "Content";
        }

        protected override void Initialize()
        {
            base.Initialize();
            //PlanBase test = new DemoPlan(this, spriteBatch,0);
            //LevelBase test = new testLevel(this, spriteBatch, 4, 3);
            //DialogueBox test = new DialogueBox(this, spriteBatch);
            LevelMaker test = new LevelMaker(this, spriteBatch);
            Components.Add(test);
        }
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
        }
        protected override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);

            if (CheckTap(Keys.Escape) || CheckTap(Buttons.Start))
            {
                graphics.ToggleFullScreen();
            }

            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            base.Draw(gameTime);
        }

        private bool CheckTap(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
                oldKeyboardState.IsKeyDown(theKey);
        }
        private bool CheckKey(Keys theKey)
        {
            currentKey = theKey;
            return oldKeyboardState.IsKeyDown(theKey);
        }
        private bool ReleaseKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey);
        }
        private bool CheckTap(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton) &&
                oldGamepadState.IsButtonDown(theButton);
        }
        private bool CheckKey(Buttons theButton)
        {
            currentButton = theButton;
            return oldGamepadState.IsButtonDown(theButton);
        }
        private bool ReleaseKey(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton);
        }
    }
}
