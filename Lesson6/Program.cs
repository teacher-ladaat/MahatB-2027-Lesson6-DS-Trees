using System;
using Unit4.CollectionsLib;
using VisualTree;

namespace Lesson6
{
    internal class Program
    {
        // מקרה בסיסי
        // עץ ריק - סכום אפס
        // מקרה מורכב
        // סכום תע"ש + סכום תע"י + ערך בשורש
        public static double Sum(BinNode<double> tree)
        {
            if (tree == null)
                return 0;
            return Sum(tree.GetLeft()) + Sum(tree.GetRight()) + tree.GetValue();
        }

        // נספור את מי שיש לו בן ימני
        // כלומר נבצע את הפעולה כשנמצאים באבא ולא בבן
        // כי הבן לא יודע שהוא ימני - רואה רק ממנו ומטה
        // (אין מצביע לאבא רק לבנים)
        public static int CountRightSons(BinNode<double> tree)
        {
            if (tree == null)
                return 0;

            if (tree.HasRight())
                return 1 + CountRightSons(tree.GetRight()) + CountRightSons(tree.GetLeft());

            return CountRightSons(tree.GetLeft());
        }

        public int CountLevel(BinNode<double> tree, int level)
        {
            // תמיד נשאל על עץ ריק
            if (tree == null)
                return 0;

            if (level == 0)
                return 1;

            return CountLevel(tree.GetLeft(), level - 1) + CountLevel(tree.GetRight(), level - 1);
        }

        public double Max(BinNode<double> tree)
        {
            if (tree == null)
                return double.MinValue;

            double maxL = Max(tree.GetLeft());
            double maxR = Max(tree.GetRight());
            return Math.Max(maxL, Math.Max(maxR, tree.GetValue()));
        }

        // מקרה בסיסי
        // 1. אם ערך השורש שונה מערכי בניו - אין מסלול כזה
        // 2. בעץ ריק - יש מסלול (ריק) כנדרש
        // מקרה מורכב
        // אם יש בן זהה לשורש - נבדוק האם בצד זה קיים מסלול כנדרש
        public bool EqualPath(BinNode<double> tree)
        {
            if (tree == null || !tree.HasLeft() && !tree.HasRight())
                return true;

            bool existsLeft = false;
            if (tree.HasLeft() && tree.GetValue() == tree.GetLeft().GetValue())
                existsLeft = EqualPath(tree.GetLeft());

            bool existsRight = false;
            if (tree.HasRight() && tree.GetValue() == tree.GetRight().GetValue())
                existsRight = EqualPath(tree.GetRight());

            return existsLeft || existsRight;
        }

        // נניח ערכי העץ ייחודיים
        public static BinNode<int> BuildFromPreIn(int[] preO, int[] inO)
        {
            BinNode<int> root = new BinNode<int>(preO[0]);

            int i;
            for (i = 0; i < inO.Length; i++)
            {
                // מצאת את השורש במערך של הסריקה התוכית
                if (preO[0] == inO[i])
                    break;
            }

            // pre[1...i]
            int[] newPre = new int[i];
            for (int j = 1; j <= i; j++)
            {
                newPre[j - 1] = preO[j];
            }

            // in[0...i-1]
            int[] newIn = new int[i];
            for (int j = 0; j <= i - 1; j++)
            {
                newIn[j - 1] = inO[j];
            }

            root.SetLeft(BuildFromPreIn(newPre, newIn));

            // pre[i+1...n]
            newPre = new int[preO.Length - i - 1];
            for (int j = i + 1; j < preO.Length; j++)
            {
                newPre[j - i - 1] = preO[j];
            }

            // in[i+1...n]
            newIn = new int[inO.Length - i - 1];
            for (int j = i + 1; j < inO.Length; j++)
            {
                newIn[j - i - 1] = inO[j];
            }

            root.SetRight(BuildFromPreIn(newPre, newIn));

            return root;
        }


        static void Main(string[] args)
        {
            #region page 66
            // PreOrder:   14 4 3 9 7 5 15 18 16 17 20
            // InOrder:    3  4 5 7 9 ...
            // PostOrder:  3  5  7 9 4 17 16 20 18 15 14
            #endregion

            BinNode<char> t1, t2, bt1, bt2, bt;

            //--- …………………………………………………………………………….. --- 
            t1 = new BinNode<char>('K');
            t2 = new BinNode<char>('M');
            t2.SetLeft(new BinNode<char>
               (null, 'F', new BinNode<char>('L')));

            bt1 = new BinNode<char>(t1, 'B', t2);
            bt1 = new BinNode<char>(null, 'J', bt1);

            //--- …………………………………………………………………………….. --- 
            t1 = new BinNode<char>('D');
            t2 = new BinNode<char>('C');

            t2.SetLeft(new BinNode<char>('I'));
            t2.SetRight(new BinNode<char>
                            (new BinNode<char>('G'), 'H', null));

            bt2 = new BinNode<char>(t1, 'E', t2);
            bt = new BinNode<char>(bt1, 'A', bt2);

            VisualBinTree<char>.DrawTree(bt);
        }
    }
}
