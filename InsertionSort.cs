namespace Assignment;

public class InsertionSort
{
    public static List<int> InsertionSortGoingDown(List<int> list)
    {
        //goes from 1 to length of list
        for (int i = 0; i <= list.Count - 2; i++)
        {
            //moves elements of the list that are higher than the key and goes one postion below
            for (int j = i + 1; j > 0; j--)
            {
                if (list[j - 1] < list[j])
                {
                    (list[j - 1], list[j]) = (list[j], list[j - 1]);
                }
            }
        }
        return list;
    }
    public static List<int> InsertionSortGoingUp(List<int> list)
    {
        for (int i = 0; i <= list.Count - 2; i++)
        {
            //moves elements of the list that are higher than the key and goes one postion ahead

            for (int j = i + 1; j > 0; j--)
            {
                if (list[j - 1] > list[j])
                {
                    (list[j - 1], list[j]) = (list[j], list[j - 1]);
                }
            }
        }
        return list;
    }

   
}