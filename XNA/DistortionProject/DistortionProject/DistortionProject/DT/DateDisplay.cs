using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DistortionProject.DT
{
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

    class DateDisplay : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Data data;
        SpriteFont font;

        public DateDisplay(Game game, SpriteBatch spriteBatch, Data data)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.data = data;
            this.font = game.Content.Load<SpriteFont>("Fonts\\startMenuFont");
            this.DrawOrder = 5;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            string Time = "";
            if (data.Time == TimeOfDay.EarlyMorning)
            {
                Time = "Early Morning";
            }
            else if (data.Time == TimeOfDay.AfterSchool)
            {
                Time = "After School";
            }
            else
            {
                Time = data.Time.ToString();
            }

            spriteBatch.DrawString(font, data.Date.ToString("M/ d- ddd"), new Vector2(0, 0), Color.White);
            spriteBatch.DrawString(font, Time, new Vector2(0, 20), Color.White);

            spriteBatch.End();
        }
    }
}
