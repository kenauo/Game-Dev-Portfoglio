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
using Arcana.Enemies;
using Arcana.Shots;
using Arcana.Interactable;
using Arcana.Obstacles;
using Arcana.Prompts;
using Arcana.Interface;

namespace Arcana.Engine
{
    enum Emblems
    {
        Magician, Priestess, Empress, Emperor, Hierophant,
        Lovers, Chariot, Justice, Hermit, Fortune,
        Strenght, Lust, Hanged, Death
    }


    class LevelBase : DrawableGameComponent
    {
        #region Variables
        protected Game game;
        protected SpriteBatch spriteBatch;
        protected int startX = 0, startY = 0;
        protected SpriteFont baseFont;
        protected Texture2D dot;

        //Elements
        protected Player player;
        protected Stage levelStage;
        protected List<ObstacleBase> obstacles = new List<ObstacleBase>();
        protected List<EnemyBase> enemies = new List<EnemyBase>();
        protected List<InteractableBase> interactables = new List<InteractableBase>();
        protected List<CharacterBase> characters = new List<CharacterBase>();
        protected List<PromptBase> prompts = new List<PromptBase>();

        //Stat info
        protected Stats stats;

        //Shots and Buffs
        protected List<ShotBase> shots = new List<ShotBase>();
        protected List<ShotBase> buffs = new List<ShotBase>();

        //Hit info
        protected LevelHUD hud;
        protected bool loadhud = true, hudStop = false;

        //Key info
        protected KeyboardState keyboardState, oldKeyboardState;
        protected GamePadState gamepadState, oldGamepadState;
        protected Keys currentKey;
        protected Buttons currentButton;

        //Interact info
        protected bool interact = false;
        protected InteractableBase interactingItem;

        //Emblem info
        protected Emblems[] eqiuppedEmblems = new Emblems[3];
        protected int[] emblemLevels = new int[3];
        protected int currentEmblem = 0;

        //Special Emblem Vars
        protected bool priestessHit = false, priestessKill = false;
        protected bool hermitShielded = false, hermitRetri = false, hermitInvuln = false;
        protected int hermitRetriValue = 0;

        #endregion

        public LevelBase(Game game, SpriteBatch spriteBatch, int startX, int startY)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.startX = startX;
            this.startY = startY;
            //Testing
            eqiuppedEmblems = new Emblems[]{Emblems.Priestess,Emblems.Magician,Emblems.Fortune};
            emblemLevels = new int[] { 1, 1, 1 };
        }

