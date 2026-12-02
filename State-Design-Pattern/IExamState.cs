using System;
using System.Collections.Generic;
using System.Text;

namespace State_Design_Pattern
{
    public interface IExamState
    {
        void Start(Exam exam);  
        void closed(Exam exam);
        void publish(Exam exam);
    }
}
