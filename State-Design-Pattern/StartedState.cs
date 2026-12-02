using System;
using System.Collections.Generic;
using System.Text;

namespace State_Design_Pattern
{
    public class StartedState:IExamState
    {
        public void Start(Exam exam)
        {
            throw new InvalidOperationException("Cannot start exam in started state.");
        }
        public void closed(Exam exam)
        {
            exam.setSate(new ClosedState());
            Console.WriteLine("Exam closed.");
        }
        public void publish(Exam exam)
        {
            throw new InvalidOperationException("Cannot publish exam in started state.");
        }
    }
}
