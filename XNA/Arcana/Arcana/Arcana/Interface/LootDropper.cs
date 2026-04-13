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
using Arcana.Prompts;
using Arcana.Engine;

namespace Arcana.Interface
{
    class LootDropper : DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;
        private LevelBase level;
        private Stage levelStage;
        private Stats stats;
        private List<int> values = new List<int>();
        private Vector2 position = new Vector2();
        

        public LootDropper(Game game, SpriteBatch spriteBatch, LevelBase level, Stage levelStage, Stats stats,
            List<int> values, Vector2 position)
           : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.level = level;
            this.levelStage = levelStage;
            this.stats = stats;
            this.values = values;
            this.position = position;
        }

        public override void Update(GameTime gameTime)
        {
            if (values.Count > 0)
            {
                Crystal drop = new Crystal(game, spriteBatch, position, level, levelStage, stats, values[0]);
                game.Components.Add(drop);
                values.RemoveAt(0);
            }
            else
            {
                game.Components.Remove(this);
                this.Dispose();
            }
        }

    }
}
