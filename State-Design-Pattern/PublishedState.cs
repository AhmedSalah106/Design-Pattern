using System;
using System.Collections.Generic;
using System.Text;

namespace State_Design_Pattern
{
    public class PublishedState : IExamState
    {
        public void Start(Exam exam)
        {
            Console.WriteLine("Starting exam in published state.");
            exam.setSate(new StartedState());
        }
        public void closed(Exam exam)
        {
            exam.setSate(new ClosedState());
            Console.WriteLine("Exam closed.");
        }
        public void publish(Exam exam)
        {
            throw new InvalidOperationException("Cannot publish exam in published state.");
        }
    }
}
