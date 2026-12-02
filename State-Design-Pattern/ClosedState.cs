using System;
using System.Collections.Generic;
using System.Text;

namespace State_Design_Pattern
{
    public class ClosedState : IExamState
    {
        public void Start(Exam exam)
        {
            throw new InvalidOperationException("Cannot start exam in closed state.");
        }
        public void closed(Exam exam)
        {
            throw new InvalidOperationException("Cannot close exam in closed state.");
        }
        public void publish(Exam exam)
        {
            throw new InvalidOperationException("Cannot publish exam in closed state.");
        }
    }
}
