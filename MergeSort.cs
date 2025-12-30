namespace Assignment;

public class MergeSort
{

  

    public static List<int> MergeSortGoingDown(List<int> list)
    {
        if (list.Count <= 1) //base case
        {
            return list;
        }
        //start at the first then mid point then last
        //more recursion 

        List<int> left = new List<int>();
        List<int> right = new List<int>();

        for (int i = 0; i < list.Count; i++)
        {
            if (i < list.Count / 2)
            {
                left.Add(list[i]);
            }
            else
            {
                right.Add(list[i]);
            }
        }
        // Recursion is fun so do it. 
        left = MergeSortGoingDown(left);
        right = MergeSortGoingDown(right);
        return MergeGoingDown(left, right);
    }
    public static List<int> MergeSortGoingUp(List<int> list)
    {
        //base
        if (list.Count <= 1)
        {
            return list;
        }
        // left and rightside 
        List<int> left = new List<int>();
        List<int> right = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            if (i < list.Count / 2)
            {
                left.Add(list[i]);
            }
            else
            {
                right.Add(list[i]);
            }
        }
        left = MergeSortGoingUp(left);
        right = MergeSortGoingUp(right);
        return MergeGoingUp(left, right);

    }
    private static List<int> MergeGoingDown(List<int> left, List<int> right)
    {
        List<int> result = new List<int>();

        while (left.Count > 0 && right.Count > 0)
        {
            if (left[0] >= right[0])
            {
                result.Add(left[0]);
                left.RemoveAt(0);
            }
            else
            {
                result.Add(right[0]);
                right.RemoveAt(0);
            }
        }
        //left or right be still be left so deal with it by removing 
        while (left.Count > 0)
        {
            result.Add(left[0]);
            left.RemoveAt(0);
        }
        while (right.Count > 0)
        {
            result.Add(right[0]);
            right.RemoveAt(0);
        }
        return result;
    }
    private static List<int> MergeGoingUp(List<int> left, List<int> right)
    {
        List<int> result = new List<int>();

        while (left.Count > 0 && right.Count > 0)
        {
            if (left[0] <= right[0])
            {
                result.Add(left[0]);
                left.RemoveAt(0);
            }
            else
            {
                result.Add(right[0]);
                right.RemoveAt(0);
            }
        }
        //left and right removal 
        while (left.Count > 0)
        {
            result.Add(left[0]);
            left.RemoveAt(0);
        }
        while (right.Count > 0)
        {
            result.Add(right[0]);
            right.RemoveAt(0);
        }
        return result;
    }

    //http://homepages.math.uic.edu/~leon/cs-mcs401-r07/handouts/mergesort.pdf
}