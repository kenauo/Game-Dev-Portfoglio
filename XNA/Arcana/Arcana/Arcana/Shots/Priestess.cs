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

namespace Arcana.Shots
{
    class Priestess : EmblemBuff
    {
        private int priestessNum = 0, priestessBoost = 0, priestessFinal = 0;
        private LevelBase levelBase;

        public Priestess(Game game, SpriteBatch spriteBatch, Stage levelStage, Stats stats,
            Emblems emblem, int level, List<ShotBase> allBuffs, LevelBase levelBase)
            : base(game, spriteBatch, levelStage, stats, emblem, level,allBuffs)
        {
            MpCost = level * 10;

            this.levelBase = levelBase;
            levelBase.PriestessKill = true;
            if (level > 3)
            {
                levelBase.PriestessHit = true;
            }

            this.priestessBoost = (int) Math.Ceiling((float)level * ((float)stats.StatValue[(int)statName.Attack] / 100));
        }

        public void BoostUp()
        {
            priestessNum++;
            priestessFinal = priestessNum * priestessBoost;
            stats.PriestessValue = priestessFinal;
            stats.calculateStats();
        }
        protected override void OnRemove()
        {
            stats.PriestessValue = 0;
            levelBase.PriestessHit = false;
            levelBase.PriestessKill = false;
            stats.calculateStats();
            base.OnRemove();
        }
    }
}
