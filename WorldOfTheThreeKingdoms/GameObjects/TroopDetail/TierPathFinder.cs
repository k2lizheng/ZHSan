using GameManager;
using GameObjects;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;



namespace GameObjects.TroopDetail
{
    public class TierPathFinder
    {
        // 每格只创建一个节点。Index 为 -1 表示已出堆，不再扩展该格。
        private readonly Dictionary<Point, GameSquare> visited = new Dictionary<Point, GameSquare>();
        private readonly List<GameSquare> openList = new List<GameSquare>();
        private readonly List<Point> lastPath = new List<Point>();

        public event GetCost OnGetCost;

        public event GetPenalizedCost OnGetPenalizedCost;

        private int distance(Point a, Point b)
        {
            return (Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y)) * 30; // 25 = 5 * 5 (5 for the map cost and 5 for Movability multiplier) (a little overestimate is better, use 30)            
        }

        private GameSquare BeginSearch(Point start)
        {
            visited.Clear();
            openList.Clear();
            var square = new GameSquare { Position = start };
            visited.Add(start, square);
            return square;
        }

        private void SetNode(int index, GameSquare square)
        {
            openList[index] = square;
            square.Index = index;
        }

        private void SiftUp(GameSquare square)
        {
            int index = square.Index;
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (openList[parent].Priority <= square.Priority) break;
                SetNode(index, openList[parent]);
                index = parent;
            }
            SetNode(index, square);
        }

        private void SiftDown(GameSquare square)
        {
            int index = square.Index;
            while (index * 2 + 1 < openList.Count)
            {
                int child = index * 2 + 1;
                if (child + 1 < openList.Count && openList[child + 1].Priority < openList[child].Priority)
                    child++;
                if (openList[child].Priority >= square.Priority) break;
                SetNode(index, openList[child]);
                index = child;
            }
            SetNode(index, square);
        }

        private GameSquare PopMinimum()
        {
            GameSquare first = openList[0];
            GameSquare last = openList[openList.Count - 1];
            openList.RemoveAt(openList.Count - 1);
            first.Index = -1;
            if (openList.Count > 0)
            {
                last.Index = 0;
                SiftDown(last);
            }
            return first;
        }

        private void CheckAdjacentSquares(GameSquare currentSquare, Point end, bool useAStar, MilitaryKind kind)
        {
            int leftSquareCost = this.MakeSquare(currentSquare, false, new Point(currentSquare.Position.X - 1, currentSquare.Position.Y), end, -1, useAStar, kind);
            int topSquareCost = this.MakeSquare(currentSquare, false, new Point(currentSquare.Position.X, currentSquare.Position.Y - 1), end, -1, useAStar, kind);
            int rightSquareCost = this.MakeSquare(currentSquare, false, new Point(currentSquare.Position.X + 1, currentSquare.Position.Y), end, -1, useAStar, kind);
            int bottomSquareCost = this.MakeSquare(currentSquare, false, new Point(currentSquare.Position.X, currentSquare.Position.Y + 1), end, -1, useAStar, kind);
            this.MakeSquare(currentSquare, true, new Point(currentSquare.Position.X - 1, currentSquare.Position.Y - 1), end, (topSquareCost > leftSquareCost) ? topSquareCost : leftSquareCost, useAStar, kind);
            this.MakeSquare(currentSquare, true, new Point(currentSquare.Position.X - 1, currentSquare.Position.Y + 1), end, (bottomSquareCost > leftSquareCost) ? bottomSquareCost : leftSquareCost, useAStar, kind);
            this.MakeSquare(currentSquare, true, new Point(currentSquare.Position.X + 1, currentSquare.Position.Y - 1), end, (topSquareCost > rightSquareCost) ? topSquareCost : rightSquareCost, useAStar, kind);
            this.MakeSquare(currentSquare, true, new Point(currentSquare.Position.X + 1, currentSquare.Position.Y + 1), end, (bottomSquareCost > rightSquareCost) ? bottomSquareCost : rightSquareCost, useAStar, kind);
        }

        private int GetCostByPosition(Point position, bool oblique, int DirectionCost, MilitaryKind kind)
        {
            if (this.OnGetCost != null)
            {
                return this.OnGetCost(position, oblique, DirectionCost, kind);
            }
            return 0xdac;
        }
        
        private void FinishSearch(GameSquare square)
        {
            lastPath.Clear();
            for (; square != null; square = square.Parent)
                lastPath.Add(square.Position);
            lastPath.Reverse();
            visited.Clear();
            openList.Clear();
        }

        public GameArea GetDayArea(Troop troop, int Days)
        {
            GameArea area = new GameArea();
            GameSquare square = BeginSearch(troop.Position);
            int num = troop.Movability * Days;
            int movabilityLeft = troop.MovabilityLeft;
            //int num3 = troop.RealMovability * Days;
            troop.MovabilityLeft = num;
            MilitaryKind kind = troop.Army.Kind;
            do
            {
                CheckAdjacentSquares(square, troop.Position, false, kind);
                if (this.openList.Count == 0)
                {
                    break;
                }
                square = PopMinimum();
                if (num >= square.G)
                {
                    if (!Session.Current.Scenario.PositionIsTroop(square.Position))
                    {
                        area.AddPoint(square.Position);
                    }
                }
                else
                {
                    break;
                }
                if (visited.Count - openList.Count > 2500) break;
            } while (true);
            troop.MovabilityLeft = movabilityLeft;
            FinishSearch(square);
            return area;
        }

        public bool GetPath(Point start, Point end, MilitaryKind kind)
        {
            bool flag = false;
            GameSquare square = BeginSearch(start);
            if (start == end)
            {
                FinishSearch(square);
                return true;
            }
            do
            {
                CheckAdjacentSquares(square, end, true, kind);
                if (this.openList.Count == 0)
                {
                    break;
                }
                square = PopMinimum();
                flag = square.Position == end;
                if (visited.Count - openList.Count > 2500) break;
            }
            while (!flag && (square.RealG < 0xdac));
            FinishSearch(square);
            return flag;
        }

        private int GetPenalizedCostByPosition(Point position, MilitaryKind kind)
        {
            if (this.OnGetPenalizedCost != null)
            {
                return this.OnGetPenalizedCost(position, kind);
            }
            return 0;
        }

        private int MakeSquare(GameSquare currentSquare, bool oblique, Point position, Point end, int DirectionCost, bool useAStar, MilitaryKind kind)
        {
            GameSquare square;
            visited.TryGetValue(position, out square);
            // 直行代价还用于限制相邻的斜行，斜行代价则取决于来向。
            if (oblique && square != null && square.Index < 0) return 0xdac;
            int cost = !oblique && square != null && square.StraightCost.HasValue
                ? square.StraightCost.Value
                : GetCostByPosition(position, oblique, DirectionCost, kind);
            if (!oblique && square != null) square.StraightCost = cost;
            if (cost >= 0xdac || (square != null && square.Index < 0)) return cost;

            int realG = currentSquare.RealG + (oblique ? 7 : 5) * cost;
            if (square != null && realG >= square.RealG) return cost;

            bool isNew = square == null;
            if (isNew)
            {
                square = new GameSquare { Position = position, Index = openList.Count };
                if (!oblique) square.StraightCost = cost;
                if (useAStar) square.H = distance(position, end);
                visited.Add(position, square);
                openList.Add(square);
            }
            int previousPriority = square.Priority;
            square.Parent = currentSquare;
            square.PenalizedCost = GetPenalizedCostByPosition(position, kind);
            square.RealG = realG;
            // 保留原有的优先级和同分时的坐标顺序。
            square.Priority = (useAStar ? square.F : square.G) * 160000 + (position.X * 400 + position.Y);
            if (isNew || square.Priority <= previousPriority)
                SiftUp(square);
            else
                SiftDown(square);
            return cost;
        }

        public void SetPath(List<Point> path)
        {
            path.Clear();
            path.AddRange(lastPath);
        }

        public delegate int GetCost(Point position, bool Oblique, int DirectionCost, MilitaryKind kind);

        public delegate int GetPenalizedCost(Point position, MilitaryKind kind);
    }
}

