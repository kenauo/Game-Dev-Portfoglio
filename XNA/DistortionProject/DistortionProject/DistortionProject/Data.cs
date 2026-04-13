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

namespace DistortionProject
{
    public enum TimeOfDay { EarlyMorning, Morning, Lunch, AfterSchool, Evening, Distorted };


    public class Data
    {
        Game game;
        SpriteBatch spriteBatch;
        DT.DateDisplay display;

        public String ProtagonistName;
        public DateTime Date = new DateTime(2009,4,6);
        public TimeOfDay Time = TimeOfDay.Evening;

        public Data(Game game, SpriteBatch spriteBatch)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            display = new DT.DateDisplay(game, spriteBatch, this);
            game.Components.Add(display);
        }
    }
}
