using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment;
using System.IO;
namespace Assignment;

public class ReadFile
{
    public static List<int> Get_Value(List<int> list)
    {
        List<int> values = new List<int>();
        //every loop skips 10 
        if (list.Count == 256)
        {
            for (int i = 0; i < list.Count; i = i + 10)
            {
                values.Add(list[i]);
            }
        }
        //2048 loop skips 50 
        else if (list.Count == 2048)
        {
            for (int i = 0; i < list.Count; i = i + 50)
            {
                values.Add(list[i]);
            }
        }
        return values;
    }
    //grabs files and holds them in the form of a list int and holds it as Read_file 
    public static List<int> Read_File(string filename)
    {
        //makes the list into a string to be manipulated later
        string[] strList = File.ReadAllLines("ShareFiles/" + filename);
        List<int> intList = new List<int>();
        //converts it into a int
        foreach (string num in strList)
        {
            intList.Add(Int32.Parse(num));
        }

        return intList;
    }



}