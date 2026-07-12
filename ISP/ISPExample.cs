using System;

namespace SOLID.ISP
{
    public class ISPExample
    {
        public void Run()
        {
            Console.WriteLine("ISP example:");
            Console.WriteLine("Split one fat interface into smaller ones.");
            Console.WriteLine();

            /**
             * Problem: Manager can't work on a task and, at the same time, no one can assign tasks to the Manager, 
             * this WorkOnTask() should not be in the Manager class. 
             * But if we implement Manager class from the ILead interface; we must provide a concrete Method. 
             * Here we are forcing the Manager class to implement a WorkOnTask() method without a purpose. 
             * 
             * Solution: 
             * We have three roles, 
             * 1. managers can only divide and assign tasks, 
             * 2. TeamLead can divide and assign the jobs and work on them
             * 3. We need to divide the responsibilities by segregating the ILead interface for the programmer 
             *    that can only work on tasks.
             * **/

            var manager = new Manager();
            var programmer = new Programmer();
            var teamLead = new TeamLead();

            manager.AssignTask();
            manager.CreateSubTask();

            programmer.WorkOnTask();

            teamLead.AssignTask();
            teamLead.CreateSubTask();
            teamLead.WorkOnTask();

            Console.WriteLine();
            Console.WriteLine("ISP idea: each class only implements the methods it really needs.");
        }
    }

    
    public interface ILead
    {
        void AssignTask();
        void CreateSubTask();
    }

    public interface IProgrammer
    {
        void WorkOnTask();
    }

    /// <summary>
    /// managers can only divide and assign tasks
    /// </summary>
    public class Manager : ILead
    {
        public void AssignTask()
        {
            Console.WriteLine("Manager assigns work to the team.");
        }

        public void CreateSubTask()
        {
            Console.WriteLine("Manager creates a sub task.");
        }
    }

    public class Programmer : IProgrammer
    {
        public void WorkOnTask()
        {
            Console.WriteLine("Programmer works on the assigned task.");
        }
    }

    public class TeamLead : ILead, IProgrammer
    {
        public void AssignTask()
        {
            Console.WriteLine("TeamLead assigns work.");
        }

        public void CreateSubTask()
        {
            Console.WriteLine("TeamLead creates a sub task.");
        }

        public void WorkOnTask()
        {
            Console.WriteLine("TeamLead also works on the task when needed.");
        }
    }
}
