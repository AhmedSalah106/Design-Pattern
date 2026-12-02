using System;
using System.Collections.Generic;
using System.Text;

namespace State_Design_Pattern
{
    public class Exam
    {
        private IExamState _state;
        public Exam()
        {
            _state = new DraftState();
        }
        public void setSate(IExamState state)
        {
            _state = state;
        }

        public void Start()
        {
            _state.Start(this);
        }

        public void Closed()
        {
            _state.closed(this);
        }

        public void Publish()
        {
            _state.publish(this);
        }

    }
}
