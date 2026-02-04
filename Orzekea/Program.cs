using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using CoreProxy;

namespace Orzekea
{
	// Token: 0x02000002 RID: 2
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Program
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
		[STAThread]
		public static void Main()
		{
			try
			{
				float num = 0.2f;
				float num2 = 0.73f;
				GetterSetter.SetField<byte>("SpotType", 11, false);
				GetterSetter.SetField<byte>("AngleType", 1, false);
				BotCore.SetCoef(0, num);
				BotCore.SetCoef(1, num2);
				if (BotCore.Initialize())
				{
					WorldPosition.InitPosition();
					WorldPosition.BeginUpdatePosition();
					InternalModule.SetFilter("24706,24703,24701,24702");
					InternalModule.SetExcluded("24710,20002");
					Point midPoint = Program.GetMidPoint();
					Point[] closePacks = Program.GetClosePacks();
					Program.MidTower = InternalModule.ToBotCoords(Program.ShitObstacle);
					if (midPoint == Point.Empty || closePacks == null)
					{
						if (midPoint == Point.Empty)
						{
							MessageBox.Show("Unable to get Mid position.\r\nTry to hit both packs of mobs and start again from inial point.");
						}
						if (closePacks == null)
						{
							MessageBox.Show("Unable to get packs position.\r\nTry to hit both packs of mobs and start again from inial point.");
						}
						Console.Beep();
						Watcher.Dispose(false);
					}
					else
					{
						Program.MidPoint = midPoint;
						Program.Pack1 = closePacks[0];
						Program.Pack2 = closePacks[1];
						Program.Pack3 = closePacks[2];
						Program.Disposed = false;
						ThreadStart threadStart;
						if ((threadStart = Program.<>O.<0>__Run) == null)
						{
							threadStart = (Program.<>O.<0>__Run = new ThreadStart(Program.Run));
						}
						Thread thread = new Thread(threadStart);
						thread.IsBackground = false;
						thread.Start();
						GetterSetter.SetField<Thread>("ExecutionThread", thread, false);
						Watcher.W8ForDeath();
						if (GetterSetter.GetField<Thread>("ExecutionThread", false).IsAlive)
						{
							GetterSetter.GetField<Thread>("ExecutionThread", false).Interrupt();
						}
						Watcher.Dispose(false);
					}
				}
			}
			catch (Exception)
			{
				Program.Disposed = true;
				Watcher.Dispose(false);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021DC File Offset: 0x000003DC
		public static void Run()
		{
			InternalModule.SetFilter("24706,24703,24701,24702");
			InternalModule.SetExcluded("24710,20002");
			int num = 0;
			if (!SkillState.InitSkills())
			{
				return;
			}
			Action[] array = new Action[2];
			int num2 = 0;
			Action action;
			if ((action = Program.<>O.<1>__BlinkOnMoveR) == null)
			{
				action = (Program.<>O.<1>__BlinkOnMoveR = new Action(Skills.BlinkOnMoveR));
			}
			array[num2] = action;
			int num3 = 1;
			Action action2;
			if ((action2 = Program.<>O.<2>__BlinkOnMoveL) == null)
			{
				action2 = (Program.<>O.<2>__BlinkOnMoveL = new Action(Skills.BlinkOnMoveL));
			}
			array[num3] = action2;
			Action[] array2 = array;
			Action[] array3 = new Action[2];
			int num4 = 0;
			Action action3;
			if ((action3 = Program.<>O.<2>__BlinkOnMoveL) == null)
			{
				action3 = (Program.<>O.<2>__BlinkOnMoveL = new Action(Skills.BlinkOnMoveL));
			}
			array3[num4] = action3;
			int num5 = 1;
			Action action4;
			if ((action4 = Program.<>O.<1>__BlinkOnMoveR) == null)
			{
				action4 = (Program.<>O.<1>__BlinkOnMoveR = new Action(Skills.BlinkOnMoveR));
			}
			array3[num5] = action4;
			Action[] array4 = array3;
			while (!Program.Disposed)
			{
				BotCore.InvokeRounds(num);
				try
				{
					Program.SpecialMoveToPoint(new MoveInfo(Program.Pack1, array2, true, 7, true, null));
					while (!Enemy.EnemyFastConfrim())
					{
						if (Program.CheckOtherMobs())
						{
							break;
						}
						Program.CheckBoss();
						Thread.Sleep(100);
					}
					for (;;)
					{
						if (!Combo.MainCombo())
						{
							if (!Program.CheckNearMobs())
							{
								break;
							}
						}
						else
						{
							Moving.MoveToPoint(new MoveInfo(Program.Pack1, array4, true, 17, true, null), true);
						}
					}
					Program.CheckBoss();
					if (num == GetterSetter.GetField<int>("FullRounds", true))
					{
						Program.SpecialMoveToPoint(new MoveInfo(Program.Pack1, array4, false, 10, true, null));
						Moving.MoveToPoint(new MoveInfo(Point.Empty, array4, true, 5, true, null), true);
						Util.FullService();
						num = 0;
					}
					Program.SpecialMoveToPoint(new MoveInfo(Program.Pack2, array2, true, 7, true, null));
					while (!Enemy.EnemyFastConfrim())
					{
						if (Program.CheckOtherMobs())
						{
							break;
						}
						Program.CheckBoss();
						Thread.Sleep(100);
					}
					for (;;)
					{
						if (!Combo.MainCombo())
						{
							if (!Program.CheckNearMobs())
							{
								break;
							}
						}
						else
						{
							Moving.MoveToPoint(new MoveInfo(Program.Pack2, array4, true, 17, true, null), true);
						}
					}
					if (num != 0 && GetterSetter.GetField<int>("DropItemsRound", true) != GetterSetter.GetField<int>("FullRounds", true) && num % GetterSetter.GetField<int>("DropItemsRound", true) == 0)
					{
						Util.DropTrashOnTheFly();
					}
					Program.CheckBoss();
					if (num != 0 && GetterSetter.GetField<int>("DropItemsRound", true) != GetterSetter.GetField<int>("FullRounds", true) && num % GetterSetter.GetField<int>("DropItemsRound", true) == 0)
					{
						Util.DropTrashOnTheFly();
					}
					Program.SpecialMoveToPoint(new MoveInfo(Program.Pack3, array2, true, 7, true, null));
					while (!Enemy.EnemyFastConfrim())
					{
						if (Program.CheckOtherMobs())
						{
							break;
						}
						Program.CheckBoss();
						Thread.Sleep(100);
					}
					for (;;)
					{
						if (!Combo.MainCombo())
						{
							if (!Program.CheckNearMobs())
							{
								break;
							}
						}
						else
						{
							Moving.MoveToPoint(new MoveInfo(Program.Pack3, array4, true, 17, true, null), true);
						}
					}
					if (num != 0 && GetterSetter.GetField<int>("DropItemsRound", true) != GetterSetter.GetField<int>("FullRounds", true) && num % GetterSetter.GetField<int>("DropItemsRound", true) == 0)
					{
						Util.DropTrashOnTheFly();
					}
					Program.CheckBoss();
					num++;
				}
				catch (Exception ex)
				{
					Program.Disposed = true;
					File.AppendAllText("ErrorLog.txt", DateTime.Now.ToString() + ex.ToString());
					break;
				}
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000024D0 File Offset: 0x000006D0
		public static bool SegmentIntersectsCircle(Point A, Point B, Point C, float radius, out Point avoidancePoint)
		{
			avoidancePoint = default(Point);
			float num = (float)A.X;
			float num2 = (float)A.Y;
			float num3 = (float)B.X;
			float num4 = (float)B.Y;
			float num5 = (float)C.X;
			float num6 = (float)C.Y;
			float num7 = num3 - num;
			float num8 = num4 - num2;
			float num9 = num5 - num;
			float num10 = num6 - num2;
			float num11 = num7 * num7 + num8 * num8;
			if (num11 < 1E-05f)
			{
				return false;
			}
			float num12 = (num9 * num7 + num10 * num8) / num11;
			num12 = Math.Clamp(num12, 0f, 1f);
			float num13 = num + num12 * num7;
			float num14 = num2 + num12 * num8;
			float num15 = num13 - num5;
			float num16 = num14 - num6;
			if (MathF.Sqrt(num15 * num15 + num16 * num16) > radius)
			{
				return false;
			}
			float num17 = MathF.Sqrt(num15 * num15 + num16 * num16);
			if (num17 < 0.0001f)
			{
				num15 = num5 - num;
				num16 = num6 - num2;
				num17 = MathF.Sqrt(num15 * num15 + num16 * num16);
				if (num17 < 0.0001f)
				{
					num17 = 1f;
				}
			}
			float num18 = num15 / num17;
			float num19 = num16 / num17;
			float num20 = num5 + num18 * (radius + 1f);
			float num21 = num6 + num19 * (radius + 1f);
			avoidancePoint = new Point((int)MathF.Round(num20), (int)MathF.Round(num21));
			return true;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000262C File Offset: 0x0000082C
		public static Program.ObstacleSide GetObstacleSide(Point A, Point B, Point C, float epsilon = 0.0001f)
		{
			float num = (float)(B.X - A.X);
			float num2 = (float)(B.Y - A.Y);
			float num3 = (float)(C.X - A.X);
			float num4 = (float)(C.Y - A.Y);
			float num5 = num * num4 - num2 * num3;
			if (num5 > epsilon)
			{
				return Program.ObstacleSide.Left;
			}
			if (num5 < -epsilon)
			{
				return Program.ObstacleSide.Right;
			}
			return Program.ObstacleSide.OnPath;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002694 File Offset: 0x00000894
		internal static void SpecialMoveToPoint(MoveInfo mv)
		{
			Point point;
			if (Program.SegmentIntersectsCircle(LocalPlayer.MyPosition, mv.EndPoint, Program.MidPoint, 17f, out point))
			{
				Action[] array = ((Program.GetObstacleSide(LocalPlayer.MyPosition, point, Program.MidTower, 0.0001f) == Program.ObstacleSide.Left) ? Program.BlinkR : Program.BlinkL);
				Moving.MoveToPoint(new MoveInfo(point, array, false, 4, true, null), true);
				mv.SideBlink = array;
			}
			Moving.MoveToPoint(mv, true);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002704 File Offset: 0x00000904
		private static Point GetMidPoint()
		{
			Point empty = Point.Empty;
			List<Entity> allEnemiesInAttackDistance = InternalModule.GetAllEnemiesInAttackDistance(100);
			if (allEnemiesInAttackDistance == null || !allEnemiesInAttackDistance.Any<Entity>())
			{
				return Point.Empty;
			}
			IEnumerable<Entity> enumerable = allEnemiesInAttackDistance.Where((Entity x) => x.ID == 24705);
			if (enumerable == null || !enumerable.Any<Entity>())
			{
				return Point.Empty;
			}
			List<Entity> list = enumerable.ToList<Entity>();
			if (list.Count < 1)
			{
				return Point.Empty;
			}
			return InternalModule.ToBotCoords(new PointF(list[0].x, list[0].y));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000027A0 File Offset: 0x000009A0
		private static Point[] GetClosePacks()
		{
			Point[] array = new Point[]
			{
				Point.Empty,
				Point.Empty,
				Point.Empty
			};
			List<Entity> enemiesInAttackDistance = InternalModule.GetEnemiesInAttackDistance(150);
			if (enemiesInAttackDistance == null || !enemiesInAttackDistance.Any<Entity>())
			{
				return null;
			}
			IEnumerable<Entity> enumerable = enemiesInAttackDistance.Where((Entity x) => x.ID == 29316);
			if (enumerable == null || !enumerable.Any<Entity>())
			{
				return null;
			}
			List<Entity> list = enumerable.ToList<Entity>();
			if (list.Count < 3)
			{
				return null;
			}
			array[0] = InternalModule.ToBotCoords(new PointF(list[0].x, list[0].y));
			for (int i = 1; i < list.Count; i++)
			{
				if (array[1].Equals(Point.Empty) && Program.GetDistance(InternalModule.ToBotCoords(new PointF(list[i].x, list[i].y)), array[0]) > 20.0)
				{
					array[1] = InternalModule.ToBotCoords(new PointF(list[i].x, list[i].y));
				}
				if (!array[1].Equals(Point.Empty) && Program.GetDistance(InternalModule.ToBotCoords(new PointF(list[i].x, list[i].y)), array[0]) > 20.0 && Program.GetDistance(InternalModule.ToBotCoords(new PointF(list[i].x, list[i].y)), array[1]) > 20.0)
				{
					array[2] = InternalModule.ToBotCoords(new PointF(list[i].x, list[i].y));
					break;
				}
			}
			return array;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000029AC File Offset: 0x00000BAC
		private static bool CheckOtherMobs()
		{
			List<Entity> enemiesInAttackDistance = InternalModule.GetEnemiesInAttackDistance(150);
			if (enemiesInAttackDistance == null || !enemiesInAttackDistance.Any<Entity>())
			{
				return false;
			}
			IEnumerable<Entity> enumerable = enemiesInAttackDistance.Where((Entity x) => x.IsAlive);
			return enumerable != null && enumerable.Any<Entity>();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002A08 File Offset: 0x00000C08
		private static bool CheckNearMobs()
		{
			List<Entity> allEnemiesInAttackDistance = InternalModule.GetAllEnemiesInAttackDistance(20);
			if (allEnemiesInAttackDistance == null || !allEnemiesInAttackDistance.Any<Entity>())
			{
				return false;
			}
			IEnumerable<Entity> enumerable = allEnemiesInAttackDistance.Where((Entity x) => x.IsAlive && x.ActorType == 257 && InternalModule.IsPrio(x));
			return enumerable != null && enumerable.Any<Entity>();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002A60 File Offset: 0x00000C60
		private static bool IsBossAlive()
		{
			List<Entity> enemiesInAttackDistance = InternalModule.GetEnemiesInAttackDistance(150);
			if (enemiesInAttackDistance == null || !enemiesInAttackDistance.Any<Entity>())
			{
				return false;
			}
			IEnumerable<Entity> enumerable = enemiesInAttackDistance.Where((Entity x) => x.ID == 24706 && x.IsAlive);
			return enumerable != null && enumerable.Any<Entity>() && enumerable.ToList<Entity>().Count >= 1;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002ACC File Offset: 0x00000CCC
		private static void CheckBoss()
		{
			List<Entity> enemiesInAttackDistance = InternalModule.GetEnemiesInAttackDistance(150);
			if (enemiesInAttackDistance == null || !enemiesInAttackDistance.Any<Entity>())
			{
				return;
			}
			IEnumerable<Entity> enumerable = enemiesInAttackDistance.Where((Entity x) => x.ID == 24706);
			if (enumerable == null || !enumerable.Any<Entity>())
			{
				return;
			}
			List<Entity> list = enumerable.ToList<Entity>();
			if (list.Count < 1)
			{
				return;
			}
			InternalModule.ToBotCoords(new PointF(list[0].x, list[0].y));
			Point pack = Program.Pack1;
			Action[] array = new Action[2];
			int num = 0;
			Action action;
			if ((action = Program.<>O.<2>__BlinkOnMoveL) == null)
			{
				action = (Program.<>O.<2>__BlinkOnMoveL = new Action(Skills.BlinkOnMoveL));
			}
			array[num] = action;
			int num2 = 1;
			Action action2;
			if ((action2 = Program.<>O.<1>__BlinkOnMoveR) == null)
			{
				action2 = (Program.<>O.<1>__BlinkOnMoveR = new Action(Skills.BlinkOnMoveR));
			}
			array[num2] = action2;
			Program.SpecialMoveToPoint(new MoveInfo(pack, array, true, 7, true, null));
			do
			{
				enumerable = InternalModule.GetAllEnemiesInAttackDistance(150);
				if (enumerable == null || !enumerable.Any<Entity>())
				{
					break;
				}
				enumerable = enumerable.Where((Entity x) => x.ID == 24706 && x.IsAlive);
				if (!enumerable.Any<Entity>())
				{
					break;
				}
				if (enumerable.First<Entity>().HitCount != 0U || enumerable.First<Entity>().Protection != 4)
				{
					Combo.MainCombo();
				}
			}
			while (!Program.Disposed);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002C18 File Offset: 0x00000E18
		internal static double GetDistance(Point first, Point second)
		{
			return Math.Sqrt(Math.Pow((double)(second.X - first.X), 2.0) + Math.Pow((double)(second.Y - first.Y), 2.0));
		}

		// Token: 0x04000001 RID: 1
		private static PointF ShitObstacle = new PointF(800009.4f, -333800.72f);

		// Token: 0x04000002 RID: 2
		private static Point MidTower = Point.Empty;

		// Token: 0x04000003 RID: 3
		private static Point MidPoint = Point.Empty;

		// Token: 0x04000004 RID: 4
		private static Point Pack1 = Point.Empty;

		// Token: 0x04000005 RID: 5
		private static Point Pack2 = Point.Empty;

		// Token: 0x04000006 RID: 6
		private static Point Pack3 = Point.Empty;

		// Token: 0x04000007 RID: 7
		private static bool Disposed = true;

		// Token: 0x04000008 RID: 8
		private static Action[] BlinkR = new Action[]
		{
			new Action(Skills.BlinkOnMoveR),
			new Action(Skills.BlinkOnMoveL)
		};

		// Token: 0x04000009 RID: 9
		private static Action[] BlinkL = new Action[]
		{
			new Action(Skills.BlinkOnMoveL),
			new Action(Skills.BlinkOnMoveR)
		};

		// Token: 0x02000004 RID: 4
		[NullableContext(0)]
		public enum ObstacleSide
		{
			// Token: 0x0400000B RID: 11
			OnPath,
			// Token: 0x0400000C RID: 12
			Left,
			// Token: 0x0400000D RID: 13
			Right
		}

		// Token: 0x02000005 RID: 5
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400000E RID: 14
			[Nullable(0)]
			public static ThreadStart <0>__Run;

			// Token: 0x0400000F RID: 15
			[Nullable(0)]
			public static Action <1>__BlinkOnMoveR;

			// Token: 0x04000010 RID: 16
			[Nullable(0)]
			public static Action <2>__BlinkOnMoveL;
		}
	}
}
