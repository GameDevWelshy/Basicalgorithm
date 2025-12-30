namespace Assignment;
public class SelectionSort
{
    public static List<int> SelectionSortGoingup(List<int> list)
    {
        for (var i = 0; i <= list.Count; i++)
        {
             
            int min = i;
            for (int j = i + 1; j <= list.Count; j++)
            {
                if (list[min] > list[j])
                {
                    min = j;
                }
            }
            if (min != i)
            {
                var lowerValue = list[min];
                list[min] = list[i];
                list[i] = lowerValue;
            }
            
        }
        return list;
    }
    public static List<int> SeletionSortGoingDown(List<int> list)
    {
        for (var i = 0; i <= list.Count; i++)
        {
            int min = i;
            for (int j = i + 1; j <= list.Count; j++)
            {
                if (list[min] < list[j])
                {
                    min = j;
                }
            }
            if (min != i)
            {
                var lowerValue = list[min];
                list[min] = list[i];
                list[i] = lowerValue;
            }

        }
        return list;
    }
    
}