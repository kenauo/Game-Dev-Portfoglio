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

namespace Arcana.Engine
{
    enum statName { HP, MP, Attack, Defence, Luck, HPregen, MPregen, ChargeTime, InvTime, Cluster };

    class Stats : DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;

        private int[] statLevel = new int[10];
        private int[] statValue = new int[10];
        private int[] boostLevel = new int[10];
        private int[] boostValue = new int[10];

        private int currentHP = 0, currentMP = 0, crystals = 0, priestessValue = 0;
        private float hpRegenTimer = 0f, hpRegenInterval = 1000f,
            mpRegenTimer = 0f, mpRegenInterval = 1000f;

        public Stats(Game game, SpriteBatch spriteBatch)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;

            for (int i = 0; i < statLevel.Length; i++)
            {
                statLevel[i] = 10;
                boostLevel[i] = 0;
                boostValue[i] = 0;
            }

            calculateStats();
            currentHP = statValue[(int)statName.HP];
            currentMP = statValue[(int)statName.MP];
        }

        public void calculateStats()
        {
            //Main Stats
            statValue[(int)statName.HP] = (statLevel[(int)statName.HP] + boostLevel[(int)statName.HP]) * 100;
            statValue[(int)statName.MP] = (statLevel[(int)statName.MP] + boostLevel[(int)statName.MP]) * 100;

            statValue[(int)statName.Attack] = 0;
            for (int i = 0; i < ((statLevel[(int)statName.Attack] + boostLevel[(int)statName.Attack]) + 1); i++)
            {
                int attackValue = (int)(Math.Floor((float)(i-1) / 10)) + 1;
                statValue[(int)statName.Attack] += (i * attackValue);
            }

            statValue[(int)statName.Defence] = 0;
            for (int i = 0; i < ((statLevel[(int)statName.Defence] + boostLevel[(int)statName.Defence]) + 1); i++)
            {
                int defenceValue = (int)(Math.Floor((float)(i - 1) / 10)) + 1;
                statValue[(int)statName.Defence] += (i * defenceValue);
            }


            statValue[(int)statName.Luck] = 0;
            for (int i = 0; i < ((statLevel[(int)statName.Luck] + boostLevel[(int)statName.Luck]) + 1); i++)
            {
                int luckValue = (int)(Math.Floor((float)(i - 1) / 10)) + 1;
                statValue[(int)statName.Luck] += (i * luckValue);
            }


            //Secondary stats
            int hpRegenValue = (int)(Math.Floor((float)(statLevel[(int)statName.HPregen] + boostLevel[(int)statName.HPregen]) / 10));
            statValue[(int)statName.HPregen] = ((int)((statLevel[(int)statName.HPregen] + boostLevel[(int)statName.HPregen]) -
                (int) (hpRegenValue * 5)) * (int)(2 * (hpRegenValue + 1))) +
                ((hpRegenValue + 1) * (statValue[(int)statName.HP]/100));

            int mpRegenValue = (int)(Math.Floor((float)(statLevel[(int)statName.MPregen] + boostLevel[(int)statName.MPregen]) / 10));
            statValue[(int)statName.MPregen] = ((int)((statLevel[(int)statName.MPregen] + boostLevel[(int)statName.MPregen]) -
                (int)(mpRegenValue * 5)) * (int)(2 * (mpRegenValue + 1))) +
                ((mpRegenValue + 1) * (statValue[(int)statName.MP] / 100));

            statValue[(int)statName.ChargeTime] = 1000 + ((500 / 20) * (21 - (statLevel[(int)statName.ChargeTime] + boostLevel[(int)statName.ChargeTime])));
            statValue[(int)statName.InvTime] = 1000 + ((500 / 20) * ((statLevel[(int)statName.InvTime] + boostLevel[(int)statName.InvTime]) - 1));
            statValue[(int)statName.Cluster] = (statLevel[(int)statName.Cluster] + boostLevel[(int)statName.Cluster]);

            for (int i = 0; i < statValue.Length; i++)
            {
                statValue[i] += boostValue[i];
            }

            statValue[(int)statName.Attack] += priestessValue;
        }

        public override void Update(GameTime gameTime)
        {
            if (statLevel[(int)statName.HPregen] > 1)
            {
                hpRegenTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (hpRegenTimer > hpRegenInterval)
                {
                    currentHP += statValue[(int)statName.HPregen];
                    if (currentHP > statValue[(int)statName.HP])
                    {
                        currentHP = statValue[(int)statName.HP];
                    }
                    hpRegenTimer = 0f;
                }
            }

            mpRegenTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (mpRegenTimer > mpRegenInterval)
            {
                currentMP += statValue[(int)statName.MPregen];
                if (currentMP > statValue[(int)statName.MP])
                {
                    currentMP = statValue[(int)statName.MP];
                }
                mpRegenTimer = 0f;
            }
        }

        public int[] StatLevel
        {
            get { return statLevel; }
            set { statLevel = value; }
        }
        public int[] StatValue
        {
            get { return statValue; }
            set { statValue = value; }
        }
        public int[] BoostLevel
        {
            get { return boostLevel; }
            set { boostLevel = value; }
        }
        public int[] BoostValue
        {
            get { return boostValue; }
            set { boostValue = value; }
        }
        public int CurrentHP
        {
            get { return currentHP; }
            set { currentHP = value; }
        }
        public int CurrentMP
        {
            get { return currentMP; }
            set { currentMP = value; }
        }
        public int Crystals
        {
            get { return crystals; }
            set { crystals = value; }
        }
        public int PriestessValue
        {
            get { return priestessValue; }
            set { priestessValue = value; }
        }
    }
}
