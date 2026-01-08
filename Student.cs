using AlgorithmsProject;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsProject
{
    internal class Student
    {
        public int Id { set; get; }
        public string FullName {  set; get; }
        public string Governorate { set; get; }
        public double FirstMark { set; get; }
        public double SecondMark { set; get; }
        public Grade Estimate { set; get; }
        public double Outcome { set; get; }

        public enum Grade
        {
            Failed,
            Good,
            VeryGood,
            Excellent
        }


        public Student(int id, string fullName, string governorate, double firstMark, double secondMark)
        {
            Id = id;
            FullName = fullName;
            Governorate = governorate;
            FirstMark = firstMark;
            SecondMark = secondMark;
            Outcome = (firstMark + secondMark) / 2;
            Estimate = CalculateEstimate(Outcome);
        }

         Grade CalculateEstimate(double avg)
        {
            if (avg < 50)
                return Grade.Failed;
            else if (avg < 65) 
                  return Grade.Good;
            else if (avg < 80) 
                    return Grade.VeryGood;
            else return Grade.Excellent;
        }

        public void Print()
        {
            Console.WriteLine($" Id = {Id}, FullName = {FullName}, Governorate = {Governorate}, FirstMark = {FirstMark}, SecondMark: {SecondMark}, Estimate = {Estimate},Outcome = {Outcome} ");
        }
    }

    class Node
    {
        public Student Data;
        public Node Befor { get; set; }
        public Node Next { get; set; }

        public Node()
        { }
        public Node(Student data)
        {
            Data = data;
        }

    }

    class StudentLinkedList
    {
        Node start;
        Node end;

        public Node Start { get; set; }
        public Node End { get; set; }

        public StudentLinkedList() { }
        public StudentLinkedList(Student s)
        {
            Node newNode = new Node(s);
            start = end = newNode;
        }

        public void AddStart(Student s)
        {
            Node temp = new Node(s);
            if (start == null)
                start = end = temp;
            else
            {
                temp.Next = start;
                start.Befor = temp;
                start = temp;
            }
        }

        public void AddEnd(Student s)
        {
            Node temp = new Node(s);
            if (end == null)
            {
                start = end = temp;
            }
            else
            {
                end.Next = temp;
                temp.Befor = end;
                end = temp;
            }
        }

        public void PrintAll()
        {
            Node current = start;
            while (current != null)
            {
                current.Data.Print();
                current = current.Next;
            }
        }
        private List<Student> ToList()
        {
            List<Student> list = new List<Student>();
            Node current = start;
            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }
            return list;
        }

        public void SortByName()
        {
            List<Student> tempList = ToList();
            tempList.Sort((a, b) => a.FullName.CompareTo(b.FullName));
            RebuildFromList(tempList);
            Console.WriteLine(" SORTED ");
        }


        public void SortByOutcome()
        {
            List<Student> tempList = ToList();
            tempList.Sort((a, b) => a.Outcome.CompareTo(b.Outcome));
            RebuildFromList(tempList);
            Console.WriteLine(" SORTED ");
        }

        public void SearchByScore(double score)
        {
            Console.WriteLine($" STUDENT MARK = {score}");
            Search(start, score);
        }

        private void Search(Node node, double score)
        {
            if (node == null)
                return;
            if (node.Data.FirstMark == score || node.Data.SecondMark == score)
            {
                node.Data.Print();
            }
            Search(node.Next, score);
        }

        private void RebuildFromList(List<Student> list)
        {
            start = end = null;
            foreach (var student in list)
            {
                AddEnd(student);
            }
        }


    } 
}



