using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype_Design_Pattern
{
    public class Exam : IPrototype<Exam>
    {
        public string Subject { get; set; }
        public int Duration { get; set; }
        public Exam(string subject, int duration)
        {
            Subject = subject;
            Duration = duration;
        }
        public Exam()
        {
            
        }


        public override string ToString()
        {
            return $"Subject: {Subject}, Duration: {Duration} minutes";
        }

        public Exam Clone()
        {
            return new Exam
            {
                Duration = this.Duration,
                Subject = this.Subject
            };
        }
    }
}
