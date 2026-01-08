// See https://aka.ms/new-console-template for more information
using AlgorithmsProject;
Console.WriteLine("Hello, World!");


  StudentLinkedList list = new StudentLinkedList();

  Console.WriteLine(" ENTER 5 STUDENTS ");
  for (int i = 1; i <= 5; i++)
  {
       Console.WriteLine($" ENTER STUDENT NUMBER {i}");
       Console.Write(" NUMBER = ");
       int id = int.Parse(Console.ReadLine());
       Console.Write(" FULL NAME = ");
       string name = Console.ReadLine();
       Console.Write(" GOVERNORATE NAME = ");
       string Governorate = Console.ReadLine();
       Console.Write(" FIRST TEST MARK = ");
       double test1 = double.Parse(Console.ReadLine());
       Console.Write(" SECOND TEST MARK = ");
       double test2 = double.Parse(Console.ReadLine());

       list.AddEnd(new Student(id, name, Governorate, test1, test2));
  }

        while (true)
        {
            Console.WriteLine(" ENTER \n");
            Console.WriteLine("1 - SORT BY NAME ");
            Console.WriteLine("2 - SORT BY OUTCOME ");
            Console.WriteLine("3 - SHEARCHING FOR MARK ");
            Console.WriteLine("4 - ADD STUDENT TO START ");
            Console.WriteLine("5 - ADD STUDENT TO END ");
            Console.WriteLine("6 - SHOW ALL STUDENTS ");
            Console.WriteLine("0 - EXIT ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                
                case "1":
                    list.SortByName();
                    Console.WriteLine(" SORTED ");
                    break;
                case "2":
                    list.SortByOutcome();
                    Console.WriteLine(" SORTED ");
                    break;
                case "3":
                    Console.Write(" ENTER MARK : ");
                    double score = double.Parse(Console.ReadLine());
                    list.SearchByScore(score);
                    break;
                case "4":
                case "5":
                    Console.Write(" NUMBER : ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write(" FULL NAME : ");
                    string name = Console.ReadLine();
                    Console.Write(" GOVERNORATE NAME : ");
                    string province = Console.ReadLine();
                    Console.Write(" FIRST TEST MARK : ");
                    double exam1 = double.Parse(Console.ReadLine());
                    Console.Write(" SECOND TEST MARK : ");
                    double exam2 = double.Parse(Console.ReadLine());
                    Student newStudent = new Student(id, name, province, exam1, exam2);
                    if (choice == "5") list.AddStart(newStudent);
                    else list.AddEnd(newStudent);
                    Console.WriteLine(" ADDED .");
                    break;
                 case "6":
                    list.PrintAll();
                    break;
                 case "0":
                    return;
                 default:
                    Console.WriteLine(" ERROR!!! ..... CHOOSE ANOTHER NUMBER ");
                    break;
            }
        }