        #region Set Elements
        protected virtual void setStage()
        {
            if (!game.Components.Contains(levelStage))
            {
                game.Components.Add(levelStage);
            }
        }
        protected virtual void setEnemies()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                game.Components.Add(enemies[i]);
            }
        }
        protected virtual void setInteractables()
        {
            for (int i = 0; i < interactables.Count; i++)
            {
                game.Components.Add(interactables[i]);
            }
        }
        protected virtual void setObstacles()
        {
            for (int i = 0; i < Obstacles.Count; i++)
            {
                game.Components.Add(Obstacles[i]);
            }
        }
        protected virtual void setCharacters()
        {
            for (int i = 0; i < characters.Count; i++)
            {
                characters[i].setEnemies(enemies);
                characters[i].setObstacles(Obstacles);
                characters[i].setStage(levelStage);
                game.Components.Add(characters[i]);
            }
        }
        protected virtual void setPrompts()
        {
            for (int i = 0; i < prompts.Count; i++)
            {
                game.Components.Add(prompts[i]);
            }
        }
        #endregion

        #region Controls, Level Adjust
        protected virtual void controls(GameTime gameTime)
        {
            if (player.AllowControls)
            {
                #region shoot
                if (ReleaseKey(Keys.X) && ReleaseKey(Buttons.B))
                {
                    if (player.Shooting)
                    {
                        normalShot();
                        player.playerShoot();
                    }
                    player.Shooting = false;
                }
                #endregion
                #region specialShoot
                if ((ReleaseKey(Keys.A) && player.SpecialShooting))
                {
                    specialShot();
                }
                
                #endregion
                #region interact
                if ((CheckKey(Keys.C) || CheckKey(Buttons.Y)) && !interact)
                {
                    itemInteract();
                    interact = true;
                }
                if (ReleaseKey(Keys.C) && ReleaseKey(Buttons.Y))
                {
                    interact = false;
                }
                #endregion
            }
        }
        private void adjustLevel()
        {
            if (player.cameraFollow)
            {
                if ((player.SpritePosition.Y + player.StageOffset.Y + player.SpriteHeight) > player.OffsetBorder.Bottom)
                {
                    int borderDimension = player.OffsetBorder.Bottom;
                    int spriteDimension = Convert.ToInt32(player.SpritePosition.Y + player.StageOffset.Y + player.SpriteHeight);
                    int difference = spriteDimension - borderDimension;
                    player.StageOffset = new Vector2(player.StageOffset.X, player.StageOffset.Y - difference);
                }
                if ((player.SpritePosition.Y + player.StageOffset.Y) < player.OffsetBorder.Top)
                {
                    int borderDimension = player.OffsetBorder.Top;
                    int spriteDimension = Convert.ToInt32(player.SpritePosition.Y + player.StageOffset.Y);
                    int difference = spriteDimension - borderDimension;
                    player.StageOffset = new Vector2(player.StageOffset.X, player.StageOffset.Y - difference);
                }
                if ((player.SpritePosition.X + player.StageOffset.X + player.SpriteWidth) > player.OffsetBorder.Right)
                {
                    int borderDimension = player.OffsetBorder.Right;
                    int spriteDimension = Convert.ToInt32(player.SpritePosition.X + player.StageOffset.X + player.SpriteWidth);
                    int difference = spriteDimension - borderDimension;
                    player.StageOffset = new Vector2(player.StageOffset.X - difference, player.StageOffset.Y);
                }
                if ((player.SpritePosition.X + player.StageOffset.X) < player.OffsetBorder.Left)
                {
                    int borderDimension = player.OffsetBorder.Left;
                    int spriteDimension = Convert.ToInt32(player.SpritePosition.X + player.StageOffset.X);
                    int difference = spriteDimension - borderDimension;
                    player.StageOffset = new Vector2(player.StageOffset.X - difference, player.StageOffset.Y);
                }
            }

            levelStage.StageOffset = player.StageOffset;
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies[i].setStageOffset(player.StageOffset);
                enemies[i].setAimLoc(player.AimLoc);
            }
            for (int i = 0; i < shots.Count; i++)
            {
                shots[i].setStageOffset(player.StageOffset);
            }
            for (int i = 0; i < interactables.Count; i++)
            {
                interactables[i].setStageOffset(player.StageOffset);
            }
            for (int i = 0; i < obstacles.Count; i++)
            {
                obstacles[i].setStageOffset(player.StageOffset);
                if (obstacles[i].GetType() == typeof(Switch))
                {
                    Switch curSwitch = (Switch) obstacles[i];
                    curSwitch.setMainBorders(player.BorderRecs);

                    List<Rectangle[]> charRecs = new List<Rectangle[]>();
                    for (int a = 0; a < characters.Count; a++)
                    {
                        charRecs.Add(characters[a].BorderRecs);
                    }
                    curSwitch.setCharBorder(charRecs);
                }
            }
            for (int i = 0; i < characters.Count; i++)
            {
                characters[i].setStageOffset(player.StageOffset);
            }
        }
        #endregion

        #region Shots, Interaction, Hud Load
        private void itemInteract()
        {
            for (int i = 0; i < interactables.Count; i++)
            {
                if (player.HitBox.Intersects(interactables[i].SpriteRec))
                {
                    setControls(false);
                    interactables[i].interact();
                    interactingItem = interactables[i];
                    break;
                }
            }
        }
        private void getHit(GameTime gameTime)
        {
            bool enemyDead = false;

            for (int i = 0; i < enemies.Count; i++)
            {
                if (!player.Invulnerable && ! hermitInvuln && !player.Phase)
                {
                    for (int a = 0; a < enemies[i].getHitRecs().Count; a++)
                    {
                        if (!hermitShielded)
                        {
                            if (player.HitBox.Intersects(enemies[i].getHitRecs()[a]))
                            {
                                #region enemyHit
                                int finalDamage = randomDevMaker(enemies[i].Damage, 20) - stats.StatValue[(int)statName.Defence];
                                if (finalDamage <= 0)
                                {
                                    finalDamage = 1;
                                }
                                stats.CurrentHP -= finalDamage;

                                if (stats.CurrentHP <= 0)
                                {
                                    this.Dispose();
                                    game.Components.Remove(this);
                                    game.Components.Add(new GameOver(game, spriteBatch));
                                }
                                player.Invulnerable = true;
                                //knockBacked = false;
                                break;
                                #endregion
                            }
                        }
                        else
                        {
                            Hermit hermitBuff = null;

                            for (int h = 0; h < buffs.Count; h++)
                            {
                                if (buffs[h].GetType() == typeof(Hermit))
                                {
                                    hermitBuff = (Hermit)buffs[h];
                                    break;
                                }
                            }
                            if (hermitBuff != null)
                            {
                                if (hermitBuff.HorRect.Intersects(enemies[i].getHitRecs()[a]) ||
                                    hermitBuff.VertRect.Intersects(enemies[i].getHitRecs()[a]))
                                {
                                    #region enemyHit Shielded

                                    int finalDamage = randomDevMaker(enemies[i].Damage, 20) - stats.StatValue[(int)statName.Defence];
                                    if (finalDamage <= 0)
                                    {
                                        finalDamage = 1;
                                    }
                                    hermitBuff.hitShield(finalDamage);

                                    hermitInvuln = true;

                                    if (hermitRetri)
                                    {
                                        int retriDamage = (int) Math.Ceiling((double) finalDamage * ((float)hermitRetriValue / 100));

                                        enemies[i].enemyHit(retriDamage);

                                        if (enemies[i].HP1 <= 0)
                                        {
                                            int baseLoot = enemies[i].LootLevel * 5 * stats.StatValue[(int)statName.Luck];
                                            dropCrystals(enemies[i], randomDevMaker(baseLoot, 40));

                                            game.Components.Remove(enemies[i]);
                                            enemies.RemoveAt(i);
                                            enemyDead = true;
                                            i--;

                                            if (priestessKill)
                                            {
                                                for (int p = 0; p < buffs.Count; p++)
                                                {
                                                    if (buffs[p].GetType() == typeof(Priestess))
                                                    {
                                                        Priestess priestessBuff = (Priestess)buffs[p];
                                                        priestessBuff.BoostUp();
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;
                                    #endregion
                                }
                            }
                        }
                    }

                    if (!enemyDead)
                    {
                        for (int a = 0; a < enemies[i].getPartRecs().Count; a++)
                        {
                            if (!hermitShielded)
                            {
                                #region enemyPartHit
                                if (player.HitBox.Intersects(enemies[i].getPartRecs()[a]))
                                {
                                    int finalDamage = randomDevMaker(enemies[i].Damage, 20) - stats.StatValue[(int)statName.Defence];
                                    if (finalDamage <= 0)
                                    {
                                        finalDamage = 1;
                                    }
                                    stats.CurrentHP -= finalDamage;

                                    if (stats.CurrentHP <= 0)
                                    {
                                        this.Dispose();
                                        game.Components.Remove(this);
                                        game.Components.Add(new GameOver(game, spriteBatch));
                                    }

                                    player.Invulnerable = true;
                                    //knockBacked = false;
                                    break;
                                }
                                #endregion
                            }
                            else
                            {
                                Hermit hermitBuff = null;

                                for (int h = 0; h < buffs.Count; h++)
                                {
                                    if (buffs[h].GetType() == typeof(Hermit))
                                    {
                                        hermitBuff = (Hermit)buffs[h];
                                        break;
                                    }
                                }
                                if (hermitBuff != null)
                                {
                                    if (hermitBuff.HorRect.Intersects(enemies[i].getPartRecs()[a]) ||
                                        hermitBuff.VertRect.Intersects(enemies[i].getPartRecs()[a]))
                                    {
                                        #region enemyPartHit Shielded

                                        int finalDamage = randomDevMaker(enemies[i].Damage, 20) - stats.StatValue[(int)statName.Defence];
                                        if (finalDamage <= 0)
                                        {
                                            finalDamage = 1;
                                        }
                                        hermitBuff.hitShield(finalDamage);

                                        hermitInvuln = true;

                                        if (hermitRetri)
                                        {
                                            int retriDamage = (int)Math.Ceiling((double)finalDamage * ((float)hermitRetriValue / 100));

                                            enemies[i].enemyHit(retriDamage);

                                            if (enemies[i].HP1 <= 0)
                                            {
                                                int baseLoot = enemies[i].LootLevel * 5 * stats.StatValue[(int)statName.Luck];
                                                dropCrystals(enemies[i], randomDevMaker(baseLoot, 40));

                                                game.Components.Remove(enemies[i]);
                                                enemies.RemoveAt(i);
                                                enemyDead = true;
                                                i--;

                                                if (priestessKill)
                                                {
                                                    for (int p = 0; p < buffs.Count; p++)
                                                    {
                                                        if (buffs[p].GetType() == typeof(Priestess))
                                                        {
                                                            Priestess priestessBuff = (Priestess)buffs[p];
                                                            priestessBuff.BoostUp();
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                }

                if (!enemyDead)
                {
                    enemies[i].resetTrigers();
                    for (int a = 0; a < enemies[i].getAlertRecs().Count; a++)
                    {
                        if (player.HitBox.Intersects(enemies[i].getAlertRecs()[a]))
                        {
                            enemies[i].trigerAlert(a);
                        }
                    }
                }
            }

            enemyHit();

            if (hermitInvuln)
            {
                player.InvTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (player.InvTimer > player.InvInterval)
                {
                    hermitInvuln = false;
                    player.InvTimer = 0f;
                }
            }
        }
        private void enemyHit()
        {
            for (int i = 0; i < shots.Count; i++)
            {
                for (int a = 0; a < enemies.Count; a++)
                {
                    for (int b = 0; b < enemies[a].getHitRecs().Count; b++)
                    {
                        if (shots[i].getShotRec().Intersects(enemies[a].getHitRecs()[b]))
                        {
                            if (!enemies[a].Invulnerable)
                            {
                                int finalDamage = randomDevMaker(shots[i].Damage,20) - enemies[a].Defence;
                                if (finalDamage <= 0)
                                {
                                    finalDamage = 1;
                                }
                                enemies[a].enemyHit(finalDamage);
                                removeShot(i);
                                i--;

                                if (priestessHit)
                                {
                                    for (int p = 0; p < buffs.Count; p++)
                                    {
                                        if (buffs[p].GetType() == typeof(Priestess))
                                        {
                                            Priestess priestessBuff = (Priestess)buffs[p];
                                            priestessBuff.BoostUp();
                                            break;
                                        }
                                    }
                                }
                            }
                            break;
                        }
                    }

                    if (enemies[a].HP1 <= 0)
                    {
                        int baseLoot = enemies[a].LootLevel * 5 * stats.StatValue[(int)statName.Luck];
                        dropCrystals(enemies[a], randomDevMaker(baseLoot,40));

                        game.Components.Remove(enemies[a]);
                        enemies.RemoveAt(a);
                        a--;

                        if (priestessKill)
                        {
                            for (int p = 0; p < buffs.Count; p++)
                            {
                                if (buffs[p].GetType() == typeof(Priestess))
                                {
                                    Priestess priestessBuff = (Priestess)buffs[p];
                                    priestessBuff.BoostUp();
                                    break;
                                }
                            }
                        }
                    }

                    if (i < 0)
                    {
                        break;
                    }
                }
            }
        }
        private void dropCrystals(EnemyBase enemy,int num)
        {
            int maxValue = 5 * 5 * 5 * 5 * 5;
            int valueNum = 6;

            List<int> values = new List<int>();

            while (num != 0)
            {
                if (num >= maxValue)
                {
                    num -= maxValue;
                    values.Add(valueNum);
                }
                else
                {
                    maxValue /= 5;
                    valueNum--;
                }
            }

            game.Components.Add(new LootDropper(game,spriteBatch,this,this.levelStage,this.stats,values,enemy.SpritePosition));
        }
        private void normalShot()
        {
            ShotBase shot = new BasicShot(game, spriteBatch, levelStage, stats, player.AimLoc, player.CurrentDirHor, player.ChargeSize);
            shots.Add(shot);
            game.Components.Add(shot);
        }
        private void specialShot()
        {
            player.SpecialShooting = false;
            ShotBase emblemShot = null;
            ShotBase buff = null;

            switch (eqiuppedEmblems[currentEmblem])
            {
                case Emblems.Magician:
                case Emblems.Fortune:
                case Emblems.Strenght:
                    {
                        buff = new BoostEmblems(game, spriteBatch, levelStage, this.stats,
                            eqiuppedEmblems[currentEmblem], emblemLevels[currentEmblem],buffs);
                        break;
                    }
                case Emblems.Priestess:
                    {
                        buff = new Priestess(game, spriteBatch, levelStage, this.stats,
                            Emblems.Priestess, emblemLevels[currentEmblem], buffs,this);
                        break;
                    }
                case Emblems.Hermit:
                    {
                        buff = new Hermit(game, spriteBatch, levelStage, this.stats,
                            Emblems.Hermit, emblemLevels[currentEmblem], buffs, this);
                        break;
                    }
                case Emblems.Empress:
                    {
                        break;
                    }
                case Emblems.Emperor:
                    {
                        break;
                    }
                case Emblems.Hierophant:
                    {
                        break;
                    }
                case Emblems.Lovers:
                    {
                        break;
                    }
                case Emblems.Chariot:
                    {
                        break;
                    }
                case Emblems.Justice:
                    {
                        break;
                    }
                case Emblems.Lust:
                    {
                        break;
                    }
                case Emblems.Hanged:
                    {
                        break;
                    }
                case Emblems.Death:
                    {
                        break;
                    }
                default:
                    break;
            }

            if (emblemShot != null)
            {
                if (stats.CurrentMP >= emblemShot.MpCost)
                {
                    stats.CurrentMP -= emblemShot.MpCost;
                    shots.Add(emblemShot);
                    game.Components.Add(emblemShot);
                }
                return;
            }
            else
            {
                if (stats.CurrentMP >= buff.MpCost)
                {
                    stats.CurrentMP -= buff.MpCost;
                    player.startShotDraw(currentEmblem);

                    for (int i = 0; i < buffs.Count; i++)
                    {
                        EmblemBuff checkBuff = (EmblemBuff)buffs[i];

                        if (!checkBuff.CheckUnique(buff))
                        {
                            return;
                        }
                    }
                    buffs.Add(buff);
                    game.Components.Add(buff);
                }
            }
        }
        private void removeShot(int index)
        {

            game.Components.Remove(shots[index]);
            shots.RemoveAt(index);
        }
        private void removeShotCheck()
        {
            for (int i = 0; i < shots.Count; i++)
            {
                if (shots[i].getRemoveFlag())
                {
                    game.Components.Remove(shots[i]);
                    shots.RemoveAt(i);
                    i--;
                }
            }

            for (int i = 0; i < buffs.Count; i++)
            {
                if (buffs[i].getRemoveFlag())
                {
                    game.Components.Remove(buffs[i]);
                    buffs.RemoveAt(i);
                    i--;
                }
            }
        }
        public void setControls(bool controlState)
        {
            player.AllowControls = controlState;
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies[i].setAllowControls(controlState);
            }
        }
        protected virtual void loadHud()
        {
            setControls(false);
            hud = new LevelHUD(game, spriteBatch, stats.StatValue[(int)statName.HP], stats.CurrentHP
                , stats.StatValue[(int)statName.MP], stats.CurrentMP, currentEmblem);
            game.Components.Add(hud);
        }
        private int randomDevMaker(int value, int dev)
        {
            Random randomDev = new Random();
            int devPercent = randomDev.Next((dev * 2) + 2);

            if (devPercent > dev)
            {
                value += (int) ((float)((float)value / 100) * ((float)devPercent - (dev + 1)));
            }
            else
            {
                value -= (int)((float)((float)value/ 100) * (float)devPercent);
            }
            return value;
        }
        protected static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }
        #endregion

        #region keyChecks
        protected bool CheckTap(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
                oldKeyboardState.IsKeyDown(theKey);
        }
        protected bool CheckKey(Keys theKey)
        {
            currentKey = theKey;
            return oldKeyboardState.IsKeyDown(theKey);
        }
        protected bool ReleaseKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey);
        }
        protected bool CheckTap(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton) &&
                oldGamepadState.IsButtonDown(theButton);
        }
        protected bool CheckKey(Buttons theButton)
        {
            currentButton = theButton;
            return oldGamepadState.IsButtonDown(theButton);
        }
        protected bool ReleaseKey(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton);
        }
        #endregion

        #region Base Methods
        public override void Initialize()
        {
            this.baseFont = game.Content.Load<SpriteFont>("Fonts\\testFont");
            this.dot = game.Content.Load<Texture2D>("Dot");

            if (levelStage == null)
            {
                levelStage = new Stage(game, spriteBatch);
            }
            setStage();
            setInteractables();
            setObstacles();
            setCharacters();
            setPrompts();
            setEnemies();

            if (player == null)
            {
                player = new Player(game, spriteBatch, startX, startY, levelStage, obstacles, eqiuppedEmblems);
                game.Components.Add(player);
            }
            adjustLevel();

            //Load Stats
            if (stats == null)
            {
                this.stats = new Stats(game, spriteBatch);
                game.Components.Add(stats);
            }
            player.ChargeInterval = stats.StatValue[(int)statName.ChargeTime];
            player.InvInterval = stats.StatValue[(int)statName.InvTime];


            //Load HUD
            if (loadhud)
            {
                loadHud();
            }
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);
            
            adjustLevel();
            controls(gameTime);
            getHit(gameTime);

            if (player.AllowControls)
            {
                removeShotCheck();
            }
            else
            {
                if (interactingItem != null && interactingItem.Finished)
                {
                    setControls(true);
                    interactingItem = null;
                }
                if (hud != null && !hudStop && hud.MpDone)
                {
                    setControls(true);
                    hudStop = true;
                }
            }

            if (hud != null)
            {
                hud.refresh(stats.StatValue[(int)statName.HP], stats.CurrentHP, stats.StatValue[(int)statName.MP], stats.CurrentMP);
                currentEmblem = hud.CurrentEmblem;
            }
            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        protected override void Dispose(bool disposing)
        {
            if (game.Components != null)
            {
                if (player != null)
                {
                    game.Components.Remove(player);
                    player.Dispose();
                }
                if (levelStage != null)
                {
                    game.Components.Remove(levelStage);
                    levelStage.Dispose();
                }
                for (int i = 0; i < enemies.Count; i++)
                {
                    game.Components.Remove(enemies[i]);
                    enemies[i].Dispose();
                }
                for (int i = 0; i < shots.Count; i++)
                {
                    game.Components.Remove(shots[i]);
                    shots[i].Dispose();
                }
                for (int i = 0; i < interactables.Count; i++)
                {
                    game.Components.Remove(interactables[i]);
                    interactables[i].Dispose();
                }
                for (int i = 0; i < obstacles.Count; i++)
                {
                    game.Components.Remove(obstacles[i]);
                    obstacles[i].Dispose();
                }
                for (int i = 0; i < characters.Count; i++)
                {
                    game.Components.Remove(characters[i]);
                    characters[i].Dispose();
                }
                for (int i = 0; i < prompts.Count; i++)
                {
                    game.Components.Remove(prompts[i]);
                    prompts[i].Dispose();
                }

                if (hud != null)
                {
                    game.Components.Remove(hud);
                }
            }
            base.Dispose(disposing);
        }
        #endregion

        #region Get/Set
        public List<CharacterBase> Characters
        {
            get { return characters; }
            set { characters = value; }
        }
        public Stats Stats
        {
            get { return stats; }
            set { stats = value; }
        }
        public bool PriestessKill
        {
            get { return priestessKill; }
            set { priestessKill = value; }
        }
        public bool PriestessHit
        {
            get { return priestessHit; }
            set { priestessHit = value; }
        }
        public bool HermitShielded
        {
            get { return hermitShielded; }
            set { hermitShielded = value; }
        }
        public bool HermitRetri
        {
            get { return hermitRetri; }
            set { hermitRetri = value; }
        }
        public int HermitRetriValue
        {
            get { return hermitRetriValue; }
            set { hermitRetriValue = value; }
        }
        public bool HermitInvuln
        {
            get { return hermitInvuln; }
            set { hermitInvuln = value; }
        }
        public Player Player
        {
            get { return player; }
            set { player = value; }
        }
        public List<ObstacleBase> Obstacles
        {
            get { return obstacles; }
            set { obstacles = value; }
        }
        #endregion
    }
}
