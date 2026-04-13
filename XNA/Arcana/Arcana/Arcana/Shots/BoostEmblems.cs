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
    class BoostEmblems : EmblemBuff
    {
        private List<int> statIndex = new List<int>();
        private List<int> statBoost = new List<int>();

        public BoostEmblems(Game game, SpriteBatch spriteBatch, Stage levelStage, Stats stats,
            Emblems emblem, int level, List<ShotBase> allBuffs)
            : base(game, spriteBatch, levelStage, stats, emblem, level,allBuffs)
        {
            MpCost = level * 20;
        }

        private void setBoosts()
        {
            switch (emblem)
            {
                case Emblems.Strenght:
                    {
                        #region Strenght
                        switch (level)
                        {
                            case 1:
                                {
                                    statIndex.Add((int) statName.Attack);
                                    statBoost.Add(2);
                                    break;
                                }
                            case 2:
                                {
                                    statIndex.Add((int)statName.Attack);
                                    statBoost.Add(4);
                                    break;
                                }
                            case 3:
                                {
                                    statIndex.Add((int)statName.Attack);
                                    statIndex.Add((int)statName.ChargeTime);
                                    statBoost.Add(6);
                                    statBoost.Add(3);
                                    break;
                                }
                            case 4:
                                {
                                    statIndex.Add((int)statName.Attack);
                                    statIndex.Add((int)statName.ChargeTime);
                                    statIndex.Add((int)statName.HP);
                                    statBoost.Add(8);
                                    statBoost.Add(6);
                                    statBoost.Add(5);
                                    break;
                                }
                            case 5:
                                {
                                    statIndex.Add((int)statName.Attack);
                                    statIndex.Add((int)statName.ChargeTime);
                                    statIndex.Add((int)statName.HP);
                                    statIndex.Add((int)statName.HPregen);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    break;
                                }
                            default:
                                break;
                        }
                        #endregion
                        break;
                    }
                case Emblems.Magician:
                    {
                        #region Magician
                        switch (level)
                        {
                            case 1:
                                {
                                    statIndex.Add((int)statName.MP);
                                    statBoost.Add(2);
                                    break;
                                }
                            case 2:
                                {
                                    statIndex.Add((int)statName.MP);
                                    statBoost.Add(4);
                                    break;
                                }
                            case 3:
                                {
                                    statIndex.Add((int)statName.MP);
                                    statIndex.Add((int)statName.MPregen);
                                    statBoost.Add(6);
                                    statBoost.Add(3);
                                    break;
                                }
                            case 4:
                                {
                                    statIndex.Add((int)statName.MP);
                                    statIndex.Add((int)statName.MPregen);
                                    statIndex.Add((int)statName.Defence);
                                    statBoost.Add(8);
                                    statBoost.Add(6);
                                    statBoost.Add(5);
                                    break;
                                }
                            case 5:
                                {
                                    statIndex.Add((int)statName.MP);
                                    statIndex.Add((int)statName.MPregen);
                                    statIndex.Add((int)statName.Defence);
                                    statIndex.Add((int)statName.InvTime);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    break;
                                }
                            default:
                                break;
                        }
                        #endregion
                        break;
                    }
                case Emblems.Fortune:
                    {
                        #region Fortune
                        switch (level)
                        {
                            case 1:
                                {
                                    statIndex.Add((int)statName.Luck);
                                    statBoost.Add(2);
                                    break;
                                }
                            case 2:
                                {
                                    statIndex.Add((int)statName.Luck);
                                    statBoost.Add(4);
                                    break;
                                }
                            case 3:
                                {
                                    statIndex.Add((int)statName.Luck);
                                    statIndex.Add((int)statName.Cluster);
                                    statBoost.Add(6);
                                    statBoost.Add(3);
                                    break;
                                }
                            case 4:
                                {
                                    statIndex.Add((int)statName.Luck);
                                    statIndex.Add((int)statName.Cluster);
                                    statBoost.Add(8);
                                    statBoost.Add(6);
                                    break;
                                }
                            case 5:
                                {
                                    statIndex.Add((int)statName.Luck);
                                    statIndex.Add((int)statName.Cluster);
                                    statBoost.Add(10);
                                    statBoost.Add(10);
                                    break;
                                }
                            default:
                                break;
                        }
                        #endregion
                        break;
                    }
                default:
                    break;
            }
        }
        private void applyBoosts()
        {
            float HPtemp = 0;
            float MPtemp = 0;

            for (int i = 0; i < statIndex.Count; i++)
            {
                if (statIndex[i] == (int)statName.HP)
                {
                    HPtemp = (float)stats.CurrentHP / (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]);
                }
                if (statIndex[i] == (int) statName.MP)
                {
                    MPtemp = (float)stats.CurrentMP / (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]);
                }

                stats.BoostLevel[statIndex[i]] += statBoost[i];
                stats.calculateStats();

                if (statIndex[i] == (int)statName.HP)
                {
                    stats.CurrentHP = (int)(HPtemp * (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]));
                }
                if (statIndex[i] == (int)statName.MP)
                {
                    stats.CurrentMP = (int)(MPtemp * (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]));
                }
            }
            stats.calculateStats();
        }
        private void removeBoosts()
        {
            float HPtemp = 0;
            float MPtemp = 0;

            for (int i = 0; i < statIndex.Count; i++)
            {
                if (statIndex[i] == (int)statName.HP)
                {
                    HPtemp = (float)stats.CurrentHP / (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]);
                }
                if (statIndex[i] == (int)statName.MP)
                {
                    MPtemp = (float)stats.CurrentMP / (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]);
                }

                stats.BoostLevel[statIndex[i]] -= statBoost[i];
                stats.calculateStats();

                if (statIndex[i] == (int)statName.HP)
                {
                    stats.CurrentHP = (int)(HPtemp * (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]));
                }
                if (statIndex[i] == (int)statName.MP)
                {
                    stats.CurrentMP = (int)(MPtemp * (stats.StatValue[statIndex[i]] + stats.BoostValue[statIndex[i]]));
                }
            }
            stats.calculateStats();
        }

        protected override void OnRemove()
        {
            removeBoosts();
            base.OnRemove();
        }
        public override void Initialize()
        {
            setBoosts();
            applyBoosts();

            base.Initialize();
        }
        
    }
}
