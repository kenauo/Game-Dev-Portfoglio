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

namespace DistortionProject
{
    public enum Direction { up, down, left, right };

    public class Distortion : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Data data;
        Layers.StartMenu startMenu;

        public Distortion()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 640;
            graphics.PreferredBackBufferHeight = 480;
            Content.RootDirectory = "Content";
        }

        protected override void Initialize()
        {
            base.Initialize();

            data = new Data(this, spriteBatch);

            //Load start menu.

            //Layers.Map map = new Layers.Map(this, spriteBatch);
            //Components.Add(map);

            startMenu = new Layers.StartMenu(this, spriteBatch, data);
            Components.Add(startMenu);

            //DT.TimeTR tr = new DT.TimeTR(this, spriteBatch, data, TimeOfDay.EarlyMorning);


            //Layers.Battle battle = new Layers.Battle(this, spriteBatch);
            //Components.Add(battle);

            //Areas.TestArea test =  new Areas.TestArea(this,spriteBatch,data,Content.Load<Texture2D>("TestArea"));
            //Components.Add(test);
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        protected override void UnloadContent()
        {

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                this.Exit();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            base.Draw(gameTime);
        }
    }
}
