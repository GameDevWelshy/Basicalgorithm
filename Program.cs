using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment;
//looks cleaner i guess 
string s = " ";
//list of files
List<int> intShare_1_256 = ReadFile.Read_File("Share_1_256.txt");
List<int> intShare_2_256 = ReadFile.Read_File("Share_2_256.txt");
List<int> intShare_3_256 = ReadFile.Read_File("Share_3_256.txt");
List<int> intShare_1_2048 = ReadFile.Read_File("Share_1_2048.txt");
List<int> intShare_2_2048 = ReadFile.Read_File("Share_2_2048.txt");
List<int> intShare_3_2048 = ReadFile.Read_File("Share_3_2048.txt");

List<int> list = new List<int> { };
//while true allow user to input int value to choose share.txt file 

while (true)
{
    Console.WriteLine(@" 1 Share_1_256.txt  2 Share_2_256.txt  3 Share_3_256.txt  4 Share_1_2048.txt 5 Share_2_2048.txt  6 Share_3_2048.txt ");

    string file_choice = Console.ReadLine();
    //cases for each list being converted into int share files and beig held as list
    switch (file_choice)
    {
        case "1":
            {
                list = intShare_1_256;
                break;
            }
        case "2":
            {
                list = intShare_2_256;
                break;
            }
        case "3":
            {
                list = intShare_3_256;
                break;
            }
        case "4":
            {
                list = intShare_1_2048;
                break;
            }
        case "5":
            {
                list = intShare_2_2048;
                break;
            }
        case "6":
            {
                list = intShare_3_2048;
                break;
            }
        default:
            {
                //illegal value = try again 
                Console.WriteLine("Enter between 1-6 pls:)");
                break;
            }
    }

    while (true)
    {
        Console.Write(@"  1 Insertion Sort 3 Merge Sort 4 Binary Search 5 linear Search 6 Selection Sort ");

        string algorithm_choice = Console.ReadLine();

        switch (algorithm_choice)
        {
            case "1":
                {

                    //INSERTIONSORT
                    List<int> list_GoingUp = InsertionSort.InsertionSortGoingUp(list);
                   //var = read file which is in list
                    list_GoingUp = ReadFile.Get_Value(list);
                    // all items in list going up writes the item and a space due to there not being a space
                    foreach (var item in list_GoingUp)
                    {
                        
                        Console.Write(item + s);
                    }
                    //linebreak
                    Console.WriteLine("\r\n");
                    //same as above but going down 
                    List<int> listGoingDown = InsertionSort.InsertionSortGoingDown(list);
                    listGoingDown = ReadFile.Get_Value(list);
                    foreach (var item in listGoingDown)
                    {
                        Console.Write(item + s);
                    }
                    break;

                }
            case "2":
                
                {
                    //BUBBLESORT
                    //
                    BubbleSort.BubbleSortGoingup(list);
                    List<int> listGoingUp = ReadFile.Get_Value(list);
                    // all items in list going up writes the item and a space due to there not being a space
                    foreach (var item in listGoingUp)
                    {
                        Console.Write(item + s);
                    }
                    Console.WriteLine("\n");
                    BubbleSort.BubbleSortGoingDown(list);
                    List<int> listGoingDown = ReadFile.Get_Value(list);
                    // all items in list going up writes the item and a space due to there not being a space
                    foreach (var item in listGoingDown)
                    {
                        Console.Write(item + s);
                    }
                    break;
                    ;
                }
            case "3":
                //MERGESORT
                {
                    List<int> listGoingUp = MergeSort.MergeSortGoingDown(list);
                    listGoingUp = ReadFile.Get_Value(list);
                    foreach (var item in listGoingUp)
                    {
                        Console.Write(item + s);
                    }
                    Console.WriteLine("\n");

                    List<int> listGoingDown = MergeSort.MergeSortGoingUp(list);
                    listGoingDown = ReadFile.Get_Value(list);
                    foreach (var item in listGoingDown)
                    {
                        Console.Write(item + s);
                    }
                    break;
                }
            case "4":
                //BINARYSEARCH
                {
                    //counter to count loops :))
                    int counter = 0;
                    //i in list and adds to counter
                    foreach(var i in list)
                    {
                        Console.Write(i + "(" + counter + ")");
                        counter++;

                    }
                    //user input 
                    Console.Write("Type in the value");

                    int value = Int32.Parse(Console.ReadLine());
                    BinarySearch.Binary_Search(list, value);
                    break;
                }
            case "5":
                {
                    //LINEARSEARCH
                    int counter = 0;

                    foreach (var i in list)
                    {
                        Console.Write(i + "(" + counter + ") ");
                        counter++;
                    }
                    Console.Write("Type in the value: ");
                    int value = Int32.Parse(Console.ReadLine());
                    LinearSearch.Linear_Search(list, value);
                    break;
                }
            case "6":
                {

                    //SELECTIONSORT

                    List<int> list_GoingUp = SelectionSort.SelectionSortGoingup(list);
                    //var = read file which is in list
                    list_GoingUp = ReadFile.Get_Value(list);
                    // all items in list going up writes the item and a space due to there not being a space
                    foreach (var item in list_GoingUp)
                    {

                        Console.Write(item + s);
                    }
                    //linebreak
                    Console.WriteLine("\r\n");
                    //same as above but going down 
                    List<int> listGoingDown= SelectionSort.SeletionSortGoingDown(list);
                    listGoingDown = ReadFile.Get_Value(list);
                    foreach (var item in listGoingDown)
                    {
                        Console.Write(item + s);
                    }
                    break;

                }
            default:
                {
                    Console.WriteLine("Enter between 1-6 pls:)");
                    break;
                }
        }


    }
}