using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace StudentPortalAI.Agent
{
    internal class EnrollmentCountTool : ITool
    {
        private readonly StudentPortalReader _reader;

        public string Name => "enrollment_count";
        public string Description => "Answers how many courses a specific student is enrolled in.";
        public EnrollmentCountTool(StudentPortalReader reader)
        {
            _reader = reader;
        }

        public bool CanHandle(string question)
        {
            return question.Contains("enrolled", StringComparison.OrdinalIgnoreCase) ||
                   question.Contains("enrollment", StringComparison.OrdinalIgnoreCase) ||
                   question.Contains("how many courses", StringComparison.OrdinalIgnoreCase);
        }
        public string Execute(string question)
        {
            return _reader.GetEnrollmentCount(question);
        }
    }
}
